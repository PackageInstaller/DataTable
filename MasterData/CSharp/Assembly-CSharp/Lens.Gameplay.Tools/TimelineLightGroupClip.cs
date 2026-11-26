using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[Serializable]
public class TimelineLightGroupClip : PlayableAsset, ITimelineClipAsset
{
	[SerializeField]
	public TimelineLightGroupBehaviour template = new TimelineLightGroupBehaviour();

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<TimelineLightGroupBehaviour>.Create(graph, template);
	}
}
