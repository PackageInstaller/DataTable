using System;
using CustomGamePlay;

namespace Flux.Ability;

[Serializable]
[XCAbilityEventBindLogicTimelineEvent(typeof(TimelineAnimationDurationEvent))]
public class XCAbilityDurationEvent_Animation : XCAbilityDurationEvent
{
	public string AnimationName = "";

	public ERoleAnimLayerFlux RoleAnimLayer;

	public float PlayRate;

	public override void InitializeFrom(FAbilityEvent fae)
	{
		FAbilityAnimationDurationEvent fAbilityAnimationDurationEvent = fae as FAbilityAnimationDurationEvent;
		AnimationName = fAbilityAnimationDurationEvent.AnimationName;
		RoleAnimLayer = fAbilityAnimationDurationEvent.RoleAnimLayer;
		PlayRate = fAbilityAnimationDurationEvent.PlayRate;
	}

	public override LogicTimelineEventBase GetLogicTimelineEvent()
	{
		return new TimelineAnimationDurationEvent
		{
			StartFrame = Start,
			EndFrame = End,
			AnimationName = AnimationName,
			RoleAnimLayer = (byte)RoleAnimLayer,
			PlayRate = PlayRate
		};
	}
}
