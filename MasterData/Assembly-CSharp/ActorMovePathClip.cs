using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[Serializable]
public class ActorMovePathClip : PlayableAsset, ITimelineClipAsset
{
	public ActorMovePathBehaviour template = new ActorMovePathBehaviour();

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph _1, GameObject _1)
	{
		return ScriptPlayable<ActorMovePathBehaviour>.Create(_1, template);
	}
}
