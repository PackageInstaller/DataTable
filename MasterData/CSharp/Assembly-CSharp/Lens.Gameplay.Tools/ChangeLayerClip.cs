using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[Serializable]
public class ChangeLayerClip : PlayableAsset, ITimelineClipAsset
{
	[SerializeField]
	public ChangeLayerAsset Asset = new ChangeLayerAsset();

	public ClipCaps clipCaps => ClipCaps.Blending;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<ChangeLayerAsset>.Create(graph, Asset);
	}
}
