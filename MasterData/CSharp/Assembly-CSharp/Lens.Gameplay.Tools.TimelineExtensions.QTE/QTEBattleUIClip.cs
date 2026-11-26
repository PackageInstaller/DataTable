using System;
using Lens.Gameplay.Story;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools.TimelineExtensions.QTE;

[Serializable]
public class QTEBattleUIClip : BaseClip, ITimelineClipAsset, IStoryEditorClip
{
	private double _trackEndTime;

	public QTEBattleUIConfig config = new QTEBattleUIConfig();

	public ClipCaps clipCaps => ClipCaps.None;

	public string GetClipType()
	{
		return "QTEBattleUI";
	}

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<QTEBattleUIClipBehaviour> scriptPlayable = ScriptPlayable<QTEBattleUIClipBehaviour>.Create(graph);
		scriptPlayable.GetBehaviour().config = config;
		return scriptPlayable;
	}

	public void UpdateTrackEndTime(double endTime)
	{
		_trackEndTime = endTime;
		config.hideWhenClipEnd = timelineClip.end < _trackEndTime;
	}

	public void OnValidate()
	{
		config.hideWhenClipEnd = timelineClip.end < _trackEndTime;
	}
}
