using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

[GenerateTemplate]
[BulletBehaviorType(EBulletBehaviorType.EBulletOnTween, 1, 10)]
public class BulletMoveForward : BulletTweenBehaviorBase
{
	public override void AnalysisParam(Entity bulletEntity, List<int> paramA, List<int> paramB, List<int> paramC, List<int> paramD, BulletModelBehavior bulletModelBehavior, ref BulletModel bulletModel, ref BulletSpawnParameterStruct bulletSpawnParameterStruct)
	{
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
	}

	public override float3 DoTween(out float3 notChangeDirectionDelta)
	{
		notChangeDirectionDelta = float3.zero;
		Entity entity = OwnerWorld.GetEntity(BulletEntityId);
		BulletDataComponent component = entity.GetComponent<BulletDataComponent, Game>();
		BulletModelDataComponent component2 = entity.GetComponent<BulletModelDataComponent, Game>();
		DynamicChangeBulletModelAndEffectScale(entity);
		if (component != null && component2 != null)
		{
			return component.ForwardVector * MoveSpeed * OwnerWorld.CurrentFrameCommandFrameInterval;
		}
		return float3.zero;
	}
}
