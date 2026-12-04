using CSnap.Core;
using CSnap.HFSM;
using CSnap.Math;
using Entitas;
using UnityEngine;

namespace CustomGamePlay;

internal class MovementFSMState_CustomVelocityMove : MovementFSMState_Base
{
	private CustomVelocityMoveConfig _customVelocityMoveConfig;

	public MovementFSMState_CustomVelocityMove(Entity entity, World w, MovementConfigBase movementConfig, bool isAutonomous)
		: base(entity, w, movementConfig, isAutonomous)
	{
	}

	public override void AddTransition()
	{
		MovementFsmComponent.CustomFSM.AddTransition(new Transition<byte>(MovementConfigBase.eMoveState, 0, (Transition<byte> t) => CheckTime()));
	}

	public override void SetMoveConfig(MovementConfigBase movementConfig)
	{
		base.SetMoveConfig(movementConfig);
		if (movementConfig is CustomVelocityMoveConfig customVelocityMoveConfig)
		{
			_customVelocityMoveConfig = customVelocityMoveConfig;
		}
	}

	protected override void OnEnterState()
	{
		base.OnEnterState();
		float3 customVelocity = _customVelocityMoveConfig.customVelocity.customVelocity;
		ApplyVelocityToVelocityComponent(customVelocity);
	}

	protected override void OnExecute(float dt)
	{
		CheckGravity(enabled: true);
		CustomVelocityConfig customVelocity = _customVelocityMoveConfig.customVelocity;
		float3 customVelocity2 = customVelocity.customVelocity;
		if (customVelocity.onlyApplyYVelocityOnEnter)
		{
			customVelocity2.y = 0f;
		}
		ApplyVelocityToVelocityComponent(customVelocity2);
	}

	protected override void OnExitState()
	{
		base.OnExitState();
		CheckGravity(enabled: false);
	}

	public override void OnGroundHit(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint, ref HitStabilityReport hitStabilityReport)
	{
		base.OnGroundHit(hitCollider, hitNormal, hitPoint, ref hitStabilityReport);
		if (hitStabilityReport.IsStable && _customVelocityMoveConfig.customVelocity.stopOnGroundHit)
		{
			MovementFsmComponent.CustomFSM.RequestStateChange(0);
		}
	}

	public override void OnMovementHit(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint, ref HitStabilityReport hitStabilityReport)
	{
		if (World.IsRunningDedicatedServer())
		{
			uint movementSourceEntityId = MovementConfigBase.movementSourceEntityId;
			uint pawnEntityID = PawnEntityID;
			PassiveSkillUtils.DoCommand(World, movementSourceEntityId, pawnEntityID, CommandID.EOnMakeEntityHitWall);
		}
	}

	private void CheckGravity(bool enabled)
	{
		if (_customVelocityMoveConfig.customVelocity.useOverrideGravity)
		{
			MoveUtil.SetOverrideGravity(World, PawnEntity, enabled, _customVelocityMoveConfig.customVelocity.overrideGravity);
		}
	}

	protected bool CheckTime()
	{
		if (passedTime >= _customVelocityMoveConfig.customVelocity.duration)
		{
			return true;
		}
		return false;
	}
}
