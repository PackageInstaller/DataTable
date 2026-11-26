using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class TimelineEventBehaviour : PlayableBehaviour
{
	[Serializable]
	public class KeyValue
	{
		public ETimelineEventType key;

		public string value;
	}

	public ITimeline control;

	private bool m_isPlay;

	[HideInInspector]
	public List<KeyValue> graphStartEvents = new List<KeyValue>();

	[HideInInspector]
	public List<KeyValue> graphEndEvents = new List<KeyValue>();

	public List<KeyValue> behaviorStartEvents = new List<KeyValue>();

	public List<KeyValue> behaviorEndEvents = new List<KeyValue>();

	[HideInInspector]
	public List<KeyValue> behaviorUpdateEvents = new List<KeyValue>();

	public override void OnGraphStart(Playable playable)
	{
		if (Application.isPlaying && control != null)
		{
			for (int i = 0; i < graphStartEvents.Count; i++)
			{
				control.Dispatch(ETimelineCycleType.GraphStart, graphStartEvents.get_Item(i).key, graphStartEvents.get_Item(i).value);
			}
		}
	}

	public override void OnGraphStop(Playable playable)
	{
		if (Application.isPlaying && control != null)
		{
			for (int i = 0; i < graphEndEvents.Count; i++)
			{
				control.Dispatch(ETimelineCycleType.GraphEnd, graphEndEvents.get_Item(i).key, graphEndEvents.get_Item(i).value);
			}
		}
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		if (!Application.isPlaying)
		{
			return;
		}
		if (control != null)
		{
			for (int i = 0; i < behaviorStartEvents.Count; i++)
			{
				control.Dispatch(ETimelineCycleType.BehaviorStart, behaviorStartEvents.get_Item(i).key, behaviorStartEvents.get_Item(i).value);
			}
		}
		m_isPlay = true;
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		if (!Application.isPlaying)
		{
			return;
		}
		if (m_isPlay && control != null)
		{
			for (int i = 0; i < behaviorEndEvents.Count; i++)
			{
				control.Dispatch(ETimelineCycleType.BehaviorEnd, behaviorEndEvents.get_Item(i).key, behaviorEndEvents.get_Item(i).value);
			}
		}
		m_isPlay = false;
	}

	public override void PrepareFrame(Playable playable, FrameData info)
	{
		if (Application.isPlaying)
		{
			for (int i = 0; i < behaviorUpdateEvents.Count; i++)
			{
				control.Dispatch(ETimelineCycleType.BehaviorUpdate, behaviorUpdateEvents.get_Item(i).key, behaviorUpdateEvents.get_Item(i).value);
			}
		}
	}
}
