using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.CommonSettle;
using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cinemachine;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.WorldHud;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.CountSheep;

public class CountSheep : IUpdatablePlayableModule, IPlayableModule, IClass
{
	private enum ModelPickScreenStatus
	{
		Valid,
		InvalidEntity,
		InvalidHitPoint,
		InactiveHitPoint,
		OutsideCameraClip
	}

	private struct ModelPickTarget
	{
		public EntityHandle entityHandle;

		public Transform hitPoint;
	}

	private struct ScreenPickEvaluation
	{
		public bool hasCamera;

		public int totalCount;

		public int validCount;

		public int inRangeCount;

		public int invalidEntityCount;

		public int invalidHitPointCount;

		public int inactiveHitPointCount;

		public int outsideCameraClipCount;

		public float selectedDepth;

		public float selectedScreenDistanceSqr;
	}

	private PlayableUnit m_PlayableUnit;

	private CountSheepInitData m_InitData;

	private CountSheepWaveController m_WaveController;

	private PageCountCloudOptions m_CountCloudOptions;

	private PlayableSettlePageComponent m_SettlePageComp;

	private int m_TotalTargetCount;

	private int m_Score;

	private int m_RewardTier;

	private int[] m_WaveTargetCounts;

	private HashSet<int> m_TargetUnitIds;

	private HashSet<int> m_TargetEntityIds;

	private HashSet<int> m_SelectedEntityIds;

	private readonly Dictionary<int, float> m_WrongKiboNextClickableTimes = new Dictionary<int, float>(32);

	private bool m_IsPlaying;

	private bool m_IsExitConfirmDialogOpened;

	private int m_CurrentWave;

	private int m_LastActivatedWave;

	private int m_LastRequestedActivationWave;

	private int m_StartReadyWaveCount;

	private int m_ActiveWaveWindowCount;

	private bool m_HasCurrentWaveCompleted;

	private bool m_IsInitialized;

	private bool m_IsGameStartRequested;

	private bool m_HasWavePrepareFailed;

	private bool m_IsPrewarmRequested;

	private bool m_HasPrewarmStarted;

	private bool m_HasWavePrepareAbortTriggered;

	private float m_GameStartRequestTime;

	private Action m_OnPreparedGameStarted;

	private List<ModelPickTarget> m_ModelPickTargets;

	private List<EffectPool.EffectHandleRef> m_SelectedEffectHandleRefs;

	private static readonly HashSet<CountSheep> s_CountGameAudioStateOwners = new HashSet<CountSheep>();

	private static bool s_IsModelPickDebugVisible = PlayerPrefs.GetInt("CountSheepModelPickDebugVisible", 0) == 1;

	public const float DEFAULT_MODEL_PICK_WORLD_RADIUS = 0.5f;

	public const float DEFAULT_MODEL_PICK_TOLERANCE_REFERENCE_PIXELS = 32f;

	public const float DEFAULT_RETURN_MARK_INTERVAL = 0.5f;

	public const float DEFAULT_WRONG_KIBO_CLICK_COOLDOWN = 2f;

	private const float MODEL_PICK_REFERENCE_SCREEN_HEIGHT = 1080f;

	private const float RETURN_MARK_EDGE_PADDING_REFERENCE_PIXELS = 64f;

	private const string MODEL_PICK_HIT_POINT = "HitPoint";

	private const string PLAYER_START_TAG = "start";

	private const string MODEL_PICK_DEBUG_VISIBLE_PLAYER_PREFS_KEY = "CountSheepModelPickDebugVisible";

	private const string COUNT_SHEEP_STAR_EFFECT_PATH = "Effect/World/Puzzle/pre_puzzle_countsheep_star.prefab";

	private const string COUNT_GAME_AUDIO_STATE_GROUP = "CountGame";

	private const string COUNT_GAME_AUDIO_STATE_IN = "In";

	private const string COUNT_GAME_AUDIO_STATE_OUT = "Out";

	private const string COUNT_GAME_AUDIO_COUNT_RESET = "Play_SFX_System_CountGame_Count_Reset";

	private const int SEGMENT_REWARD_TIER_COUNT = 3;

	private const int DEFAULT_START_READY_WAVE_COUNT = 3;

	private const int MOBILE_START_READY_WAVE_COUNT = 3;

	private const int DEFAULT_ACTIVE_WAVE_WINDOW_COUNT = 3;

	private const int MOBILE_ACTIVE_WAVE_WINDOW_COUNT = 3;

	private const int WAVE_PREPARE_STARTS_PER_UPDATE = 1;

	private const int WAVE_PREPARE_MAX_IN_FLIGHT = 2;

	private const float MIN_RETURN_PATH_DISTANCE = 0.001f;

	private const float MIN_CAMERA_TRAVEL_DURATION = 0.001f;

	private const float TRY_START_TIME_OUT = 30f;

	private WavePathRange[] m_WavePathRanges;

	private float m_StartPathPosition;

	private float m_CameraTravelDuration;

	private float m_CameraTravelElapsedDuration;

	private float m_CameraTravelStartPosition;

	private float m_CameraTravelEndPosition;

	private float[] m_CameraTravelSegmentEndPositions;

	private float[] m_CameraTravelSegmentEndDurations;

	private float[] m_CameraTravelSegmentSpeeds;

	private DollyTrackComponent m_CameraDolly;

	private float m_CameraDollySpeed;

	private CinemachineTrackedDolly m_CameraTrackedDolly;

	private bool m_IsCameraProgressRunning;

	private bool m_IsReturning;

	private bool m_IsSettleAnimationComplete;

	private bool m_HasPlayerStartPlacement;

	private bool m_IsPlayerStartPending;

	private bool m_HasSavedPlayerTransform;

	private Vector3 m_SavedPlayerPosition;

	private WorldCameraManager m_ExitCameraManager;

	private WorldCinemachineCollider m_ExitWorldCameraCollider;

	private WorldCinemachineCollider m_ExitRiderCameraCollider;

	private bool m_ExitWorldCameraApplyCollision;

	private bool m_ExitRiderCameraApplyCollision;

	private List<List<int>> m_PerWaveTargetEntityIds;

	private List<List<EntityHandle>> m_PerWaveEntityHandles;

	private Queue<int> m_ReturnMarkQueue;

	private Queue<int> m_ReturnPendingMarkQueue;

	private float m_ReturnMarkTimer;

	private int m_ReturnEndPathPoint = -1;

	private int m_ReturnEndReachedFrame = -1;

	public Action<int> OnKiboSelectSuccess;

	public Action OnCurrentWaveComplete;

	public Action<bool> OnGameEndCallback;

	public Action OnAllWavesTraversed;

	public Action OnGamePreparedFailed;

	public bool isUnique => false;

	public uint objIndex { get; set; }

	public int version { get; set; }

	PlayableUnit IPlayableModule.playableUnit
	{
		get
		{
			return m_PlayableUnit;
		}
		set
		{
			m_PlayableUnit = value;
		}
	}

	public int TotalTargetCount => m_TotalTargetCount;

	public int CurrentScore => m_Score;

	public bool IsSuccess => m_RewardTier > 0;

	public bool IsHighestReward => m_RewardTier == 3;

	public static bool GetIsModelPickDebugVisible()
	{
		return s_IsModelPickDebugVisible;
	}

	public static void SetIsModelPickDebugVisible(bool isVisible)
	{
		s_IsModelPickDebugVisible = isVisible;
		PlayerPrefs.SetInt("CountSheepModelPickDebugVisible", isVisible ? 1 : 0);
	}

	public void OnCreate()
	{
	}

	public void OnPlayableStart()
	{
		try
		{
			AcquireCountGameAudioState();
			RequestWavePrewarm();
		}
		catch
		{
			ReleaseCountGameAudioState();
			throw;
		}
	}

	public void OnPlayableStop()
	{
		try
		{
			StopGame();
		}
		finally
		{
			ReleaseCountGameAudioState();
		}
	}

	public void OnRenderUpdate(float deltaTime)
	{
		if (m_IsReturning && m_IsSettleAnimationComplete)
		{
			UpdateReturnMark(deltaTime);
			if (m_ReturnEndReachedFrame >= 0 && Time.frameCount > m_ReturnEndReachedFrame && CanCompleteReturnMark())
			{
				OnReturnComplete();
			}
		}
	}

