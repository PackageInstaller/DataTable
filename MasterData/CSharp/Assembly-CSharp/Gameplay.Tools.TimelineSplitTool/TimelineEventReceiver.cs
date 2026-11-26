using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

namespace Gameplay.Tools.TimelineSplitTool;

public class TimelineEventReceiver : MonoBehaviour, INotificationReceiver
{
	public List<TimelineEventData> eventDatas = new List<TimelineEventData>();

	private HashSet<int> emitterEventHash;

	private Dictionary<int, TimelineEventData> eventDic;

	private Action<TimelineEventData> eventHandle;

	public void Init(Action<TimelineEventData> eventHandle)
	{
		this.eventHandle = eventHandle;
		eventDic = new Dictionary<int, TimelineEventData>();
		foreach (TimelineEventData eventData in eventDatas)
		{
			if (!eventDic.ContainsKey(eventData.uuid))
			{
				eventDic.Add(eventData.uuid, eventData);
			}
		}
		emitterEventHash = new HashSet<int>();
	}

	public void EmitterReleaseEvent()
	{
		if (eventHandle == null)
		{
			return;
		}
		if (emitterEventHash == null)
		{
			emitterEventHash = new HashSet<int>();
		}
		foreach (TimelineEventData eventData in eventDatas)
		{
			if (eventData.skipCanEmit && !emitterEventHash.Contains(eventData.uuid))
			{
				eventHandle(eventData);
				emitterEventHash.Add(eventData.uuid);
			}
		}
	}

	public void OnNotify(Playable origin, INotification notification, object context)
	{
		if (eventHandle == null)
		{
			return;
		}
		if (emitterEventHash == null)
		{
			emitterEventHash = new HashSet<int>();
		}
		TimelineEventEmitter timelineEventEmitter = notification as TimelineEventEmitter;
		if (timelineEventEmitter != null && eventDic.ContainsKey(timelineEventEmitter.uuid))
		{
			eventHandle(eventDic.get_Item(timelineEventEmitter.uuid));
			if (emitterEventHash != null && !emitterEventHash.Contains(timelineEventEmitter.uuid))
			{
				emitterEventHash.Add(timelineEventEmitter.uuid);
			}
		}
	}
}
