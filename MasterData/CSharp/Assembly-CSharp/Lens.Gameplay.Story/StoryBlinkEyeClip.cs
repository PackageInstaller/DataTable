using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryBlinkEyeClip : PlayableAsset, ITimelineClipAsset, IStoryEditorClip
{
	public StoryBlinkEyeAsset config = new StoryBlinkEyeAsset();

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<StoryBlinkEyeAsset>.Create(graph, config);
	}

	public string GetClipType()
	{
		return "StoryBlinkEyeClip";
	}
}
