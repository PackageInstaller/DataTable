using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[Serializable]
public class ChangeSceneClip : PlayableAsset, ITimelineClipAsset
{
	public ChangeSceneBehaviour template = new ChangeSceneBehaviour();

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph _1, GameObject _1)
	{
		return ScriptPlayable<ChangeSceneBehaviour>.Create(_1, template);
	}
}
