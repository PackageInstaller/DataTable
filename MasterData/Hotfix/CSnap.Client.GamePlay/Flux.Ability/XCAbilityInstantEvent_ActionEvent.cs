using CustomGamePlay;
using FluxEnum;

namespace Flux.Ability;

[XCAbilityEventBindLogicTimelineEvent(typeof(TimelineActionEvent))]
public class XCAbilityInstantEvent_ActionEvent : XCAbilityInstantEvent
{
	public EActionType ActionType;

	public override void InitializeFrom(FAbilityEvent fae)
	{
		FAbilityActionEvent fAbilityActionEvent = fae as FAbilityActionEvent;
		ActionType = fAbilityActionEvent.ActionType;
	}

	public override LogicTimelineEventBase GetLogicTimelineEvent()
	{
		return new TimelineActionEvent
		{
			ExecuteFrame = Start,
			ActionType = ActionType
		};
	}
}
