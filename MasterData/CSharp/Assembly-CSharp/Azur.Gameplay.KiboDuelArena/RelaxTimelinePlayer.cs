using System;
using System.Collections.Generic;
using System.Threading;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Cinemachine;
using Cysharp.Threading.Tasks;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.Guide;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Azur.Gameplay.KiboDuelArena;

public sealed class RelaxTimelinePlayer
{
	private const float DefaultRelaxTimelineIdleTime = 5f;

	private const float TimelineEndOffset = 0.001f;

	private const float TimelineLoadRetryInterval = 1f;

	private readonly Func<bool> m_IsBattleStageProvider;

	private readonly Action m_OnTimelineStarted;

	private readonly Action m_OnTimelineStopped;

	private readonly List<string> m_TimelinePaths = new List<string>();

	private readonly HashSet<string> m_TimelinePathSet = new HashSet<string>();

	private static readonly Dictionary<string, ITimeline> s_TimelineCache = new Dictionary<string, ITimeline>();

	private static readonly HashSet<ITimeline> s_RetainedTimelines = new HashSet<ITimeline>();

	private static int s_SceneCacheVersion;

	private ITimeline m_CurrentTimeline;

	private ITimeline m_NextTimeline;

	private CancellationTokenSource m_LoadCancellation;

	private CinemachineBlendDefinition m_PreviousBlend;

	private float m_IdleTime;

	private float m_RelaxTimelineIdleTime = 5f;

	private float m_CurrentTimelineElapsed;

	private float m_CurrentTimelineDuration;

	private float m_NextLoadRetryTime;

	private int m_CurrentTimelineIndex = -1;

	private int m_NextTimelineIndex = -1;

	private int m_PlayRequestVersion;

	private int m_PlaybackVersion;

	private int m_BlendOverrideVersion;

	private bool m_IsEnabled;

	private bool m_IsBattleStage;

	private bool m_IsLoading;

	private bool m_InputRegistered;

	private bool m_HasInput;

	private bool m_CutOverrideActive;

	private bool m_HasSavedBlend;

	private Vector3 m_CamBirdPos = Vector3.zero;

	public RelaxTimelinePlayer(Func<bool> isBattleStageProvider, Action onTimelineStarted = null, Action onTimelineStopped = null)
	{
		m_IsBattleStageProvider = isBattleStageProvider;
		m_OnTimelineStarted = onTimelineStarted;
		m_OnTimelineStopped = onTimelineStopped;
	}

	public void Start()
	{
		m_RelaxTimelineIdleTime = TDGameTable.QueryFloat(ConstType.KIBO_DUEL_RELAX_TIMELINE_ENTERTIME, 5f);
		if (!m_IsEnabled)
		{
			BuildTimelinePathList();
			m_IsEnabled = KiboDuelAPI.kiboDuelType != ClientKiboDuelType.KiboRing_PVP && TDGameTable.QueryBool(ConstType.KIBO_DUEL_RELAX_TIMELINE_SWITCH) && m_TimelinePaths.Count > 0 && TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(KiboDuelAPI.GetMapData().levelId).enableRelaxCam;
			if (!m_IsEnabled)
			{
				return;
			}
		}
		else
		{
			Suspend();
		}
		m_CamBirdPos = Vector3.zero;
		RegisterInput();
		ResetIdleState();
	}

	public void Suspend()
	{
		UnregisterInput();
		StopRelaxTimeline();
		ResetIdleState();
	}

	public void Stop()
	{
		m_IsEnabled = false;
		UnregisterInput();
		CancelLoading();
		StopRelaxTimeline();
		ResetIdleState();
	}

	public void Dispose()
	{
		Stop();
		m_TimelinePaths.Clear();
		m_TimelinePathSet.Clear();
	}

	public static void ReleaseSceneCache()
	{
		s_SceneCacheVersion++;
		foreach (ITimeline s_RetainedTimeline in s_RetainedTimelines)
		{
			ReleaseTimeline(s_RetainedTimeline);
		}
		s_RetainedTimelines.Clear();
		s_TimelineCache.Clear();
	}

