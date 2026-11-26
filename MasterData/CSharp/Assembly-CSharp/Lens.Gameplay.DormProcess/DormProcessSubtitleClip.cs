using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

[Serializable]
public class DormProcessSubtitleClip : PlayableAsset, ITimelineClipAsset, IDormProcessClip
{
	public DormProcessSubtitleAsset config = new DormProcessSubtitleAsset();

	public ClipCaps clipCaps => ClipCaps.Looping | ClipCaps.ClipIn | ClipCaps.SpeedMultiplier;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<DormProcessSubtitleAsset>.Create(graph, config);
	}

	public string GetClipType()
	{
		return "CommonSubtitleClip";
	}
}
