using CustomGamePlay;

namespace Flux.Ability;

[XCAbilityEventBindLogicTimelineEvent(typeof(TimelineAcceptPreInputDurationEvent))]
public class XCAbilityDurationEvent_AcceptPreInputEvent : XCAbilityDurationEvent
{
	public bool Accept = true;

	public override void InitializeFrom(FAbilityEvent fae)
	{
		FAbilityAcceptPreInputEvent fAbilityAcceptPreInputEvent = fae as FAbilityAcceptPreInputEvent;
		Accept = fAbilityAcceptPreInputEvent.Accept;
	}

	public override LogicTimelineEventBase GetLogicTimelineEvent()
	{
		return new TimelineAcceptPreInputDurationEvent
		{
			StartFrame = Start,
			EndFrame = End
		};
	}
}
