using System;
using System.Collections.Generic;
using CustomGamePlay;

namespace Flux.Ability;

[Serializable]
[XCAbilityEventBindLogicTimelineEvent(typeof(TimelineSkillActionEvent))]
public class XCAbilityInstantEvent_SkillAction : XCAbilityInstantEvent
{
	public List<int> SkillActionList;

	public override void InitializeFrom(FAbilityEvent fae)
	{
		FAbilitySkillActionEvent fAbilitySkillActionEvent = fae as FAbilitySkillActionEvent;
		SkillActionList = new List<int>(fAbilitySkillActionEvent.skillActionList);
	}

	public override LogicTimelineEventBase GetLogicTimelineEvent()
	{
		return new TimelineSkillActionEvent
		{
			ExecuteFrame = range.Start,
			BindingActionIDList = new List<int>(SkillActionList)
		};
	}
}
