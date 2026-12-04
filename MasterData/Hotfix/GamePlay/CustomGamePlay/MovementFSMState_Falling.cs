#define LOG_PUBLISH
using CSnap.Core;
using CSnap.HFSM;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

internal class MovementFSMState_Falling : MovementFSMState_Walk
{
	protected MovementFSMState_Walk baseWalkMove;

	protected FallingMoveConfig _fallingMoveConfig;

	public MovementFSMState_Falling(Entity entity, World w, MovementConfigBase movementConfig, bool isAutonomous)
		: base(entity, w, movementConfig, isAutonomous)
	{
	}

	public override void AddTransition()
	{
		MovementFsmComponent.CustomFSM.AddTransitionFromAny(new Transition<byte>(0, 3, (Transition<byte> t) => OwnerIsFalling() && !OwnerEntityIsOnAbilityMove()));
		MovementFsmComponent.CustomFSM.AddTransition(new Transition<byte>(3, 0, (Transition<byte> t) => OwnerEntityIsGrounded() && !HasMoveInput()));
		MovementFsmComponent.CustomFSM.AddTransition(new Transition<byte>(3, 1, (Transition<byte> t) => OwnerEntityIsGrounded() && HasMoveInput()));
	}

	public override void SetMoveConfig(MovementConfigBase movementConfig)
	{
		base.SetMoveConfig(movementConfig);
		_fallingMoveConfig = movementConfig as FallingMoveConfig;
		if (_fallingMoveConfig == null)
		{
			Log.Error($"[MoveConfig]:{PawnEntity?.ID} movementConfig {movementConfig.moveConfigID} as FallingMoveConfig is null");
			return;
		}
		VelocityComponent pawnVelocityComponent = GetPawnVelocityComponent();
		if (pawnVelocityComponent != null)
		{
			pawnVelocityComponent.BaseGravity = new float3(0f, _fallingMoveConfig.gravity, 0f);
		}
		MaxFallingSpeed = _fallingMoveConfig.maxFallingSpeed;
	}

	protected override void OnEnterState()
	{
		if (baseWalkMove == null)
		{
			GetWalkMoveConfig();
		}
	}

	private void GetWalkMoveConfig()
	{
		StateBase<byte> stateBase = MovementFsmComponent.CustomFSM.TryGetState(1);
		if (stateBase == null)
		{
			Log.Error($"[HFSM]:{PawnEntity?.ID}GetWalkMoveConfig WalkState 不存在 或未初始化");
		}
		else if (stateBase is MovementFSMState_Walk movementFSMState_Walk)
		{
			baseWalkMove = movementFSMState_Walk;
			if (baseWalkMove.MovementConfigBase is WalkMoveConfig walkMoveConfig)
			{
				_walkMoveConfig = walkMoveConfig;
			}
		}
	}

	protected virtual void GetVelocityOnFalling(float3 acceleration, ref float3 desiredVelocity, float dt)
	{
	}

	public override void OnUpdate(float dt)
	{
	}

	public override bool IsValid()
	{
		return baseWalkMove != null;
	}

	protected override void OnExecute(float dt)
	{
		if (IsValid())
		{
			MovementFsmComponent.SubMoveState = _fallingMoveConfig.subMoveState;
			AccelerationComponent pawnAccelerationComponent = GetPawnAccelerationComponent();
			float3 inputAcceleration = baseWalkMove.GetInputAcceleration();
			float3 baseDesiredVelocity = baseWalkMove.GetBaseDesiredVelocity();
			float3 fallingLateralAcceleration = GetFallingLateralAcceleration(inputAcceleration, baseDesiredVelocity);
			fallingLateralAcceleration.y = 0f;
			float3 float5 = baseDesiredVelocity;
			float3 desiredAcceleration = pawnAccelerationComponent.DesiredAcceleration;
			inputAcceleration = fallingLateralAcceleration;
			baseDesiredVelocity = new float3(baseDesiredVelocity.x, 0f, baseDesiredVelocity.z);
			GetVelocityOnFalling(inputAcceleration, ref baseDesiredVelocity, dt);
			baseDesiredVelocity = new float3(baseDesiredVelocity.x, float5.y, baseDesiredVelocity.z);
			inputAcceleration = desiredAcceleration;
			ApplyVelocityToVelocityComponent(baseDesiredVelocity);
			pawnAccelerationComponent.DesiredAcceleration = inputAcceleration;
		}
	}

	protected float3 GetFallingLateralAcceleration(float3 acceleration, float3 velocity)
	{
		float3 float5 = new float3(acceleration.x, 0f, acceleration.z);
		if (SizeSquared2D(float5) > 0f)
		{
			float5 = GetAirControl(_fallingMoveConfig.AirControlFactor, float5, velocity);
			return GetClampedToMaxSize(float5, _fallingMoveConfig.maxAcceleration);
		}
		return float5;
	}

	protected float3 GetAirControl(float airControlFactor, float3 fallAcceleration, float3 velocity)
	{
		if (airControlFactor != 0f)
		{
			airControlFactor = BoostAirControl(airControlFactor, velocity);
		}
		return airControlFactor * fallAcceleration;
	}

	protected float BoostAirControl(float airControlFactor, float3 velocity)
	{
		if (_fallingMoveConfig.AirControlBoostMultiplier > 0f && SizeSquared2D(velocity) < _fallingMoveConfig.AirControlBoostVelocityThreshold * _fallingMoveConfig.AirControlBoostVelocityThreshold)
		{
			airControlFactor = math.min(1f, _fallingMoveConfig.AirControlBoostMultiplier * airControlFactor);
		}
		return airControlFactor;
	}

	protected override void OnExitState()
	{
		GetPawnVelocityComponent().DesiredVelocity.y = 0f;
	}

	protected bool OwnerIsFalling()
	{
		if (MovementFsmComponent.AirState != EAirState.Suspend)
		{
			return !OwnerEntityIsGrounded();
		}
		return false;
	}
}
