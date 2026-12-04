using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

public class ApplyPointDamageInfo : ApplyDamageInfo
{
	public EHitGroup HitGroup;

	public float3 HitSourcePos;

	public float3 HitNormal;

	public float3 HitPos;

	public float3 SourcePos;

	public uint WeaponEntityId;

	public float3 HitFromDir => math.normalizesafe(SourcePos - HitPos, float3.forward);

	public override void InitByDamageReq(ref TakeDamageReq takeDamageReq)
	{
		TargetEntityID = takeDamageReq.TakeDamageReqStruct.DamageToEntityId;
		CasterEntityID = takeDamageReq.TakeDamageReqStruct.DamageFromEntityId;
		DamageNum = takeDamageReq.TakeDamageReqStruct.DamageHp;
		HitGroup = takeDamageReq.TakeDamageReqStruct.HitGroup;
		HitSourcePos = takeDamageReq.TakeDamageReqStruct.HitSourcePos;
		HitNormal = takeDamageReq.TakeDamageReqStruct.HitNormal;
		HitPos = takeDamageReq.TakeDamageReqStruct.HitPos;
		SourcePos = takeDamageReq.TakeDamageReqStruct.SourcePos;
		WeaponEntityId = takeDamageReq.TakeDamageReqStruct.WeaponID;
		HitTypeMask = takeDamageReq.TakeDamageReqStruct.HitTypeMask;
		HitBodyPartID = takeDamageReq.TakeDamageReqStruct.HitBodyPartID;
		DamageAttributeMark = takeDamageReq.TakeDamageReqStruct.DamageAttributeMark;
		DamageType = takeDamageReq.TakeDamageReqStruct.DamageType;
		DamageWay = takeDamageReq.TakeDamageReqStruct.DamageWay;
		DamageWayEntityId = takeDamageReq.TakeDamageReqStruct.DamageWayEntityId;
		DamageWayConfigId = takeDamageReq.TakeDamageReqStruct.DamageWayConfigId;
		CasterCamp = takeDamageReq.TakeDamageReqStruct.CasterCamp;
		FireTokenIndex = takeDamageReq.TakeDamageReqStruct.FireTokenIndex;
		DamageStartPosition = takeDamageReq.TakeDamageReqStruct.DamageStartPosition;
		DamageInfoMaskValue = takeDamageReq.TakeDamageReqStruct.DamageInfoMaskValue;
		DistanceAttenuationCoeff = takeDamageReq.TakeDamageReqStruct.DistanceAttenuationCoeff;
		BulletId = takeDamageReq.TakeDamageReqStruct.BulletId;
		BDSource = takeDamageReq.TakeDamageReqStruct.BDSource;
		if (takeDamageReq.DamageTags != null && takeDamageReq.DamageTags.Count > 0)
		{
			DamageTags = CollectionPool<List<int>, int>.Get();
			DamageTags.AddRange(takeDamageReq.DamageTags);
		}
		WeaponOverheatMulti = takeDamageReq.TakeDamageReqStruct.MultiOverheat;
		WeaponChargeMulti = takeDamageReq.TakeDamageReqStruct.MultiCharge;
		WeaponEnergyMulti = takeDamageReq.TakeDamageReqStruct.MultiEnergy;
		WeaponInitDamage = takeDamageReq.TakeDamageReqStruct.WeaponInitDamage;
	}

	public override void InitByTakeDamageNotify(ref TakeDamageNotify takeDamageNotify)
	{
		TargetEntityID = takeDamageNotify.takeDamageNotifyStruct.DamagedToEntityId;
		CasterEntityID = takeDamageNotify.takeDamageNotifyStruct.DamagedFromEntityId;
		DamageNum = FDamageNumNet.GetDamageNumStruct(takeDamageNotify.takeDamageNotifyStruct.DamageHpNet);
		IsDamageKillEntity = takeDamageNotify.takeDamageNotifyStruct.IsKillEntity;
		HitGroup = takeDamageNotify.takeDamageNotifyStruct.HitGroup;
		HitSourcePos = takeDamageNotify.takeDamageNotifyStruct.HitSourcePos;
		HitNormal = takeDamageNotify.takeDamageNotifyStruct.HitNormal;
		HitPos = takeDamageNotify.takeDamageNotifyStruct.HitPos;
		SourcePos = takeDamageNotify.takeDamageNotifyStruct.SourcePos;
		WeaponEntityId = takeDamageNotify.takeDamageNotifyStruct.WeaponID;
		HitTypeMask = takeDamageNotify.takeDamageNotifyStruct.HitTypeMask;
		HitBodyPartID = takeDamageNotify.takeDamageNotifyStruct.HitBodyPartID;
		DamageAttributeMark = takeDamageNotify.takeDamageNotifyStruct.DamageAttributeMark;
		DamageType = takeDamageNotify.takeDamageNotifyStruct.DamageType;
		DamageWay = takeDamageNotify.takeDamageNotifyStruct.DamageWay;
		DamageWayEntityId = takeDamageNotify.takeDamageNotifyStruct.DamageWayEntityId;
		CasterCamp = takeDamageNotify.takeDamageNotifyStruct.CasterCamp;
		DamageStartPosition = takeDamageNotify.takeDamageNotifyStruct.DamageStartPosition;
		IsCanKillEntity = takeDamageNotify.takeDamageNotifyStruct.IsCanKillEntity;
		DamageInfoMaskValue = takeDamageNotify.takeDamageNotifyStruct.DamageInfoMaskValue;
		DistanceAttenuationCoeff = takeDamageNotify.takeDamageNotifyStruct.DistanceAttenuationCoeff;
		BulletId = takeDamageNotify.takeDamageNotifyStruct.BulletId;
		BDSource = takeDamageNotify.takeDamageNotifyStruct.BDSource;
		FireIndex = takeDamageNotify.takeDamageNotifyStruct.FireIndex;
		FireTokenIndex = takeDamageNotify.takeDamageNotifyStruct.FireTokenIndex;
		if (takeDamageNotify.DamageTags != null && takeDamageNotify.DamageTags.Count > 0)
		{
			DamageTags = CollectionPool<List<int>, int>.Get();
			DamageTags.AddRange(takeDamageNotify.DamageTags);
		}
	}

