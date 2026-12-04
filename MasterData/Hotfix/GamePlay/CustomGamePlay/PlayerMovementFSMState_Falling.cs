using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

internal class PlayerMovementFSMState_Falling : MovementFSMState_Falling
{
	public PlayerMovementFSMState_Falling(Entity entity, World w, MovementConfigBase movementConfig, bool isAutonomous)
		: base(entity, w, movementConfig, isAutonomous)
	{
	}

	protected override void GetVelocityOnFalling(float3 acceleration, ref float3 desiredVelocity, float dt)
	{
		float num = PlayerGetMaxSpeed(GetMovementDirection(), default, dt);
		num *= MoveUtil.GetPawnSpeedRate(World, PawnEntityID);
		MovementUtils.VelocityConfigInfo info = new MovementUtils.VelocityConfigInfo
		{
			MaxAcceleration = _fallingMoveConfig.maxAcceleration,
			Acceleration = acceleration,
			MaxSpeed = num,
			Friction = _fallingMoveConfig.fallingLateralFriction,
			MaintainHorizontalVelocity = false,
			BrakingConfig = _fallingMoveConfig.brakingConfig
		};
		MovementUtils.CalcVelocity(ref desiredVelocity, info, dt);
	}
}
