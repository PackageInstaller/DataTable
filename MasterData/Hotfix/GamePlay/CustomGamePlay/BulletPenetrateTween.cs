using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[BulletBehaviorType(EBulletBehaviorType.EBulletOnTween, 9, 10)]
public class BulletPenetrateTween : BulletTweenBehaviorBase
{
	public bool IsRepeatedInjury;

	public int PenetrateLayerNum = -1;

	public float PenetrateAdjustmentRate = 1f;

	public List<int> IgnoreEntityTag;

	public bool IgnoreAll;

	public float CollisionIgnoreTime = 99999f;

	public bool DestroyOnEnvironment;

	private GamePlayTagContainerCfg _tempGamePlayTagContainerCfg;

	public override void AnalysisParam(Entity bulletEntity, List<int> paramA, List<int> paramB, List<int> paramC, List<int> paramD, BulletModelBehavior bulletModelBehavior, ref BulletModel bulletModel, ref BulletSpawnParameterStruct bulletSpawnParameterStruct)
	{
		List<int> bulletTags = bulletModelBehavior.bulletAttribute.BulletTags;
		IgnoreEntityTag = paramA;
		IgnoreAll = IgnoreEntityTag.Count == 0;
		IsRepeatedInjury = paramB.GetByIndex(0) == 1;
		PenetrateLayerNum = paramB.GetByIndex(1);
		PenetrateAdjustmentRate = (float)paramB.GetByIndex(2) / 1000f;
		CollisionIgnoreTime = ((paramB.GetByIndex(3) != 0) ? ((float)paramB.GetByIndex(3) / 1000f) : 99999f);
		DestroyOnEnvironment = paramB.GetByIndex(4) > 0;
		if (PenetrateLayerNum == -1)
		{
			PenetrateLayerNum = 999999;
		}
		if (_tempGamePlayTagContainerCfg == null)
		{
			_tempGamePlayTagContainerCfg = CommonObjectPool.Instance().GetOneObject<GamePlayTagContainerCfg>();
		}
		_tempGamePlayTagContainerCfg.Reset();
		_tempGamePlayTagContainerCfg.AddTagListToContainer(OwnerWorld, bulletTags);
		BulletDataComponent component = bulletEntity.GetComponent<BulletDataComponent, Game>();
		PenetrateLayerNum = (int)GamePlayStaticUtils.ApplyPropertyModifier(OwnerWorld, EPropertyEnum.BulletExtraPenetrationTimes, PenetrateLayerNum, component.OwnerEntityId, _tempGamePlayTagContainerCfg);
		PenetrateAdjustmentRate = GamePlayStaticUtils.ApplyPropertyModifier(OwnerWorld, EPropertyEnum.PenetrationDamageModifierRate, PenetrateAdjustmentRate, component.OwnerEntityId, _tempGamePlayTagContainerCfg);
		for (int i = 0; i < bulletModelBehavior.bulletAttribute.DistanceAttenuationCoefficients.Count; i++)
		{
			FBulletDistanceAttenuationCoefficient fBulletDistanceAttenuationCoefficient = bulletModelBehavior.bulletAttribute.DistanceAttenuationCoefficients[i];
			fBulletDistanceAttenuationCoefficient.AttenuationCoefficient *= PenetrateAdjustmentRate;
		}
	}

	protected override void OnReset()
	{
		IgnoreEntityTag = null;
		IgnoreAll = false;
		IsRepeatedInjury = false;
		PenetrateLayerNum = -1;
		PenetrateAdjustmentRate = 1f;
		CollisionIgnoreTime = 99999f;
		DestroyOnEnvironment = false;
		if (_tempGamePlayTagContainerCfg == null)
		{
			CommonObjectPool.Instance().RecycleToPool(ref _tempGamePlayTagContainerCfg);
		}
		_tempGamePlayTagContainerCfg = null;
	}

	public override FBulletOnHitResult DoPreOnHit()
	{
		Entity entity = OwnerWorld.GetEntity(BulletEntityId);
		BulletDataComponent component = entity.GetComponent<BulletDataComponent, Game>();
		BulletModelDataComponent component2 = entity.GetComponent<BulletModelDataComponent>();
		for (int i = 0; i < component.hitResultList.Count; i++)
		{
			ImpactInfo impactInfo = component.hitResultList[i];
			Entity entity2 = OwnerWorld.GetEntity(impactInfo.HitEntityId);
			if ((uint)impactInfo.HitEntityId == 0)
			{
				if (DestroyOnEnvironment)
				{
					PenetrateLayerNum = -1;
				}
				else
				{
					PenetrateLayerNum--;
				}
			}
			else if (entity2 != null)
			{
				if (IgnoreAll || entity2.HasAnyTags(IgnoreEntityTag))
				{
					component.UpdateCollisionIgnoreInfo(impactInfo.HitEntityId, OwnerWorld.CommandFrameTime, CollisionIgnoreTime);
					PenetrateLayerNum--;
				}
				else
				{
					PenetrateLayerNum = -1;
				}
			}
			if (IsRepeatedInjury && entity2 != null && component.CheckAlreadyDamaged(entity2.ID, EBulletIgnoreCheckType.Damage))
			{
				component.RemoveAlreadyDamageInfo(entity2.ID, EBulletIgnoreCheckType.Damage);
			}
			if (PenetrateLayerNum >= 0)
			{
				impactInfo.bAlreadyPenetrated = true;
			}
			float commandFrameTime = OwnerWorld.CommandFrameTime;
			if (entity2 != null && entity2.HasTag(36) && component.CheckCanDamage(entity2.ID, commandFrameTime, 0f, EBulletIgnoreCheckType.Damage) && BulletUtil.IsBulletAutonomous(OwnerWorld, entity))
			{
				ImpactInfo impactInfo2 = impactInfo;
				BulletApplyDamage(entity, impactInfo2, entity2.ID, component, component2, component2.Model.RankedDamage, !IsRepeatedInjury);
			}
			if (PenetrateLayerNum < 0)
			{
				break;
			}
		}
		component.DynParam.PenetrateLayerNum = PenetrateLayerNum;
		if (PenetrateLayerNum < 0)
		{
			return new FBulletOnHitResult
			{
				bIsNeedDestroyThisHit = true,
				bIsInterruptOnHit = false
			};
		}
		return new FBulletOnHitResult
		{
			bIsNeedDestroyThisHit = false,
			bIsInterruptOnHit = false
		};
	}

	public override float3 DoTween(out float3 notChangeDirectionDelta)
	{
		notChangeDirectionDelta = float3.zero;
		return float3.zero;
	}
}
