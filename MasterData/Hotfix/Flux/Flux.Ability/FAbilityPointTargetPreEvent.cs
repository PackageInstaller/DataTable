using CustomGamePlay;
using Flux.AbilityTrack;
using UnityEngine;

namespace Flux.Ability;

[FEvent("Ability/(角色)选点预览", typeof(FAbilityPointTargetPreTrack))]
public class FAbilityPointTargetPreEvent : FAbilityDurationEvent
{
	[SerializeField]
	public AbilityPointTargetPreEventParam Param;

	public override string Text => "选点特效 " + Param.PreVfxId;

	public override LogicTimelineDurationEventBase GetLogicTimelineEvent()
	{
		return new TimelinePointTargetPreEvent
		{
			StartFrame = Start,
			EndFrame = End,
			Param = Param
		};
	}
}