	public void OnReset()
	{
		try
		{
			StopGame();
		}
		finally
		{
			ReleaseCountGameAudioState();
		}
	}

	private void AcquireCountGameAudioState()
	{
		if (s_CountGameAudioStateOwners.Add(this) && s_CountGameAudioStateOwners.Count <= 1 && !SetCountGameAudioState("In"))
		{
			s_CountGameAudioStateOwners.Remove(this);
		}
	}

	private void ReleaseCountGameAudioState()
	{
		if (s_CountGameAudioStateOwners.Remove(this) && s_CountGameAudioStateOwners.Count == 0)
		{
			SetCountGameAudioState("Out");
		}
	}

	private static bool SetCountGameAudioState(string stateName)
	{
		AKRESULT aKRESULT = AudioManager.SetState("CountGame", stateName);
		if (aKRESULT == AKRESULT.AK_Success)
		{
			return true;
		}
		MJLog.LogError("[CountSheep] Set Wwise State failed. group:{0}, state:{1}, result:{2}", "CountGame", stateName, aKRESULT, ELogModule.Audio);
		return false;
	}

	public void OnUpdate(float deltaTime)
	{
		CheckGameStartTimeout();
		if (m_HasPrewarmStarted && m_WaveController != null)
		{
			m_WaveController.PumpPrepareRequests(1, 2);
			if (m_HasWavePrepareFailed && (m_IsGameStartRequested || m_IsPlaying))
			{
				AbortGameForWavePrepareFailure();
			}
		}
	}

	public void OnWorldUpdate(float deltaTime)
	{
		UpdateCameraProgress();
	}

	public void RegisterOnStartEvent(Action<IPlayableModule> cb)
	{
	}

	public void RegisterOnStopEvent(Action<IPlayableModule, bool> cb)
	{
	}

	public void UnregisterOnStartEvent(Action<IPlayableModule> cb)
	{
	}

	public void UnregisterOnStopEvent(Action<IPlayableModule, bool> cb)
	{
	}

	public void Initialize(CountSheepInitData initData)
	{
		SetAllEntityIgnoreAoiEffectCulling(ignore: false);
		ClearSelectedEffects();
		m_IsInitialized = false;
		m_HasPrewarmStarted = false;
		m_HasPlayerStartPlacement = false;
		m_IsPlayerStartPending = false;
		m_HasSavedPlayerTransform = false;
		m_SavedPlayerPosition = Vector3.zero;
		m_HasWavePrepareFailed = false;
		m_HasWavePrepareAbortTriggered = false;
		m_InitData = initData;
		bool isMobilePlatform = AppConfigManager.IsMobilePlatform;
		m_StartReadyWaveCount = (isMobilePlatform ? 3 : 3);
		m_ActiveWaveWindowCount = (isMobilePlatform ? 3 : 3);
		if (m_InitData.modelPickWorldRadius <= 0f)
		{
			m_InitData.modelPickWorldRadius = 0.5f;
		}
		if (m_InitData.modelPickToleranceReferencePixels <= 0f)
		{
			m_InitData.modelPickToleranceReferencePixels = 32f;
		}
		if (m_InitData.returnMarkInterval <= 0f)
		{
			m_InitData.returnMarkInterval = 0.5f;
		}
		if (m_InitData.wrongKiboClickCooldown <= 0f)
		{
			m_InitData.wrongKiboClickCooldown = 2f;
		}
		m_TargetEntityIds = new HashSet<int>();
		m_SelectedEntityIds = new HashSet<int>();
		m_TargetUnitIds = new HashSet<int>();
		int[] targetUnitIds = initData.targetUnitIds;
		if (targetUnitIds != null)
		{
			foreach (int num in targetUnitIds)
			{
				if (num > 0)
				{
					m_TargetUnitIds.Add(num);
				}
			}
		}
		m_ModelPickTargets = new List<ModelPickTarget>(32);
		m_PerWaveTargetEntityIds = new List<List<int>>(initData.waveTags?.Length ?? 0);
		m_PerWaveEntityHandles = new List<List<EntityHandle>>(initData.waveTags?.Length ?? 0);
		if (m_WaveController == null)
		{
			m_WaveController = new CountSheepWaveController();
		}
		m_IsInitialized = m_WaveController.Initialize(m_PlayableUnit, initData.waveTags, OnSpawnerPrepared, OnWavePrepared, OnAllWavesPrepared, OnWavePrepareFailed);
		if (m_IsInitialized)
		{
			CountTargetsFromTable(initData);
			m_SelectedEffectHandleRefs = new List<EffectPool.EffectHandleRef>(m_TotalTargetCount);
			for (int j = 0; j < m_WaveController.waveCount; j++)
			{
				m_PerWaveTargetEntityIds.Add(new List<int>(m_WaveTargetCounts[j]));
				m_PerWaveEntityHandles.Add(new List<EntityHandle>());
			}
			m_WavePathRanges = initData.wavePathRanges ?? Array.Empty<WavePathRange>();
			m_StartPathPosition = ((m_WavePathRanges.Length != 0) ? m_WavePathRanges[0].start : 0f);
			TryStartWavePrewarm();
		}
	}

	private void RequestWavePrewarm()
	{
		m_IsPrewarmRequested = true;
		TryStartWavePrewarm();
	}

	private void TryStartWavePrewarm()
	{
		if (m_IsPrewarmRequested && !m_HasPrewarmStarted && m_IsInitialized && m_WaveController != null)
		{
			m_HasPrewarmStarted = true;
			m_WaveController.BeginPrepareWaves(m_StartReadyWaveCount);
			m_WaveController.PumpPrepareRequests(1, 2);
		}
	}

	private bool ValidatePathConfiguration()
	{
		if (!m_IsInitialized || m_WaveController == null || m_WaveController.waveCount == 0)
		{
			MJLog.LogError("[CountSheep][{0}] wave controller is not initialized", m_PlayableUnit.id, ELogModule.Playable);
			return false;
		}
		if (m_WavePathRanges.Length < m_WaveController.waveCount)
		{
			MJLog.LogError("[CountSheep][{0}] wave path range count:{1} is less than wave count:{2}", m_PlayableUnit.id, m_WavePathRanges.Length, m_WaveController.waveCount, ELogModule.Playable);
			return false;
		}
		if ((float)m_InitData.cameraReturnPathPoint <= m_StartPathPosition)
		{
			MJLog.LogError("[CountSheep][{0}] invalid camera path range. start:{1}, return:{2}", m_PlayableUnit.id, m_StartPathPosition, m_InitData.cameraReturnPathPoint, ELogModule.Playable);
			return false;
		}
		if (!TryInitializeReturnPath())
		{
			return false;
		}
		return true;
	}

	private bool TryInitializeReturnPath()
	{
		ResetReturnPathData();
		DollyTrackComponent dollyTrackComponent = (CameraManager.GetTactics(ECameraType.WorldCommon) as WorldCommonCameraTacticsManager)?.GetCameraComponent<DollyTrackComponent>();
		CinemachineTrackedDolly cinemachineTrackedDolly = dollyTrackComponent?.trackedDolly;
		CinemachinePathBase cinemachinePathBase = cinemachineTrackedDolly?.m_Path;
		if (cinemachinePathBase == null)
		{
			MJLog.LogError("[CountSheep][{0}] camera dolly path is unavailable", m_PlayableUnit.id, ELogModule.Playable);
			return false;
		}
		if (cinemachinePathBase.Looped)
		{
			MJLog.LogError("[CountSheep][{0}] camera dolly path must not be looped", m_PlayableUnit.id, ELogModule.Playable);
			return false;
		}
		int num = Mathf.RoundToInt(cinemachinePathBase.MaxPos);
		if (num < 0 || m_InitData.cameraReturnPathPoint > num)
		{
			MJLog.LogError("[CountSheep][{0}] camera return path point:{1} exceeds last path point:{2}", m_PlayableUnit.id, m_InitData.cameraReturnPathPoint, num, ELogModule.Playable);
			return false;
		}
		float num2 = cinemachinePathBase.FromPathNativeUnits(m_InitData.cameraReturnPathPoint, CinemachinePathBase.PositionUnits.Distance);
		if (cinemachinePathBase.PathLength - num2 <= 0.001f)
		{
			MJLog.LogError("[CountSheep][{0}] return path distance is invalid. start:{1}, pathLength:{2}", m_PlayableUnit.id, num2, cinemachinePathBase.PathLength, ELogModule.Playable);
			return false;
		}
		m_ReturnEndPathPoint = num;
		return TryCalculateCameraTravelDuration(dollyTrackComponent, cinemachineTrackedDolly, cinemachinePathBase);
	}

