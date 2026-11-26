using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryCharacterAnimationClip : PlayableAsset, ITimelineClipAsset, IStoryEditorClip
{
	public StoryCharacterExpressionClip relationExpressionClipHead;

	public StoryCharacterExpressionClip relationExpressionClipFace;

	public StoryCharacterAnimationAsset config = new StoryCharacterAnimationAsset();

	public ClipCaps clipCaps => ClipCaps.Looping | ClipCaps.Extrapolation | ClipCaps.ClipIn | ClipCaps.SpeedMultiplier | ClipCaps.Blending;

	public override double duration => config.MaxDuration;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<StoryCharacterAnimationAsset>.Create(graph, config);
	}

	public string GetClipType()
	{
		return "StoryCharacterAnimationClip";
	}
}
