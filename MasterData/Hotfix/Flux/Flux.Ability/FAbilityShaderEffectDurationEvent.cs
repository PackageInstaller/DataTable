using CustomGamePlay;
using UnityEngine;

namespace Flux.Ability;

[FEvent("Ability/ShaderEffect", typeof(FAbilityShaderEffectDurationTrack))]
public class FAbilityShaderEffectDurationEvent : FAbilityDurationEvent
{
	[SerializeField]
	public TimelineShaderEffectDurationEventParam Param;

	public override string Text => Param.EffectType.ToString();

	public override LogicTimelineDurationEventBase GetLogicTimelineEvent()
	{
		return new TimelineShaderEffectDurationEvent
		{
			StartFrame = Start,
			EndFrame = End,
			Param = Param
		};
	}
}
