using CustomGamePlay;
using Flux.AbilityTrack;
using UnityEngine;

namespace Flux.Ability;

[FEvent("Ability/(角色)动画持续型", typeof(FAbilityAnimationDurationTrack))]
public class FAbilityAnimationDurationEvent : FAbilityDurationEvent
{
	[Header("动画名称")]
	public string AnimationName = "";

	[Header("播放层级")]
	public ERoleAnimLayerFlux RoleAnimLayer;

	[Header("播放速度")]
	public float PlayRate = 1f;

	[Header("是否循环")]
	public bool IsLoop;

	public override string Text => AnimationName;

	public override LogicTimelineDurationEventBase GetLogicTimelineEvent()
	{
		return new TimelineAnimationDurationEvent
		{
			StartFrame = Start,
			EndFrame = End,
			AnimationName = AnimationName,
			RoleAnimLayer = (byte)RoleAnimLayer,
			PlayRate = PlayRate
		};
	}
}
