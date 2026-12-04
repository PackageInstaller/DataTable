using CustomGamePlay;

namespace Flux.Ability;

public abstract class XCAbilityEvent : XCEvent
{
	public abstract void InitializeFrom(FAbilityEvent fae);

	public abstract LogicTimelineEventBase GetLogicTimelineEvent();
}
