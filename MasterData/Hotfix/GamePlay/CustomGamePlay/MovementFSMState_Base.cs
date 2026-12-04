using System;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using UnityEngine;

namespace CustomGamePlay;

public abstract class MovementFSMState_Base : MoveFSMState_Base
{
	protected MovementFSMComponent MovementFsmComponent => PawnEntity.GetComponent<MovementFSMComponent, Game>();

	public override void InitCustomMovementConfigData()
	{
		CustomMovementConfigData customMoveConfigData = MoveUtil.CreateCustomMovementConfigData((EMoveState)MovementConfigBase.eMoveState);
		SetCustomMoveConfigData(customMoveConfigData);
	}

	protected TransformPositionComponent GetPawnTransformPositionComponent()
	{
		return PawnEntity.GetComponent<TransformPositionComponent, Game>();
	}

	protected PlayerAimViewComponent GetPawnAimViewComponent()
	{
		return PawnEntity.GetComponent<PlayerAimViewComponent, Game>();
	}

	protected TransformRotationComponent GetPawnRotationComponent()
	{
		return PawnEntity.GetComponent<TransformRotationComponent, Game>();
	}

	protected MonsterRotationDataComponent GetMonsterRotationComponent()
	{
		return PawnEntity.GetComponent<MonsterRotationDataComponent, Game>();
	}

	protected INavigationAgent GetMonsterAgent()
	{
		return PawnEntityActor as INavigationAgent;
	}

	protected INavigationAgent GetMonsterInputComponent()
	{
		return GetMonsterAgent();
	}

	protected MovementFSMState_Base(Entity entity, World w, MovementConfigBase movementConfig, bool isAutonomous)
		: base(entity, w, movementConfig, isAutonomous)
	{
	}

	protected override void SetDefaultSubMoveState()
	{
		if (MovementConfigBase.subMoveState != ESubMoveState.None && !MovementConfigBase.isAdditiveMove)
		{
			MovementFsmComponent.SubMoveState = MovementConfigBase.subMoveState;
		}
	}

	protected override void ResetSubMoveState()
	{
		if (MovementConfigBase.subMoveState != ESubMoveState.None && !MovementConfigBase.isAdditiveMove)
		{
			MovementFsmComponent.SubMoveState = ESubMoveState.None;
		}
	}

	public override void OnGroundHit(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint, ref HitStabilityReport hitStabilityReport)
	{
		if (MovementFsmComponent.AirState != EAirState.Grounded || MovementFsmComponent.AirState != EAirState.Landing_Base || MovementFsmComponent.AirState != EAirState.Landing_High)
		{
			UpdateAirState(0f);
		}
	}

	protected override void AfterExecute(float dt)
	{
		if (MovementFsmComponent.LastAirState != MovementFsmComponent.AirState)
		{
			MovementFsmComponent.LastAirState = MovementFsmComponent.AirState;
		}
		UpdateAirState(dt);
	}

