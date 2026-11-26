using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

[Serializable]
public class DormProcessCharacterMouthShapeClip : PlayableAsset, ITimelineClipAsset, IDormProcessClip
{
	public DormProcessCharacterMouthShapeAsset config = new DormProcessCharacterMouthShapeAsset();

	public ClipCaps clipCaps => ClipCaps.Looping | ClipCaps.Extrapolation | ClipCaps.ClipIn | ClipCaps.Blending;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<DormProcessCharacterMouthShapeAsset>.Create(graph, config);
	}

	public string GetClipType()
	{
		return "DormProcessCharacterMouthShapeClip";
	}
}
