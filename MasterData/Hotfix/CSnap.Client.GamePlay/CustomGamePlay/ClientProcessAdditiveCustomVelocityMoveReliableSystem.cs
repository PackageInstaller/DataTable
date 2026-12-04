using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class ClientProcessAdditiveCustomVelocityMoveReliableSystem : ClientProcessReliableMsgBaseSystem<ChangeMoveStateCustomVelocityReliableMsg>
{
	protected override bool ProcessSingleReliableMsg(ChangeMoveStateCustomVelocityReliableMsg notify)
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
		if (MoveUtil.GetCustomMovementConfigData(world, entity, moveConfigById) is CustomOverrideVelocityMovementConfig customOverrideVelocityMovementConfig)
		{
			customOverrideVelocityMovementConfig.customVelocity = notify.CustomConfig;
		}
		MoveUtil.ChangeMoveState(world, entity, notify.MoveStateInfo.CasterEntityId, moveConfigById);
		return true;
	}
}
