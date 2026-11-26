using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

[Serializable]
public class DormProcessDynaItemClip : PlayableAsset, ITimelineClipAsset, IDormProcessClip
{
	public DormProcessDynaItemAsset config = new DormProcessDynaItemAsset();

	public ClipCaps clipCaps => ClipCaps.Looping | ClipCaps.Extrapolation | ClipCaps.ClipIn | ClipCaps.SpeedMultiplier | ClipCaps.Blending;

	public override double duration => config.Duration;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<DormProcessDynaItemAsset>.Create(graph, config);
	}

	public string GetClipType()
	{
		return "DormProcessDynaItemClip";
	}
}
