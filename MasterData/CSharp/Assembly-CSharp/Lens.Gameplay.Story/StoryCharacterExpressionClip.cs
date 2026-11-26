using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryCharacterExpressionClip : PlayableAsset, ITimelineClipAsset, IStoryEditorClip
{
	public StoryCharacterExpressionAsset config = new StoryCharacterExpressionAsset();

	public ClipCaps clipCaps => ClipCaps.Looping | ClipCaps.Extrapolation | ClipCaps.ClipIn | ClipCaps.Blending;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<StoryCharacterExpressionAsset>.Create(graph, config);
	}

	public string GetClipType()
	{
		return "StoryCharacterExpressionClip";
	}
}
