using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[Serializable]
public class DialogueClip : PlayableAsset, ITimelineClipAsset
{
	public DialogueBehaviour template = new DialogueBehaviour();

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph p1, GameObject p2)
	{
		return ScriptPlayable<DialogueBehaviour>.Create(p1, template);
	}
}
