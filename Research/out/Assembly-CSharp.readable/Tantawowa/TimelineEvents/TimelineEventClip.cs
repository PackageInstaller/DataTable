using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Tantawowa.TimelineEvents;

[Serializable]
public class TimelineEventClip : PlayableAsset, ITimelineClipAsset
{
	public TimelineEventBehaviour template = new TimelineEventBehaviour();

	public GameObject TrackTargetObject { get; set; }

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph p1, GameObject p2)
	{
		ScriptPlayable<TimelineEventBehaviour> scriptPlayable = ScriptPlayable<TimelineEventBehaviour>.Create(p1, template);
		scriptPlayable.GetBehaviour().TargetObject = TrackTargetObject;
		return scriptPlayable;
	}
}
