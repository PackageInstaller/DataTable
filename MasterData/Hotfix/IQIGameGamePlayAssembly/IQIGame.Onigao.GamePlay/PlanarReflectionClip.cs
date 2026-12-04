using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace IQIGame.Onigao.GamePlay;

[Serializable]
public class PlanarReflectionClip : PlayableAsset, ITimelineClipAsset
{
	public override double duration => 1.0;

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<PlanarReflectionBehaviour>.Create(graph);
	}
}