	private void Init(ImpactInfo impactInfo, uint targetEntityID, uint casterEntityID, float damageNum, EDamageWay damageWay, uint damageWayEntityId, int fireTokenIndex, int casterCamp = 0, uint weaponEntityId = 0u, EDamageAttributeMarkers damageAttributeMark = EDamageAttributeMarkers.Normal, EDamageType damageType = EDamageType.Direct, List<int>? damageTags = null, int fireIndex = -1, float3 damageStartPosition = default(float3), int damageWayConfigId = 0, float distanceAttenuationCoeff = 1f, int bulletId = -1, BDSource BDSource = default(BDSource), float multiOverheat = 1f, float multiCharge = 1f, float multiEnergy = 1f, float weaponInitDamage = 0f)
	{
		CasterEntityID = casterEntityID;
		TargetEntityID = targetEntityID;
		DamageNum = damageNum;
		IsDamageKillEntity = false;
		HitGroup = impactInfo.HitGroup;
		HitSourcePos = impactInfo.HitObjPosition;
		HitNormal = impactInfo.HitNormal;
		HitPos = impactInfo.HitLocation;
		SourcePos = impactInfo.StartPosition;
		WeaponEntityId = weaponEntityId;
		HitTypeMask = impactInfo.HitTypeMask;
		HitBodyPartID = impactInfo.HitBodyPartID;
		DamageAttributeMark = damageAttributeMark;
		DamageType = damageType;
		DamageWay = damageWay;
		DamageWayEntityId = damageWayEntityId;
		FireIndex = fireIndex;
		FireTokenIndex = fireTokenIndex;
		CasterCamp = casterCamp;
		DamageStartPosition = damageStartPosition;
		DamageWayConfigId = damageWayConfigId;
		IsWeakDamage = false;
		base.BDSource = BDSource;
		if (damageTags != null && damageTags.Count > 0)
		{
			DamageTags = CollectionPool<List<int>, int>.Get();
			DamageTags.AddRange(damageTags);
		}
		DistanceAttenuationCoeff = distanceAttenuationCoeff;
		BulletId = bulletId;
		IsAlreadyPenetrated = impactInfo.bAlreadyPenetrated;
		WeaponOverheatMulti = multiOverheat;
		WeaponChargeMulti = multiCharge;
		WeaponEnergyMulti = multiEnergy;
		WeaponInitDamage = weaponInitDamage;
	}

	public static ApplyPointDamageInfo SpawnNew_ApplyPointDamageInfo(ImpactInfo impactInfo, uint targetEntityID, uint casterEntityID, float damageNum, EDamageWay damageWay, uint damageWayEntityId, int fireTokenIndex, int casterCamp = 0, uint weaponEntityId = 0u, EDamageAttributeMarkers damageAttributeMark = EDamageAttributeMarkers.Normal, EDamageType damageType = EDamageType.Direct, List<int>? damageTags = null, int fireIndex = -1, float3 damageStartPosition = default(float3), int damageWayConfigId = 0, float distanceAttenuationCoeff = 1f, int bulletId = -1, BDSource BDSource = default(BDSource), float multiOverheat = 1f, float multiCharge = 1f, float multiEnergy = 1f, float weaponInitDamage = 0f)
	{
		ApplyPointDamageInfo oneObject = CommonObjectPool.Instance().GetOneObject<ApplyPointDamageInfo>();
		oneObject.Init(impactInfo, targetEntityID, casterEntityID, damageNum, damageWay, damageWayEntityId, fireTokenIndex, casterCamp, weaponEntityId, damageAttributeMark, damageType, damageTags, fireIndex, damageStartPosition, damageWayConfigId, distanceAttenuationCoeff, bulletId, BDSource, multiOverheat, multiCharge, multiEnergy, weaponInitDamage);
		return oneObject;
	}

	public override void OnReset()
	{
		base.OnReset();
		HitGroup = EHitGroup.Belly;
		HitSourcePos = float3.zero;
		HitNormal = float3.zero;
		HitPos = float3.zero;
		SourcePos = float3.zero;
		WeaponEntityId = 0u;
	}

	public override ApplyDamageInfo CopyOne()
	{
		ApplyPointDamageInfo oneObject = CommonObjectPool.Instance().GetOneObject<ApplyPointDamageInfo>();
		oneObject.CopyFrom(this);
		return oneObject;
	}

	protected override void CopyFrom(ApplyDamageInfo src)
	{
		base.CopyFrom(src);
		if (src is ApplyPointDamageInfo applyPointDamageInfo)
		{
			HitGroup = applyPointDamageInfo.HitGroup;
			HitSourcePos = applyPointDamageInfo.HitSourcePos;
			HitNormal = applyPointDamageInfo.HitNormal;
			HitPos = applyPointDamageInfo.HitPos;
			SourcePos = applyPointDamageInfo.SourcePos;
			WeaponEntityId = applyPointDamageInfo.WeaponEntityId;
		}
	}
}
