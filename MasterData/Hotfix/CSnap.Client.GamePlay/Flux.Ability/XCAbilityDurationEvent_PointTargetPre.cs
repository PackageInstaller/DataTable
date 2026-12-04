using System;
using CustomGamePlay;

namespace Flux.Ability;

[Serializable]
[XCAbilityEventBindLogicTimelineEvent(typeof(TimelinePointTargetPreEvent))]
public class XCAbilityDurationEvent_PointTargetPre : XCAbilityDurationEvent
{
	public int PreVfxId;

	public float PreVfxYOffset;

	public float maxDistance;

	public float minDistance;

	public override void InitializeFrom(FAbilityEvent fae)
	{
	}

	public override LogicTimelineEventBase GetLogicTimelineEvent()
	{
		return new TimelinePointTargetPreEvent
		{
			StartFrame = Start,
			EndFrame = End
		};
	}
}
