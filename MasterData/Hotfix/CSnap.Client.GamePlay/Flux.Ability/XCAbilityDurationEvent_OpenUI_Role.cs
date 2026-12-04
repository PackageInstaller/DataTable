using System;
using CustomGamePlay;

namespace Flux.Ability;

[Serializable]
[XCAbilityEventBindLogicTimelineEvent(typeof(TimelineOpenUIEvent_Role))]
public class XCAbilityDurationEvent_OpenUI_Role : XCAbilityDurationEvent
{
	public string ScreenId;

	public override void InitializeFrom(FAbilityEvent fae)
	{
		FAbilityOpenUIEvent_Role fAbilityOpenUIEvent_Role = fae as FAbilityOpenUIEvent_Role;
		ScreenId = fAbilityOpenUIEvent_Role.ScreenId;
	}

	public override LogicTimelineEventBase GetLogicTimelineEvent()
	{
		return new TimelineOpenUIEvent_Role
		{
			StartFrame = Start,
			EndFrame = End,
			ScreenId = ScreenId
		};
	}
}
