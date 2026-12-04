using CSnap.Core;
using CSnap.HFSM;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

internal class MovementFSMState_Idle : MovementFSMState_Base
{
	protected BaseIdleConfig baseIdleConfig;

	protected float idlePassedTime;

	protected ESubMoveState cachedLastFrameSubMoveState;

	public MovementFSMState_Idle(Entity entity, World world, MovementConfigBase movementConfig, bool isAutonomous)
		: base(entity, world, movementConfig, isAutonomous)
	{
	}

	public override void AddTransition()
	{
		MovementFsmComponent.CustomFSM.AddTransition(new Transition<byte>(0, 1, (Transition<byte> t) => !OwnerEntityIsIdle() && !OwnerEntityIsAbnormalState()));
		MovementFsmComponent.CustomFSM.AddTransitionFromAny(new Transition<byte>(0, 0, (Transition<byte> t) => OwnerEntityIsAbnormalState()));
	}

	public override void SetMoveConfig(MovementConfigBase movementConfig)
	{
		base.SetMoveConfig(movementConfig);
		baseIdleConfig = MovementConfigBase as BaseIdleConfig;
	}

	protected override void OnEnterState()
	{
		if (OwnerEntityIsIdle())
		{
			ResetVelocity();
		}
		if (OwnerEntityIsAbnormalState())
		{
			ResetVelocity(onlyOnXZPlane: true);
		}
		AdditiveMovementFSMComponent pawnAdditiveMovementFSMComponent = GetPawnAdditiveMovementFSMComponent();
		if (pawnAdditiveMovementFSMComponent == null || pawnAdditiveMovementFSMComponent.MoveState == EAdditiveMoveState.Idle)
		{
			VelocityComponent pawnVelocityComponent = GetPawnVelocityComponent();
			if (pawnVelocityComponent != null)
			{
				pawnVelocityComponent.UnTickable = true;
			}
		}
		idlePassedTime = 0f;
		MovementFsmComponent.SubMoveState = ESubMoveState.Idle;
		cachedLastFrameSubMoveState = ESubMoveState.Idle;
	}

	protected override void OnExecute(float dt)
	{
		CheckIdleCasualState(dt);
	}

	protected override void OnExitState()
	{
		MovementFsmComponent.SubMoveState = ESubMoveState.None;
		cachedLastFrameSubMoveState = ESubMoveState.None;
		if (MovementFsmComponent.openIdleCasual)
		{
			SetPlayerInputCasual(isCasual: false);
		}
		VelocityComponent pawnVelocityComponent = GetPawnVelocityComponent();
		if (pawnVelocityComponent != null)
		{
			pawnVelocityComponent.UnTickable = false;
		}
	}

	protected virtual void ResetVelocity(bool onlyOnXZPlane = false)
	{
		VelocityComponent pawnVelocityComponent = GetPawnVelocityComponent();
		AccelerationComponent pawnAccelerationComponent = GetPawnAccelerationComponent();
		if (onlyOnXZPlane)
		{
			pawnVelocityComponent.DesiredVelocity.x = 0f;
			pawnVelocityComponent.DesiredVelocity.z = 0f;
			pawnAccelerationComponent.DesiredAcceleration.x = 0f;
			pawnAccelerationComponent.DesiredAcceleration.z = 0f;
		}
		else
		{
			pawnVelocityComponent.DesiredVelocity = float3.zero;
			pawnAccelerationComponent.DesiredAcceleration = float3.zero;
		}
		MovementFsmComponent.SubMoveState = ESubMoveState.None;
	}

	private void CheckIdleCasualState(float dt)
	{
		if (!MovementFsmComponent.openIdleCasual)
		{
			return;
		}
		if (!OwnerEntityIsRaiseGun())
		{
			idlePassedTime += dt;
		}
		else
		{
			idlePassedTime = 0f;
			MovementFsmComponent.SubMoveState = ESubMoveState.Idle;
			if (cachedLastFrameSubMoveState != ESubMoveState.Idle)
			{
				SetPlayerInputCasual(isCasual: false);
			}
		}
		if (idlePassedTime >= baseIdleConfig.casualWaitTime)
		{
			MovementFsmComponent.SubMoveState = ESubMoveState.Idle_Casual;
			if (cachedLastFrameSubMoveState != ESubMoveState.Idle_Casual)
			{
				SetPlayerInputCasual(isCasual: true);
			}
		}
		cachedLastFrameSubMoveState = MovementFsmComponent.SubMoveState;
	}

	private void SetPlayerInputCasual(bool isCasual)
	{
		IInputService service = World.GetService<IInputService>(EServiceType.Input);
		if (service != null)
		{
			EInGameInputMode inGameInputMode = (isCasual ? EInGameInputMode.Relax : EInGameInputMode.Normal);
			service.SetInGameInputMode(inGameInputMode);
		}
	}

	protected virtual bool OwnerEntityIsRaiseGun()
	{
		if (PawnUtil.IsRolePawn(PawnEntity))
		{
			Entity currentWeaponEntity = PawnUtil.GetCurrentWeaponEntity(PawnEntity, World);
			if (currentWeaponEntity == null)
			{
				return false;
			}
			return WeaponStateUtil.WeaponStateIsRaisingGun(currentWeaponEntity);
		}
		return false;
	}
}
