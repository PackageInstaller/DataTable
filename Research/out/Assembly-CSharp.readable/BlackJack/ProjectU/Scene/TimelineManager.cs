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

	public bool PlayTimeline(int p1, int p2, DirectorWrapMode p3, Action<int> p4 = null)
	{
		if (m_currentTimelineId == p1)
		{
			return false;
		}
		StopTimeline();
		m_eventOnTimelinePlayEnd = p4;
		m_currentTimelineId = p1;
		m_currentTimelineDirectorWrapMode = p3;
		return PlayNormalTimeline(m_currentTimelineId, p2, p3);
	}

	public bool PlayTimeline(int p1, GameObject p2, DirectorWrapMode p3)
	{
		if (m_currentTimelineId == p1)
		{
			return true;
		}
		StopTimeline();
		m_currentTimelineId = p1;
		m_currentTimelineDirectorWrapMode = p3;
		return PlayNormalTimeline(m_currentTimelineId, p2, p3);
	}

	public bool PlayTimeline(int p1, Grid2D p2, DirectorWrapMode p3)
	{
		if (m_currentTimelineId == p1)
		{
			return true;
		}
		Vector3 p4 = new Vector3(p2.m_x, 0f, p2.m_y);
		if (Singleton<BattleSceneManager>.Instance.BattleMapInfo != null)
		{
			p4 = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(p2);
		}
		StopTimeline();
		m_currentTimelineId = p1;
		m_currentTimelineDirectorWrapMode = p3;
		return PlayNormalTimeline(m_currentTimelineId, p4, p3);
	}

	public bool PlayTimeline(int p1, Vector3 p2, Vector3 p3, DirectorWrapMode p4, Action<int> p5 = null)
	{
		if (m_currentTimelineId == p1)
		{
			return true;
		}
		StopTimeline();
		m_eventOnTimelinePlayEnd = p5;
		m_currentTimelineId = p1;
		m_currentTimelineDirectorWrapMode = p4;
		return PlayNormalTimeline(m_currentTimelineId, p2, p3, p4);
	}

	public bool PlayTimeline(int p1, DirectorWrapMode p2)
	{
		if (m_currentTimelineId == p1)
		{
			return true;
		}
		StopTimeline();
		m_currentTimelineId = p1;
		m_currentTimelineDirectorWrapMode = p2;
		return PlayIndependentTimeline(p1, p2);
	}

	public void StopTimeline()
	{
		if (m_state != TimelineMode.Stoped)
		{
			m_curTime = 0f;
			Singleton<TimeScaleManager>.Instance.SetStaticTimeScaleEnable(ETimeScaleId.Global, ETimeScaleEnableId.Timeline, p3: true);
			if (m_playableDirector != null)
			{
				Singleton<EventManager>.Instance._0024bOb(EventID.UnityTimelineEnd);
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

	public void PasueTimeline(int p1)
	{
		if (m_currentTimelineId == p1 && m_state == TimelineMode.Playing)
		{
			if (m_playableDirector != null)
			{
				m_playableDirector.Pause();
			}
			m_state = TimelineMode.Paused;
		}
	}

	public void ResumeTimeline(int p1)
	{
		if (m_currentTimelineId == p1 && m_state == TimelineMode.Paused)
		{
			if (m_playableDirector != null)
			{
				m_playableDirector.Resume();
			}
			m_state = TimelineMode.Playing;
		}
	}

	public bool IsPlaying(float p1 = 0f)
	{
		if (m_state == TimelineMode.Stoped || m_playableDirector == null)
		{
			return false;
		}
		return (double)(m_curTime + p1) < m_durationTime;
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

	private bool PlayIndependentTimeline(int p1, DirectorWrapMode p2)
	{
		Transform timelineObject = GetTimelineObject(p1, Vector3.one * 10000f, Quaternion.identity);
		return Play(timelineObject, p2);
	}

	private bool PlayNormalTimeline(int p1, GameObject p2, DirectorWrapMode p3)
	{
		if (p2 == null)
		{
			return false;
		}
		Transform timelineObject = GetTimelineObject(p1, p2.transform.position, p2.transform.rotation);
		return Play(timelineObject, p3);
	}

	private bool PlayNormalTimeline(int p1, int p2, DirectorWrapMode p3)
	{
		GameObject actorGameObject = GetActorGameObject(p2);
		if (actorGameObject == null)
		{
			return false;
		}
		Transform timelineObject = GetTimelineObject(p1, actorGameObject.transform.position, actorGameObject.transform.rotation);
		return Play(timelineObject, p3);
	}

	private bool PlayNormalTimeline(int p1, Vector3 p2, DirectorWrapMode p3)
	{
		Transform timelineObject = GetTimelineObject(p1, p2, Quaternion.identity);
		return Play(timelineObject, p3);
	}

	private bool PlayNormalTimeline(int p1, Vector3 p2, Vector3 p3, DirectorWrapMode p4)
	{
		Transform timelineObject = GetTimelineObject(p1, p2, Quaternion.Euler(p3));
		return Play(timelineObject, p4);
	}

	private bool Play(Transform p1, DirectorWrapMode p2)
	{
		if (p1 == null)
		{
			return false;
		}
		CommonUtility.ConfigureVideoPlaybackInChildren(p1.gameObject);
		m_timelineTransform = p1;
		m_state = TimelineMode.Playing;
		m_curTime = 0f;
		m_playableDirector = p1.GetComponent<PlayableDirector>();
		if (m_playableDirector == null)
		{
			m_playableDirector = p1.GetComponentInChildren<PlayableDirector>();
		}
		if (m_playableDirector == null)
		{
			return false;
		}
		m_playableDirector.extrapolationMode = p2;
		PretreatmentTimeline(m_playableDirector);
		Singleton<EventManager>.Instance._0024bOb(EventID.UnityTimelineBegin);
		Singleton<TimeScaleManager>.Instance.SetStaticTimeScaleEnable(ETimeScaleId.Global, ETimeScaleEnableId.Timeline, p3: false);
		m_durationTime = m_playableDirector.duration;
		m_playableDirector.Play();
		TimelineSyncController component = m_playableDirector.GetComponent<TimelineSyncController>();
		if (component != null)
		{
			component.StartSync();
		}
		return true;
	}

	private GameObject GetActorGameObject(int p1)
	{
		if (BattleSceneActorManager.Instance == null)
		{
			return null;
		}
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(p1);
		if (!(sceneActor != null))
		{
			return null;
		}
		return sceneActor.gameObject;
	}

	private Transform GetTimelineObject(int p1, Vector3 p2, Quaternion p3)
	{
		if (!m_timelinePairs.TryGetValue(p1, out var value))
		{
			ConfigDataTimeLineInfo configDataTimeLineInfo = ((p1 > 0) ? ConfigDataLoader.Instance.GetConfigDataTimeLineInfo(p1) : null);
			if (configDataTimeLineInfo == null)
			{
				Debug.LogError("Timeline数据获取失败，ID: " + p1);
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
			m_timelinePairs.Add(p1, value);
		}
		if (value == null)
		{
			Debug.LogErrorFormat("初始化TimelinePrefab失败，ID: {0}", p1);
			return null;
		}
		Transform transform = EZ_PoolManager.Spawn(value.transform, p2, p3);
		transform.GetComponentsInChildren<CinemachineVirtualCamera>().ToList().ForEach((CinemachineVirtualCamera cinemachineVirtualCamera) =>
		{
			cinemachineVirtualCamera.Priority = m_timelineCinemachinePiority;
		});
		return transform;
	}

	private void PretreatmentTimeline([NotNull] PlayableDirector p1)
	{
		if (p1 == null)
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
		foreach (PlayableBinding output in p1.playableAsset.outputs)
		{
			if (output.outputTargetType != null && output.outputTargetType == typeof(CinemachineBrain))
			{
				p1.SetGenericBinding(output.sourceObject, component);
			}
		}
	}

	protected void TestTimeline(PlayableDirector p1)
	{
		if (p1 == null)
		{
			return;
		}
		TimelineAsset timelineAsset = p1.playableAsset as TimelineAsset;
		if (!(timelineAsset != null))
		{
			return;
		}
		foreach (TrackAsset outputTrack in timelineAsset.GetOutputTracks())
		{
			foreach (TimelineClip clip in outputTrack.GetClips())
			{
				CinemachineShot cinemachineShot = clip.asset as CinemachineShot;
				if (cinemachineShot != null && p1.playableGraph.IsValid())
				{
					CinemachineVirtualCameraBase cinemachineVirtualCameraBase = cinemachineShot.VirtualCamera.Resolve(p1.playableGraph.GetResolver());
					Debug.LogError(string.Format("[CTL] VirtualCamera:[{0}]  ExposedName:[{1}]", (cinemachineVirtualCameraBase == null) ? "vm == null" : cinemachineVirtualCameraBase.name, cinemachineShot.VirtualCamera.exposedName));
				}
			}
		}
	}

	private void Test()
	{
	}
}
