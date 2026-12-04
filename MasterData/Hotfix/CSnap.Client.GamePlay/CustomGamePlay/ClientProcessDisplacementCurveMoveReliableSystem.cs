using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class ClientProcessDisplacementCurveMoveReliableSystem : ClientProcessReliableMsgBaseSystem<ChangeDisplacementCurveMoveReliableMsg>
{
	protected override bool ProcessSingleReliableMsg(ChangeDisplacementCurveMoveReliableMsg notify)
	{
		World world = GetWorld();
		Entity entity = world.GetEntity(notify.MoveStateInfo.TargetEntityId);
		if (entity == null || !entity.IsAutonomousEntity(world))
		{
			return true;
		}
		MovementConfigBase moveConfigById = MoveUtil.GetMoveConfigById(world, (int)notify.MoveStateInfo.MoveConfigId);
		if (moveConfigById == null)
		{
			return true;
		}
		CustomMovementConfigData customMovementConfigData = MoveUtil.GetCustomMovementConfigData(world, entity, moveConfigById);
		if (moveConfigById.isAdditiveMove)
		{
			if (moveConfigById.eMoveState == 2 && customMovementConfigData is CustomDisplacementCurveConfig customDisplacementCurveConfig)
			{
				customDisplacementCurveConfig.config = notify.CustomConfig;
			}
		}
		else
		{
			EMoveState eMoveState = (EMoveState)moveConfigById.eMoveState;
			if ((eMoveState - 6 <= EMoveState.Walk || eMoveState == EMoveState.CommonProceduralMove) && customMovementConfigData is CustomDisplacementCurveConfig customDisplacementCurveConfig2)
			{
				customDisplacementCurveConfig2.config = notify.CustomConfig;
			}
		}
		MoveUtil.ChangeMoveState(world, entity, notify.MoveStateInfo.CasterEntityId, moveConfigById);
		return true;
	}
}
