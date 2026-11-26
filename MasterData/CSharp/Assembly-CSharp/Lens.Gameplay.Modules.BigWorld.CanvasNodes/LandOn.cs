using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Name("跟随者着陆", 0)]
[Category("Entity/LSA/Follow")]
public class LandOn : ActionTask
{
	protected override void OnExecute()
	{
		AliveEntity aliveEntity = entity.GetEntity<AliveEntity>();
		FsmGlobalData globalData = aliveEntity.state.globalData;
		if (aliveEntity.data.aiProperty.LandType == CheckEntityIsChangeMoveType.MoveTypeTransition.AirToGround)
		{
			aliveEntity.state.SetInteger(globalData.LandOnType, 1);
			aliveEntity.state.SetTrigger(globalData.LandOn);
			aliveEntity.state.SetBool(globalData.CanGround, v: true);
		}
		else if (aliveEntity.data.aiProperty.LandType == CheckEntityIsChangeMoveType.MoveTypeTransition.AirToWater)
		{
			aliveEntity.state.SetInteger(globalData.LandOnType, 3);
			aliveEntity.state.SetTrigger(globalData.LandOn);
			aliveEntity.state.SetBool(globalData.CanWaterSurface, v: true);
		}
	}

	protected override void OnUpdate()
	{
		AliveEntity aliveEntity = entity.GetEntity<AliveEntity>();
		if (aliveEntity.data.controlProperty.currentMoveType != ControlProperty.EMoveType.Air)
		{
			if (aliveEntity.data.aiProperty.LandPos != Vector3.zero)
			{
				aliveEntity.data.aiProperty.LandPos = Vector3.zero;
			}
			aliveEntity.data.aiProperty.LandType = CheckEntityIsChangeMoveType.MoveTypeTransition.None;
			EndAction(success: true);
		}
	}
}
