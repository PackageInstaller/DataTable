using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

internal class MonsterMovementFSMState_Idle : MovementFSMState_Idle
{
	public MonsterMovementFSMState_Idle(Entity entity, World w, MovementConfigBase movementConfig, bool isAutonomous)
		: base(entity, w, movementConfig, isAutonomous)
	{
	}

	protected override void AfterExecute(float dt)
	{
	}
}
