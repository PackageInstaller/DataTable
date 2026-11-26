using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

[Serializable]
public class DormProcessCharacterExpressionClip : PlayableAsset, ITimelineClipAsset, IDormProcessClip
{
	public DormProcessCharacterExpressionAsset config = new DormProcessCharacterExpressionAsset();

	public ClipCaps clipCaps => ClipCaps.Looping | ClipCaps.Extrapolation | ClipCaps.ClipIn | ClipCaps.Blending;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<DormProcessCharacterExpressionAsset>.Create(graph, config);
	}

	public string GetClipType()
	{
		return "DormProcessCharacterExpressionClip";
	}
}