	private bool TryCalculateCameraTravelDuration(DollyTrackComponent dolly, CinemachineTrackedDolly trackedDolly, CinemachinePathBase path)
	{
		float start = m_WavePathRanges[0].start;
		float end = m_WavePathRanges[m_WaveController.waveCount - 1].end;
		if (start < path.MinPos || end > path.MaxPos || end <= start || end > (float)m_InitData.cameraReturnPathPoint)
		{
			MJLog.LogError("[CountSheep][{0}] invalid camera travel range. start:{1}, end:{2}, return:{3}, path:[{4},{5}]", m_PlayableUnit.id, start, end, m_InitData.cameraReturnPathPoint, path.MinPos, path.MaxPos, ELogModule.Playable);
			return false;
		}
		if (dolly.speed <= 0f || float.IsNaN(dolly.speed) || float.IsInfinity(dolly.speed))
		{
			MJLog.LogError("[CountSheep][{0}] camera dolly speed is invalid:{1}", m_PlayableUnit.id, dolly.speed, ELogModule.Playable);
			return false;
		}
		DollyTrackPath dollyTrackPath = path as DollyTrackPath;
		if (dollyTrackPath == null)
		{
			MJLog.LogError("[CountSheep][{0}] camera dolly path does not support waypoint speed", m_PlayableUnit.id, ELogModule.Playable);
			return false;
		}
		float num = 0f;
		float num2 = start;
		int num3 = Mathf.CeilToInt(end) - Mathf.FloorToInt(start);
		float[] array = new float[num3];
		float[] array2 = new float[num3];
		float[] array3 = new float[num3];
		for (int i = 0; i < num3; i++)
		{
			float num4 = Mathf.Min(Mathf.Floor(num2) + 1f, end);
			float num5 = path.FromPathNativeUnits(num2, trackedDolly.m_PositionUnits);
			float num6 = path.FromPathNativeUnits(num4, trackedDolly.m_PositionUnits);
			float num7 = Mathf.Abs(num6 - num5);
			float num8 = dolly.speed * dollyTrackPath.EvaluateSpeed(num2);
			num += num7 / num8;
			array[i] = num6;
			array2[i] = num;
			array3[i] = num8;
			num2 = num4;
		}
		if (num <= 0.001f || float.IsNaN(num) || float.IsInfinity(num))
		{
			MJLog.LogError("[CountSheep][{0}] camera travel duration is invalid. start:{1}, end:{2}, duration:{3}", m_PlayableUnit.id, start, end, num, ELogModule.Playable);
			return false;
		}
		m_CameraTravelDuration = num;
		m_CameraTravelStartPosition = path.FromPathNativeUnits(start, trackedDolly.m_PositionUnits);
		m_CameraTravelEndPosition = array[num3 - 1];
		m_CameraTravelSegmentEndPositions = array;
		m_CameraTravelSegmentEndDurations = array2;
		m_CameraTravelSegmentSpeeds = array3;
		m_CameraDolly = dolly;
		m_CameraDollySpeed = dolly.speed;
		m_CameraTrackedDolly = trackedDolly;
		return true;
	}

	public void StartCameraProgress()
	{
		if (!m_IsPlaying || m_CameraDolly == null || m_CameraTrackedDolly == null || m_CameraTravelSegmentEndPositions == null)
		{
			MJLog.LogError("[CountSheep][{0}] camera progress cannot start before path initialization", m_PlayableUnit.id, ELogModule.Playable);
			return;
		}
		m_CameraDolly.SetSpeed(m_CameraDollySpeed);
		m_IsCameraProgressRunning = true;
		UpdateCameraProgress();
	}

	private void UpdateCameraProgress()
	{
		if (m_IsCameraProgressRunning && !(m_CameraTrackedDolly == null))
		{
			float pathPosition = m_CameraTrackedDolly.m_PathPosition;
			float cameraTravelElapsedDuration = CalculateCameraTravelElapsedDuration(pathPosition);
			m_CameraTravelElapsedDuration = cameraTravelElapsedDuration;
			m_CountCloudOptions?.SetTravelElapsedDuration(m_CameraTravelElapsedDuration);
			if (pathPosition >= m_CameraTravelEndPosition)
			{
				m_IsCameraProgressRunning = false;
			}
		}
	}

	private float CalculateCameraTravelElapsedDuration(float currentPosition)
	{
		if (currentPosition <= m_CameraTravelStartPosition)
		{
			return 0f;
		}
		int num = m_CameraTravelSegmentEndPositions.Length;
		for (int i = 0; i < num; i++)
		{
			float num2 = m_CameraTravelSegmentEndPositions[i];
			if (!(currentPosition >= num2))
			{
				float num3 = ((i > 0) ? m_CameraTravelSegmentEndPositions[i - 1] : m_CameraTravelStartPosition);
				return ((i > 0) ? m_CameraTravelSegmentEndDurations[i - 1] : 0f) + (currentPosition - num3) / m_CameraTravelSegmentSpeeds[i];
			}
		}
		return m_CameraTravelDuration;
	}

	private void ResetReturnPathData()
	{
		m_ReturnEndPathPoint = -1;
		m_CameraTravelDuration = 0f;
		m_CameraTravelElapsedDuration = 0f;
		m_CameraTravelStartPosition = 0f;
		m_CameraTravelEndPosition = 0f;
		m_CameraTravelSegmentEndPositions = null;
		m_CameraTravelSegmentEndDurations = null;
		m_CameraTravelSegmentSpeeds = null;
		m_CameraDolly = null;
		m_CameraDollySpeed = 0f;
		m_CameraTrackedDolly = null;
		m_IsCameraProgressRunning = false;
	}

	private void CountTargetsFromTable(CountSheepInitData initData)
	{
		m_TotalTargetCount = 0;
		string[] waveTags = initData.waveTags;
		m_WaveTargetCounts = new int[waveTags.Length];
		List<PlayableObjectBase> resultList = new List<PlayableObjectBase>();
		for (int i = 0; i < waveTags.Length; i++)
		{
			int num = 0;
			resultList.Clear();
			if (!m_PlayableUnit.TryGetPlayableObjects(waveTags[i], ref resultList))
			{
				continue;
			}
			foreach (PlayableObjectBase item in resultList)
			{
				if (!(item is PlayableObjectSpawner playableObjectSpawner))
				{
					continue;
				}
				if (item.IsEnemyGroup())
				{
					num += CountEnemyGroupTargets(playableObjectSpawner);
					continue;
				}
				TDWorldSpawner spawnerTpl = playableObjectSpawner.spawnerTpl;
				if (spawnerTpl != null && m_TargetUnitIds.Contains(spawnerTpl.resourceId))
				{
					num++;
				}
			}
			m_WaveTargetCounts[i] = num;
			m_TotalTargetCount += num;
		}
	}

	private int CountEnemyGroupTargets(PlayableObjectSpawner spawner)
	{
		spawner.Cfg.dynamicsProperty.GetConfigValue<int>("enemyGroupId", out var value);
		if (value <= 0)
		{
			return 0;
		}
		List<int> enemyList = TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetData(value).enemyList;
		if (enemyList == null)
		{
			return 0;
		}
		int num = 0;
		foreach (int item in enemyList)
		{
			TDEnemyPack data = TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetData(item);
			if (!(data == null))
			{
				TDEnemy data2 = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(data.enemyId);
				if (m_TargetUnitIds.Contains(data2.unitId))
				{
					num++;
				}
			}
		}
		return num;
	}

	public bool GameStart(Action onGameStarted)
	{
		if (!ValidatePathConfiguration())
		{
			return false;
		}
		RequestWavePrewarm();
		if (!m_IsInitialized)
		{
			return false;
		}
		if (!m_IsGameStartRequested)
		{
			m_GameStartRequestTime = Time.realtimeSinceStartup;
		}
		m_IsGameStartRequested = true;
		m_OnPreparedGameStarted = onGameStarted;
		if (m_HasWavePrepareFailed || m_WaveController.hasFailed)
		{
			MJLog.LogError("[CountSheep][{0}] game cannot start because wave preparation failed", m_PlayableUnit.id, ELogModule.Playable);
			StopGame();
			return false;
		}
		TryApplyPlayerStartPosition();
		TryStartPreparedGame();
		return true;
	}

