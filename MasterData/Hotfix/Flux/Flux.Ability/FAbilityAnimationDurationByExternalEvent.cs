using CustomGamePlay;
using Flux.AbilityTrack;
using UnityEngine;

namespace Flux.Ability;

[FEvent("Ability/(角色)动画持续型(timeline外部提供动画型)", typeof(FAbilityAnimationDurationTrack))]
public class FAbilityAnimationDurationByExternalEvent : FAbilityDurationEvent
{
	[Header("外部来源类型")]
	public EExternalAnimInfo externalAnim;

	[Header("播放速度")]
	public float PlayRate = 1f;

	public override string Text => externalAnim.ToString();

	public override LogicTimelineDurationEventBase GetLogicTimelineEvent()
	{
		return new TimelineAnimationDurationByExternalEvent
		{
			StartFrame = Start,
			EndFrame = End,
			externalAnimInfo = externalAnim,
			PlayRate = PlayRate
		};
	}
}
