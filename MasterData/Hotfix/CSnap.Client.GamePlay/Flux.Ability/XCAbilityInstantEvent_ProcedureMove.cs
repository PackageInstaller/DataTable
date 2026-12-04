using System;
using CustomGamePlay;
using UnityEngine;

namespace Flux.Ability;

[Serializable]
[XCAbilityEventBindLogicTimelineEvent(typeof(TimelineProcedureMoveEvent))]
public class XCAbilityInstantEvent_ProcedureMove : XCAbilityInstantEvent
{
	[Header("移动配置ID")]
	public int MovementConfigID;

	public override void InitializeFrom(FAbilityEvent fae)
	{
		FAbilityProcedureMoveEvent fAbilityProcedureMoveEvent = fae as FAbilityProcedureMoveEvent;
		MovementConfigID = fAbilityProcedureMoveEvent.MovementConfig;
	}

	public override LogicTimelineEventBase GetLogicTimelineEvent()
	{
		return new TimelineProcedureMoveEvent
		{
			ExecuteFrame = Start,
			MovementConfig = MovementConfigID
		};
	}
}
