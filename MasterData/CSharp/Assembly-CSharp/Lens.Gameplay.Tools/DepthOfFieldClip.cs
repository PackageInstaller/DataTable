using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[Serializable]
public class DepthOfFieldClip : PlayableAsset, ITimelineClipAsset
{
	[SerializeField]
	public DepthOfFieldAsset Asset = new DepthOfFieldAsset();

	public ClipCaps clipCaps => ClipCaps.Blending;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<DepthOfFieldAsset>.Create(graph, Asset);
	}
}
