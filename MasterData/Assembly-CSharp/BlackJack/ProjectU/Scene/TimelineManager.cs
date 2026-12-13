using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using Cinemachine;
using Cinemachine.Timeline;
using EZ_Pooling;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace BlackJack.ProjectU.Scene;

public class TimelineManager : MonoSingleton<TimelineManager>
{
	private float m_curTime;

	private TimelineMode m_state;

	private double m_durationTime;

	private static int m_timelineCinemachinePiority = 10;

	private Transform m_timelineTransform;

	public PlayableDirector m_playableDirector;

	public int m_currentTimelineId;

	public DirectorWrapMode m_currentTimelineDirectorWrapMode;

	public Dictionary<int, GameObject> m_timelinePairs = new Dictionary<int, GameObject>();

	public Action<int> m_eventOnTimelinePlayEnd;

	public PlayableDirector CurDirector => m_playableDirector;

	protected void Update()
	{
		Test();
		if (m_state == TimelineMode.Playing)
		{
			m_curTime += Time.deltaTime;
			Camera mainCamera = MonoSingleton<BattleSceneCameraManager>.Instance.MainCamera;
			if (mainCamera != null)
			{
				AudioPlayUtility.Set3DListener(mainCamera.transform.position, mainCamera.transform.rotation);
			}
		}
		if (m_currentTimelineDirectorWrapMode == DirectorWrapMode.None && m_playableDirector != null && !IsPlaying())
		{
			StopTimeline();
		}
	}

	public bool PlayTimeline(int _1, int _1, DirectorWrapMode _1, Action<int> _1 = null)
	{
		if (m_currentTimelineId == _1)
		{
			return false;
		}
		StopTimeline();
		m_eventOnTimelinePlayEnd = _1;
		m_currentTimelineId = _1;
		m_currentTimelineDirectorWrapMode = _1;
		return PlayNormalTimeline(m_currentTimelineId, _1, _1);
	}

	public bool PlayTimeline(int _1, GameObject _1, DirectorWrapMode _1)
	{
		if (m_currentTimelineId == _1)
		{
			return true;
		}
		StopTimeline();
		m_currentTimelineId = _1;
		m_currentTimelineDirectorWrapMode = _1;
		return PlayNormalTimeline(m_currentTimelineId, _1, _1);
	}

	public bool PlayTimeline(int _1, Grid2D _1, DirectorWrapMode _1)
	{
		if (m_currentTimelineId == _1)
		{
			return true;
		}
		Vector3 vector = new Vector3(_1.m_x, 0f, _1.m_y);
		if (Singleton<BattleSceneManager>.Instance.BattleMapInfo != null)
		{
			vector = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(_1);
		}
		StopTimeline();
		m_currentTimelineId = _1;
		m_currentTimelineDirectorWrapMode = _1;
		return PlayNormalTimeline(m_currentTimelineId, vector, _1);
	}

	public bool PlayTimeline(int _1, Vector3 _1, Vector3 _1, DirectorWrapMode _1, Action<int> _1 = null)
	{
		if (m_currentTimelineId == _1)
		{
			return true;
		}
		StopTimeline();
		m_eventOnTimelinePlayEnd = _1;
		m_currentTimelineId = _1;
		m_currentTimelineDirectorWrapMode = _1;
		return PlayNormalTimeline(m_currentTimelineId, _1, _1, _1);
	}

	public bool PlayTimeline(int _1, DirectorWrapMode _1)
	{
		if (m_currentTimelineId == _1)
		{
			return true;
		}
		StopTimeline();
		m_currentTimelineId = _1;
		m_currentTimelineDirectorWrapMode = _1;
		return PlayIndependentTimeline(_1, _1);
	}

