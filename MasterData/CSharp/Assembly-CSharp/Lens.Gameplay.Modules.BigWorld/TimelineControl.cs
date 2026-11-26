using System.Collections.Generic;
using Cinemachine;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Modules.BigWorld;

public class TimelineControl : MonoBehaviour, ITimeline
{
	public PlayableDirector playableDirector;

	public PlayableDirector[] shots;

	public Transform[] customPosTracks;

	public CinemachineVirtualCamera fixedCamera;

	public float fixedTime = 1f;

	public Component[] components = new Component[0];

	public bool timelineRootMotion;

	public float fixCameraY;

	public AnimationCurve fixCameraCurve;

	public float blendTime = 0.5f;

	public Vector3 relativePosition = Vector3.zero;

	public Vector3 relativeEulerAngles = Vector3.zero;

	private bool m_autoFree = true;

	private TimelineHandler m_timelineOverHandler;

	private bool m_fixed;

	private float m_fixedTime;

	private GameObject m_gameObject;

	private float m_playableTime;

	public float duration
	{
		get
		{
			return (float)playableDirector.duration;
		}
		set
		{
		}
	}

	bool ITimeline.autoFree
	{
		get
		{
			return m_autoFree;
		}
		set
		{
			m_autoFree = value;
		}
	}

	public float freeTime { get; set; }

	long ITimeline.index { get; set; }

	bool ITimeline.canBreak { get; set; }

	GameObject ITimeline.gameObject
	{
		get
		{
			return m_gameObject;
		}
		set
		{
		}
	}

	private event TimelineEventHandler graphStartHandler;

	private event TimelineEventHandler graphEndHandler;

	private event TimelineEventHandler behaviorStartHandler;

	private event TimelineEventHandler behaviorEndHandler;

	private event TimelineEventHandler behaviorUpdateHandler;

	private void OnEnable()
	{
		m_playableTime = Time.time;
		graphStartHandler = null;
		graphEndHandler = null;
		behaviorStartHandler = null;
		behaviorEndHandler = null;
		behaviorUpdateHandler = null;
	}

	private void OnDisable()
	{
		graphStartHandler = null;
		graphEndHandler = null;
		behaviorStartHandler = null;
		behaviorEndHandler = null;
		behaviorUpdateHandler = null;
		m_timelineOverHandler = null;
	}

	private void Update()
	{
		if (m_autoFree && playableDirector != null && (double)(Time.time - m_playableTime) >= playableDirector.duration)
		{
			if (m_timelineOverHandler != null)
			{
				m_timelineOverHandler();
			}
			TimelineManager.Free(this);
			m_timelineOverHandler = null;
			playableDirector.Stop();
		}
		if (m_fixed && Time.time - m_fixedTime > fixedTime)
		{
			fixedCamera.Priority = 1;
			fixedCamera.gameObject.SetActive(value: false);
			m_fixed = false;
		}
	}

	void ITimeline.Dispatch(ETimelineCycleType cycleType, ETimelineEventType type, object str)
	{
		switch (cycleType)
		{
		case ETimelineCycleType.GraphStart:
			if (graphStartHandler != null)
			{
				graphStartHandler(type, str);
			}
			break;
		case ETimelineCycleType.GraphEnd:
			if (graphEndHandler != null)
			{
				graphEndHandler(type, str);
			}
			break;
		case ETimelineCycleType.BehaviorStart:
			if (behaviorStartHandler != null)
			{
				behaviorStartHandler(type, str);
			}
			break;
		case ETimelineCycleType.BehaviorEnd:
			if (behaviorEndHandler != null)
			{
				behaviorEndHandler(type, str);
			}
			break;
		case ETimelineCycleType.BehaviorUpdate:
			if (behaviorUpdateHandler != null)
			{
				behaviorUpdateHandler(type, str);
			}
			break;
		}
	}

	void ITimeline.Create()
	{
		m_gameObject = gameObject;
		if (playableDirector == null)
		{
			TryGetComponent<PlayableDirector>(out playableDirector);
		}
		if (fixedCamera == null)
		{
			fixedCamera = GetComponentInChildren<CinemachineVirtualCamera>();
		}
	}

	void ITimeline.AddEvent(ETimelineCycleType type, TimelineEventHandler handler)
	{
		switch (type)
		{
		case ETimelineCycleType.GraphStart:
			graphStartHandler += handler;
			break;
		case ETimelineCycleType.GraphEnd:
			graphEndHandler += handler;
			break;
		case ETimelineCycleType.BehaviorStart:
			behaviorStartHandler += handler;
			break;
		case ETimelineCycleType.BehaviorEnd:
			behaviorEndHandler += handler;
			break;
		case ETimelineCycleType.BehaviorUpdate:
			behaviorUpdateHandler += handler;
			break;
		}
	}