	public void Update(float deltaTime)
	{
		if (!m_IsEnabled)
		{
			return;
		}
		if (m_HasInput || HasContinuousArenaInput())
		{
			m_HasInput = false;
			StopRelaxTimeline();
			ResetIdleState();
		}
		if (!IsBattleStage())
		{
			if (m_IsBattleStage || m_CurrentTimeline != null || m_IsLoading)
			{
				StopRelaxTimeline();
			}
			ResetIdleState();
			return;
		}
		if (!m_IsBattleStage)
		{
			m_IsBattleStage = true;
			m_IdleTime = 0f;
		}
		if (m_CurrentTimeline == null && !IsDefaultArenaCameraActive())
		{
			if (m_IsLoading)
			{
				StopRelaxTimeline();
			}
			m_IdleTime = 0f;
		}
		else if (m_CurrentTimeline != null && !IsDefaultArenaCameraActive() && !IsRelaxTimelineCameraActive(m_CurrentTimeline))
		{
			StopRelaxTimeline();
			m_IdleTime = 0f;
		}
		else if (m_CurrentTimeline != null && (!IsTimelineValid(m_CurrentTimeline) || !m_CurrentTimeline.gameObject.activeInHierarchy))
		{
			StopRelaxTimeline();
			m_IdleTime = 0f;
		}
		else if (m_CurrentTimeline != null)
		{
			UpdateCurrentTimeline(deltaTime);
		}
		else if (m_CurrentTimeline == null && !m_IsLoading)
		{
			m_IdleTime += deltaTime;
			if (m_IdleTime >= m_RelaxTimelineIdleTime)
			{
				StartNextTimeline();
			}
		}
	}

	private void BuildTimelinePathList()
	{
		m_TimelinePaths.Clear();
		m_TimelinePathSet.Clear();
		List<string> kiboDuelRelaxTimelinePaths = BattleConfigManager.Data.kiboDuelRelaxTimelinePaths;
		if (kiboDuelRelaxTimelinePaths == null)
		{
			return;
		}
		foreach (string item in kiboDuelRelaxTimelinePaths)
		{
			if (!string.IsNullOrWhiteSpace(item) && m_TimelinePathSet.Add(item))
			{
				m_TimelinePaths.Add(item);
			}
		}
	}

	private void RegisterInput()
	{
		if (!m_InputRegistered)
		{
			InputSystem.onActionChange += OnInputActionChange;
			m_InputRegistered = true;
		}
	}

	private void UnregisterInput()
	{
		if (m_InputRegistered)
		{
			InputSystem.onActionChange -= OnInputActionChange;
			m_InputRegistered = false;
		}
	}

	private void OnInputActionChange(object inputAction, InputActionChange actionChange)
	{
		if (actionChange == InputActionChange.ActionStarted || actionChange == InputActionChange.ActionPerformed)
		{
			m_HasInput = true;
		}
	}

	private void StartNextTimeline()
	{
		if (!m_IsLoading && m_CurrentTimeline == null && m_TimelinePaths.Count != 0)
		{
			int timelineIndex = SelectNextTimelineIndex();
			if (TryGetCachedTimeline(timelineIndex, out var timeline) && ActivateTimeline(timeline, timelineIndex))
			{
				PreloadNextTimeline();
			}
			else
			{
				LoadTimeline(timelineIndex, isPreload: false);
			}
		}
	}

	private void PreloadNextTimeline()
	{
		if (m_IsLoading || m_CurrentTimeline == null || m_NextTimeline != null || m_TimelinePaths.Count <= 1 || Time.unscaledTime < m_NextLoadRetryTime)
		{
			return;
		}
		int num = SelectNextTimelineIndex();
		if (num != m_CurrentTimelineIndex)
		{
			if (TryGetCachedTimeline(num, out var timeline))
			{
				m_NextTimeline = timeline;
				m_NextTimelineIndex = num;
			}
			else
			{
				LoadTimeline(num, isPreload: true);
			}
		}
	}

