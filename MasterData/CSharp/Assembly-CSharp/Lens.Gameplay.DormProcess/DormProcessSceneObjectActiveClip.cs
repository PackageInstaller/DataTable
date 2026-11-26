using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

[Serializable]
public class DormProcessSceneObjectActiveClip : PlayableAsset, ITimelineClipAsset, IDormProcessClip
{
	public DormProcessSceneObjectActiveAsset config = new DormProcessSceneObjectActiveAsset();

	public ClipCaps clipCaps => ClipCaps.None;

	public string GetClipType()
	{
		return "DormProcessSceneObjectActiveClip";
	}

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<DormProcessSceneObjectActiveAsset>.Create(graph, config);
	}
}
