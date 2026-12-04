using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[BulletBehaviorType(EBulletBehaviorType.EBulletOnTween, 5, 10)]
public class BulletRotationTween : BulletTweenBehaviorBase
{
	public uint OwnerEntityID;

	public float MaxRadius;

	public float Radius;

	public float MaxRotationalSpeed;

	public float RotationalSpeed;

	public float InitialAngle;

	public float K_TimeVarying;

	public float RadiusLerpMaxTime;

	public float BulletExtraRotateSpeedLimitation;

	public float BulletExtraRotateSpeedLimitationRaisePercent;

	public float BulletExtraRotateSpeed;

	public float BulletExtraRotateSpeedRaisePercent;

	public float BulletExtraTickRotateSpeed;

	public float BulletExtraTickRotateSpeedRaisePercent;

	public int AxialDirection;

	public int SurroundingEntity;

	public float BulletExtraRadius;

	public float BulletExtraRadiusRaisePercent;

	public float BulletExtraRadiusLimitation;

	public float BulletExtraRadiusLimitationRaisePercent;

	public float BulletExtraTickRadius;

	public float BulletExtraTickRadiusRaisePercent;

	public float3 CurrentCenterPosition;

	public float RadiusLerpTime;

	public override void AnalysisParam(Entity bulletEntity, List<int> paramA, List<int> paramB, List<int> paramC, List<int> paramD, BulletModelBehavior bulletModelBehavior, ref BulletModel bulletModel, ref BulletSpawnParameterStruct bulletSpawnParameterStruct)
	{
		Radius = (float)paramA[0] / 1000f;
		MaxRadius = Radius;
		RotationalSpeed = math.radians(paramA[1]);
		MaxRotationalSpeed = RotationalSpeed;
		if (paramA.Count >= 4)
		{
			InitialAngle = (float)paramA[3] / 2f;
		}
		if (paramA.Count >= 5)
		{
			K_TimeVarying = (float)paramA[4] / 1000f;
		}
		RadiusLerpMaxTime = (float)paramA.GetByIndex(5) * 0.001f;
		AxialDirection = paramB[0];
		SurroundingEntity = paramB[1];
		Duration = bulletModel.MaxDuration;
		MaxDuration = Duration;
		Duration = AttributeCalculation(Duration, BulletExtraDuration, BulletExtraDurationRaisePercent);
		MaxDuration = LimitingValueOfAttributeCalculation(Duration, BulletExtraDurationLimitation, BulletExtraDurationLimitationRaisePercent);
		MoveSpeed = bulletModel.moveSpeed;
		MaxMoveSpeed = MoveSpeed;
		MoveSpeed = AttributeCalculation(MoveSpeed, BulletExtraSpeed, BulletExtraSpeedRaisePercent);
		MaxMoveSpeed = LimitingValueOfAttributeCalculation(MoveSpeed, BulletExtraSpeedLimitation, BulletExtraSpeedLimitationRaisePercent);
		OwnerEntityID = bulletEntity.GetComponent<BulletDataComponent>().OwnerEntityId;
		CurrentCenterPosition = bulletEntity.GetComponent<BulletDataComponent>().Position;
		BulletExtraRotateSpeedLimitation = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, OwnerEntityID, EPropertyEnum.BulletExtraRotateSpeedLimitation);
		BulletExtraRotateSpeedLimitationRaisePercent = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, OwnerEntityID, EPropertyEnum.BulletExtraRotateSpeedLimitationRaisePercent);
		BulletExtraRotateSpeed = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, OwnerEntityID, EPropertyEnum.BulletExtraRotateSpeed);
		BulletExtraRotateSpeedRaisePercent = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, OwnerEntityID, EPropertyEnum.BulletExtraRotateSpeedRaisePercent);
		BulletExtraTickRotateSpeed = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, OwnerEntityID, EPropertyEnum.BulletExtraTickRotateSpeed);
		BulletExtraTickRotateSpeedRaisePercent = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, OwnerEntityID, EPropertyEnum.BulletExtraTickRotateSpeedRaisePercent);
		RotationalSpeed = AttributeCalculation(RotationalSpeed, BulletExtraRotateSpeed, BulletExtraRotateSpeedRaisePercent);
		MaxRotationalSpeed = LimitingValueOfAttributeCalculation(MaxRotationalSpeed, BulletExtraRotateSpeedLimitation, BulletExtraRotateSpeedLimitationRaisePercent);
		BulletExtraRotateSpeedLimitation = GamePlayStaticUtils.GetBulletPropertyModifyByTag(OwnerWorld, OwnerEntityID, bulletModelBehavior.bulletAttribute.BulletTags, BulletExtraRotateSpeedLimitation, EPropertyEnum.BulletExtraRotateSpeedLimitation);
		BulletExtraRotateSpeedLimitationRaisePercent = GamePlayStaticUtils.GetBulletPropertyModifyByTag(OwnerWorld, OwnerEntityID, bulletModelBehavior.bulletAttribute.BulletTags, BulletExtraRotateSpeedLimitationRaisePercent, EPropertyEnum.BulletExtraRotateSpeedLimitationRaisePercent);
		BulletExtraRotateSpeed = GamePlayStaticUtils.GetBulletPropertyModifyByTag(OwnerWorld, OwnerEntityID, bulletModelBehavior.bulletAttribute.BulletTags, BulletExtraRotateSpeed, EPropertyEnum.BulletExtraRotateSpeed);
		BulletExtraRotateSpeedRaisePercent = GamePlayStaticUtils.GetBulletPropertyModifyByTag(OwnerWorld, OwnerEntityID, bulletModelBehavior.bulletAttribute.BulletTags, BulletExtraRotateSpeedRaisePercent, EPropertyEnum.BulletExtraRotateSpeedRaisePercent);
		BulletExtraTickRotateSpeed = GamePlayStaticUtils.GetBulletPropertyModifyByTag(OwnerWorld, OwnerEntityID, bulletModelBehavior.bulletAttribute.BulletTags, BulletExtraTickRotateSpeed, EPropertyEnum.BulletExtraTickRotateSpeed);
		BulletExtraTickRotateSpeedRaisePercent = GamePlayStaticUtils.GetBulletPropertyModifyByTag(OwnerWorld, OwnerEntityID, bulletModelBehavior.bulletAttribute.BulletTags, BulletExtraTickRotateSpeedRaisePercent, EPropertyEnum.BulletExtraTickRotateSpeedRaisePercent);
		RotationalSpeed = AttributeCalculation(RotationalSpeed, BulletExtraRotateSpeed, BulletExtraRotateSpeedRaisePercent);
		MaxRotationalSpeed = LimitingValueOfAttributeCalculation(MaxRotationalSpeed, BulletExtraRotateSpeedLimitation, BulletExtraRotateSpeedLimitationRaisePercent);
		BulletExtraRadius = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, OwnerEntityID, EPropertyEnum.BulletExtraRadius);
		BulletExtraRadiusRaisePercent = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, OwnerEntityID, EPropertyEnum.BulletExtraRadiusRaisePercent);
		BulletExtraRadiusLimitation = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, OwnerEntityID, EPropertyEnum.BulletExtraRadiusLimitation);
		BulletExtraRadiusLimitationRaisePercent = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, OwnerEntityID, EPropertyEnum.BulletExtraRadiusLimitationRaisePercent);
		BulletExtraTickRadius = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, OwnerEntityID, EPropertyEnum.BulletExtraTickRadius);
		BulletExtraTickRadiusRaisePercent = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, OwnerEntityID, EPropertyEnum.BulletExtraTickRadiusRaisePercent);
		Radius = AttributeCalculation(Radius, BulletExtraRadius, BulletExtraRadiusRaisePercent);
		MaxRadius = LimitingValueOfAttributeCalculation(Radius, BulletExtraRadiusLimitation, BulletExtraRadiusLimitationRaisePercent);
		BulletExtraRadius = GamePlayStaticUtils.GetBulletPropertyModifyByTag(OwnerWorld, OwnerEntityID, bulletModelBehavior.bulletAttribute.BulletTags, BulletExtraRadius, EPropertyEnum.BulletExtraRadius);
		BulletExtraRadiusRaisePercent = GamePlayStaticUtils.GetBulletPropertyModifyByTag(OwnerWorld, OwnerEntityID, bulletModelBehavior.bulletAttribute.BulletTags, BulletExtraRadiusRaisePercent, EPropertyEnum.BulletExtraRadiusRaisePercent);
		BulletExtraRadiusLimitation = GamePlayStaticUtils.GetBulletPropertyModifyByTag(OwnerWorld, OwnerEntityID, bulletModelBehavior.bulletAttribute.BulletTags, BulletExtraRadiusLimitation, EPropertyEnum.BulletExtraRadiusLimitation);
		BulletExtraRadiusLimitationRaisePercent = GamePlayStaticUtils.GetBulletPropertyModifyByTag(OwnerWorld, OwnerEntityID, bulletModelBehavior.bulletAttribute.BulletTags, BulletExtraRadiusLimitationRaisePercent, EPropertyEnum.BulletExtraRadiusLimitationRaisePercent);
		BulletExtraTickRadius = GamePlayStaticUtils.GetBulletPropertyModifyByTag(OwnerWorld, OwnerEntityID, bulletModelBehavior.bulletAttribute.BulletTags, BulletExtraTickRadius, EPropertyEnum.BulletExtraTickRadius);
		BulletExtraTickRadiusRaisePercent = GamePlayStaticUtils.GetBulletPropertyModifyByTag(OwnerWorld, OwnerEntityID, bulletModelBehavior.bulletAttribute.BulletTags, BulletExtraTickRadiusRaisePercent, EPropertyEnum.BulletExtraTickRadiusRaisePercent);
		Radius = AttributeCalculation(Radius, BulletExtraRadius, BulletExtraRadiusRaisePercent);
		MaxRadius = LimitingValueOfAttributeCalculation(Radius, BulletExtraRadiusLimitation, BulletExtraRadiusLimitationRaisePercent);
		BulletDataComponent component = bulletEntity.GetComponent<BulletDataComponent, Game>();
		if (InitialAngle == 0f && component != null)
		{
			float x = RandomUtil.worldRandomFloat(0f, 1f) * 180f;
			InitialAngle = math.radians(x);
			component.DynParam.angle = InitialAngle;
		}
	}

	protected override void OnReset()
	{
		OwnerEntityID = 0u;
		CurrentCenterPosition = float3.zero;
		MaxRadius = 0f;
		Radius = 0f;
		MaxRotationalSpeed = 0f;
		RotationalSpeed = 0f;
		InitialAngle = 0f;
		K_TimeVarying = 0f;
		AxialDirection = 0;
		SurroundingEntity = 0;
		BulletExtraRotateSpeedLimitation = 0f;
		BulletExtraRotateSpeedLimitationRaisePercent = 0f;
		BulletExtraRotateSpeed = 0f;
		BulletExtraRotateSpeedRaisePercent = 0f;
		BulletExtraTickRotateSpeed = 0f;
		BulletExtraTickRotateSpeedRaisePercent = 0f;
		BulletExtraRadius = 0f;
		BulletExtraRadiusRaisePercent = 0f;
		BulletExtraRadiusLimitation = 0f;
		BulletExtraRadiusLimitationRaisePercent = 0f;
		BulletExtraTickRadius = 0f;
		BulletExtraTickRadiusRaisePercent = 0f;
		RadiusLerpTime = 0f;
		RadiusLerpMaxTime = 0f;
	}

	public override float3 DoTween(out float3 notChangeDirectionDelta)
	{
		notChangeDirectionDelta = float3.zero;
		float3 float5 = float3.zero;
		float3 float6 = float3.zero;
		_ = float3.zero;
		Entity entity = OwnerWorld.GetEntity(BulletEntityId);
		BulletModelDataComponent component = entity.GetComponent<BulletModelDataComponent, Game>();
		BulletDataComponent component2 = entity.GetComponent<BulletDataComponent, Game>();
		if (component2 != null && component != null)
		{
			Duration = AttributeCalculationByTick(Duration, BulletExtraTickDuration, BulletExtraTickDurationRaisePercent);
			if (Duration > MaxDuration)
			{
				Duration = MaxDuration;
			}
			component.Model.MaxDuration = Duration;
			MoveSpeed = AttributeCalculationByTick(MoveSpeed, BulletExtraTickSpeed, BulletExtraTickSpeedRaisePercent);
			if (MoveSpeed > MaxMoveSpeed)
			{
				MoveSpeed = MaxMoveSpeed;
			}
			component.Model.moveSpeed = MoveSpeed;
			CurrentCenterPosition += component2.ForwardVector * MoveSpeed * OwnerWorld.CurrentFrameCommandFrameInterval;
			if (SurroundingEntity == 0)
			{
				float5 = CurrentCenterPosition;
				float6 = component2.ForwardVector;
			}
			else if (SurroundingEntity == 1)
			{
				Entity entity2 = OwnerWorld.GetEntity(component2.OwnerEntityId);
				CombatActor combatActor = ((entity2 == null) ? null : entity2.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor);
				if (entity2 == null || combatActor == null)
				{
					return component2.Position;
				}
				float5 = combatActor.GetLogicPos();
				float6 = combatActor.GetLogicForwardVector();
			}
			RotationalSpeed = AttributeCalculationByTick(RotationalSpeed, BulletExtraTickRotateSpeed, BulletExtraTickRotateSpeedRaisePercent);
			if (RotationalSpeed > MaxRotationalSpeed)
			{
				RotationalSpeed = MaxRotationalSpeed;
			}
			float num = RotationalSpeed * OwnerWorld.CurrentFrameCommandFrameInterval;
			num += component2.DynParam.angle;
			float angle = component2.DynParam.angle;
			component2.DynParam.angle = num;
			Radius = AttributeCalculationByTick(Radius, BulletExtraTickRadius, BulletExtraTickRadiusRaisePercent);
			Radius *= 1f + K_TimeVarying;
			if (Radius > MaxRadius)
			{
				Radius = MaxRadius;
			}
			float num2 = Radius;
			if (RadiusLerpMaxTime > 0f && RadiusLerpTime < RadiusLerpMaxTime)
			{
				num2 = math.lerp(0f, MaxRadius, RadiusLerpTime / RadiusLerpMaxTime);
				RadiusLerpTime += OwnerWorld.CurrentFrameCommandFrameInterval;
			}
			float3 result = component2.ForwardVector * MoveSpeed * OwnerWorld.CurrentFrameCommandFrameInterval;
			if (AxialDirection == 0)
			{
				quaternion b = quaternion.LookRotationSafe(math.cross(float3.up, float6), float3.up);
				quaternion a = quaternion.LookRotationSafe(float3.forward, component2.ForwardVector);
				float3 float7 = math.mul(v: new float3(0f, math.cos(num) * num2, math.sin(num) * num2), q: math.mul(a, b));
				float3 float8 = math.mul(v: new float3(0f, math.cos(angle) * num2, math.sin(angle) * num2), q: math.mul(a, b));
				notChangeDirectionDelta = float7 - float8;
			}
			else if (AxialDirection == 1)
			{
				float3 float9 = new float3(math.cos(num) * num2, 1.2f, math.sin(num) * num2);
				result = float5 + float9 - component2.Position;
			}
			else if (AxialDirection == 2)
			{
				quaternion q = quaternion.LookRotationSafe(float6, float3.up);
				float3 v = new float3(math.cos(num) * num2, math.sin(num) * num2, 0f);
				v = math.mul(q, v);
				float3 v2 = new float3(math.cos(angle) * num2, math.sin(angle) * num2, 0f);
				v2 = math.mul(q, v2);
				notChangeDirectionDelta = v - v2;
			}
			DynamicChangeBulletModelAndEffectScale(entity);
			return result;
		}
		return float3.zero;
	}
}
