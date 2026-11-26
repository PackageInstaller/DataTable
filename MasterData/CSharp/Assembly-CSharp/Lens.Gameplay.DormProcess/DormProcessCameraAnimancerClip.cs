using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

[Serializable]
public class DormProcessCameraAnimancerClip : PlayableAsset, ITimelineClipAsset, IDormProcessClip
{
	public DormProcessCameraAnimancerAsset config = new DormProcessCameraAnimancerAsset();

	public ClipCaps clipCaps => ClipCaps.Looping | ClipCaps.Extrapolation | ClipCaps.ClipIn | ClipCaps.SpeedMultiplier | ClipCaps.Blending;

	public override double duration => config.Duration;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<DormProcessCameraAnimancerAsset>.Create(graph, config);
	}

	public string GetClipType()
	{
		return "DormProcessDormCameraAnimancerClip";
	}
}