	private void LoadTimeline(int timelineIndex, bool isPreload)
	{
		m_IsLoading = true;
		string timelinePath = m_TimelinePaths.get_Item(timelineIndex);
		int requestVersion = ++m_PlayRequestVersion;
		int playbackVersion = m_PlaybackVersion;
		int sceneCacheVersion = s_SceneCacheVersion;
		m_LoadCancellation = new CancellationTokenSource();
		CancellationToken cancellationToken = m_LoadCancellation.Token;
		UniTask.Void(async () =>
		{
			ITimeline timeline = null;
			try
			{
				timeline = await TimelineManager.StoreNGet(timelinePath, 0, cancellationToken);
			}
			catch (OperationCanceledException)
			{
			}
			if (sceneCacheVersion != s_SceneCacheVersion)
			{
				ReleaseTimeline(timeline);
			}
			else
			{
				if (timeline != null)
				{
					timeline = CacheTimeline(timelinePath, timeline);
				}
				if (requestVersion == m_PlayRequestVersion && !cancellationToken.IsCancellationRequested && m_IsEnabled)
				{
					ClearLoadCancellation();
					m_IsLoading = false;
					if (timeline == null)
					{
						if (isPreload)
						{
							m_NextLoadRetryTime = Time.unscaledTime + 1f;
						}
						else
						{
							m_IdleTime = 0f;
						}
						MJLog.LogError("[ARENA] Relax timeline load failed:{0}", timelinePath, ELogModule.KiboArena);
					}
					else if (playbackVersion == m_PlaybackVersion)
					{
						if (isPreload)
						{
							if (m_CurrentTimeline != null && timelineIndex != m_CurrentTimelineIndex && CanContinueRelaxTimeline(m_CurrentTimeline))
							{
								m_NextTimeline = timeline;
								m_NextTimelineIndex = timelineIndex;
							}
						}
						else if (CanPlayRelaxTimeline() && m_CurrentTimeline == null && ActivateTimeline(timeline, timelineIndex))
						{
							PreloadNextTimeline();
						}
					}
				}
			}
		});
	}

	private static ITimeline CacheTimeline(string timelinePath, ITimeline timeline)
	{
		if (!IsTimelineValid(timeline))
		{
			return null;
		}
		timeline.autoFree = false;
		DeactivateTimeline(timeline);
		s_RetainedTimelines.Add(timeline);
		if (s_TimelineCache.TryGetValue(timelinePath, out var value) && IsTimelineValid(value))
		{
			return value;
		}
		s_TimelineCache.set_Item(timelinePath, timeline);
		return timeline;
	}

	private bool TryGetCachedTimeline(int timelineIndex, out ITimeline timeline)
	{
		string key = m_TimelinePaths.get_Item(timelineIndex);
		if (s_TimelineCache.TryGetValue(key, out timeline) && IsTimelineValid(timeline))
		{
			return true;
		}
		s_TimelineCache.Remove(key);
		timeline = null;
		return false;
	}

	private bool ActivateTimeline(ITimeline timeline, int timelineIndex)
	{
		if (!IsTimelineValid(timeline))
		{
			return false;
		}
		m_CurrentTimeline = timeline;
		m_CurrentTimelineIndex = timelineIndex;
		m_CurrentTimelineElapsed = 0f;
		m_CurrentTimelineDuration = 0f;
		m_NextLoadRetryTime = 0f;
		timeline.autoFree = false;
		GameObject gameObject = timeline.gameObject;
		gameObject.SetActive(value: false);
		if (m_CamBirdPos == Vector3.zero)
		{
			KiboDuelSceneData mapData = KiboDuelAPI.GetMapData();
			if (mapData != null)
			{
				Vector3 endPos = mapData.GetEndPos(ECampType.Blue);
				Vector3 endPos2 = mapData.GetEndPos(ECampType.Red);
				m_CamBirdPos = (endPos + endPos2) * 0.5f;
			}
		}
		timeline.Bind(null, ETimelineBindType.Origin, m_CamBirdPos, Vector3.zero, canBreak: false, null, null);
		Transform transform = gameObject.transform;
		transform.SetParent(null, worldPositionStays: false);
		transform.SetPositionAndRotation(m_CamBirdPos, Quaternion.identity);
		ApplyCutBlend();
		gameObject.SetActive(value: true);
		timeline.Play();
		timeline.SetTime(0f);
		m_CurrentTimelineDuration = Mathf.Max(0f, timeline.duration);
		m_OnTimelineStarted?.Invoke();
		return true;
	}

