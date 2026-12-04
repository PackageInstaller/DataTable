using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

internal class MovementFSMState_AbilityJump : MovementFSMState_Base
{
	private AbilityJumpMoveConfig _jumpMoveConfig;

	private bool _isJumped;

	public MovementFSMState_AbilityJump(Entity entity, World w, MovementConfigBase movementConfig, bool isAutonomous)
		: base(entity, w, movementConfig, isAutonomous)
	{
		needsExitTime = true;
	}

	public override void SetMoveConfig(MovementConfigBase movementConfig)
	{
		base.SetMoveConfig(movementConfig);
		_jumpMoveConfig = MovementConfigBase as AbilityJumpMoveConfig;
	}

	protected override void OnEnterState()
	{
		_isJumped = false;
		MovementFsmComponent.AirState = EAirState.Jumping;
	}

	protected override void OnExecute(float dt)
	{
		if (_isJumped || OwnerEntityIsAbnormalState())
		{
			fsm.StateCanExit();
		}
		else if (CanStartJump() && !_isJumped)
		{
			TryJump();
		}
	}

	private void TryJump()
	{
		VelocityComponent pawnVelocityComponent = GetPawnVelocityComponent();
		float3 actualVelocity = pawnVelocityComponent.ActualVelocity;
		actualVelocity.y = math.max(_jumpMoveConfig.JumpSpeed, actualVelocity.y + _jumpMoveConfig.JumpSpeed);
		_isJumped = true;
		ApplyVelocityToVelocityComponent(actualVelocity, pawnVelocityComponent);
	}

	protected override void OnExitState()
	{
		MovementFsmComponent.AirState = EAirState.Rising;
	}

	private bool CanStartJump()
	{
		return passedTime >= _jumpMoveConfig.JumpStartPhaseTime;
	}
}