	protected void UpdateAirState(float dt)
	{
		if (MovementFsmComponent.AirState == EAirState.Suspend)
		{
			return;
		}
		if (MovementFsmComponent.AirState == EAirState.Landing_Base || MovementFsmComponent.AirState == EAirState.Landing_High)
		{
			MovementFsmComponent.LandTimer += dt;
		}
		if (OwnerEntityIsGrounded())
		{
			switch (MovementFsmComponent.AirState)
			{
			case EAirState.Landing_Base:
			case EAirState.Landing_High:
				if (MovementFsmComponent.LandTimer > MovementFsmComponent.LandTime)
				{
					MovementFsmComponent.AirState = EAirState.Grounded;
					if (MovementFsmComponent.MoveState == EMoveState.Idle || MovementFsmComponent.MoveState == EMoveState.Falling)
					{
						MovementFsmComponent.SubMoveState = ESubMoveState.None;
					}
					MovementFsmComponent.LandTimer = 0f;
				}
				break;
			case EAirState.Rising:
			case EAirState.Falling:
			{
				MovementFsmComponent.LandTimer = 0f;
				CommonBaseMoveConfig commonBaseMoveConfig = CombatBasePawnActor?.PawnMoveConfigs.CommonBaseMoveConfig;
				if (PawnUtil.IsRolePawn(PawnEntity) && commonBaseMoveConfig != null)
				{
					bool flag = CheckIsLandLow(commonBaseMoveConfig);
					MovementFsmComponent.LandTime = (flag ? commonBaseMoveConfig.LandTime : commonBaseMoveConfig.HighLandTime);
					MovementFsmComponent.AirState = (flag ? EAirState.Landing_Base : EAirState.Landing_High);
				}
				else
				{
					MovementFsmComponent.AirState = EAirState.Landing_Base;
				}
				break;
			}
			}
			return;
		}
		VelocityComponent pawnVelocityComponent = GetPawnVelocityComponent();
		float3 newVelocity = AddGravity(pawnVelocityComponent.DesiredVelocity, dt);
		ApplyVelocityToVelocityComponent(newVelocity, pawnVelocityComponent, checkCanUnGround: false);
		if (pawnVelocityComponent.DesiredVelocity.y > 0f && MovementFsmComponent.AirState != EAirState.Jumping)
		{
			MovementFsmComponent.AirState = EAirState.Rising;
		}
		if (pawnVelocityComponent.DesiredVelocity.y <= 0f)
		{
			MovementFsmComponent.AirState = EAirState.Falling;
			if (PawnUtil.IsRolePawn(PawnEntity))
			{
				CheckFallingStartHeight();
			}
		}
		if (MoveFSMState_Base.IsDebugMode)
		{
			PawnUtil.IsRolePawn(PawnEntity);
		}
	}

	private void CheckFallingStartHeight()
	{
		if (MovementFsmComponent.LastAirState != EAirState.Falling && MovementFsmComponent.AirState == EAirState.Falling)
		{
			float y = PawnEntity.GetComponent<TransformPositionComponent, Game>().LogicPosition.y;
			MovementFsmComponent.StartFallingHeight = y;
		}
	}

	private bool CheckIsLandLow(CommonBaseMoveConfig commonBaseMoveConfig)
	{
		if (commonBaseMoveConfig != null && PawnEntity != null)
		{
			float y = PawnEntity.GetComponent<TransformPositionComponent, Game>().LogicPosition.y;
			MovementFsmComponent.LandHeight = MovementFsmComponent.StartFallingHeight - y;
			return MovementFsmComponent.LandHeight < commonBaseMoveConfig.LandHighHeight;
		}
		return true;
	}

	protected float3 GetBaseVelocity(bool showlog = false)
	{
		float3 result = float3.zero;
		CarriedByComponent component = PawnEntity.GetComponent<CarriedByComponent, Game>();
		if (component != null && component.CarrierEntityID != 0)
		{
			Entity entity = World.GetEntity(component.CarrierEntityID);
			if (entity != null)
			{
				MoveRoadTargetComponent component2 = entity.GetComponent<MoveRoadTargetComponent, Game>();
				if (component2 != null && component2.Active)
				{
					result = component2.CurVel;
				}
			}
		}
		return result;
	}

	protected virtual void ApplyVelocityToVelocityComponent(float3 newVelocity, VelocityComponent velocityComponent = null, bool checkCanUnGround = true)
	{
		if (velocityComponent == null)
		{
			velocityComponent = GetPawnVelocityComponent();
		}
		if (CharacterControllerProxy == null)
		{
			return;
		}
		velocityComponent.DesiredVelocity = newVelocity;
		if (checkCanUnGround && CharacterControllerProxy.GetIsGrounded())
		{
			float3 baseVelocity = GetBaseVelocity();
			if (velocityComponent.DesiredVelocity.y - baseVelocity.y > 0f)
			{
				CharacterControllerProxy.ForceUnGround();
			}
		}
	}

