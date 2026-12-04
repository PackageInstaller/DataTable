using CSnap.Core;
using CSnap.HFSM;
using CSnap.Math;
using Entitas;
using UnityEngine;

namespace CustomGamePlay;

internal class AdditiveMoveState_ProceduralMove : AdditiveMoveState_Base
{
	protected CustomDisplacementCurveConfig CustomDisplacementCurveConfig;

	protected AdditiveProceduralMoveConfig _additiveProceduralMoveConfig;

	protected quaternion cachedMoveRot;

	protected float3 cachedMoveDir;

	protected float3 cachedMoveVelocity;

	protected float3 XYZCoeff;

	public AdditiveMoveState_ProceduralMove(Entity entity, World w, MovementConfigBase movementConfig, bool isAutonomous)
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
		_additiveProceduralMoveConfig = movementConfig as AdditiveProceduralMoveConfig;
	}

	public override void SetCustomMoveConfigData(CustomMovementConfigData customMovementConfigData)
	{
		base.SetCustomMoveConfigData(customMovementConfigData);
		CustomDisplacementCurveConfig = customMovementConfigData as CustomDisplacementCurveConfig;
	}

	protected override void OnEnterState()
	{
		XYZCoeff = ((!CustomConfigIsValid() || CustomDisplacementCurveConfig.config.movementScale.Equals(float3.zero)) ? _additiveProceduralMoveConfig.CurveConfig.MovementScale : CustomDisplacementCurveConfig.config.movementScale);
		DisplacementCurveMoveUtil.GetMoveRot(World, _additiveProceduralMoveConfig.CurveConfig, CustomDisplacementCurveConfig, PawnEntity, out cachedMoveRot);
		DisplacementCurveMoveUtil.CheckRotate(_additiveProceduralMoveConfig.CurveConfig, PawnEntity, cachedMoveRot);
		cachedMoveVelocity = float3.zero;
		ProcessPassiveGroup(_inEnter: true);
	}

	protected override void OnExecute(float dt)
	{
		float3 desiredVelocity = DisplacementCurveMoveUtil.GetDesiredVelocity(_additiveProceduralMoveConfig.CurveConfig, XYZCoeff, ref cachedMoveVelocity, passedTime, cachedMoveRot, dt, GetDuration());
		ApplyVelocityToAdditiveMoveComponent(desiredVelocity);
	}

	protected override void OnExitState()
	{
		ProcessPassiveGroup(_inEnter: false);
		base.OnExitState();
	}

	protected bool CheckTime()
	{
		if (passedTime >= GetDuration())
		{
			return true;
		}
		return false;
	}

	protected float GetDuration()
	{
		float duration = _additiveProceduralMoveConfig.CurveConfig.duration;
		if (CustomConfigIsValid() && CustomDisplacementCurveConfig.config.Duration > 0f)
		{
			duration = CustomDisplacementCurveConfig.config.Duration;
		}
		return duration;
	}

	public override void OnGroundHit(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint, ref HitStabilityReport hitStabilityReport)
	{
		if (_additiveProceduralMoveConfig.stopOnGroundHit && hitStabilityReport.IsStable)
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

	protected virtual void ProcessPassiveGroup(bool _inEnter)
	{
		if (!World.IsRunningClient() || World.IsStandalone)
		{
			int num = ((!CustomConfigIsValid()) ? (-1) : CustomDisplacementCurveConfig.config.PassiveGroupId);
			if (num > 0)
			{
				MoveUtil.ProcessPassiveGroup(World, PawnEntity, num, _inEnter);
			}
		}
	}
}
