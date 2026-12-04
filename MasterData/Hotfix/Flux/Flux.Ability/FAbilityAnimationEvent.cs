using CustomGamePlay;
using Flux.AbilityTrack;
using UnityEngine;

namespace Flux.Ability;

[FEvent("Ability/(角色)动画瞬间型", typeof(FAbilityAnimationTrack))]
public class FAbilityAnimationEvent : FAbilityInstantEvent
{
	[Header("动画名称")]
	public string AnimationName = "";

	[Header("播放层级")]
	public ERoleAnimLayerFlux RoleAnimLayer;

	[Header("播放速度")]
	public float PlayRate;

	public override string Text => AnimationName;

	public override LogicTimelineInstantEventBase GetLogicTimelineEvent()
	{
		return new TimelineAnimationEvent
		{
			ExecuteFrame = Start,
			AnimationName = AnimationName,
			PlayRate = PlayRate,
			RoleAnimLayer = (byte)RoleAnimLayer
		};
	}
}
