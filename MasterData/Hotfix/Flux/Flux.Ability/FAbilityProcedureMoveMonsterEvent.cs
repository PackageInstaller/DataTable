using CustomGamePlay;
using Flux.AbilityTrack;
using UnityEngine;

namespace Flux.Ability;

[FEvent("Ability/(怪物)ProcedureMove", typeof(FAbilityProcedureMoveMonsterTrack))]
public class FAbilityProcedureMoveMonsterEvent : FAbilityDurationEvent
{
	[Header("位移数据资产配置ID")]
	public int MovementConfig;

	public override string Text => MovementConfig.ToString();

	public override LogicTimelineDurationEventBase GetLogicTimelineEvent()
	{
		return new TimelineProcedureMoveMonsterEvent
		{
			StartFrame = Start,
			EndFrame = End,
			MovementConfig = MovementConfig
		};
	}
}
