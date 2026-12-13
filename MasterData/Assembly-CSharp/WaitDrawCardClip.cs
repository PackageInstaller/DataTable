using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[Serializable]
public class WaitDrawCardClip : PlayableAsset, ITimelineClipAsset
{
	public WaitDrawCardBehaviour template = new WaitDrawCardBehaviour();

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph _1, GameObject _1)
	{
		return ScriptPlayable<WaitDrawCardBehaviour>.Create(_1, template);
	}
}
