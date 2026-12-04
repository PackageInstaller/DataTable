using CustomGamePlay;

namespace Flux;

public abstract class FAbilityDurationEvent : FAbilityEvent
{
	public sealed override LogicTimelineEventBase GetLogicTimelineEventBase()
	{
		return GetLogicTimelineEvent();
	}

	public abstract LogicTimelineDurationEventBase GetLogicTimelineEvent();
}
