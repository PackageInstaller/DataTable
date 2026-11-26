using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[Serializable]
public class CharacterOutlineLightClip : PlayableAsset, ITimelineClipAsset
{
	[SerializeField]
	public CharacterOutlineLightAsset Asset = new CharacterOutlineLightAsset();

	public ClipCaps clipCaps => ClipCaps.Blending;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<CharacterOutlineLightAsset>.Create(graph, Asset);
	}
}
