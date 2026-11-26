using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[Serializable]
public class CharacterTimelineEffectClip : PlayableAsset, ITimelineClipAsset
{
	[SerializeField]
	public CharacterTimelineEffectAsset Asset = new CharacterTimelineEffectAsset();

	public ClipCaps clipCaps => ClipCaps.Blending;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<CharacterTimelineEffectAsset>.Create(graph, Asset);
	}
}