	public float3 MoveTowards(float3 current, float3 target, float maxDistanceDelta)
	{
		float num = target.x - current.x;
		float num2 = target.y - current.y;
		float num3 = target.z - current.z;
		float num4 = num * num + num2 * num2 + num3 * num3;
		if (num4 == 0f || num4 <= maxDistanceDelta * maxDistanceDelta)
		{
			return target;
		}
		float num5 = math.sqrt(num4);
		return new float3(current.x + num / num5 * maxDistanceDelta, current.y + num2 / num5 * maxDistanceDelta, current.z + num3 / num5 * maxDistanceDelta);
	}

	protected bool OwnerEntityIsDead()
	{
		return PawnUtil.IsDead(PawnEntity);
	}

	protected float2 GetOwnerEntityInputAxis()
	{
		if (OwnerEntityIsDead())
		{
			return float2.zero;
		}
		if (PawnUtil.IsRolePawn(PawnEntity))
		{
			return PlayerGetInputAxis();
		}
		if (PawnUtil.IsMonster(PawnEntity))
		{
			return MonsterGetInputAxis();
		}
		return float2.zero;
	}

	protected virtual float2 PlayerGetInputAxis()
	{
		return MovementUtils.PlayerGetInputAxis(World, PawnEntity);
	}

	protected virtual float2 MonsterGetInputAxis()
	{
		return GetMonsterAgent().GetSimulatedInput();
	}

	protected bool OwnerEntityIsSuspend()
	{
		return MovementFsmComponent.AirState == EAirState.Suspend;
	}

	protected bool OwnerEntityIsIdle()
	{
		if (!OwnerEntityIsGrounded())
		{
			return false;
		}
		return !HasMoveInput();
	}

	protected bool OwnerEntityIsAbnormalState()
	{
		if (!OwnerEntityIsStun() && !OwnerEntityIsImprison() && !OwnerEntityIsFrozen())
		{
			return !OwnerEntityIsShow();
		}
		return true;
	}

	protected bool OwnerEntityIsShow()
	{
		if (PawnUtil.IsRolePawn(PawnEntity))
		{
			return PawnEntity.HasTag(46);
		}
		return true;
	}

	protected bool OwnerEntityIsStun()
	{
		return GamePlayStaticUtils.IsInStatusEffect(World, PawnEntityID, EStatusEffectType.Stun);
	}

	protected bool OwnerEntityIsImprison()
	{
		return GamePlayStaticUtils.IsInStatusEffect(World, PawnEntityID, EStatusEffectType.Imprison);
	}

	protected bool OwnerEntityIsFrozen()
	{
		return GamePlayStaticUtils.IsInStatusEffect(World, PawnEntityID, EStatusEffectType.Freeze);
	}

	protected bool OwnerEntityIsOnAbilityMove()
	{
		EMoveState moveState = MovementFsmComponent.MoveState;
		if (moveState != EMoveState.CustomVelocity)
		{
			return moveState == EMoveState.CommonProceduralMove;
		}
		return true;
	}

	protected bool HasMoveInput()
	{
		if (!OwnerEntityIsDead())
		{
			return !GetOwnerEntityInputAxis().Equals(float2.zero);
		}
		return false;
	}

	public float SizeSquared2D(float3 v)
	{
		return v.x * v.x + v.z * v.z;
	}

	public float3 GetClampedToMaxSize(float3 v, float maxSize)
	{
		if (maxSize < 1E-08f)
		{
			return float3.zero;
		}
		float num = v.x * v.x + v.y * v.y + v.z * v.z;
		if (num > maxSize * maxSize)
		{
			float num2 = maxSize / (float)System.Math.Sqrt(num);
			return new float3(num2 * v.x, num2 * v.y, num2 * v.z);
		}
		return v;
	}
}