	public void StopTimeline()
	{
		if (m_state != TimelineMode.Stoped)
		{
			m_curTime = 0f;
			Singleton<TimeScaleManager>.Instance.SetStaticTimeScaleEnable(ETimeScaleId.Global, ETimeScaleEnableId.Timeline, _1: true);
			if (m_playableDirector != null)
			{
				Singleton<EventManager>.Instance._0024RNb(EventID.UnityTimelineEnd);
				m_playableDirector.Stop();
				m_playableDirector = null;
			}
			if (m_timelineTransform != null)
			{
				EZ_PoolManager.Despawn(m_timelineTransform);
				m_timelineTransform = null;
			}
			if (m_eventOnTimelinePlayEnd != null)
			{
				Action<int> eventOnTimelinePlayEnd = m_eventOnTimelinePlayEnd;
				m_eventOnTimelinePlayEnd = null;
				eventOnTimelinePlayEnd(m_currentTimelineId);
			}
			m_currentTimelineId = -1;
			m_currentTimelineDirectorWrapMode = DirectorWrapMode.None;
			m_state = TimelineMode.Stoped;
		}
	}

	public void PasueTimeline(int _1)
	{
		if (m_currentTimelineId == _1 && m_state == TimelineMode.Playing)
		{
			if (m_playableDirector != null)
			{
				m_playableDirector.Pause();
			}
			m_state = TimelineMode.Paused;
		}
	}

	public void ResumeTimeline(int _1)
	{
		if (m_currentTimelineId == _1 && m_state == TimelineMode.Paused)
		{
			if (m_playableDirector != null)
			{
				m_playableDirector.Resume();
			}
			m_state = TimelineMode.Playing;
		}
	}

	public bool IsPlaying(float _1 = 0f)
	{
		if (m_state == TimelineMode.Stoped || m_playableDirector == null)
		{
			return false;
		}
		return (double)(m_curTime + _1) < m_durationTime;
	}

	public void Clear()
	{
		m_timelinePairs.Clear();
	}

	public void UpdateBetweenSceneChange()
	{
		if (IsPlaying())
		{
			PretreatmentTimeline(m_playableDirector);
		}
	}

	private bool PlayIndependentTimeline(int _1, DirectorWrapMode _1)
	{
		Transform timelineObject = GetTimelineObject(_1, Vector3.one * 10000f, Quaternion.identity);
		return Play(timelineObject, _1);
	}

	private bool PlayNormalTimeline(int _1, GameObject _1, DirectorWrapMode _1)
	{
		if (_1 == null)
		{
			return false;
		}
		Transform timelineObject = GetTimelineObject(_1, _1.transform.position, _1.transform.rotation);
		return Play(timelineObject, _1);
	}

	private bool PlayNormalTimeline(int _1, int _1, DirectorWrapMode _1)
	{
		GameObject actorGameObject = GetActorGameObject(_1);
		if (actorGameObject == null)
		{
			return false;
		}
		Transform timelineObject = GetTimelineObject(_1, actorGameObject.transform.position, actorGameObject.transform.rotation);
		return Play(timelineObject, _1);
	}

	private bool PlayNormalTimeline(int _1, Vector3 _1, DirectorWrapMode _1)
	{
		Transform timelineObject = GetTimelineObject(_1, _1, Quaternion.identity);
		return Play(timelineObject, _1);
	}

	private bool PlayNormalTimeline(int _1, Vector3 _1, Vector3 _1, DirectorWrapMode _1)
	{
		Transform timelineObject = GetTimelineObject(_1, _1, Quaternion.Euler(_1));
		return Play(timelineObject, _1);
	}

	private bool Play(Transform _1, DirectorWrapMode _1)
	{
		if (_1 == null)
		{
			return false;
		}
		CommonUtility.ConfigureVideoPlaybackInChildren(_1.gameObject);
		m_timelineTransform = _1;
		m_state = TimelineMode.Playing;
		m_curTime = 0f;
		m_playableDirector = _1.GetComponent<PlayableDirector>();
		if (m_playableDirector == null)
		{
			m_playableDirector = _1.GetComponentInChildren<PlayableDirector>();
		}
		if (m_playableDirector == null)
		{
			return false;
		}
		m_playableDirector.extrapolationMode = _1;
		PretreatmentTimeline(m_playableDirector);
		Singleton<EventManager>.Instance._0024RNb(EventID.UnityTimelineBegin);
		Singleton<TimeScaleManager>.Instance.SetStaticTimeScaleEnable(ETimeScaleId.Global, ETimeScaleEnableId.Timeline, _1: false);
		m_durationTime = m_playableDirector.duration;
		m_playableDirector.Play();
		TimelineSyncController component = m_playableDirector.GetComponent<TimelineSyncController>();
		if (component != null)
		{
			component.StartSync();
		}
		return true;
	}

