using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay.Math;
using Entitas;
using UnityEngine;

namespace CustomGamePlay;

[GenerateTemplate]
[BulletBehaviorType(EBulletBehaviorType.EBulletOnTween, 2, 10)]
public class BulletSimulateGravityTween : BulletTweenBehaviorBase
{
	public float GravityAcceleration;

	public override void AnalysisParam(Entity bulletEntity, List<int> paramA, List<int> paramB, List<int> paramC, List<int> paramD, BulletModelBehavior bulletModelBehavior, ref BulletModel bulletModel, ref BulletSpawnParameterStruct bulletSpawnParameterStruct)
	{
		GravityAcceleration = (float)paramA[0] / 1000f;
		Duration = bulletModel.MaxDuration;
		MaxDuration = Duration;
		Duration = AttributeCalculation(Duration, BulletExtraDuration, BulletExtraDurationRaisePercent);
		MaxDuration = LimitingValueOfAttributeCalculation(Duration, BulletExtraDurationLimitation, BulletExtraDurationLimitationRaisePercent);
		MoveSpeed = bulletModel.moveSpeed;
		MaxMoveSpeed = MoveSpeed;
		MoveSpeed = AttributeCalculation(MoveSpeed, BulletExtraSpeed, BulletExtraSpeedRaisePercent);
		MaxMoveSpeed = LimitingValueOfAttributeCalculation(MoveSpeed, BulletExtraSpeedLimitation, BulletExtraSpeedLimitationRaisePercent);
	}

	protected override void OnReset()
	{
		GravityAcceleration = 0f;
	}

	public override float3 DoTween(out float3 notChangeDirectionDelta)
	{
		notChangeDirectionDelta = float3.zero;
		Entity entity = OwnerWorld.GetEntity(BulletEntityId);
		BulletDataComponent component = entity.GetComponent<BulletDataComponent, Game>();
		BulletModelDataComponent component2 = entity.GetComponent<BulletModelDataComponent, Game>();
		if (component != null && component2 != null)
		{
			Duration = AttributeCalculationByTick(Duration, BulletExtraTickDuration, BulletExtraTickDurationRaisePercent);
			if (Duration > MaxDuration)
			{
				Duration = MaxDuration;
			}
			component2.Model.MaxDuration = Duration;
			MoveSpeed = AttributeCalculationByTick(MoveSpeed, BulletExtraTickSpeed, BulletExtraTickSpeedRaisePercent);
			if (MoveSpeed > MaxMoveSpeed)
			{
				MoveSpeed = MaxMoveSpeed;
			}
			component2.Model.moveSpeed = MoveSpeed;
			BulletDynamicParamComponent component3 = entity.GetComponent<BulletDynamicParamComponent, Game>();
			if (component3 != null)
			{
				if (!component3.ProjectileInitVelocity.Equals(float3.zero))
				{
					component2.Model.moveSpeed = math.length(component3.ProjectileInitVelocity);
				}
				if (component3.ProjectileGravity != 0f)
				{
					GravityAcceleration = component3.ProjectileGravity;
				}
			}
			Vector3 down = Vector3.down;
			Vector3 vector = component.ForwardVector.ToVector3().normalized * component2.Model.moveSpeed;
			Vector3 vector2 = GravityAcceleration * down * OwnerWorld.CurrentFrameCommandFrameInterval;
			Vector3 v = vector + vector2;
			component2.Model.moveSpeed = v.magnitude;
			Entity entity2 = OwnerWorld.GetEntity(component.OwnerEntityId);
			if (component3 != null && PawnUtil.IsMonster(entity2))
			{
				component3.ProjectileInitVelocity = v.ToFloat3();
			}
			DynamicChangeBulletModelAndEffectScale(entity);
			return v.ToFloat3() * OwnerWorld.CurrentFrameCommandFrameInterval;
		}
		return float3.zero;
	}
}
