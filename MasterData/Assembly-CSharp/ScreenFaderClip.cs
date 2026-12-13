using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[Serializable]
public class ScreenFaderClip : PlayableAsset, ITimelineClipAsset
{
	public ScreenFaderBehaviour template = new ScreenFaderBehaviour();

	public ClipCaps clipCaps => ClipCaps.Blending;

	public override Playable CreatePlayable(PlayableGraph _1, GameObject _1)
	{
		return ScriptPlayable<ScreenFaderBehaviour>.Create(_1, template);
	}
}
