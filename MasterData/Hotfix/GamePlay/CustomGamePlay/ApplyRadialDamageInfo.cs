using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public class ApplyRadialDamageInfo : ApplyDamageInfo
{
	public float3 RadialCenterPoint;

	public float3 HitPos;

	public override void InitByDamageReq(ref TakeDamageReq takeDamageReq)
	{
		FTakeDamageReq takeDamageReqStruct = takeDamageReq.TakeDamageReqStruct;
		TargetEntityID = takeDamageReqStruct.DamageToEntityId;
		CasterEntityID = takeDamageReqStruct.DamageFromEntityId;
		DamageNum = takeDamageReqStruct.DamageHp;
		RadialCenterPoint = takeDamageReqStruct.SourcePos;
		HitPos = takeDamageReqStruct.HitPos;
		DamageAttributeMark = takeDamageReqStruct.DamageAttributeMark;
		DamageType = takeDamageReqStruct.DamageType;
		CasterCamp = takeDamageReqStruct.CasterCamp;
		DamageStartPosition = takeDamageReqStruct.DamageStartPosition;
		HitTypeMask = takeDamageReqStruct.HitTypeMask;
		DamageInfoMaskValue = takeDamageReqStruct.DamageInfoMaskValue;
		DistanceAttenuationCoeff = takeDamageReqStruct.DistanceAttenuationCoeff;
		BulletId = takeDamageReqStruct.BulletId;
		BDSource = takeDamageReqStruct.BDSource;
		if (takeDamageReq.DamageTags != null && takeDamageReq.DamageTags.Count > 0)
		{
			DamageTags = CollectionPool<List<int>, int>.Get();
			DamageTags.AddRange(takeDamageReq.DamageTags);
		}
		WeaponOverheatMulti = takeDamageReqStruct.MultiOverheat;
		WeaponChargeMulti = takeDamageReqStruct.MultiCharge;
		WeaponEnergyMulti = takeDamageReqStruct.MultiEnergy;
		WeaponInitDamage = takeDamageReqStruct.WeaponInitDamage;
		FireIndex = takeDamageReqStruct.FireIndex;
		FireTokenIndex = takeDamageReqStruct.FireTokenIndex;
	}

	public override void InitByTakeDamageNotify(ref TakeDamageNotify takeDamageNotify)
	{
		FTakeDamageNotify takeDamageNotifyStruct = takeDamageNotify.takeDamageNotifyStruct;
		TargetEntityID = takeDamageNotifyStruct.DamagedToEntityId;
		CasterEntityID = takeDamageNotifyStruct.DamagedFromEntityId;
		DamageNum = FDamageNumNet.GetDamageNumStruct(takeDamageNotifyStruct.DamageHpNet);
		IsDamageKillEntity = takeDamageNotifyStruct.IsKillEntity;
		RadialCenterPoint = takeDamageNotifyStruct.SourcePos;
		HitPos = takeDamageNotifyStruct.HitPos;
		DamageAttributeMark = takeDamageNotifyStruct.DamageAttributeMark;
		DamageType = takeDamageNotifyStruct.DamageType;
		CasterCamp = takeDamageNotifyStruct.CasterCamp;
		DamageStartPosition = takeDamageNotifyStruct.DamageStartPosition;
		HitTypeMask = takeDamageNotifyStruct.HitTypeMask;
		DamageInfoMaskValue = takeDamageNotifyStruct.DamageInfoMaskValue;
		DistanceAttenuationCoeff = takeDamageNotifyStruct.DistanceAttenuationCoeff;
		BulletId = takeDamageNotifyStruct.BulletId;
		BDSource = takeDamageNotifyStruct.BDSource;
		FireIndex = takeDamageNotifyStruct.FireIndex;
		FireTokenIndex = takeDamageNotifyStruct.FireTokenIndex;
		if (takeDamageNotify.DamageTags != null && takeDamageNotify.DamageTags.Count > 0)
		{
			DamageTags = CollectionPool<List<int>, int>.Get();
			DamageTags.AddRange(takeDamageNotify.DamageTags);
		}
	}

	private void Init(uint targetEntityID, uint casterEntityID, float damageNum, float3 radialCenterPoint, float3 hitPos, int casterCamp, EDamageAttributeMarkers damageAttributeMark = EDamageAttributeMarkers.Normal, EDamageType damageType = EDamageType.Direct, EDamageWay damageWay = EDamageWay.None, List<int>? damageTags = null, int fireIndex = -1, float3 damageStartPosition = default(float3), uint damageWayEntityId = 0u, int damageWayConfigId = 0, BDSource BDSource = default(BDSource))
	{
		TargetEntityID = targetEntityID;
		CasterEntityID = casterEntityID;
		DamageNum = damageNum;
		IsDamageKillEntity = false;
		RadialCenterPoint = radialCenterPoint;
		HitPos = hitPos;
		DamageAttributeMark = damageAttributeMark;
		DamageType = damageType;
		CasterCamp = casterCamp;
		FireTokenIndex = fireIndex;
		DamageStartPosition = damageStartPosition;
		IsWeakDamage = false;
		DamageWayEntityId = damageWayEntityId;
		DamageWayConfigId = damageWayConfigId;
		DamageWay = damageWay;
		base.BDSource = BDSource;
		if (damageTags != null && damageTags.Count > 0)
		{
			DamageTags = CollectionPool<List<int>, int>.Get();
			DamageTags.AddRange(damageTags);
		}
	}

	public static ApplyRadialDamageInfo SpawnNew_ApplyRadialDamageInfo(uint targetEntityID, uint casterEntityID, float damageNum, float3 radialCenterPoint, float3 hitPos, int fireTokenIndex, int casterCamp = 0, EDamageAttributeMarkers damageAttributeMark = EDamageAttributeMarkers.Normal, EDamageType damageType = EDamageType.Direct, EDamageWay damageWay = EDamageWay.None, List<int>? damageTags = null, int fireIndex = -1, float3 damageStartPosition = default(float3), uint damageWayEntityId = 0u, int damageWayConfigId = 0, BDSource BDSource = default(BDSource))
	{
		ApplyRadialDamageInfo oneObject = CommonObjectPool.Instance().GetOneObject<ApplyRadialDamageInfo>();
		oneObject.Init(targetEntityID, casterEntityID, damageNum, radialCenterPoint, hitPos, casterCamp, damageAttributeMark, damageType, damageWay, damageTags, fireIndex, damageStartPosition, damageWayEntityId, damageWayConfigId, BDSource);
		return oneObject;
	}

	public static void ApplyDamageByID(World world, uint targetEntityID, uint casterEntityID, NormalDamageBehavior damageBehavior, int damageCfgID = 0, float3 radialCenterPoint = default(float3), BDSource BDSource = default(BDSource))
	{
		Entity entity = world.GetEntity(targetEntityID);
		if (entity != null)
		{
			float3 logicPos = entity.GetComponent<BaseCombatActorComponent>().BaseCombatActor.GetLogicPos();
			ApplyRadialDamageInfo oneObject = CommonObjectPool.Instance().GetOneObject<ApplyRadialDamageInfo>();
			int teamId = (int)TeamUtils.GetGenericTeamId(world, casterEntityID).TeamId;
			oneObject.Init(targetEntityID, casterEntityID, teamId, damageBehavior, BDSource);
			oneObject.DamageCfgID = damageCfgID;
			oneObject.HitPos = logicPos;
			oneObject.RadialCenterPoint = radialCenterPoint;
			GamePlayStaticUtils.ApplyDamageTo(world, oneObject);
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		RadialCenterPoint = float3.zero;
		HitPos = float3.zero;
	}

	public override ApplyDamageInfo CopyOne()
	{
		ApplyRadialDamageInfo oneObject = CommonObjectPool.Instance().GetOneObject<ApplyRadialDamageInfo>();
		oneObject.CopyFrom(this);
		return oneObject;
	}

	protected override void CopyFrom(ApplyDamageInfo src)
	{
		base.CopyFrom(src);
		ApplyRadialDamageInfo applyRadialDamageInfo = src as ApplyRadialDamageInfo;
		RadialCenterPoint = applyRadialDamageInfo.RadialCenterPoint;
		HitPos = applyRadialDamageInfo.HitPos;
	}
}
