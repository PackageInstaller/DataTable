using CSnap.Core;
using CSnap.HFSM;
using CSnap.Math;
using Entitas;
using UnityEngine;

namespace CustomGamePlay;

internal class AdditiveMoveState_CustomVelocityMove : AdditiveMoveState_Base
{
	private AdditiveCustomVelocityMoveConfig _customVelocityMoveConfig;

	private CustomOverrideVelocityMovementConfig _customOverrideVelocityMovementConfig;

	public AdditiveMoveState_CustomVelocityMove(Entity entity, World w, MovementConfigBase movementConfig, bool isAutonomous)
		: base(entity, w, movementConfig, isAutonomous)
	{
	}

	public override void AddTransition()
	{
		AdditiveMoveFSMComponent.CustomFSM.AddTransition(new Transition<byte>(MovementConfigBase.eMoveState, 0, (Transition<byte> t) => CheckTime()));
	}

	public override void SetMoveConfig(MovementConfigBase movementConfig)
	{
		base.SetMoveConfig(movementConfig);
		if (movementConfig is AdditiveCustomVelocityMoveConfig customVelocityMoveConfig)
		{
			_customVelocityMoveConfig = customVelocityMoveConfig;
		}
	}

	public override void SetCustomMoveConfigData(CustomMovementConfigData customMovementConfigData)
	{
		base.SetCustomMoveConfigData(customMovementConfigData);
		_customOverrideVelocityMovementConfig = customMovementConfigData as CustomOverrideVelocityMovementConfig;
	}

	private CustomVelocityConfig GetVelocityConfig()
	{
		if (CustomConfigIsValid())
		{
			return _customOverrideVelocityMovementConfig.customVelocity;
		}
		return _customVelocityMoveConfig.customVelocity;
	}

	protected override void OnEnterState()
	{
		base.OnEnterState();
		float3 customVelocity = GetVelocityConfig().customVelocity;
		ApplyVelocityToAdditiveMoveComponent(customVelocity);
	}

	protected override void OnExecute(float dt)
	{
		CheckGravity(enabled: true);
		CustomVelocityConfig velocityConfig = GetVelocityConfig();
		float3 customVelocity = velocityConfig.customVelocity;
		if (velocityConfig.onlyApplyYVelocityOnEnter)
		{
			customVelocity.y = 0f;
		}
		ApplyVelocityToAdditiveMoveComponent(customVelocity);
	}

	protected override void OnExitState()
	{
		base.OnExitState();
		CheckGravity(enabled: false);
	}

	public override void OnGroundHit(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint, ref HitStabilityReport hitStabilityReport)
	{
		CustomVelocityConfig velocityConfig = GetVelocityConfig();
		if (hitStabilityReport.IsStable && velocityConfig.stopOnGroundHit)
		{
			AdditiveMoveFSMComponent.CustomFSM.RequestStateChange(0);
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
		CustomVelocityConfig velocityConfig = GetVelocityConfig();
		if (velocityConfig.useOverrideGravity)
		{
			MoveUtil.SetOverrideGravity(World, PawnEntity, enabled, velocityConfig.overrideGravity);
		}
	}

	protected bool CheckTime()
	{
		CustomVelocityConfig velocityConfig = GetVelocityConfig();
		if (passedTime >= velocityConfig.duration)
		{
			return true;
		}
		return false;
	}
}