	private void TryStartPreparedGame()
	{
		if (m_IsGameStartRequested && !m_IsPlaying && AreStartWavesReady())
		{
			_ = Time.realtimeSinceStartup;
			_ = m_GameStartRequestTime;
			m_IsPlaying = true;
			m_IsGameStartRequested = false;
			ClearSelectedEffects();
			m_Score = 0;
			m_RewardTier = 0;
			m_PlayableUnit?.SetFinishResultData(0u);
			m_CurrentWave = 0;
			m_LastActivatedWave = -1;
			m_LastRequestedActivationWave = -1;
			m_HasCurrentWaveCompleted = false;
			m_TargetEntityIds.Clear();
			m_SelectedEntityIds.Clear();
			m_WrongKiboNextClickableTimes.Clear();
			m_ModelPickTargets.Clear();
			if (m_IsPlayerStartPending)
			{
				TryApplyPlayerStartPosition();
			}
			if (!ActivateWavesThrough(1))
			{
				m_IsPlaying = false;
				m_OnPreparedGameStarted = null;
				return;
			}
			TryPlayWaveStory(0);
			StartCountCloudUI();
			ScreenTouch.On_Touch -= OnScreenPress;
			InputManager.On_VirtualCursorClick -= OnScreenPress;
			ScreenTouch.On_Touch += OnScreenPress;
			InputManager.On_VirtualCursorClick += OnScreenPress;
			m_IsReturning = false;
			m_ReturnEndReachedFrame = -1;
			AudioManager.Play("Play_SFX_System_CountGame_Count_Reset");
			m_OnPreparedGameStarted?.Invoke();
		}
	}

	private bool AreStartWavesReady()
	{
		if (m_WaveController == null || m_WaveController.waveCount <= 0)
		{
			return false;
		}
		int num = Mathf.Min(m_StartReadyWaveCount, m_WaveController.waveCount);
		return m_WaveController.AreWavesReadyThrough(num - 1);
	}

	private void CheckGameStartTimeout()
	{
		if (m_IsGameStartRequested && !m_IsPlaying)
		{
			float num = Time.realtimeSinceStartup - m_GameStartRequestTime;
			if (!(num < 30f))
			{
				m_IsGameStartRequested = false;
				MJLog.LogError("[CountSheep][{0}] game start timed out after {1} seconds. reason: {2}", m_PlayableUnit.id, num, BuildGameStartBlockedReason(), ELogModule.Playable);
				AbortGameForWavePrepareFailure();
			}
		}
	}

	private string BuildGameStartBlockedReason()
	{
		if (m_WaveController == null)
		{
			return "wave controller is null";
		}
		if (m_WaveController.hasFailed)
		{
			return "wave preparation failed. " + m_WaveController.BuildDebugInfo();
		}
		return "start waves not ready. " + m_WaveController.BuildDebugInfo();
	}

	private void OnCountCloudOpened(bool isSuccess)
	{
		if (isSuccess && m_CountCloudOptions != null)
		{
			InitializeCountCloudUI();
		}
	}

	private void StartCountCloudUI()
	{
		if (m_CountCloudOptions == null)
		{
			m_CountCloudOptions = new PageCountCloudOptions();
			UIManager.Open<PageCountCloud>(m_CountCloudOptions, OnCountCloudOpened);
		}
		else
		{
			m_CountCloudOptions.Reset();
			InitializeCountCloudUI();
		}
	}

	private void InitializeCountCloudUI()
	{
		m_CountCloudOptions.Start(m_WaveController.waveCount, m_CameraTravelDuration, OnCloseClicked, OnInternalRestartRequested);
		m_CountCloudOptions.SetWave(m_CurrentWave + 1);
		m_CountCloudOptions.SetTravelElapsedDuration(m_CameraTravelElapsedDuration);
	}

	private void EnterWave(int waveIndex)
	{
		if (m_IsPlaying && waveIndex > m_CurrentWave && waveIndex < m_WaveController.waveCount)
		{
			m_HasCurrentWaveCompleted = false;
			m_CurrentWave = waveIndex;
			m_CountCloudOptions?.SetWave(m_CurrentWave + 1);
			TryPlayWaveStory(m_CurrentWave);
		}
	}

	private void TryPlayWaveStory(int waveIndex)
	{
		int[] waveStoryIds = m_InitData.waveStoryIds;
		if (waveStoryIds != null && waveIndex >= 0 && waveIndex < waveStoryIds.Length)
		{
			int num = waveStoryIds[waveIndex];
			if (num > 0 && !AzurWorld.FreedomDialogMgr.TryPlayFreedomDialogStory(num, 2))
			{
				MJLog.LogError("[CountSheep][{0}] 第{1}波自由对话播放失败，找不到剧情ID:{2}", m_PlayableUnit.id, waveIndex + 1, num, ELogModule.Playable);
			}
		}
	}

	public void CameraProceed(int pathPoint)
	{
		if (m_IsReturning)
		{
			HandleReturnPathPoint(pathPoint);
		}
		else
		{
			if (!m_IsPlaying)
			{
				return;
			}
			int num = FindWaveIndex(pathPoint);
			if (num >= 0)
			{
				if (num > m_CurrentWave)
				{
					EnterWave(num);
				}
				ActivateWavesThrough(num + m_ActiveWaveWindowCount - 1);
			}
			if (pathPoint >= m_InitData.cameraReturnPathPoint)
			{
				BeginReturnPhase();
				HandleReturnPathPoint(pathPoint);
			}
		}
	}

	private int FindWaveIndex(float pathPosition)
	{
		if (m_WavePathRanges == null || m_WavePathRanges.Length == 0)
		{
			return -1;
		}
		int num = Mathf.Min(m_WavePathRanges.Length, m_WaveController.waveCount) - 1;
		for (int num2 = num; num2 >= 0; num2--)
		{
			WavePathRange wavePathRange = m_WavePathRanges[num2];
			if (pathPosition >= wavePathRange.start && (pathPosition < wavePathRange.end || (num2 == num && pathPosition <= wavePathRange.end)))
			{
				return num2;
			}
		}
		return -1;
	}

	private bool ActivateWavesThrough(int lastWaveIndex)
	{
		int b = Mathf.Min(lastWaveIndex, m_WaveController.waveCount - 1);
		m_LastRequestedActivationWave = Mathf.Max(m_LastRequestedActivationWave, b);
		for (int i = m_LastActivatedWave + 1; i <= m_LastRequestedActivationWave; i++)
		{
			if (!m_WaveController.IsWaveReady(i))
			{
				return false;
			}
			if (!m_WaveController.ActivateWave(i))
			{
				return false;
			}
			ActivateWaveEntities(i);
			m_LastActivatedWave = i;
		}
		return true;
	}

	private void ActivateWaveEntities(int waveIndex)
	{
		List<EntityHandle> list = m_PerWaveEntityHandles.get_Item(waveIndex);
		for (int i = 0; i < list.Count; i++)
		{
			EntityHandle entityHandle = list.get_Item(i);
			if (entityHandle != null && entityHandle.IsValid())
			{
				SetEntityIgnoreAoiEffectCulling(entityHandle, ignore: true);
				AddModelPickTarget(entityHandle);
			}
		}
		List<int> list2 = m_PerWaveTargetEntityIds.get_Item(waveIndex);
		for (int j = 0; j < list2.Count; j++)
		{
			m_TargetEntityIds.Add(list2.get_Item(j));
		}
	}

	private void AddModelPickTarget(EntityHandle handle)
	{
		IModel model = handle.GetEntity<AliveEntity>()?.model;
		if (model != null && model.IsValid())
		{
			Transform transform = model.GetTransform("HitPoint");
			if ((bool)transform)
			{
				m_ModelPickTargets.Add(new ModelPickTarget
				{
					entityHandle = handle,
					hitPoint = transform
				});
			}
		}
	}

