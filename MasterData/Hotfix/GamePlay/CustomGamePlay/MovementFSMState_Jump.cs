using System;
using CSnap.Core;
using CSnap.HFSM;
using CSnap.Math;
using CustomGamePlay.MessageService;
using Entitas;

namespace CustomGamePlay;

internal class MovementFSMState_Jump : MovementFSMState_Base
{
	private JumpMoveConfig _jumpMoveConfig;

	private bool _isJumped;

	public MovementFSMState_Jump(Entity entity, World w, MovementConfigBase movementConfig, bool isAutonomous)
		: base(entity, w, movementConfig, isAutonomous)
	{
	}

	public override void AddTransition()
	{
		MovementFsmComponent.CustomFSM.AddTransitionFromAny(new Transition<byte>(0, 2, (Transition<byte> t) => OwnerEntityIsJump() && CheckCanJump()));
		needsExitTime = true;
	}

	public override void SetMoveConfig(MovementConfigBase movementConfig)
	{
		base.SetMoveConfig(movementConfig);
		_jumpMoveConfig = MovementConfigBase as JumpMoveConfig;
	}

	private bool CheckCanJump()
	{
		return MovementFsmComponent.AirState == EAirState.Grounded;
	}

	protected override void OnEnterState()
	{
		_isJumped = false;
		MovementFsmComponent.AirState = EAirState.Jumping;
		MovementFsmComponent.ContinuousJumpCoolDownTime = _jumpMoveConfig.ContinuousJumpCoolDownTime;
		if (World.IsRunningDedicatedServer() && PawnEntity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor is CombatActorRole combatActorRole)
		{
			combatActorRole.SetRoleInterpolateEnable(enableInterpolate: true, 8f);
		}
	}

	protected override void CommonOnEnterState()
	{
		if (World.IsRunningClient())
		{
			World.GetService<IMessageSystem>("MessageService").DoBroadCast(8006u, entity.ID);
		}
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
		float pawnJumpSpeedRate = MoveUtil.GetPawnJumpSpeedRate(World, PawnEntityID);
		float num = MathF.Max(_jumpMoveConfig.JumpSpeed * pawnJumpSpeedRate, 0f);
		float3 baseVelocity = GetBaseVelocity();
		float3 desiredVelocity = pawnVelocityComponent.DesiredVelocity;
		if (_jumpMoveConfig.OverrideFallingSpeed)
		{
			desiredVelocity.y = math.max(num, baseVelocity.y + num);
		}
		else
		{
			desiredVelocity.y = baseVelocity.y + num;
		}
		_isJumped = true;
		ApplyVelocityToVelocityComponent(desiredVelocity, pawnVelocityComponent);
	}

	protected override void OnExitState()
	{
		if (OwnerEntityIsGrounded())
		{
			MovementFsmComponent.AirState = EAirState.Grounded;
		}
		else if (GetPawnVelocityComponent().DesiredVelocity.y > 0f)
		{
			MovementFsmComponent.AirState = EAirState.Rising;
		}
		else
		{
			MovementFsmComponent.AirState = EAirState.Falling;
		}
		if (World.IsRunningDedicatedServer() && PawnEntity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor is CombatActorRole combatActorRole)
		{
			combatActorRole.SetRoleInterpolateEnable(enableInterpolate: true);
		}
	}

	private bool CanStartJump()
	{
		return passedTime >= _jumpMoveConfig.JumpStartPhaseTime;
	}

	protected bool OwnerEntityIsJump()
	{
		if (PawnUtil.IsRolePawn(PawnEntity))
		{
			return PawnEntity.GetComponent<SpecialMoveComponent, Game>().IsJump;
		}
		PawnUtil.IsMonster(PawnEntity);
		return false;
	}
}