	private void UpdateCurrentTimeline(float deltaTime)
	{
		if (m_NextTimeline == null && !m_IsLoading)
		{
			PreloadNextTimeline();
		}
		if (m_CurrentTimelineDuration <= 0.001f)
		{
			m_CurrentTimelineDuration = Mathf.Max(0f, m_CurrentTimeline.duration);
			if (m_CurrentTimelineDuration <= 0.001f)
			{
				return;
			}
		}
		m_CurrentTimelineElapsed += deltaTime;
		if (!(m_CurrentTimelineElapsed < GetTimelineSwitchTime(deltaTime)))
		{
			if (m_NextTimeline != null)
			{
				SwitchToNextTimeline();
			}
			else
			{
				RestartCurrentTimeline();
			}
		}
	}

	private float GetTimelineSwitchTime(float deltaTime)
	{
		return Mathf.Max(0f, m_CurrentTimelineDuration - Mathf.Max(deltaTime, 0.001f));
	}

	private void RestartCurrentTimeline()
	{
		if (IsTimelineValid(m_CurrentTimeline))
		{
			m_CurrentTimelineElapsed = 0f;
			m_CurrentTimeline.SetTime(0f);
			m_CurrentTimeline.Play();
		}
	}

	private void SwitchToNextTimeline()
	{
		if (m_CurrentTimeline == null || m_NextTimeline == null)
		{
			return;
		}
		if (!CanContinueRelaxTimeline(m_CurrentTimeline))
		{
			StopRelaxTimeline();
			return;
		}
		ITimeline currentTimeline = m_CurrentTimeline;
		ITimeline nextTimeline = m_NextTimeline;
		int nextTimelineIndex = m_NextTimelineIndex;
		m_NextTimeline = null;
		m_NextTimelineIndex = -1;
		if (!ActivateTimeline(nextTimeline, nextTimelineIndex))
		{
			m_NextLoadRetryTime = Time.unscaledTime + 1f;
			RestartCurrentTimeline();
		}
		else
		{
			DeactivateTimeline(currentTimeline);
			PreloadNextTimeline();
		}
	}

	private bool CanPlayRelaxTimeline()
	{
		if (m_IsEnabled && IsBattleStage() && !m_HasInput)
		{
			return IsDefaultArenaCameraActive();
		}
		return false;
	}

	private int SelectNextTimelineIndex()
	{
		if (m_TimelinePaths.Count == 1)
		{
			return 0;
		}
		if (m_CurrentTimelineIndex < 0 || m_CurrentTimelineIndex >= m_TimelinePaths.Count)
		{
			return UnityEngine.Random.Range(0, m_TimelinePaths.Count);
		}
		int num = UnityEngine.Random.Range(0, m_TimelinePaths.Count - 1);
		if (num >= m_CurrentTimelineIndex)
		{
			num++;
		}
		return num;
	}

	private void StopRelaxTimeline()
	{
		m_PlaybackVersion++;
		ITimeline currentTimeline = m_CurrentTimeline;
		ITimeline nextTimeline = m_NextTimeline;
		m_CurrentTimeline = null;
		m_NextTimeline = null;
		m_NextTimelineIndex = -1;
		m_CurrentTimelineElapsed = 0f;
		m_CurrentTimelineDuration = 0f;
		m_NextLoadRetryTime = 0f;
		DeactivateTimeline(currentTimeline);
		if (nextTimeline != currentTimeline)
		{
			DeactivateTimeline(nextTimeline);
		}
		ScheduleRestoreBlend();
		if (currentTimeline != null)
		{
			m_OnTimelineStopped?.Invoke();
		}
	}

	private void CancelLoading()
	{
		if (m_IsLoading || m_LoadCancellation != null)
		{
			m_PlayRequestVersion++;
			m_IsLoading = false;
			if (m_LoadCancellation != null)
			{
				m_LoadCancellation.Cancel();
				m_LoadCancellation.Dispose();
				m_LoadCancellation = null;
			}
		}
	}

	private void ClearLoadCancellation()
	{
		m_LoadCancellation?.Dispose();
		m_LoadCancellation = null;
	}

