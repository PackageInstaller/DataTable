using System;
using CustomGamePlay;
using UnityEngine;

namespace Flux.Ability;

[Serializable]
[XCAbilityEventBindLogicTimelineEvent(typeof(TimelineProcedureMoveDurationEvent))]
public class XCAbilityDurationEvent_ProcedureMove : XCAbilityDurationEvent
{
	[Header("移动配置ID")]
	public int MovementConfigID;

	public override void InitializeFrom(FAbilityEvent fae)
	{
		FAbilityProcedureMoveDurationEvent fAbilityProcedureMoveDurationEvent = fae as FAbilityProcedureMoveDurationEvent;
		MovementConfigID = fAbilityProcedureMoveDurationEvent.MovementConfig;
	}

	public override LogicTimelineEventBase GetLogicTimelineEvent()
	{
		return new TimelineProcedureMoveDurationEvent
		{
			StartFrame = Start,
			EndFrame = End,
			MovementConfig = MovementConfigID
		};
	}
}
