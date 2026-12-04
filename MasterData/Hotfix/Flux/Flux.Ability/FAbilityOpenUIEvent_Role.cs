using CustomGamePlay;
using Flux.AbilityTrack;

namespace Flux.Ability;

[FEvent("Ability/(角色)打开UI", typeof(FAbilityOpenUITrack_Role))]
public class FAbilityOpenUIEvent_Role : FAbilityDurationEvent
{
	public string ScreenId;

	public override string Text => ScreenId;

	public override LogicTimelineDurationEventBase GetLogicTimelineEvent()
	{
		return new TimelineOpenUIEvent_Role
		{
			StartFrame = Start,
			EndFrame = End,
			ScreenId = ScreenId
		};
	}
}
