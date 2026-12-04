using System;
using CustomGamePlay;

namespace Flux.Ability;

[Serializable]
[XCAbilityEventBindLogicTimelineEvent(typeof(TimelinePlayParticleEvent))]
public class XCAbilityInstantEvent_PlayParticle : XCAbilityDurationEvent
{
	public TimelinePlayParticleEventParam Param;

	public override void InitializeFrom(FAbilityEvent fae)
	{
		FAbilityPlayParticleEvent fAbilityPlayParticleEvent = fae as FAbilityPlayParticleEvent;
		Param.transformType = fAbilityPlayParticleEvent.transformType;
		Param.FirePointName = fAbilityPlayParticleEvent.FirePointName;
		Param.PointDistributionId = fAbilityPlayParticleEvent.PointDistributionId;
		Param.VFXId = fAbilityPlayParticleEvent.VFXId;
		Param.ManuallyRecycle = fAbilityPlayParticleEvent.ManuallyRecycle;
	}

	public override LogicTimelineEventBase GetLogicTimelineEvent()
	{
		return new TimelinePlayParticleEvent
		{
			StartFrame = Start,
			EndFrame = End,
			ParticleParam = Param
		};
	}
}
