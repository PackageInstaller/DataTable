using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

public class BloomClipV2 : PlayableAsset, ITimelineClipAsset
{
	[SerializeField]
	public BloomBehaviourV2 config = new BloomBehaviourV2();

	public ClipCaps clipCaps => ClipCaps.Blending;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<BloomBehaviourV2>.Create(graph, config);
	}
}
