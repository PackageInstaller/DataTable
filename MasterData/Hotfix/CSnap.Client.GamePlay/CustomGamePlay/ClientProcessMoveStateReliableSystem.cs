using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class ClientProcessMoveStateReliableSystem : ClientProcessReliableMsgBaseSystem<ChangeMoveStateReliableMsg>
{
	protected override bool ProcessSingleReliableMsg(ChangeMoveStateReliableMsg notify)
	{
		World world = GetWorld();
		Entity entity = world.GetEntity(notify.MoveStateInfo.TargetEntityId);
		if (entity == null || !entity.IsAutonomousEntity(world))
		{
			return false;
		}
		MovementConfigBase moveConfigById = MoveUtil.GetMoveConfigById(world, (int)notify.MoveStateInfo.MoveConfigId);
		if (moveConfigById == null)
		{
			return false;
		}
		MoveUtil.ChangeMoveState(world, entity, notify.MoveStateInfo.CasterEntityId, moveConfigById);
		return true;
	}
}
