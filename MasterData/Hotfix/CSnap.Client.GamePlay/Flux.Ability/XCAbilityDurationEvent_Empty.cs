using System;
using CustomGamePlay;

namespace Flux.Ability;

[Serializable]
[XCAbilityEventBindLogicTimelineEvent(typeof(TimelineEmptyEvent))]
public class XCAbilityDurationEvent_Empty : XCAbilityDurationEvent
{
	public override void InitializeFrom(FAbilityEvent fae)
	{
	}

	public override LogicTimelineEventBase GetLogicTimelineEvent()
	{
		return new TimelineEmptyEvent
		{
			StartFrame = Start,
			EndFrame = End
		};
	}
}
