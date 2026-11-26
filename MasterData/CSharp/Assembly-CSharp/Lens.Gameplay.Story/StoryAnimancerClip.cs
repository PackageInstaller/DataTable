using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryAnimancerClip : PlayableAsset, ITimelineClipAsset, IStoryEditorClip
{
	public StoryAnimancerAsset config = new StoryAnimancerAsset();

	public ClipCaps clipCaps => ClipCaps.Looping | ClipCaps.Extrapolation | ClipCaps.ClipIn | ClipCaps.SpeedMultiplier | ClipCaps.Blending;

	public override double duration => config.Duration;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<StoryAnimancerAsset>.Create(graph, config);
	}

	public string GetClipType()
	{
		return "Animancer";
	}
}
