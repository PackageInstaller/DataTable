using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

[GenerateTemplate]
[BulletBehaviorType(EBulletBehaviorType.EBulletOnTween, 10, 10)]
public class BulletTraceTween : BulletTweenBehaviorBase
{
	private float NormalAcceleration = 5f;

	private float LockingAngle = 90f;

	private float rotationSpeed = 0.1f;

	protected override void OnInit(Entity bulletEntity)
	{
	}

	public override void AnalysisParam(Entity bulletEntity, List<int> paramA, List<int> paramB, List<int> paramC, List<int> paramD, BulletModelBehavior bulletModelBehavior, ref BulletModel bulletModel, ref BulletSpawnParameterStruct bulletSpawnParameterStruct)
	{
		NormalAcceleration = (float)paramA[0] / 1000f;
		LockingAngle = paramB[0];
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
		NormalAcceleration = 5f;
		LockingAngle = 90f;
		rotationSpeed = 0.1f;
	}

	public override float3 DoTween(out float3 notChangeDirectionDelta)
	{
		notChangeDirectionDelta = float3.zero;
		Entity entity = OwnerWorld.GetEntity(BulletEntityId);
		BulletDataComponent component = entity.GetComponent<BulletDataComponent, Game>();
		BulletModelDataComponent component2 = entity.GetComponent<BulletModelDataComponent, Game>();
		BulletDynamicParamComponent component3 = entity.GetComponent<BulletDynamicParamComponent, Game>();
		if (component != null && component2 != null && component3 != null)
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
			DynamicChangeBulletModelAndEffectScale(entity);
			uint num = 0u;
			if (component3.TargetEntityId != 0)
			{
				num = component3.TargetEntityId;
				float3 float5 = float3.zero;
				if (!component3.EndPosition.Equals(float3.zero))
				{
					float5 = component3.EndPosition;
				}
				float3 float6 = float3.zero;
				Entity entity2 = OwnerWorld.GetEntity(num);
				if (entity2 != null || !float5.Equals(float3.zero))
				{
					CombatActor combatActor = ((entity2 == null) ? null : entity2.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor);
					if (entity2 != null && combatActor != null && PawnUtil.IsAlive(entity2) && entity2.isEnabled)
					{
						float6 = combatActor.GetLogicPos() + float3.up;
					}
					else if (!float5.Equals(float3.zero))
					{
						float6 = float5;
					}
				}
				quaternion q = quaternion.LookRotation(BDUtils.NormalizeSafe(float6 - component.Position), float3.up);
				quaternion.LookRotation(BDUtils.NormalizeSafe(component.ForwardVector), float3.up);
				return math.mul(q, new float3(0f, 0f, 1f)) * MoveSpeed * OwnerWorld.CurrentFrameCommandFrameInterval;
			}
			return component.ForwardVector * MoveSpeed * OwnerWorld.CurrentFrameCommandFrameInterval;
		}
		return float3.forward;
	}
}
