using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

[Serializable]
public class DormProcessLookAtClip : PlayableAsset, ITimelineClipAsset, IDormProcessClip
{
	[SerializeField]
	public DormProcessLookAtAsset config = new DormProcessLookAtAsset();

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<DormProcessLookAtAsset>.Create(graph, config);
	}

	public string GetClipType()
	{
		return "DormProcessLookAtClip";
	}
}
