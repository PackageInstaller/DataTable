using CustomGamePlay;
using Flux.AbilityTrack;

namespace Flux.Ability;

[FEvent("Ability/空白轨, 定义技能长度", typeof(FAbilityEffectTrack))]
public class FAbilityEmptyEvent : FAbilityDurationEvent
{
	public override LogicTimelineDurationEventBase GetLogicTimelineEvent()
	{
		return new TimelineEmptyEvent
		{
			StartFrame = Start,
			EndFrame = End
		};
	}
}
