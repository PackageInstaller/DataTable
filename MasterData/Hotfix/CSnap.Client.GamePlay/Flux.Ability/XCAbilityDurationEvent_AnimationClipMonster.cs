using System;
using CustomGamePlay;

namespace Flux.Ability;

[Serializable]
[XCAbilityEventBindLogicTimelineEvent(typeof(TimelineAnimationClipMonsterEvent))]
public class XCAbilityDurationEvent_AnimationClipMonster : XCAbilityDurationEvent
{
	public TimelineAnimationClipMonsterEventParam Param;

	public override void InitializeFrom(FAbilityEvent fae)
	{
		FAbilityAnimationClipMonsterEvent fAbilityAnimationClipMonsterEvent = fae as FAbilityAnimationClipMonsterEvent;
		Param = fAbilityAnimationClipMonsterEvent.Param;
	}

	public override LogicTimelineEventBase GetLogicTimelineEvent()
	{
		return new TimelineAnimationClipMonsterEvent
		{
			StartFrame = Start,
			EndFrame = End,
			Param = Param
		};
	}
}
