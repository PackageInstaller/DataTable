using CustomGamePlay;
using Flux.AbilityTrack;

namespace Flux.Ability;

[FEvent("Ability/(怪物)AnimationClip Monster", typeof(FAbilityAnimationClipMonsterTrack))]
public class FAbilityAnimationClipMonsterEvent : FAbilityDurationEvent
{
	public TimelineAnimationClipMonsterEventParam Param;

	public override string Text => Param.AnimationClipPath;

	public override LogicTimelineDurationEventBase GetLogicTimelineEvent()
	{
		TimelineAnimationClipMonsterEvent timelineAnimationClipMonsterEvent = new TimelineAnimationClipMonsterEvent
		{
			StartFrame = Start,
			EndFrame = End,
			Param = Param
		};
		if (!timelineAnimationClipMonsterEvent.Param.AnimationClipPath.StartsWith("Assets"))
		{
			timelineAnimationClipMonsterEvent.AssembledAnimationClipPath = "Assets/GameRes/GameResMobile/Battle/FluxSkill/Anim/" + timelineAnimationClipMonsterEvent.Param.AnimationClipPath + ".anim";
		}
		else
		{
			timelineAnimationClipMonsterEvent.AssembledAnimationClipPath = timelineAnimationClipMonsterEvent.Param.AnimationClipPath;
		}
		return timelineAnimationClipMonsterEvent;
	}
}