	private static void DeactivateTimeline(ITimeline timeline)
	{
		if (IsTimelineValid(timeline))
		{
			timeline.Stop();
			if (timeline.gameObject != null)
			{
				timeline.gameObject.SetActive(value: false);
			}
		}
	}

	private static void ReleaseTimeline(ITimeline timeline)
	{
		if (IsTimelineValid(timeline))
		{
			DeactivateTimeline(timeline);
			TimelineManager.Free(timeline);
		}
	}

	private static bool IsTimelineValid(ITimeline timeline)
	{
		if (timeline == null)
		{
			return false;
		}
		if (timeline is UnityEngine.Object obj && obj == null)
		{
			return false;
		}
		if (timeline is TimelineControl timelineControl && timelineControl.playableDirector == null)
		{
			return false;
		}
		return timeline.gameObject != null;
	}

	private void ApplyCutBlend()
	{
		CinemachineBrain mainCameraBrain = CameraManager.GetMainCameraBrain();
		if (!(mainCameraBrain == null))
		{
			m_BlendOverrideVersion++;
			if (!m_HasSavedBlend)
			{
				m_PreviousBlend = mainCameraBrain.m_DefaultBlend;
				m_HasSavedBlend = true;
			}
			CinemachineBlendDefinition defaultBlend = mainCameraBrain.m_DefaultBlend;
			defaultBlend.m_Style = CinemachineBlendDefinition.Style.Cut;
			defaultBlend.m_Time = 0f;
			mainCameraBrain.m_DefaultBlend = defaultBlend;
			m_CutOverrideActive = true;
		}
	}

	private void ScheduleRestoreBlend()
	{
		if (!m_HasSavedBlend)
		{
			return;
		}
		m_CutOverrideActive = false;
		int restoreVersion = ++m_BlendOverrideVersion;
		UniTask.Void(async () =>
		{
			await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
			if (restoreVersion == m_BlendOverrideVersion && !m_CutOverrideActive && m_HasSavedBlend)
			{
				CinemachineBrain mainCameraBrain = CameraManager.GetMainCameraBrain();
				if (mainCameraBrain != null)
				{
					mainCameraBrain.m_DefaultBlend = m_PreviousBlend;
				}
				m_HasSavedBlend = false;
			}
		});
	}

	private static bool IsDefaultArenaCameraActive()
	{
		NewCameraTacticsBase tactics = CameraManager.GetTactics();
		if (tactics != null)
		{
			return tactics.cameraType == ECameraType.BirdViewRotateNew;
		}
		return false;
	}

	private bool CanContinueRelaxTimeline(ITimeline timeline)
	{
		if (m_IsEnabled && IsBattleStage() && !m_HasInput)
		{
			if (!IsDefaultArenaCameraActive())
			{
				return IsRelaxTimelineCameraActive(timeline);
			}
			return true;
		}
		return false;
	}

	private bool IsBattleStage()
	{
		return m_IsBattleStageProvider?.Invoke() ?? false;
	}

	private static bool IsRelaxTimelineCameraActive(ITimeline timeline)
	{
		if (!IsTimelineValid(timeline))
		{
			return false;
		}
		NewCameraTacticsBase tactics = CameraManager.GetTactics();
		if (tactics == null || tactics.cameraType != ECameraType.ForeignManaged || tactics.cineMachineCamera == null)
		{
			return false;
		}
		Transform transform = timeline.gameObject.transform;
		Transform transform2 = tactics.cineMachineCamera.transform;
		if (!(transform2 == transform))
		{
			return transform2.IsChildOf(transform);
		}
		return true;
	}

	private static bool HasContinuousArenaInput()
	{
		InputManager.EInputAxisType key = InputManager.EInputAxisType.EArenaRotateCamera;
		if (!GuideConst.InputAxisKey2ActionMap.TryGetValue(key, out var value))
		{
			return false;
		}
		InputAction action = InputManager.GetAction(value);
		if (action != null && action.enabled)
		{
			return action.ReadValue<Vector2>().sqrMagnitude > 0.0001f;
		}
		return false;
	}

	private void ResetIdleState()
	{
		m_IdleTime = 0f;
		m_IsBattleStage = false;
		m_HasInput = false;
	}
}
