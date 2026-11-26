using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[Serializable]
public class OverlapClip : PlayableAsset, ITimelineClipAsset
{
	public OverlapBehaviour behaviour = new OverlapBehaviour();

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<OverlapBehaviour>.Create(graph, behaviour);
	}
}
