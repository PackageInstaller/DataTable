using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[Serializable]
public class ActorMovePathClip : PlayableAsset, ITimelineClipAsset
{
	public ActorMovePathBehaviour template = new ActorMovePathBehaviour();

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph p1, GameObject p2)
	{
		return ScriptPlayable<ActorMovePathBehaviour>.Create(p1, template);
	}
}
