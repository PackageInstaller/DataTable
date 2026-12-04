using System;
using CSnap.Client;
using CustomGamePlay;

namespace Flux.Ability;

[Serializable]
[XCAbilityEventBindLogicTimelineEvent(typeof(TimelineAnimationEvent))]
public class XCAbilityInstantEvent_Animation : XCAbilityInstantEvent
{
	public string AnimationName;

	public ERoleAnimLayer RoleAnimLayer;

	public float PlayRate;

	public override void InitializeFrom(FAbilityEvent fae)
	{
		FAbilityAnimationEvent fAbilityAnimationEvent = fae as FAbilityAnimationEvent;
		AnimationName = fAbilityAnimationEvent.AnimationName;
		RoleAnimLayer = (ERoleAnimLayer)fAbilityAnimationEvent.RoleAnimLayer;
		PlayRate = fAbilityAnimationEvent.PlayRate;
	}

	public override LogicTimelineEventBase GetLogicTimelineEvent()
	{
		return new TimelineAnimationEvent
		{
			ExecuteFrame = Start,
			AnimationName = AnimationName,
			PlayRate = PlayRate,
			RoleAnimLayer = (byte)RoleAnimLayer
		};
	}
}
