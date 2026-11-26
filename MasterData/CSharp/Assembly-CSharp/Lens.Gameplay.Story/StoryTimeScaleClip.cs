using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryTimeScaleClip : BaseClip, ITimelineClipAsset, IStoryEditorClip
{
	[Tooltip("轨道ID，用于QTE成功/失败逻辑无效化时匹配")]
	public int trackId;

	[Tooltip("变速曲线，X为0~1归一化时间，Y为倍率")]
	public AnimationCurve timeScaleCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	public ClipCaps clipCaps => ClipCaps.None;

	public string GetClipType()
	{
		return "StoryTimeScale";
	}

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<StoryTimeScaleBehaviour> scriptPlayable = ScriptPlayable<StoryTimeScaleBehaviour>.Create(graph);
		StoryTimeScaleBehaviour behaviour = scriptPlayable.GetBehaviour();
		behaviour.SetClip(this);
		behaviour.SyncConfigFromClip();
		return scriptPlayable;
	}
}