	private GameObject GetActorGameObject(int _1)
	{
		if (BattleSceneActorManager.Instance == null)
		{
			return null;
		}
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(_1);
		if (!(sceneActor != null))
		{
			return null;
		}
		return sceneActor.gameObject;
	}

	private Transform GetTimelineObject(int _1, Vector3 _1, Quaternion _1)
	{
		if (!m_timelinePairs.TryGetValue(_1, out var value))
		{
			ConfigDataTimeLineInfo configDataTimeLineInfo = ((_1 > 0) ? ConfigDataLoader.Instance.GetConfigDataTimeLineInfo(_1) : null);
			if (configDataTimeLineInfo == null)
			{
				Debug.LogError("Timeline数据获取失败，ID: " + _1);
				return null;
			}
			if (!Singleton<BattleResourceScheduler>.HasInstance)
			{
				value = ResourceManager.Instance.LoadAssetSync<GameObject>(configDataTimeLineInfo.ResPath);
			}
			else if (!Singleton<BattleResourceScheduler>.Instance.TryGetResource<GameObject>(configDataTimeLineInfo.ResPath, out value))
			{
				Singleton<BattleResourceScheduler>.Instance.LogSyncFallback(configDataTimeLineInfo.ResPath, "TimelineManager.GetTimelineObject");
				value = ResourceManager.Instance.LoadAssetSync<GameObject>(configDataTimeLineInfo.ResPath);
				Singleton<BattleResourceScheduler>.Instance.RegisterSyncResource(configDataTimeLineInfo.ResPath, value);
			}
			m_timelinePairs.Add(_1, value);
		}
		if (value == null)
		{
			Debug.LogErrorFormat("初始化TimelinePrefab失败，ID: {0}", _1);
			return null;
		}
		Transform transform = EZ_PoolManager.Spawn(value.transform, _1, _1);
		transform.GetComponentsInChildren<CinemachineVirtualCamera>().ToList().ForEach((CinemachineVirtualCamera cinemachineVirtualCamera) =>
		{
			cinemachineVirtualCamera.Priority = m_timelineCinemachinePiority;
		});
		return transform;
	}

	private void PretreatmentTimeline([NotNull] PlayableDirector _1)
	{
		if (_1 == null)
		{
			throw new ArgumentNullException("playableDirector");
		}
		Camera main = Camera.main;
		if (main == null)
		{
			return;
		}
		CinemachineBrain component = main.GetComponent<CinemachineBrain>();
		if (component == null)
		{
			return;
		}
		foreach (PlayableBinding output in _1.playableAsset.outputs)
		{
			if (output.outputTargetType != null && output.outputTargetType == typeof(CinemachineBrain))
			{
				_1.SetGenericBinding(output.sourceObject, component);
			}
		}
	}

	protected void TestTimeline(PlayableDirector _1)
	{
		if (_1 == null)
		{
			return;
		}
		TimelineAsset timelineAsset = _1.playableAsset as TimelineAsset;
		if (!(timelineAsset != null))
		{
			return;
		}
		foreach (TrackAsset outputTrack in timelineAsset.GetOutputTracks())
		{
			foreach (TimelineClip clip in outputTrack.GetClips())
			{
				CinemachineShot cinemachineShot = clip.asset as CinemachineShot;
				if (cinemachineShot != null && _1.playableGraph.IsValid())
				{
					CinemachineVirtualCameraBase cinemachineVirtualCameraBase = cinemachineShot.VirtualCamera.Resolve(_1.playableGraph.GetResolver());
					Debug.LogError(string.Format("[CTL] VirtualCamera:[{0}]  ExposedName:[{1}]", (cinemachineVirtualCameraBase == null) ? "vm == null" : cinemachineVirtualCameraBase.name, cinemachineShot.VirtualCamera.exposedName));
				}
			}
		}
	}

	private void Test()
	{
	}
}
