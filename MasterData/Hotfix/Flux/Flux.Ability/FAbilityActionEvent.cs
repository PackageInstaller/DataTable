using CustomGamePlay;
using Flux.AbilityTrack;
using FluxEnum;

namespace Flux.Ability;

[FEvent("Ability/Action Event", typeof(FSkillActionTrack))]
public class FAbilityActionEvent : FAbilityInstantEvent
{
	public EActionType ActionType;

	public override string Text => ActionType.ToString();

	public override LogicTimelineInstantEventBase GetLogicTimelineEvent()
	{
		return new TimelineActionEvent
		{
			ExecuteFrame = Start,
			ActionType = ActionType
		};
	}
}
