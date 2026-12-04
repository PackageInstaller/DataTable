using System;
using CustomGamePlay;

namespace Flux.Ability;

[Serializable]
[XCAbilityEventBindLogicTimelineEvent(typeof(TimelineOpenUIEvent))]
public class XCAbilityDurationEvent_OpenUI : XCAbilityDurationEvent
{
	public string ScreenId;

	public bool IsOnlyTarget;

	public override void InitializeFrom(FAbilityEvent fae)
	{
		FAbilityOpenUIEvent fAbilityOpenUIEvent = fae as FAbilityOpenUIEvent;
		ScreenId = fAbilityOpenUIEvent.ScreenId;
		IsOnlyTarget = fAbilityOpenUIEvent.IsOnlyTarget;
	}

	public override LogicTimelineEventBase GetLogicTimelineEvent()
	{
		return new TimelineOpenUIEvent
		{
			StartFrame = Start,
			EndFrame = End,
			ScreenId = ScreenId,
			IsOnlyTarget = IsOnlyTarget
		};
	}
}
