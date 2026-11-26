using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

public class VisiableLayerClip : PlayableAsset, ITimelineClipAsset
{
	[SerializeField]
	private VisiableLayerAsset LayerProperties = new VisiableLayerAsset();

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<VisiableLayerAsset>.Create(graph, LayerProperties);
	}
}
