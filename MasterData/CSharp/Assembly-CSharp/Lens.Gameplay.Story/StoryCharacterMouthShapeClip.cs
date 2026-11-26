using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryCharacterMouthShapeClip : PlayableAsset, ITimelineClipAsset, IStoryEditorClip
{
	public StoryCharacterMouthShapeAsset config = new StoryCharacterMouthShapeAsset();

	public ClipCaps clipCaps => ClipCaps.Looping | ClipCaps.Extrapolation | ClipCaps.ClipIn | ClipCaps.Blending;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<StoryCharacterMouthShapeAsset>.Create(graph, config);
	}

	public string GetClipType()
	{
		return "StoryCharacterMouthShapeClip";
	}
}
