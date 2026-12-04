using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

internal abstract class AdditiveMoveState_Base : MoveFSMState_Base
{
	protected AdditiveMovementConfigBase _additiveMovementConfigBase;

	protected AdditiveMovementFSMComponent AdditiveMoveFSMComponent => PawnEntity.GetComponent<AdditiveMovementFSMComponent, Game>();

	protected TransformPositionComponent GetPawnTransformPositionComponent()
	{
		return PawnEntity.GetComponent<TransformPositionComponent, Game>();
	}

	public override void InitCustomMovementConfigData()
	{
		CustomMovementConfigData customMoveConfigData = MoveUtil.CreateCustomMovementConfigData((EAdditiveMoveState)MovementConfigBase.eMoveState);
		SetCustomMoveConfigData(customMoveConfigData);
	}

	protected AdditiveMoveState_Base(Entity entity, World w, MovementConfigBase movementConfig, bool isAutonomous)
		: base(entity, w, movementConfig, isAutonomous)
	{
	}

	public override void SetMoveConfig(MovementConfigBase movementConfig)
	{
		base.SetMoveConfig(movementConfig);
		if (movementConfig is AdditiveMovementConfigBase additiveMovementConfigBase)
		{
			_additiveMovementConfigBase = additiveMovementConfigBase;
		}
	}

	protected AdditiveMovementComponent GetPawnAdditiveMoveComponent()
	{
		return PawnEntity.GetComponent<AdditiveMovementComponent, Game>();
	}

	protected bool OwnerEntityIsDead()
	{
		return PawnUtil.IsDead(PawnEntity);
	}

	protected override void SetDefaultSubMoveState()
	{
		if (MovementConfigBase.subMoveState != ESubMoveState.None && MovementConfigBase.isAdditiveMove)
		{
			AdditiveMoveFSMComponent.SubMoveState = MovementConfigBase.subMoveState;
		}
	}

	protected virtual void ApplyVelocityToAdditiveMoveComponent(float3 additiveVelocity)
	{
		VelocityComponent pawnVelocityComponent = GetPawnVelocityComponent();
		AdditiveMovementComponent pawnAdditiveMoveComponent = GetPawnAdditiveMoveComponent();
		float3 lastFrameAdditiveVelocity = pawnAdditiveMoveComponent.LastFrameAdditiveVelocity;
		float3 desiredVelocity = pawnVelocityComponent.DesiredVelocity;
		float3 lastFrameDesiredVelocity = pawnVelocityComponent.LastFrameDesiredVelocity;
		pawnAdditiveMoveComponent.AdditiveVelocity = additiveVelocity;
		pawnAdditiveMoveComponent.OverrideSetting = _additiveMovementConfigBase.overrideSetting;
		if (additiveVelocity.y > 0f && lastFrameDesiredVelocity.y + lastFrameAdditiveVelocity.y <= 0f && desiredVelocity.y + additiveVelocity.y > 0f)
		{
			CharacterControllerProxy?.ForceUnGround(0f);
		}
		PostProcessVelocity(pawnVelocityComponent, pawnAdditiveMoveComponent);
	}

	protected void PostProcessVelocity(VelocityComponent velocityComp, AdditiveMovementComponent additiveMoveComponent)
	{
		float3 additiveVelocity = additiveMoveComponent.AdditiveVelocity;
		bool3 overrideSetting = additiveMoveComponent.OverrideSetting;
		if (overrideSetting.x)
		{
			velocityComp.DesiredVelocity.x = additiveVelocity.x;
			additiveMoveComponent.AdditiveVelocity.x = 0f;
		}
		if (overrideSetting.y)
		{
			velocityComp.DesiredVelocity.y = additiveVelocity.y;
			additiveMoveComponent.AdditiveVelocity.y = 0f;
		}
		if (overrideSetting.z)
		{
			velocityComp.DesiredVelocity.z = additiveVelocity.z;
			additiveMoveComponent.AdditiveVelocity.z = 0f;
		}
	}

	protected override void OnExitState()
	{
		AdditiveMovementComponent pawnAdditiveMoveComponent = GetPawnAdditiveMoveComponent();
		if (_additiveMovementConfigBase.inheritAdditiveVelocityOnExit)
		{
			VelocityComponent pawnVelocityComponent = GetPawnVelocityComponent();
			pawnVelocityComponent.DesiredVelocity += pawnAdditiveMoveComponent.AdditiveVelocity;
			pawnVelocityComponent.ActualVelocity += pawnAdditiveMoveComponent.ActualAdditiveVelocity;
		}
		pawnAdditiveMoveComponent.AdditiveVelocity = float3.zero;
		pawnAdditiveMoveComponent.ActualAdditiveVelocity = float3.zero;
	}
}
