using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[Serializable]
public class ActiveSceneClip : PlayableAsset, ITimelineClipAsset
{
	public ActiveSceneBehaviour template = new ActiveSceneBehaviour();

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph p1, GameObject p2)
	{
		return ScriptPlayable<ActiveSceneBehaviour>.Create(p1, template);
	}
}
