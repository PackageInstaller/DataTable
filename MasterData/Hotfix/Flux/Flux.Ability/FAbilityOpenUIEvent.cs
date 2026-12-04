using CustomGamePlay;
using Flux.AbilityTrack;

namespace Flux.Ability;

[FEvent("Ability/(怪物)打开UI", typeof(FAbilityOpenUITrack))]
public class FAbilityOpenUIEvent : FAbilityDurationEvent
{
	public string ScreenId;

	public bool IsOnlyTarget;

	public override string Text => ScreenId;

	public override LogicTimelineDurationEventBase GetLogicTimelineEvent()
	{
		return new TimelineOpenUIEvent
		{
			StartFrame = Start,
			EndFrame = End,
			ScreenId = ScreenId,
			IsOnlyTarget = IsOnlyTarget
		};
	}
}
