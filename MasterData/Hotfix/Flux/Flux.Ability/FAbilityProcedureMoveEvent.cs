using CustomGamePlay;
using Flux.AbilityTrack;
using UnityEngine;

namespace Flux.Ability;

[FEvent("Ability/(角色)ProcedureMove", typeof(FAbilityProcedureMoveTrack))]
public class FAbilityProcedureMoveEvent : FAbilityInstantEvent
{
	[Header("位移数据资产配置ID")]
	public int MovementConfig;

	public override string Text => MovementConfig.ToString();

	public override LogicTimelineInstantEventBase GetLogicTimelineEvent()
	{
		return new TimelineProcedureMoveEvent
		{
			ExecuteFrame = Start,
			MovementConfig = MovementConfig
		};
	}
}
