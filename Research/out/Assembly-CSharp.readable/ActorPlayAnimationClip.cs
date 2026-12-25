using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[Serializable]
public class ActorPlayAnimationClip : PlayableAsset, ITimelineClipAsset
{
	public ActorPlayAnimationBehaviour template = new ActorPlayAnimationBehaviour();

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph p1, GameObject p2)
	{
		return ScriptPlayable<ActorPlayAnimationBehaviour>.Create(p1, template);
	}
}
