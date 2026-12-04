using CustomGamePlay;
using Flux.AbilityTrack;
using UnityEngine;

namespace Flux.Ability;

[FEvent("Ability/(角色)ProcedureMove持续型", typeof(FAbilityProcedureMoveDurationTrack))]
public class FAbilityProcedureMoveDurationEvent : FAbilityDurationEvent
{
	[Header("位移数据资产配置ID")]
	public int MovementConfig;

	public override string Text => MovementConfig.ToString();

	public override LogicTimelineDurationEventBase GetLogicTimelineEvent()
	{
		return new TimelineProcedureMoveDurationEvent
		{
			StartFrame = Start,
			EndFrame = End,
			MovementConfig = MovementConfig
		};
	}
}
