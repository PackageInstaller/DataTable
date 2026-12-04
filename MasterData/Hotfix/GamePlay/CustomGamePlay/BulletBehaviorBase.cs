using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[Serializable]
public abstract class BulletBehaviorBase : IResetable
{
	public uint BulletEntityId;

	public World OwnerWorld;

	public float BulletScale = 1f;

	public float BulletScaleMax;

	public float BulletExtraScale;

	public float BulletExtraScaleRaisePercent;

	public float BulletExtraScaleLimitation;

	public float BulletExtraScaleLimitationRaisePercent;

	public float BulletExtraTickScale;

	public float BulletExtraTickScaleRaisePercent;

	public float Duration;

	public float MaxDuration;

	public float BulletExtraDuration;

	public float BulletExtraDurationRaisePercent;

	public float BulletExtraDurationLimitation;

	public float BulletExtraDurationLimitationRaisePercent;

	public float BulletExtraTickDuration;

	public float BulletExtraTickDurationRaisePercent;

	public float MoveSpeed;

	public float MaxMoveSpeed;

	public float BulletExtraSpeedLimitation;

	public float BulletExtraSpeedLimitationRaisePercent;

	public float BulletExtraSpeed;

	public float BulletExtraSpeedRaisePercent;

	public float BulletExtraTickSpeed;

	public float BulletExtraTickSpeedRaisePercent;

	public BDSource BDSource;

	protected int GetBulletId()
	{
		return ((OwnerWorld?.GetEntity(BulletEntityId))?.GetComponent<BulletDataComponent, Game>())?.BulletId ?? (-1);
	}

	public abstract void AnalysisParam(Entity bulletEntity, List<int> paramA, List<int> paramB, List<int> paramC, List<int> paramD, BulletModelBehavior bulletModelBehavior, ref BulletModel bulletModel, ref BulletSpawnParameterStruct bulletSpawnParameterStruct);

	public virtual FBulletOnHitResult DoPreOnHit()
	{
		return new FBulletOnHitResult
		{
			bIsInterruptOnHit = false,
			bIsNeedDestroyThisHit = true
		};
	}

	public virtual void DoAfterOnHit()
	{
	}

