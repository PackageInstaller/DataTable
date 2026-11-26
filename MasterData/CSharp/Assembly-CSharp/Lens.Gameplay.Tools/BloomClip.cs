using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[Serializable]
public class BloomClip : PlayableAsset, ITimelineClipAsset
{
	[SerializeField]
	public BloomBehaviour config = new BloomBehaviour();

	public ClipCaps clipCaps => ClipCaps.Blending;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<BloomBehaviour>.Create(graph, config);
	}
}