	private void OnSpawnerPrepared(int waveIndex, AzurUnitInstanceComponentBase instanceComp)
	{
		if (waveIndex < 0 || waveIndex >= m_PerWaveEntityHandles.Count || instanceComp == null)
		{
			return;
		}
		if (instanceComp is EnemyGroupInstanceComponent { enemyGroup: var enemyGroup })
		{
			if (enemyGroup == null)
			{
				return;
			}
			for (int i = 0; i < enemyGroup.MaxEnemyCount; i++)
			{
				EnemyUnit enemyUnitByEnemyIndex = enemyGroup.GetEnemyUnitByEnemyIndex(i);
				if (enemyUnitByEnemyIndex != null)
				{
					AddPreparedEntity(waveIndex, enemyUnitByEnemyIndex.monsterEntity);
				}
			}
		}
		else if (instanceComp is WorldUnitInstanceComponent worldUnitInstanceComponent)
		{
			AddPreparedEntity(waveIndex, worldUnitInstanceComponent.entityHandle);
		}
	}

	private void AddPreparedEntity(int waveIndex, EntityHandle entityHandle)
	{
		if (entityHandle != null && entityHandle.IsValid())
		{
			HideEntityHud(entityHandle);
			m_PerWaveEntityHandles.get_Item(waveIndex).Add(entityHandle);
			if (m_TargetUnitIds.Contains(GetEntityUnitId(entityHandle)))
			{
				m_PerWaveTargetEntityIds.get_Item(waveIndex).Add(entityHandle.entity.data.entityId);
			}
		}
	}

	private static int GetEntityUnitId(EntityHandle entityHandle)
	{
		return (entityHandle?.GetEntity<AliveEntity>())?.data.unitConfig.id ?? 0;
	}

	private static void HideEntityHud(EntityHandle entityHandle)
	{
		using CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
		commonArgs.SetValue("reason", WorldHudDefine.EHudHideReason.HudSysHideAll);
		entityHandle.entity.Transmit(ETransmitType.HideAllHud, commonArgs);
	}

	private void OnWavePrepared(int waveIndex)
	{
		if (waveIndex >= 0 && waveIndex < m_PerWaveTargetEntityIds.Count)
		{
			_ = m_PerWaveTargetEntityIds.get_Item(waveIndex).Count;
			int num = m_WaveTargetCounts[waveIndex];
			TryStartPreparedGame();
			if (m_IsPlaying && m_LastActivatedWave < m_LastRequestedActivationWave)
			{
				ActivateWavesThrough(m_LastRequestedActivationWave);
			}
		}
	}

	private void OnAllWavesPrepared()
	{
		TryStartPreparedGame();
	}

	private void OnWavePrepareFailed(int waveIndex)
	{
		m_HasWavePrepareFailed = true;
		MJLog.LogError("[CountSheep][{0}] wave preparation failed. wave:{1}", m_PlayableUnit.id, waveIndex, ELogModule.Playable);
	}

	private void AbortGameForWavePrepareFailure()
	{
		if (!m_HasWavePrepareAbortTriggered)
		{
			m_HasWavePrepareAbortTriggered = true;
			Action onGamePreparedFailed = OnGamePreparedFailed;
			StopGame();
			m_HasWavePrepareAbortTriggered = true;
			onGamePreparedFailed?.Invoke();
		}
	}

	private void OnScreenPress(Gesture gesture)
	{
		Vector2 position = gesture.position;
		ScreenPickEvaluation evaluation = default;
		if (!m_IsCameraProgressRunning || gesture.IsOverUIElement())
		{
			return;
		}
		EntityHandle entityByScreenDistance = GetEntityByScreenDistance(position, out evaluation);
		if (entityByScreenDistance == null || !entityByScreenDistance.IsValid())
		{
			return;
		}
		int entityId = entityByScreenDistance.entity.data.entityId;
		int entityUnitId = GetEntityUnitId(entityByScreenDistance);
		if (!m_SelectedEntityIds.Contains(entityId))
		{
			if (m_TargetUnitIds.Contains(entityUnitId) && m_TargetEntityIds.Contains(entityId))
			{
				m_SelectedEntityIds.Add(entityId);
				m_Score++;
				CreateSelectedEffect(entityByScreenDistance);
				_ = m_CountCloudOptions;
				_ = OnKiboSelectSuccess;
				m_CountCloudOptions?.ExecMark(entityId, success: true);
				OnKiboSelectSuccess?.Invoke(entityId);
				TryCompleteCurrentWave();
			}
			else if (TryStartWrongKiboClickCooldown(entityId))
			{
				m_Score = Mathf.Max(0, m_Score - 1);
				m_CountCloudOptions?.ExecMark(entityId, success: false);
			}
		}
	}

