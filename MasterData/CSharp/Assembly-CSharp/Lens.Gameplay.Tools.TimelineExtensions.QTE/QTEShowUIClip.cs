using System;
using Lens.Gameplay.Story;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools.TimelineExtensions.QTE;

[Serializable]
public class QTEShowUIClip : BaseClip, ITimelineClipAsset, IStoryEditorClip
{
	public ClipCaps clipCaps => ClipCaps.None;

	public string GetClipType()
	{
		return "QTEShowUI";
	}

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<QTEShowUIClipBehaviour> scriptPlayable = ScriptPlayable<QTEShowUIClipBehaviour>.Create(graph);
		scriptPlayable.GetBehaviour();
		return scriptPlayable;
	}
}
