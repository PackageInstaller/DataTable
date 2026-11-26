using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryCharacterEyeLookAtClip : PlayableAsset, ITimelineClipAsset, IStoryEditorClip
{
	public StoryCharacterEyeLookAtAsset config = new StoryCharacterEyeLookAtAsset();

	public ClipCaps clipCaps => ClipCaps.Looping | ClipCaps.Extrapolation | ClipCaps.ClipIn;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<StoryCharacterEyeLookAtAsset>.Create(graph, config);
	}

	public string GetClipType()
	{
		return "StoryCharacterEyeLookAtClip";
	}
}
