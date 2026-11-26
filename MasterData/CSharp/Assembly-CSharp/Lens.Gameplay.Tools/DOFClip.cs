using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[Serializable]
public class DOFClip : PlayableAsset, ITimelineClipAsset
{
	[SerializeField]
	public DOFAsset config = new DOFAsset();

	public ClipCaps clipCaps => ClipCaps.Blending;

	public virtual DOFAsset GetConfig()
	{
		return config;
	}

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<DOFAsset>.Create(graph, GetConfig());
	}
}
