using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[Serializable]
public class DepthRimClipV2 : PlayableAsset, ITimelineClipAsset
{
	public DepthRimBehaviourV2 Asset = new DepthRimBehaviourV2();

	public ClipCaps clipCaps => ClipCaps.Blending;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<DepthRimBehaviourV2>.Create(graph, Asset);
	}
}
