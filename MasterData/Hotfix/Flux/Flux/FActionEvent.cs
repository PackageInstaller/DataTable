using FluxEnum;

namespace Flux;

[FEvent("Action/FActionEvent", typeof(FTrack))]
public class FActionEvent : FEvent
{
	public EActionType ActionType;
}
