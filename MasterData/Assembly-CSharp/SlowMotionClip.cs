using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[Serializable]
public class SlowMotionClip : PlayableAsset, ITimelineClipAsset
{
	public SlowMotionBehaviour template = new SlowMotionBehaviour();

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph p1, GameObject p2)
	{
		return ScriptPlayable<SlowMotionBehaviour>.Create(p1, template);
	}
}
