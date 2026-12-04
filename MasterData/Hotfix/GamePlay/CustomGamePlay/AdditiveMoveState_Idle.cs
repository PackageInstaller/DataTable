using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

internal class AdditiveMoveState_Idle : AdditiveMoveState_Base
{
	public AdditiveMoveState_Idle(Entity entity, World w, MovementConfigBase movementConfig, bool isAutonomous)
		: base(entity, w, movementConfig, isAutonomous)
	{
	}

	protected override void OnEnterState()
	{
		base.OnEnterState();
		ResetVelocity();
		MovementFSMComponent pawnMovementFSMComponent = GetPawnMovementFSMComponent();
		if (pawnMovementFSMComponent == null || pawnMovementFSMComponent.MoveState == EMoveState.Idle)
		{
			VelocityComponent pawnVelocityComponent = GetPawnVelocityComponent();
			if (pawnVelocityComponent != null)
			{
				pawnVelocityComponent.UnTickable = true;
			}
		}
	}

	protected virtual void ResetVelocity()
	{
		GetPawnAdditiveMoveComponent().AdditiveVelocity = float3.zero;
	}

	protected override void OnExitState()
	{
		VelocityComponent pawnVelocityComponent = GetPawnVelocityComponent();
		if (pawnVelocityComponent != null)
		{
			pawnVelocityComponent.UnTickable = false;
		}
	}
}
