using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[BulletBenchMarkBehaviorType(EBulletBenchMarkBehaviorType.ApplyDamage, 10)]
public class BulletApplyDamageBehavior : BulletBenchMarkBehaviorBase
{
	public bool IsMaxHealthPercentDamage;

	public float HealthPercent;

	public bool IsRealDamage;

	public float MinDamageBetTime;

	public override void AnalysisParam(Entity bulletEntity, List<int> paramA, List<int> paramB, List<int> paramC, List<int> paramD, BulletModelBehavior bulletModelBehavior, ref BulletModel bulletModel, ref BulletSpawnParameterStruct bulletSpawnParameterStruct)
	{
		IsMaxHealthPercentDamage = paramA.GetByIndex(0) == 1;
		if (IsMaxHealthPercentDamage)
		{
			HealthPercent = paramA.GetByIndex(1);
		}
		IsRealDamage = paramA.Count >= 3 && paramA.GetByIndex(2) == 1;
		MinDamageBetTime = ((paramA.Count >= 4) ? ((float)paramA[3] / 1000f) : 0f);
	}

	protected override void OnReset()
	{
		IsMaxHealthPercentDamage = false;
		HealthPercent = 0f;
	}

	public override void OnDoExecute(EBulletBehaviorType bulletBehaviorType)
	{
		Entity entity = OwnerWorld.GetEntity(BulletEntityId);
		BulletDataComponent component = entity.GetComponent<BulletDataComponent, Game>();
		BulletModelDataComponent component2 = entity.GetComponent<BulletModelDataComponent, Game>();
		if (component.hitResultList.Count == 0)
		{
			return;
		}
		ImpactInfo impactInfo = component.hitResultList[0];
		Entity entity2 = OwnerWorld.GetEntity(impactInfo.HitEntityId);
		int materialId = (int)impactInfo.materialId;
		int hitMaterialEffectID = component2.Model.HitMaterialEffectID;
		TbPhysicsMaterialEffectConfig tbPhysicsMaterialEffectConfig = OwnerWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbPhysicsMaterialEffectConfig;
		if (tbPhysicsMaterialEffectConfig.DataMap.ContainsKey(hitMaterialEffectID) && tbPhysicsMaterialEffectConfig.DataMap[hitMaterialEffectID].MaterialAudioIDMap.TryGetValue(materialId, out var value))
		{
			AudioUtil.GetAudioService(OwnerWorld).PostEvent(OwnerWorld, value, impactInfo.HitLocation);
		}
		float commandFrameTime = OwnerWorld.CommandFrameTime;
		if (entity2 == null || !entity2.HasTag(36) || !component.CheckCanDamage(entity2.ID, commandFrameTime, MinDamageBetTime, EBulletIgnoreCheckType.Damage))
		{
			return;
		}
		if (OwnerWorld.IsRunningClient())
		{
			if (BulletUtil.IsBulletAutonomous(OwnerWorld, entity))
			{
				NormalOnHit(component, entity, component2);
			}
		}
		else
		{
			NormalOnHit(component, entity, component2);
		}
	}

	private void NormalOnHit(BulletDataComponent bulletData, Entity bulletBase, BulletModelDataComponent modelData)
	{
		ImpactInfo impactInfo = bulletData.hitResultList[0];
		Entity entity = OwnerWorld.GetEntity(bulletData.hitResultList[0].HitEntityId);
		float accumulateDistance = bulletData.AccumulateDistance;
		accumulateDistance = ((!(impactInfo.Distance > 0.01f)) ? (accumulateDistance + 0.01f) : (accumulateDistance + math.distance(bulletData.LastPosition, bulletData.hitResultList[0].HitLocation)));
		float rankedDamage = modelData.Model.RankedDamage;
		float attenuationCoefficient = 1f;
		if (!IsMaxHealthPercentDamage)
		{
			rankedDamage = CalDamageByDistance(bulletBase, modelData.Model.RankedDamage, accumulateDistance, out attenuationCoefficient);
		}
		else
		{
			rankedDamage = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, bulletData.hitResultList[0].HitEntityId, EPropertyEnum.MaxHealth) * (HealthPercent / 1000f);
			rankedDamage = modelData.Model.RankFactor.Modify(rankedDamage);
		}
		EDamageAttributeMarkers damageAttributeMarkers = EDamageAttributeMarkers.Normal;
		if (IsRealDamage)
		{
			damageAttributeMarkers = EDamageAttributeMarkers.RealDamage;
		}
		BulletApplyDamage(bulletBase, impactInfo, entity.ID, bulletData, modelData, rankedDamage, isUpdateDamagedTime: true, damageAttributeMarkers, attenuationCoefficient);
		PassiveSkillUtils.DoCommand(OwnerWorld, entity.ID, bulletData.OwnerEntityId, CommandID.EOnBulletHit);
	}

	private static float CalDamageByDistance(Entity bulletEntity, float damageNum, float realDistance, out float attenuationCoefficient)
	{
		attenuationCoefficient = 1f;
		BulletDataComponent component = bulletEntity.GetComponent<BulletDataComponent, Game>();
		BulletModelDataComponent component2 = bulletEntity.GetComponent<BulletModelDataComponent, Game>();
		if (component == null || component2 == null)
		{
			return damageNum;
		}
		for (int i = 0; i < component2.bulletModelBehavior.bulletAttribute.DistanceAttenuationCoefficients.Count; i++)
		{
			FBulletDistanceAttenuationCoefficient fBulletDistanceAttenuationCoefficient = component2.bulletModelBehavior.bulletAttribute.DistanceAttenuationCoefficients[i];
			if (realDistance < fBulletDistanceAttenuationCoefficient.DistanceInterval.y && realDistance > fBulletDistanceAttenuationCoefficient.DistanceInterval.x)
			{
				damageNum *= fBulletDistanceAttenuationCoefficient.AttenuationCoefficient;
				attenuationCoefficient = fBulletDistanceAttenuationCoefficient.AttenuationCoefficient;
				return damageNum;
			}
		}
		return damageNum;
	}
}
