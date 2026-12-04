using CustomGamePlay;
using UnityEngine;

namespace Flux.Ability;

[XCAbilityEventBindLogicTimelineEvent(typeof(TimelineProcedureMoveMonsterEvent))]
public class XCAbilityDurationEvent_ProcedureMoveMonster : XCAbilityDurationEvent
{
	[Header("移动配置ID")]
	public int MovementConfigID;

	public string MovementConfigFilename;

	public override void InitializeFrom(FAbilityEvent fae)
	{
		FAbilityProcedureMoveMonsterEvent fAbilityProcedureMoveMonsterEvent = fae as FAbilityProcedureMoveMonsterEvent;
		MovementConfigID = fAbilityProcedureMoveMonsterEvent.MovementConfig;
	}

	public override LogicTimelineEventBase GetLogicTimelineEvent()
	{
		return new TimelineProcedureMoveMonsterEvent
		{
			StartFrame = Start,
			EndFrame = End,
			MovementConfig = MovementConfigID,
			MovementConfigFilename = MovementConfigFilename
		};
	}
}
