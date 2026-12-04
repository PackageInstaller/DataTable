using CustomGamePlay;
using Flux.AbilityTrack;

namespace Flux.Ability;

[FEvent("Ability/(角色) 在选点召唤随从", typeof(FAbilityAudioDurationTrack))]
public class FAbilitySummonMinionEvent_Role : FAbilityDurationEvent
{
	public FCreateMinionParam Param;

	public override string Text => "召唤" + Param.MonsterInstanceId;

	public override LogicTimelineDurationEventBase GetLogicTimelineEvent()
	{
		return new TimelineSummonMinionEvent_Role
		{
			StartFrame = Start,
			EndFrame = End,
			Param = Param
		};
	}
}
