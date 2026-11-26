using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

[Serializable]
public class DormProcessDynaPropClip : PlayableAsset, ITimelineClipAsset, IDormProcessClip
{
	public DormProcessDynaPropAsset config = new DormProcessDynaPropAsset();

	public ClipCaps clipCaps => ClipCaps.Looping | ClipCaps.Extrapolation | ClipCaps.ClipIn | ClipCaps.SpeedMultiplier | ClipCaps.Blending;

	public override double duration => config.Duration;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<DormProcessDynaPropAsset>.Create(graph, config);
	}

	public string GetClipType()
	{
		return "DormProcessDynaPropClip";
	}
}