	private void BaseInit(Entity bulletEntity, List<int> bulletTags)
	{
		uint ownerEntityId = bulletEntity.GetComponent<BulletDataComponent>().OwnerEntityId;
		BulletScale = 1f;
		BulletScaleMax = BulletScale;
		BulletExtraScale = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, ownerEntityId, EPropertyEnum.BulletExtraScale);
		BulletExtraScaleRaisePercent = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, ownerEntityId, EPropertyEnum.BulletExtraScaleRaisePercent);
		BulletExtraScaleLimitation = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, ownerEntityId, EPropertyEnum.BulletExtraScaleLimitation);
		BulletExtraScaleLimitationRaisePercent = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, ownerEntityId, EPropertyEnum.BulletExtraScaleLimitationRaisePercent);
		BulletExtraTickScale = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, ownerEntityId, EPropertyEnum.BulletExtraTickScale);
		BulletExtraTickScaleRaisePercent = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, ownerEntityId, EPropertyEnum.BulletExtraTickScaleRaisePercent);
		BulletScale = AttributeCalculation(BulletScale, BulletExtraScale, BulletExtraScaleRaisePercent);
		BulletScaleMax = LimitingValueOfAttributeCalculation(BulletScale, BulletExtraScaleLimitation, BulletExtraScaleLimitationRaisePercent);
		BulletExtraDuration = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, ownerEntityId, EPropertyEnum.BulletExtraDuration);
		BulletExtraDurationRaisePercent = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, ownerEntityId, EPropertyEnum.BulletExtraDurationRaisePercent);
		BulletExtraDurationLimitation = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, ownerEntityId, EPropertyEnum.BulletExtraDurationLimitation);
		BulletExtraDurationLimitationRaisePercent = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, ownerEntityId, EPropertyEnum.BulletExtraDurationLimitationRaisePercent);
		BulletExtraTickDuration = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, ownerEntityId, EPropertyEnum.BulletExtraTickDuration);
		BulletExtraTickDurationRaisePercent = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, ownerEntityId, EPropertyEnum.BulletExtraTickDurationRaisePercent);
		BulletExtraSpeedLimitation = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, ownerEntityId, EPropertyEnum.BulletExtraSpeedLimitation);
		BulletExtraSpeedLimitationRaisePercent = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, ownerEntityId, EPropertyEnum.BulletExtraSpeedLimitationRaisePercent);
		BulletExtraSpeed = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, ownerEntityId, EPropertyEnum.BulletExtraSpeed);
		BulletExtraSpeedRaisePercent = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, ownerEntityId, EPropertyEnum.BulletExtraSpeedRaisePercent);
		BulletExtraTickSpeed = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, ownerEntityId, EPropertyEnum.BulletExtraTickSpeed);
		BulletExtraTickSpeedRaisePercent = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, ownerEntityId, EPropertyEnum.BulletExtraTickSpeedRaisePercent);
		BulletExtraScale = GamePlayStaticUtils.GetBulletPropertyModifyByTag(OwnerWorld, ownerEntityId, bulletTags, BulletExtraScale, EPropertyEnum.BulletExtraScale);
		BulletExtraScaleRaisePercent = GamePlayStaticUtils.GetBulletPropertyModifyByTag(OwnerWorld, ownerEntityId, bulletTags, BulletExtraScaleRaisePercent, EPropertyEnum.BulletExtraScaleRaisePercent);
		BulletExtraScaleLimitation = GamePlayStaticUtils.GetBulletPropertyModifyByTag(OwnerWorld, ownerEntityId, bulletTags, BulletExtraScaleLimitation, EPropertyEnum.BulletExtraScaleLimitation);
		BulletExtraScaleLimitationRaisePercent = GamePlayStaticUtils.GetBulletPropertyModifyByTag(OwnerWorld, ownerEntityId, bulletTags, BulletExtraScaleLimitationRaisePercent, EPropertyEnum.BulletExtraScaleLimitationRaisePercent);
		BulletExtraTickScale = GamePlayStaticUtils.GetBulletPropertyModifyByTag(OwnerWorld, ownerEntityId, bulletTags, BulletExtraTickScale, EPropertyEnum.BulletExtraTickScale);
		BulletExtraTickScaleRaisePercent = GamePlayStaticUtils.GetBulletPropertyModifyByTag(OwnerWorld, ownerEntityId, bulletTags, BulletExtraTickScaleRaisePercent, EPropertyEnum.BulletExtraTickScaleRaisePercent);
		BulletScale = AttributeCalculation(BulletScale, BulletExtraScale, BulletExtraScaleRaisePercent);
		BulletScaleMax = LimitingValueOfAttributeCalculation(BulletScale, BulletExtraScaleLimitation, BulletExtraScaleLimitationRaisePercent);
		BulletExtraDuration = GamePlayStaticUtils.GetBulletPropertyModifyByTag(OwnerWorld, ownerEntityId, bulletTags, BulletExtraDuration, EPropertyEnum.BulletExtraDuration);
		BulletExtraDurationRaisePercent = GamePlayStaticUtils.GetBulletPropertyModifyByTag(OwnerWorld, ownerEntityId, bulletTags, BulletExtraDurationRaisePercent, EPropertyEnum.BulletExtraDurationRaisePercent);
		BulletExtraDurationLimitation = GamePlayStaticUtils.GetBulletPropertyModifyByTag(OwnerWorld, ownerEntityId, bulletTags, BulletExtraDurationLimitation, EPropertyEnum.BulletExtraDurationLimitation);
		BulletExtraDurationLimitationRaisePercent = GamePlayStaticUtils.GetBulletPropertyModifyByTag(OwnerWorld, ownerEntityId, bulletTags, BulletExtraDurationLimitationRaisePercent, EPropertyEnum.BulletExtraDurationLimitationRaisePercent);
		BulletExtraTickDuration = GamePlayStaticUtils.GetBulletPropertyModifyByTag(OwnerWorld, ownerEntityId, bulletTags, BulletExtraTickDuration, EPropertyEnum.BulletExtraTickDuration);
		BulletExtraTickDurationRaisePercent = GamePlayStaticUtils.GetBulletPropertyModifyByTag(OwnerWorld, ownerEntityId, bulletTags, BulletExtraTickDurationRaisePercent, EPropertyEnum.BulletExtraTickDurationRaisePercent);
		BulletExtraSpeedLimitation = GamePlayStaticUtils.GetBulletPropertyModifyByTag(OwnerWorld, ownerEntityId, bulletTags, BulletExtraSpeedLimitation, EPropertyEnum.BulletExtraSpeedLimitation);
		BulletExtraSpeedLimitationRaisePercent = GamePlayStaticUtils.GetBulletPropertyModifyByTag(OwnerWorld, ownerEntityId, bulletTags, BulletExtraSpeedLimitationRaisePercent, EPropertyEnum.BulletExtraSpeedLimitationRaisePercent);
		BulletExtraSpeed = GamePlayStaticUtils.GetBulletPropertyModifyByTag(OwnerWorld, ownerEntityId, bulletTags, BulletExtraSpeed, EPropertyEnum.BulletExtraSpeed);
		BulletExtraSpeedRaisePercent = GamePlayStaticUtils.GetBulletPropertyModifyByTag(OwnerWorld, ownerEntityId, bulletTags, BulletExtraSpeedRaisePercent, EPropertyEnum.BulletExtraSpeedRaisePercent);
		BulletExtraTickSpeed = GamePlayStaticUtils.GetBulletPropertyModifyByTag(OwnerWorld, ownerEntityId, bulletTags, BulletExtraTickSpeed, EPropertyEnum.BulletExtraTickSpeed);
		BulletExtraTickSpeedRaisePercent = GamePlayStaticUtils.GetBulletPropertyModifyByTag(OwnerWorld, ownerEntityId, bulletTags, BulletExtraTickSpeedRaisePercent, EPropertyEnum.BulletExtraTickSpeedRaisePercent);
	}

	protected virtual void OnInit(Entity bulletEntity)
	{
	}

	protected virtual void DynamicChangeBulletModelAndEffectScale(Entity bulletEntity)
	{
		BulletModelDataComponent component = bulletEntity.GetComponent<BulletModelDataComponent, Game>();
		BulletDataComponent component2 = bulletEntity.GetComponent<BulletDataComponent, Game>();
		if (component2 != null && component != null)
		{
			ref BulletDynamicParams dynParam = ref component2.DynParam;
			BulletScale = AttributeCalculationByTick(BulletScale, BulletExtraTickScale, BulletExtraTickScaleRaisePercent);
			BulletScale = math.min(BulletScale, BulletScaleMax);
			if (dynParam.TotalVariation == 0f)
			{
				dynParam.TotalVariation = BulletScale;
			}
			else
			{
				BulletScale = dynParam.TotalVariation;
			}
			if (dynParam.ScaleX == 0f)
			{
				dynParam.ScaleX = component.Model.Width.x;
			}
			if (dynParam.ScaleY == 0f)
			{
				dynParam.ScaleY = component.Model.Width.y;
			}
			if (dynParam.ScaleZ == 0f)
			{
				dynParam.ScaleZ = component.Model.Width.z;
			}
			if (dynParam.TotalVariation < BulletScaleMax)
			{
				dynParam.TotalVariation = AttributeCalculationByTick(dynParam.TotalVariation, BulletExtraTickScale, BulletExtraTickScaleRaisePercent);
			}
			else
			{
				dynParam.TotalVariation = BulletScaleMax;
			}
			component.Model.Width.x = dynParam.ScaleX * dynParam.TotalVariation;
			component.Model.Width.y = dynParam.ScaleY * dynParam.TotalVariation;
			component.Model.Width.z = dynParam.ScaleZ * dynParam.TotalVariation;
		}
	}

	protected abstract void OnReset();

	public void Init(Entity bulletEntity, List<int> bulletTags, ref BulletModel bulletModel, World world)
	{
		if (bulletEntity != null)
		{
			BulletEntityId = bulletEntity.ID;
			OwnerWorld = world;
			BDSource = bulletModel.BDSource;
			BaseInit(bulletEntity, bulletTags);
			OnInit(bulletEntity);
		}
	}

	protected void BulletApplyDamage(Entity bulletBase, ImpactInfo impactInfo, uint targetEntityID, BulletDataComponent bulletData, BulletModelDataComponent modelData, float damageNum, bool isUpdateDamagedTime, EDamageAttributeMarkers damageAttributeMarkers = EDamageAttributeMarkers.Normal, float distanceAttenuationCoeff = 1f)
	{
		if (!(damageNum <= 0.001f))
		{
			int ownerTeamId = bulletData.OwnerTeamId;
			ApplyPointDamageInfo applyPointDamageInfo = ApplyPointDamageInfo.SpawnNew_ApplyPointDamageInfo(impactInfo, targetEntityID, bulletData.OwnerEntityId, damageNum, EDamageWay.EntityBullet, bulletBase.ID, -1, ownerTeamId, 0u, damageAttributeMarkers, EDamageType.Direct, modelData.bulletModelBehavior.bulletAttribute.DamageTags, bulletData.FireIndex, bulletData.Position, bulletData.BulletId, distanceAttenuationCoeff, bulletData.BulletId, BDSource);
			applyPointDamageInfo.WeaponEntityId = bulletData.CasterEntityId;
			GamePlayStaticUtils.ApplyDamageTo(OwnerWorld, applyPointDamageInfo);
			if (isUpdateDamagedTime)
			{
				bulletData.UpdateDamagedTime(targetEntityID, OwnerWorld.CommandFrameTime, EBulletIgnoreCheckType.Damage);
			}
		}
	}

	public void Reset()
	{
		BulletEntityId = 0u;
		OwnerWorld = null;
		BDSource = default;
		BulletScale = 1f;
		BulletScaleMax = 0f;
		BulletExtraScale = 0f;
		BulletExtraScaleRaisePercent = 0f;
		BulletExtraScaleLimitation = 0f;
		BulletExtraScaleLimitationRaisePercent = 0f;
		BulletExtraTickScale = 0f;
		BulletExtraTickScaleRaisePercent = 0f;
		Duration = 0f;
		MaxDuration = 0f;
		BulletExtraDuration = 0f;
		BulletExtraDurationRaisePercent = 0f;
		BulletExtraDurationLimitation = 0f;
		BulletExtraDurationLimitationRaisePercent = 0f;
		BulletExtraTickDuration = 0f;
		BulletExtraTickDurationRaisePercent = 0f;
		MoveSpeed = 0f;
		MaxMoveSpeed = 0f;
		BulletExtraSpeedLimitation = 0f;
		BulletExtraSpeedLimitationRaisePercent = 0f;
		BulletExtraSpeed = 0f;
		BulletExtraSpeedRaisePercent = 0f;
		BulletExtraTickSpeed = 0f;
		BulletExtraTickSpeedRaisePercent = 0f;
		OnReset();
	}

	protected float AttributeCalculation(float baseAttribute, float extraAttribute, float extraAttributePercent)
	{
		baseAttribute *= 1f + extraAttributePercent;
		baseAttribute += extraAttribute;
		return baseAttribute;
	}

	protected float AttributeCalculationByTick(float baseAttribute, float extraAttributeTick, float extraAttributePercentTick)
	{
		baseAttribute *= 1f + extraAttributePercentTick;
		baseAttribute += extraAttributeTick;
		return baseAttribute;
	}

	protected float LimitingValueOfAttributeCalculation(float baseAttribute, float extraAttributeLimitation, float extraAttributePercentLimitation)
	{
		baseAttribute *= 1f + extraAttributePercentLimitation;
		baseAttribute += extraAttributeLimitation;
		return baseAttribute;
	}
}
