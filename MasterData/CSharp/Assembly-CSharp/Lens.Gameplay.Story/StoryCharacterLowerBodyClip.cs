using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryCharacterLowerBodyClip : PlayableAsset, ITimelineClipAsset, IStoryEditorClip
{
	public StoryCharacterLowerBodyAsset config = new StoryCharacterLowerBodyAsset();

	public ClipCaps clipCaps => ClipCaps.Looping | ClipCaps.Extrapolation | ClipCaps.ClipIn | ClipCaps.Blending;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<StoryCharacterLowerBodyAsset>.Create(graph, config);
	}

	public string GetClipType()
	{
		return "StoryCharacterLowerBodyClip";
	}
}
