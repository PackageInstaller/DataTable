using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

internal class MonsterMovementFSMState_Falling : MovementFSMState_Falling
{
	public MonsterMovementFSMState_Falling(Entity entity, World w, MovementConfigBase movementConfig, bool isAutonomous)
		: base(entity, w, movementConfig, isAutonomous)
	{
	}
}
