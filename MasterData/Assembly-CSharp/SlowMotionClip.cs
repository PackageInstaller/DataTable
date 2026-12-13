using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[Serializable]
public class SlowMotionClip : PlayableAsset, ITimelineClipAsset
{
	public SlowMotionBehaviour template = new SlowMotionBehaviour();

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph _1, GameObject _1)
	{
		return ScriptPlayable<SlowMotionBehaviour>.Create(_1, template);
	}
}
