using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

internal class PlayerMovementFSMState_Walk : MovementFSMState_Walk
{
	public PlayerMovementFSMState_Walk(Entity entity, World w, MovementConfigBase movementConfig, bool isAutonomous)
		: base(entity, w, movementConfig, isAutonomous)
	{
	}

	protected override float3 GetVelocity(AccelerationComponent accelerationComponent, VelocityComponent velocityComponent, float dt, WalkMoveConfig.WalkVelocityParam param)
	{
		float3 desiredAcceleration = accelerationComponent.DesiredAcceleration;
		float3 desiredVelocity = GetBaseDesiredVelocity();
		float num = PlayerGetMaxSpeed(GetMovementDirection(), param, dt);
		num *= MoveUtil.GetPawnSpeedRate(World, PawnEntityID);
		float currentFriction = MovementUtils.GetCurrentFriction(_walkMoveConfig);
		MovementUtils.VelocityConfigInfo info = new MovementUtils.VelocityConfigInfo
		{
			MaxAcceleration = _walkMoveConfig.maxAcceleration,
			Acceleration = desiredAcceleration,
			MaxSpeed = num,
			Friction = currentFriction,
			MaintainHorizontalVelocity = _walkMoveConfig.bMaintainHorizontalGroundVelocity,
			BrakingConfig = _walkMoveConfig.brakingConfig
		};
		MovementUtils.CalcVelocity(ref desiredVelocity, info, dt);
		return desiredVelocity;
	}

	public override float3 GetInputAcceleration()
	{
		float2 ownerEntityInputAxis = GetOwnerEntityInputAxis();
		float3 logicAimRotation = GetPawnAimViewComponent().LogicAimRotation;
		float3 float5 = new float3(ownerEntityInputAxis.x, 0f, ownerEntityInputAxis.y);
		logicAimRotation.x = 0f;
		logicAimRotation.y = math.radians(logicAimRotation.y);
		logicAimRotation.z = 0f;
		float5 = math.mul(quaternion.Euler(logicAimRotation), float3.forward) * float5.z + math.mul(quaternion.Euler(logicAimRotation), float3.right) * float5.x;
		return PlayerGetInputAcceleration(float5);
	}

	private float3 PlayerGetInputAcceleration(float3 inputAxis)
	{
		return _walkMoveConfig.maxAcceleration * MovementUtils.ClampMagnitude(inputAxis, 1f);
	}
}
