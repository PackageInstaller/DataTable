using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Modules.BigWorld;

[ExecuteInEditMode]
public class MultiStateBinding : MonoBehaviour, ITimeline
{
	public PlayableDirector playableDirector;

	public int id;

	public bool showHighest;

	private TimelineHandler m_imelineOver;

	private bool m_autoFree = true;

	float ITimeline.duration { get; set; }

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

	bool ITimeline.canBreak { get; set; }

	GameObject ITimeline.gameObject { get; set; }

	long ITimeline.index
	{
		get
		{
			return id;
		}
		set
		{
		}
	}

	private event TimelineEventHandler m_stateHandler;

	void ITimeline.AddEvent(ETimelineCycleType type, TimelineEventHandler handler)
	{
		if (type == ETimelineCycleType.StateMachine)
		{
			m_stateHandler += handler;
		}
	}

	void ITimeline.RemoveEvent(ETimelineCycleType type, TimelineEventHandler handler)
	{
		if (type == ETimelineCycleType.StateMachine)
		{
			m_stateHandler -= handler;
		}
	}

	void ITimeline.Bind(Transform trans, ETimelineBindType bindType, Vector3 offset, Vector3 eulerOffset, bool canBreak, Dictionary<string, Object> genericBinding, TimelineHandler onTimelineOver)
	{
		if (playableDirector != null)
		{
			foreach (PlayableBinding output in playableDirector.playableAsset.outputs)
			{
				if (genericBinding != null && genericBinding.ContainsKey(output.streamName))
				{
					playableDirector.SetGenericBinding(output.sourceObject, genericBinding.get_Item(output.streamName));
				}
			}
		}
		m_imelineOver = onTimelineOver;
	}

	void ITimeline.Create()
	{
	}

	void ITimeline.Dispatch(ETimelineCycleType cycleType, ETimelineEventType type, object str)
	{
		if (cycleType == ETimelineCycleType.StateMachine && m_stateHandler != null)
		{
			m_stateHandler(type, str);
		}
	}

	void ITimeline.ForceFree()
	{
	}

	void ITimeline.Pause()
	{
	}

	void ITimeline.Resume()
	{
		playableDirector.Resume();
	}

	void ITimeline.Validate()
	{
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
		playableDirector.Evaluate();
	}

	void ITimeline.SetUpdateMode(ETimelineUpdateMode mode)
	{
	}

	void ITimeline.SetTime(float time)
	{
		playableDirector.time = time;
	}

	public void TimelineOver()
	{
		if (m_imelineOver != null)
		{
			m_imelineOver();
		}
	}
}
