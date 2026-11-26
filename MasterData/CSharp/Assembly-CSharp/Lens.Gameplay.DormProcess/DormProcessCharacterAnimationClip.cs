using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

[Serializable]
public class DormProcessCharacterAnimationClip : PlayableAsset, ITimelineClipAsset, IDormProcessClip
{
	public DormProcessCharacterAnimationAsset config = new DormProcessCharacterAnimationAsset();

	public ClipCaps clipCaps => ClipCaps.Looping | ClipCaps.Extrapolation | ClipCaps.ClipIn | ClipCaps.SpeedMultiplier | ClipCaps.Blending;

	public override double duration => config.MaxDuration;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<DormProcessCharacterAnimationAsset>.Create(graph, config);
	}

	public string GetClipType()
	{
		return "CommomStoryCharacterAnimationClip";
	}
}
