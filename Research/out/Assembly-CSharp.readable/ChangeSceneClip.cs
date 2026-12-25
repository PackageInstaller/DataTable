using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[Serializable]
public class ChangeSceneClip : PlayableAsset, ITimelineClipAsset
{
	public ChangeSceneBehaviour template = new ChangeSceneBehaviour();

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph p1, GameObject p2)
	{
		return ScriptPlayable<ChangeSceneBehaviour>.Create(p1, template);
	}
}
