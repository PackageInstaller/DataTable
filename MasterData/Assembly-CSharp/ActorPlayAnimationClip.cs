using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[Serializable]
public class ActorPlayAnimationClip : PlayableAsset, ITimelineClipAsset
{
	public ActorPlayAnimationBehaviour template = new ActorPlayAnimationBehaviour();

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph _1, GameObject _1)
	{
		return ScriptPlayable<ActorPlayAnimationBehaviour>.Create(_1, template);
	}
}
