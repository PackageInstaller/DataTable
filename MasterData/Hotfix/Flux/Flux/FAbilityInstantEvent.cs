using CustomGamePlay;

namespace Flux;

public abstract class FAbilityInstantEvent : FAbilityEvent
{
	public sealed override LogicTimelineEventBase GetLogicTimelineEventBase()
	{
		return GetLogicTimelineEvent();
	}

	public abstract LogicTimelineInstantEventBase GetLogicTimelineEvent();
}
