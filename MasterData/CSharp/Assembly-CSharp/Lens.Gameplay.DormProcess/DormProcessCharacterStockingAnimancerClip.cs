using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

[Serializable]
public class DormProcessCharacterStockingAnimancerClip : PlayableAsset, ITimelineClipAsset, IDormProcessClip
{
	public DormProcessCharacterStockingAnimancerAsset config = new DormProcessCharacterStockingAnimancerAsset();

	public ClipCaps clipCaps => ClipCaps.Looping | ClipCaps.Extrapolation | ClipCaps.ClipIn | ClipCaps.SpeedMultiplier | ClipCaps.Blending;

	public override double duration => config.Duration;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<DormProcessCharacterStockingAnimancerAsset>.Create(graph, config);
	}

	public string GetClipType()
	{
		return "DormProcessCharacterStockingAnimancerClicp";
	}
}