	private bool TryStartWrongKiboClickCooldown(int entityId)
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (m_WrongKiboNextClickableTimes.TryGetValue(entityId, out var value) && realtimeSinceStartup < value)
		{
			return false;
		}
		m_WrongKiboNextClickableTimes.set_Item(entityId, realtimeSinceStartup + m_InitData.wrongKiboClickCooldown);
		return true;
	}

	private bool CreateSelectedEffect(EntityHandle entityHandle)
	{
		if (entityHandle == null || !entityHandle.IsValid())
		{
			return false;
		}
		AliveEntity entity = entityHandle.GetEntity<AliveEntity>();
		IModel model = entity?.model;
		if (model == null || !model.IsValid() || !model.GetTransform("HitPoint"))
		{
			return false;
		}
		using EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>();
		effectTransmitArgs.id = EffectManager.GetEffectId();
		effectTransmitArgs.effectSourceInfo = EffectSourceInfo.Create(EffectSourceType.Normal);
		effectTransmitArgs.path = "Effect/World/Puzzle/pre_puzzle_countsheep_star.prefab";
		effectTransmitArgs.resourceId = "Effect/World/Puzzle/pre_puzzle_countsheep_star.prefab".GetHashCode();
		effectTransmitArgs.duration = -1;
		effectTransmitArgs.bindType = EEffectBindType.Local;
		effectTransmitArgs.bindPoint = "HitPoint";
		effectTransmitArgs.bindTarget = EEffectBindTarget.Self;
		effectTransmitArgs.rotateType = EEffectRotateType.BindPoint;
		effectTransmitArgs.bindScaleType = EEffectScaleType.World;
		effectTransmitArgs.offset = Vector3.zero;
		effectTransmitArgs.euler = Vector3.zero;
		effectTransmitArgs.scale = Vector3.one;
		effectTransmitArgs.effectType = EffectType.Normal;
		effectTransmitArgs.noRemoveWithEntity = false;
		entity.Transmit(ETransmitType.CreateEffect, effectTransmitArgs);
		bool flag = effectTransmitArgs.effectHandleRef.IsValid();
		if (flag)
		{
			m_SelectedEffectHandleRefs?.Add(effectTransmitArgs.effectHandleRef);
		}
		return flag;
	}

	private void ClearSelectedEffects()
	{
		if (m_SelectedEffectHandleRefs == null)
		{
			return;
		}
		for (int num = m_SelectedEffectHandleRefs.Count - 1; num >= 0; num--)
		{
			EffectPool.EffectHandleRef effectHandleRef = m_SelectedEffectHandleRefs.get_Item(num);
			if (effectHandleRef.IsValid())
			{
				EffectManager.FreeEffectHandleRefImmediately(effectHandleRef);
			}
		}
		m_SelectedEffectHandleRefs.Clear();
	}

	private EntityHandle GetEntityByScreenDistance(Vector2 screenPos, out ScreenPickEvaluation evaluation)
	{
		evaluation = new ScreenPickEvaluation
		{
			selectedDepth = float.MaxValue,
			selectedScreenDistanceSqr = float.MaxValue
		};
		Camera mainCamera = CameraManager.mainCamera;
		if (mainCamera == null)
		{
			return null;
		}
		evaluation.hasCamera = true;
		if (m_ModelPickTargets == null)
		{
			return null;
		}
		float tolerancePixels = m_InitData.modelPickToleranceReferencePixels * (float)mainCamera.pixelHeight / 1080f;
		Vector3 worldRadiusOffset = mainCamera.transform.right * m_InitData.modelPickWorldRadius;
		EntityHandle result = null;
		float num = float.MaxValue;
		float num2 = float.MaxValue;
		evaluation.totalCount = m_ModelPickTargets.Count;
		for (int i = 0; i < m_ModelPickTargets.Count; i++)
		{
			ModelPickTarget target = m_ModelPickTargets.get_Item(i);
			ModelPickScreenStatus modelPickScreenStatus = TryGetModelPickScreenData(mainCamera, target, tolerancePixels, worldRadiusOffset, out var hitPointScreenPosition, out var pickRadiusPixels);
			if (modelPickScreenStatus != ModelPickScreenStatus.Valid)
			{
				CountInvalidModelPickCandidate(modelPickScreenStatus, ref evaluation);
				continue;
			}
			evaluation.validCount++;
			float num3 = screenPos.x - hitPointScreenPosition.x;
			float num4 = screenPos.y - hitPointScreenPosition.y;
			float num5 = num3 * num3 + num4 * num4;
			if (num5 <= pickRadiusPixels * pickRadiusPixels)
			{
				evaluation.inRangeCount++;
				bool flag = hitPointScreenPosition.z < num2;
				bool flag2 = hitPointScreenPosition.z == num2;
				bool flag3 = num5 < num;
				if (flag || (flag2 && flag3))
				{
					result = target.entityHandle;
					num = num5;
					num2 = hitPointScreenPosition.z;
				}
			}
		}
		evaluation.selectedDepth = num2;
		evaluation.selectedScreenDistanceSqr = num;
		return result;
	}

	private static ModelPickScreenStatus TryGetModelPickScreenData(Camera cam, ModelPickTarget target, float tolerancePixels, Vector3 worldRadiusOffset, out Vector3 hitPointScreenPosition, out float pickRadiusPixels)
	{
		hitPointScreenPosition = default;
		pickRadiusPixels = 0f;
		if (target.entityHandle == null || !target.entityHandle.IsValid())
		{
			return ModelPickScreenStatus.InvalidEntity;
		}
		if (!target.hitPoint)
		{
			return ModelPickScreenStatus.InvalidHitPoint;
		}
		if (!target.hitPoint.gameObject.activeInHierarchy)
		{
			return ModelPickScreenStatus.InactiveHitPoint;
		}
		Vector3 position = target.hitPoint.position;
		hitPointScreenPosition = cam.WorldToScreenPoint(position);
		if (hitPointScreenPosition.z < cam.nearClipPlane || hitPointScreenPosition.z > cam.farClipPlane)
		{
			return ModelPickScreenStatus.OutsideCameraClip;
		}
		Vector3 vector = cam.WorldToScreenPoint(position + worldRadiusOffset);
		float num = vector.x - hitPointScreenPosition.x;
		float num2 = vector.y - hitPointScreenPosition.y;
		float num3 = Mathf.Sqrt(num * num + num2 * num2);
		pickRadiusPixels = num3 + tolerancePixels;
		return ModelPickScreenStatus.Valid;
	}

	private static void CountInvalidModelPickCandidate(ModelPickScreenStatus status, ref ScreenPickEvaluation evaluation)
	{
		switch (status)
		{
		case ModelPickScreenStatus.InvalidEntity:
			evaluation.invalidEntityCount++;
			break;
		case ModelPickScreenStatus.InvalidHitPoint:
			evaluation.invalidHitPointCount++;
			break;
		case ModelPickScreenStatus.InactiveHitPoint:
			evaluation.inactiveHitPointCount++;
			break;
		case ModelPickScreenStatus.OutsideCameraClip:
			evaluation.outsideCameraClipCount++;
			break;
		}
	}

	private void TryCompleteCurrentWave()
	{
		if (m_HasCurrentWaveCompleted || m_CurrentWave < 0 || m_CurrentWave >= m_PerWaveTargetEntityIds.Count)
		{
			return;
		}
		List<int> list = m_PerWaveTargetEntityIds.get_Item(m_CurrentWave);
		if (list == null || list.Count == 0)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (!m_SelectedEntityIds.Contains(list.get_Item(i)))
			{
				return;
			}
		}
		m_HasCurrentWaveCompleted = true;
		OnCurrentWaveComplete?.Invoke();
	}

	private int CalculateRewardTier()
	{
		if (m_TotalTargetCount <= 0)
		{
			return 0;
		}
		int[] rewardThreshold = m_InitData.rewardThreshold;
		if (rewardThreshold == null || rewardThreshold.Length == 0)
		{
			MJLog.LogError("[CountSheep][{0}] rewardThreshold is not configured", m_PlayableUnit.id, ELogModule.Playable);
			return 0;
		}
		for (int num = Mathf.Min(rewardThreshold.Length, 3); num > 0; num--)
		{
			if (m_Score >= rewardThreshold[num - 1])
			{
				return num;
			}
		}
		return 0;
	}

	private void ApplyFinishRewardScore()
	{
		uint finishResultData = 0u;
		TDPlayable data = TDBaseTable<TDPlayableTable, TDPlayable, int>.GetData(m_PlayableUnit.id);
		List<int> playScore = data.playScore;
		if (playScore == null || playScore.Count < 3)
		{
			MJLog.LogError("[CountSheep][{0}] playable table requires at least {1} playScore entries", m_PlayableUnit.id, 3, ELogModule.Playable);
		}
		else
		{
			bool flag = true;
			for (int i = 0; i < 3; i++)
			{
				if (playScore.get_Item(i) < 0 || (i > 0 && playScore.get_Item(i) <= playScore.get_Item(i - 1)))
				{
					flag = false;
					MJLog.LogError("[CountSheep][{0}] playScore must contain non-negative, strictly increasing values. index:{1} value:{2}", m_PlayableUnit.id, i, playScore.get_Item(i), ELogModule.Playable);
					break;
				}
			}
			if (flag && m_RewardTier > 0)
			{
				finishResultData = (uint)Mathf.Max(0, playScore.get_Item(m_RewardTier - 1));
			}
		}
		if (data.statusReward == null || data.statusReward.Count < 3)
		{
			MJLog.LogError("[CountSheep][{0}] playable table requires at least {1} statusReward entries", m_PlayableUnit.id, 3, ELogModule.Playable);
		}
		m_PlayableUnit.SetFinishResultData(finishResultData);
	}

	private void TryApplyPlayerStartPosition()
	{
		if (m_HasPlayerStartPlacement || !TryGetPlayerStartPosition(out var startPosition))
		{
			return;
		}
		AliveEntity aliveEntity = EntityManager.ControllingEntity?.GetEntity<AliveEntity>();
		if (aliveEntity == null || !aliveEntity.IsValid())
		{
			m_IsPlayerStartPending = true;
			return;
		}
		if (!m_HasSavedPlayerTransform)
		{
			m_SavedPlayerPosition = aliveEntity.transform.position;
			m_HasSavedPlayerTransform = true;
		}
		m_IsPlayerStartPending = true;
		if (aliveEntity.SafeSetPosition(startPosition, forceMovement: true))
		{
			m_IsPlayerStartPending = false;
			m_HasPlayerStartPlacement = true;
		}
	}

	private bool TryGetPlayerStartPosition(out Vector3 startPosition)
	{
		startPosition = Vector3.zero;
		if (m_PlayableUnit == null)
		{
			return false;
		}
		if (!m_PlayableUnit.TryGetFirstPlayableObject("start", out var target) || target == null)
		{
			return false;
		}
		startPosition = target.GetWorldPosition();
		return true;
	}

	private void RestorePlayerStartPosition()
	{
		bool hasPlayerStartPlacement = m_HasPlayerStartPlacement;
		bool hasSavedPlayerTransform = m_HasSavedPlayerTransform;
		Vector3 savedPlayerPosition = m_SavedPlayerPosition;
		m_HasPlayerStartPlacement = false;
		m_IsPlayerStartPending = false;
		m_HasSavedPlayerTransform = false;
		m_SavedPlayerPosition = Vector3.zero;
		if (hasPlayerStartPlacement && hasSavedPlayerTransform)
		{
			AliveEntity aliveEntity = EntityManager.ControllingEntity?.GetEntity<AliveEntity>();
			if (aliveEntity != null && aliveEntity.IsValid() && !aliveEntity.SafeSetPosition(savedPlayerPosition, forceMovement: true))
			{
				MJLog.LogError("[CountSheep][{0}] 恢复玩家位置失败,坐标不合法,pos:{1}", m_PlayableUnit.id, savedPlayerPosition, ELogModule.Playable);
			}
		}
	}

	private void InvokeGameEndCallback(bool isSuccess)
	{
		try
		{
			if (m_ExitCameraManager == null)
			{
				m_ExitCameraManager = AzurWorld.WorldCameraMgr;
				m_ExitCameraManager?.RegisterEvent(EWorlcCameraEvent.CameraExit, OnExitCameraBlendComplete);
			}
			DisableExitCameraCollision(ECameraType.NewWorld, ref m_ExitWorldCameraCollider, ref m_ExitWorldCameraApplyCollision);
			DisableExitCameraCollision(ECameraType.Rider, ref m_ExitRiderCameraCollider, ref m_ExitRiderCameraApplyCollision);
			RestorePlayerStartPosition();
			Action<bool> onGameEndCallback = OnGameEndCallback;
			if (onGameEndCallback == null)
			{
				RestoreExitCameraCollision();
			}
			else
			{
				onGameEndCallback(isSuccess);
			}
		}
		catch
		{
			RestoreExitCameraCollision();
			throw;
		}
	}

	private static void DisableExitCameraCollision(ECameraType cameraType, ref WorldCinemachineCollider savedCollider, ref bool savedApplyCollision)
	{
		if (!(savedCollider != null))
		{
			WorldCinemachineCollider worldCinemachineCollider = CameraManager.GetTactics(cameraType)?.collider;
			if (!(worldCinemachineCollider == null))
			{
				savedCollider = worldCinemachineCollider;
				savedApplyCollision = worldCinemachineCollider.applyCollision;
				worldCinemachineCollider.applyCollision = false;
			}
		}
	}

	private void OnExitCameraBlendComplete(EWorlcCameraEvent eventType, VarList args)
	{
		RestoreExitCameraCollision();
	}

	private void RestoreExitCameraCollision()
	{
		WorldCameraManager exitCameraManager = m_ExitCameraManager;
		m_ExitCameraManager = null;
		exitCameraManager?.UnregisterEvent(EWorlcCameraEvent.CameraExit, OnExitCameraBlendComplete);
		if (m_ExitWorldCameraCollider != null)
		{
			m_ExitWorldCameraCollider.applyCollision = m_ExitWorldCameraApplyCollision;
		}
		if (m_ExitRiderCameraCollider != null)
		{
			m_ExitRiderCameraCollider.applyCollision = m_ExitRiderCameraApplyCollision;
		}
		m_ExitWorldCameraCollider = null;
		m_ExitRiderCameraCollider = null;
	}

	private void BeginReturnPhase()
	{
		if (m_IsReturning)
		{
			return;
		}
		m_IsPlaying = false;
		m_IsReturning = true;
		m_IsSettleAnimationComplete = false;
		m_HasCurrentWaveCompleted = false;
		m_ReturnEndReachedFrame = -1;
		ScreenTouch.On_Touch -= OnScreenPress;
		InputManager.On_VirtualCursorClick -= OnScreenPress;
		m_ReturnMarkQueue = new Queue<int>(m_TotalTargetCount);
		m_ReturnPendingMarkQueue = new Queue<int>(m_TotalTargetCount);
		for (int num = m_PerWaveTargetEntityIds.Count - 1; num >= 0; num--)
		{
			List<int> list = m_PerWaveTargetEntityIds.get_Item(num);
			for (int i = 0; i < list.Count; i++)
			{
				m_ReturnMarkQueue.Enqueue(list.get_Item(i));
			}
		}
		m_ReturnMarkTimer = 0f;
		m_CameraDolly?.SetSpeed(0f);
		if (m_CountCloudOptions != null)
		{
			m_CountCloudOptions.StartSettle(OnSettleAnimationComplete);
		}
		else
		{
			OnSettleAnimationComplete();
		}
	}

	private void OnSettleAnimationComplete()
	{
		if (m_IsReturning)
		{
			m_IsSettleAnimationComplete = true;
			m_CameraDolly?.SetSpeed(m_CameraDollySpeed);
			OnAllWavesTraversed?.Invoke();
		}
	}

	private void UpdateReturnMark(float deltaTime)
	{
		if (deltaTime <= 0f)
		{
			return;
		}
		m_ReturnMarkTimer += deltaTime;
		if (m_ReturnMarkTimer < m_InitData.returnMarkInterval || m_CountCloudOptions == null)
		{
			return;
		}
		Camera mainCamera = CameraManager.mainCamera;
		if (mainCamera == null)
		{
			return;
		}
		m_ReturnMarkTimer = 0f;
		if (!TryMarkPendingReturnEntity(mainCamera) && m_ReturnMarkQueue != null && m_ReturnMarkQueue.Count != 0)
		{
			int num = m_ReturnMarkQueue.Dequeue();
			if (IsEntityInReturnMarkArea(num, mainCamera))
			{
				m_CountCloudOptions.ExecSettleMark(num);
			}
			else
			{
				m_ReturnPendingMarkQueue.Enqueue(num);
			}
		}
	}

	private bool TryMarkPendingReturnEntity(Camera cam)
	{
		if (m_ReturnPendingMarkQueue == null || m_ReturnPendingMarkQueue.Count == 0)
		{
			return false;
		}
		bool flag = false;
		int count = m_ReturnPendingMarkQueue.Count;
		for (int i = 0; i < count; i++)
		{
			int num = m_ReturnPendingMarkQueue.Dequeue();
			if (!flag && IsEntityInReturnMarkArea(num, cam))
			{
				m_CountCloudOptions.ExecSettleMark(num);
				flag = true;
			}
			else
			{
				m_ReturnPendingMarkQueue.Enqueue(num);
			}
		}
		return flag;
	}

	private bool CanCompleteReturnMark()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (m_CountCloudOptions == null)
		{
			return true;
		}
		Camera mainCamera = CameraManager.mainCamera;
		if (mainCamera == null)
		{
			return true;
		}
		if (m_ReturnMarkQueue != null && m_ReturnMarkQueue.Count > 0)
		{
			return false;
		}
		if (m_ReturnPendingMarkQueue == null || m_ReturnPendingMarkQueue.Count == 0)
		{
			return true;
		}
		Enumerator<int> enumerator = m_ReturnPendingMarkQueue.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				if (IsEntityInReturnMarkArea(enumerator.Current, mainCamera))
				{
					return false;
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		return true;
	}

	private static bool IsEntityInReturnMarkArea(int entityId, Camera cam)
	{
		EntityHandle entity = EntityManager.GetEntity(entityId);
		if (entity == null || !entity.IsValid())
		{
			return false;
		}
		RelativeTransform transform = entity.entity.transform;
		if (transform == null)
		{
			return false;
		}
		Vector3 position = transform.position;
		if (position == Vector3.zero)
		{
			return false;
		}
		Vector3 vector = cam.WorldToScreenPoint(position);
		if (vector.z < cam.nearClipPlane || vector.z > cam.farClipPlane)
		{
			return false;
		}
		float num = 64f * (float)cam.pixelHeight / 1080f;
		if (vector.x >= num && vector.x <= (float)Screen.width - num && vector.y >= num)
		{
			return vector.y <= (float)Screen.height - num;
		}
		return false;
	}

	private void HandleReturnPathPoint(int pathPoint)
	{
		if (pathPoint >= m_ReturnEndPathPoint && m_ReturnEndReachedFrame < 0)
		{
			m_ReturnEndReachedFrame = Time.frameCount;
		}
	}

	private void OnReturnComplete()
	{
		if (m_IsReturning)
		{
			if (m_ReturnMarkQueue != null)
			{
				_ = m_ReturnMarkQueue.Count;
				_ = 0;
			}
			if (m_ReturnPendingMarkQueue != null)
			{
				_ = m_ReturnPendingMarkQueue.Count;
				_ = 0;
			}
			m_IsReturning = false;
			m_ReturnMarkQueue?.Clear();
			m_ReturnPendingMarkQueue?.Clear();
			m_CountCloudOptions?.FinishSettle();
			UIManager.Close<PageCountCloud>();
			m_CountCloudOptions = null;
			m_RewardTier = CalculateRewardTier();
			ApplyFinishRewardScore();
			PlayableSuccessSettlePageOptions options = new PlayableSuccessSettlePageOptions(new PlayableCommonSettleSuccessData(m_RewardTier, showStar: true, "Play_SFX_System_CountGame_Complete_Star01", "Play_SFX_System_CountGame_Complete_Star02", "Play_SFX_System_CountGame_Complete_Star03", "Play_SFX_System_CountGame_Complete", playSettleAudio: true), EPlayableCommonSettleDetailType.CountCloud, new PlayableCommonSettleDetailData(m_RewardTier, showScore: true, m_Score, m_TotalTargetCount), OnSettleFinish, OnInternalRestartRequested, OnSettleFinish);
			m_SettlePageComp = m_PlayableUnit.GetComponent<PlayableSettlePageComponent>();
			if (m_SettlePageComp == null)
			{
				m_SettlePageComp = m_PlayableUnit.AddComponent<PlayableSettlePageComponent>();
			}
			m_SettlePageComp?.ShowSuccessSettle(options);
		}
	}

	private void OnSettleFinish()
	{
		InvokeGameEndCallback(IsSuccess);
	}

	private void OnInternalRestartRequested()
	{
		if (!m_IsGameStartRequested && !TryRestartRound())
		{
			MJLog.LogError("[CountSheep][{0}] internal restart failed, fall back to playable reset", m_PlayableUnit.id, ELogModule.Playable);
			InvokeGameEndCallback(isSuccess: false);
		}
	}

	private bool TryRestartRound()
	{
		if (!CanRestartRound() || !m_WaveController.ResetActivationForReplay())
		{
			return false;
		}
		m_GameStartRequestTime = Time.realtimeSinceStartup;
		m_IsGameStartRequested = true;
		ScreenTouch.On_Touch -= OnScreenPress;
		InputManager.On_VirtualCursorClick -= OnScreenPress;
		ClearSelectedEffects();
		SetAllEntityIgnoreAoiEffectCulling(ignore: false);
		m_IsPlaying = false;
		m_IsReturning = false;
		m_IsSettleAnimationComplete = false;
		m_IsCameraProgressRunning = false;
		m_ReturnEndReachedFrame = -1;
		m_ReturnMarkTimer = 0f;
		m_ReturnMarkQueue = null;
		m_ReturnPendingMarkQueue = null;
		m_CameraTravelElapsedDuration = 0f;
		m_CameraDolly.StopTransition();
		m_CameraDolly.SetSpeed(0f);
		m_CameraDolly.SetPathPosition(m_CameraTravelStartPosition);
		m_CameraDolly.SnapLookAtToPath();
		TryStartPreparedGame();
		if (m_IsPlaying)
		{
			return true;
		}
		m_IsGameStartRequested = false;
		return false;
	}

	private bool CanRestartRound()
	{
		bool flag = m_IsInitialized && !m_IsGameStartRequested && !m_HasWavePrepareFailed && m_WaveController != null && m_OnPreparedGameStarted != null;
		bool flag2 = m_CameraDolly != null && m_CameraTrackedDolly != null && m_CameraDolly.trackedDolly == m_CameraTrackedDolly && m_CameraTravelSegmentEndPositions != null && m_CameraDollySpeed > 0f;
		if (flag & flag2)
		{
			return true;
		}
		MJLog.LogError("[CountSheep][{0}] internal restart state is invalid. runtime:{1}, camera:{2}", m_PlayableUnit.id, flag, flag2, ELogModule.Playable);
		return false;
	}

	private void OnCloseClicked()
	{
		if (m_IsPlaying && !m_IsExitConfirmDialogOpened && m_IsCameraProgressRunning)
		{
			m_IsExitConfirmDialogOpened = true;
			ShowExitConfirmDialog();
		}
	}

	private void ShowExitConfirmDialog()
	{
		PageDieDieLePauseTipParams pageDieDieLePauseTipParams = ClassManager.Get<PageDieDieLePauseTipParams>();
		pageDieDieLePauseTipParams.txtTitle = TDWordsTable.GetValue("notice_title_hint");
		pageDieDieLePauseTipParams.txtContent = TDWordsTable.GetValue("ui_world_puzzle_stacking_title");
		pageDieDieLePauseTipParams.txtQuit = TDWordsTable.GetValue("ui_world_puzzle_stacking_end");
		pageDieDieLePauseTipParams.txtRestart = TDWordsTable.GetValue("ui_world_puzzle_stacking_retry");
		pageDieDieLePauseTipParams.txtContinue = TDWordsTable.GetValue("ui_world_puzzle_stacking_resume");
		pageDieDieLePauseTipParams.confirmCallback = OnExitConfirmed;
		pageDieDieLePauseTipParams.continueCallback = OnExitCancelled;
		pageDieDieLePauseTipParams.quitCallback = OnExitConfirmed;
		pageDieDieLePauseTipParams.restartCallback = OnRestartConfirm;
		pageDieDieLePauseTipParams.closeCallback = OnExitCancelled;
		pageDieDieLePauseTipParams.hideCancel = true;
		pageDieDieLePauseTipParams.hideConfirm = true;
		pageDieDieLePauseTipParams.pageClosedCallback = OnExitConfirmDialogClosed;
		pageDieDieLePauseTipParams.useStaticBackGround = false;
		UIManager.Open("pageDieDieLePauseTip", pageDieDieLePauseTipParams);
	}

	private void OnExitConfirmed()
	{
		InvokeGameEndCallback(isSuccess: false);
	}

	private void OnExitCancelled()
	{
		m_IsExitConfirmDialogOpened = false;
	}

	private void OnRestartConfirm()
	{
		m_IsExitConfirmDialogOpened = false;
		OnInternalRestartRequested();
	}

	private void OnExitConfirmDialogClosed()
	{
	}

	private void StopGame()
	{
		try
		{
			StopGameInternal();
		}
		finally
		{
			RestoreExitCameraCollision();
		}
	}

	private void StopGameInternal()
	{
		RestorePlayerStartPosition();
		ClearSelectedEffects();
		if (m_IsPlaying)
		{
			m_IsPlaying = false;
			ScreenTouch.On_Touch -= OnScreenPress;
			InputManager.On_VirtualCursorClick -= OnScreenPress;
		}
		UIManager.Close<PageCountCloud>();
		m_CountCloudOptions = null;
		m_SettlePageComp = null;
		SetAllEntityIgnoreAoiEffectCulling(ignore: false);
		m_WaveController?.Reset();
		m_TargetUnitIds?.Clear();
		m_TargetEntityIds?.Clear();
		m_SelectedEntityIds?.Clear();
		m_ModelPickTargets?.Clear();
		m_TotalTargetCount = 0;
		m_Score = 0;
		m_RewardTier = 0;
		m_CurrentWave = 0;
		m_LastActivatedWave = -1;
		m_LastRequestedActivationWave = -1;
		m_HasCurrentWaveCompleted = false;
		m_IsInitialized = false;
		m_IsGameStartRequested = false;
		m_IsExitConfirmDialogOpened = false;
		m_HasWavePrepareFailed = false;
		m_IsPrewarmRequested = false;
		m_HasPrewarmStarted = false;
		m_HasWavePrepareAbortTriggered = false;
		m_GameStartRequestTime = 0f;
		m_OnPreparedGameStarted = null;
		OnGamePreparedFailed = null;
		m_IsReturning = false;
		m_IsSettleAnimationComplete = false;
		ResetReturnPathData();
		m_ReturnEndReachedFrame = -1;
		m_ReturnMarkTimer = 0f;
		m_PerWaveTargetEntityIds?.Clear();
		m_PerWaveEntityHandles?.Clear();
		m_ReturnMarkQueue = null;
		m_ReturnPendingMarkQueue = null;
		m_WrongKiboNextClickableTimes.Clear();
		OnCurrentWaveComplete = null;
		OnGameEndCallback = null;
		OnAllWavesTraversed = null;
	}

	private static void SetEntityIgnoreAoiEffectCulling(EntityHandle entityHandle, bool ignore)
	{
		if (entityHandle == null || !entityHandle.IsValid())
		{
			return;
		}
		using GenericBoolTransmitArgs genericBoolTransmitArgs = ClassManager.Get<GenericBoolTransmitArgs>();
		genericBoolTransmitArgs.value = ignore;
		entityHandle.entity.Transmit(ETransmitType.EffectIgnoreAoiCulling, genericBoolTransmitArgs);
	}

	private void SetAllEntityIgnoreAoiEffectCulling(bool ignore)
	{
		if (m_PerWaveEntityHandles == null)
		{
			return;
		}
		for (int i = 0; i < m_PerWaveEntityHandles.Count; i++)
		{
			List<EntityHandle> list = m_PerWaveEntityHandles.get_Item(i);
			for (int j = 0; j < list.Count; j++)
			{
				SetEntityIgnoreAoiEffectCulling(list.get_Item(j), ignore);
			}
		}
	}
}
