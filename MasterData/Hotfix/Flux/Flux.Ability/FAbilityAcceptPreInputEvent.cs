using CustomGamePlay;
using Flux.AbilityTrack;

namespace Flux.Ability;

[FEvent("Ability/Accept PreInput Event", typeof(FSkillActionTrack))]
public class FAbilityAcceptPreInputEvent : FAbilityInstantEvent
{
	public bool Accept = true;

	public override LogicTimelineInstantEventBase GetLogicTimelineEvent()
	{
		return null;
	}
}