	void ITimeline.RemoveEvent(ETimelineCycleType type, TimelineEventHandler handler)
	{
		switch (type)
		{
		case ETimelineCycleType.GraphStart:
			graphStartHandler -= handler;
			break;
		case ETimelineCycleType.GraphEnd:
			graphEndHandler -= handler;
			break;
		case ETimelineCycleType.BehaviorStart:
			behaviorStartHandler -= handler;
			break;
		case ETimelineCycleType.BehaviorEnd:
			behaviorEndHandler -= handler;
			break;
		case ETimelineCycleType.BehaviorUpdate:
			behaviorUpdateHandler -= handler;
			break;
		}
	}

	void ITimeline.Bind(Transform trans, ETimelineBindType bindType, Vector3 offset, Vector3 eulerOffset, bool canBreak, Dictionary<string, Object> genericBinding, TimelineHandler onTimelineOver)
	{
		switch (bindType)
		{
		case ETimelineBindType.Local:
			transform.SetParent(trans);
			transform.localPosition = Vector3.zero + offset;
			transform.localEulerAngles = Vector3.zero + eulerOffset;
			break;
		case ETimelineBindType.Origin:
			transform.SetParent(null);
			transform.position = offset;
			break;
		default:
			transform.SetParent(null);
			if (trans != null)
			{
				transform.position = trans.position + offset;
				transform.rotation = trans.rotation;
			}
			break;
		}
		PlayableDirectorBind(playableDirector, genericBinding);
		if (shots != null)
		{
			PlayableDirector[] array = shots;
			foreach (PlayableDirector director in array)
			{
				PlayableDirectorBind(director, genericBinding);
			}
		}
		((ITimeline)this).canBreak = canBreak;
		m_timelineOverHandler = onTimelineOver;
	}

	private void PlayableDirectorBind(PlayableDirector director, Dictionary<string, Object> genericBinding)
	{
		if (!(director != null) || genericBinding == null)
		{
			return;
		}
		foreach (PlayableBinding output in director.playableAsset.outputs)
		{
			if (!(output.streamName == "Cinemachine") && genericBinding.TryGetValue(output.streamName, out var value))
			{
				director.SetGenericBinding(output.sourceObject, value);
			}
		}
	}

	void ITimeline.ForceFree()
	{
		if (enabled)
		{
			playableDirector.Stop();
			if (m_timelineOverHandler != null)
			{
				m_timelineOverHandler();
			}
			TimelineManager.Free(this);
			m_timelineOverHandler = null;
		}
	}

	public void ForceFixedCamera(Vector3 position, Vector3 euler)
	{
		if (fixedCamera != null)
		{
			fixedCamera.Priority = 99;
			fixedCamera.gameObject.SetActive(value: true);
			fixedCamera.transform.position = position;
			fixedCamera.transform.eulerAngles = euler;
			m_fixed = true;
			m_fixedTime = Time.time;
		}
	}

	public T Get<T>() where T : Component
	{
		for (int i = 0; i < components.Length; i++)
		{
			if (components[i] is T)
			{
				return (T)components[i];
			}
		}
		return GetComponentInChildren<T>(includeInactive: true);
	}

	void ITimeline.Pause()
	{
		playableDirector.Pause();
	}

	void ITimeline.Play()
	{
		playableDirector.Play();
	}

	void ITimeline.Stop()
	{
		playableDirector.Stop();
	}

	void ITimeline.Evaluate(float time)
	{
		if (playableDirector.playableGraph.IsValid())
		{
			playableDirector.playableGraph.Evaluate(time);
		}
	}

	void ITimeline.SetTime(float time)
	{
		playableDirector.time = time;
		playableDirector.Evaluate();
	}

	void ITimeline.Resume()
	{
		playableDirector.Resume();
		PlayableDirector[] array = shots;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Resume();
		}
	}

	void ITimeline.Validate()
	{
	}

	void ITimeline.SetUpdateMode(ETimelineUpdateMode mode)
	{
		switch (mode)
		{
		case ETimelineUpdateMode.Manual:
			playableDirector.timeUpdateMode = DirectorUpdateMode.Manual;
			break;
		case ETimelineUpdateMode.Normal:
			playableDirector.timeUpdateMode = DirectorUpdateMode.GameTime;
			break;
		}
	}
}
