using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[Serializable]
public class DepthRimClip : PlayableAsset, ITimelineClipAsset
{
	[SerializeField]
	public DepthRimAsset config = new DepthRimAsset();

	public ClipCaps clipCaps => ClipCaps.Blending;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<DepthRimAsset>.Create(graph, config);
	}
}
