using System;
using CustomGamePlay;

namespace Flux.Ability;

[Serializable]
[XCAbilityEventBindLogicTimelineEvent(typeof(TimelineShaderEffectDurationEvent))]
public class XCAbilityDurationEvent_ShaderEffect : XCAbilityDurationEvent
{
	public TimelineShaderEffectDurationEventParam Param;

	public override void InitializeFrom(FAbilityEvent fae)
	{
		FAbilityShaderEffectDurationEvent fAbilityShaderEffectDurationEvent = fae as FAbilityShaderEffectDurationEvent;
		Param = fAbilityShaderEffectDurationEvent.Param;
	}

	public override LogicTimelineEventBase GetLogicTimelineEvent()
	{
		return new TimelineShaderEffectDurationEvent
		{
			StartFrame = Start,
			EndFrame = End,
			Param = Param
		};
	}
}
