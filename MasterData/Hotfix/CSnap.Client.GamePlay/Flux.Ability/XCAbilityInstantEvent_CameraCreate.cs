using System;
using CustomGamePlay;

namespace Flux.Ability;

[Serializable]
[XCAbilityEventBindLogicTimelineEvent(typeof(TimelineCameraCreateEvent))]
public class XCAbilityInstantEvent_CameraCreate : XCAbilityInstantEvent
{
	public CameraSpawnParam Param;

	public override void InitializeFrom(FAbilityEvent fae)
	{
		FAbilityCameraCreateEvent fAbilityCameraCreateEvent = fae as FAbilityCameraCreateEvent;
		Param = fAbilityCameraCreateEvent.Param;
	}

	public override LogicTimelineEventBase GetLogicTimelineEvent()
	{
		return new TimelineCameraCreateEvent
		{
			StartFrame = Start,
			EndFrame = End,
			SpawnParam = Param
		};
	}
}
