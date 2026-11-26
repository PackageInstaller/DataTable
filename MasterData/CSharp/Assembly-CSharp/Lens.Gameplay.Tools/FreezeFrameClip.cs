using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[Serializable]
public class FreezeFrameClip : PlayableAsset, ITimelineClipAsset
{
	[SerializeField]
	public FreezeFrameAsset config = new FreezeFrameAsset();

	public ClipCaps clipCaps => ClipCaps.Blending;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<FreezeFrameAsset>.Create(graph, config);
	}
}
