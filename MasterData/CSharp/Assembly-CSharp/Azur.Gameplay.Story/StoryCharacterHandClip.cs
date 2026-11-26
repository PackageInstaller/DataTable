using System;
using Lens.Gameplay.Story;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Azur.Gameplay.Story;

[Serializable]
public class StoryCharacterHandClip : PlayableAsset, ITimelineClipAsset, IStoryEditorClip
{
	public StoryCharacterHandAsset config = new StoryCharacterHandAsset();

	public ClipCaps clipCaps => ClipCaps.Looping | ClipCaps.Extrapolation | ClipCaps.ClipIn | ClipCaps.Blending;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<StoryCharacterHandAsset>.Create(graph, config);
	}

	public string GetClipType()
	{
		return "StoryCharacterHandClip";
	}
}
