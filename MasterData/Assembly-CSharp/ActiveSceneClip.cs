using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[Serializable]
public class ActiveSceneClip : PlayableAsset, ITimelineClipAsset
{
	public ActiveSceneBehaviour template = new ActiveSceneBehaviour();

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph _1, GameObject _1)
	{
		return ScriptPlayable<ActiveSceneBehaviour>.Create(_1, template);
	}
}
