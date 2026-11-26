using System;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

[Serializable]
[DisplayName("[Common]无用轨道片段")]
public class DormProcessNothingClip : PlayableAsset, ITimelineClipAsset
{
	public ClipCaps clipCaps => ClipCaps.None;

	public string GetClipType()
	{
		return "无用轨道 真的啥都不能干";
	}

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<DormProcessNothingBehaviour>.Create(graph);
	}
}
