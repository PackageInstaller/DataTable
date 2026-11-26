using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[Serializable]
public class QTEClip : BaseClip, ITimelineClipAsset, IStoryEditorClip
{
	public QTEClipConfig config = new QTEClipConfig();

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<QTEBehaviour> scriptPlayable = ScriptPlayable<QTEBehaviour>.Create(graph);
		scriptPlayable.GetBehaviour().config = config;
		return scriptPlayable;
	}

	public string GetClipType()
	{
		return "QTEClip";
	}
}
