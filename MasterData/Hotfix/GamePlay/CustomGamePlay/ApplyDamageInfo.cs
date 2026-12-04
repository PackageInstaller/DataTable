using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public class ApplyDamageInfo : IResetable
{
	public uint TargetEntityID;

	public uint CasterEntityID;

	public FDamageNum DamageNum;

	public int HitTypeMask;

	public int HitBodyPartID;

	public EDamageAttributeMarkers DamageAttributeMark;

	public EDamageType DamageType;

	public List<int>? DamageTags;

	public EDamageWay DamageWay;

	public uint DamageWayEntityId;

	public int DamageWayConfigId;

	public uint HatredEntityID;

	public float DistanceAttenuationCoeff = 1f;

	public int BulletId;

	public int CasterCamp;

	public int FireIndex;

	public int FireTokenIndex;

	public float3 DamageStartPosition;

	public bool IsDamageKillEntity;

	public bool IsCanKillEntity;

	public bool IsWeakDamage;

	public int DamageCfgID;

	public BDSource BDSource;

	public bool isSameHitGroup;

	public bool IsConvertedElementDamage;

	public float ArmorApplyCoe = 1f;

	public float WeaponArmorApplyCoe = 1f;

	public float WeaponChargeMulti = 1f;

	public float WeaponOverheatMulti = 1f;

	public float WeaponEnergyMulti = 1f;

	public float WeaponInitDamage;

	public Dictionary<uint, float> BDRaiseValue;

	public static int kCriticalMaskValue = 2;

	public static int kArmorPiercingMaskValue = 4;

	public static int kDamageCorrectCoeHighMaskValue = 8;

	public static int kAlreadyPenetratedMaskValue = 16;

	public static int kZeroDamageMaskValue = 32;

	public static int kLargeDistanceAttenuationMaskValue = 64;

	public static int kLowFinalDamageMultiplierMaskValue = 128;

	public static int kArmorBrealMaskValue = 256;

	public static int kAntiCheatMaskValue = int.MinValue;

	public int DamageInfoMaskValue;

	public bool IsCritical
	{
		get
		{
			return Bitwise.GetBit(DamageInfoMaskValue, kCriticalMaskValue);
		}
		set
		{
			DamageInfoMaskValue = Bitwise.SetBit(DamageInfoMaskValue, kCriticalMaskValue, value);
		}
	}

	public bool DidBreakArmor
	{
		get
		{
			return Bitwise.GetBit(DamageInfoMaskValue, kArmorBrealMaskValue);
		}
		set
		{
			DamageInfoMaskValue = Bitwise.SetBit(DamageInfoMaskValue, kArmorBrealMaskValue, value);
		}
	}

	public bool HasArmorPiercing
	{
		get
		{
			return Bitwise.GetBit(DamageInfoMaskValue, kArmorPiercingMaskValue);
		}
		set
		{
			DamageInfoMaskValue = Bitwise.SetBit(DamageInfoMaskValue, kArmorPiercingMaskValue, value);
		}
	}

	public bool IsDamageCorrectCoeHigh => (float)DamageNum.DamageCorrectCoe > GameConfigManager.DamageConfig.DamageCorrectCoeHighValue;

	public bool IsAlreadyPenetrated
	{
		get
		{
			return Bitwise.GetBit(DamageInfoMaskValue, kAlreadyPenetratedMaskValue);
		}
		set
		{
			DamageInfoMaskValue = Bitwise.SetBit(DamageInfoMaskValue, kAlreadyPenetratedMaskValue, value);
		}
	}

	public bool IsZeroDamage => (float)DamageNum.TotalDamageNum == 0f;

	public bool IsLargeDistanceAttenuation => DistanceAttenuationCoeff <= GameConfigManager.DamageConfig.LargeDistanceAttenuationValue;

	public bool IsLowFinalDamageMultiplier => (float)DamageNum.WeaponDamageRate * (float)DamageNum.DamageCorrectCoe < GameConfigManager.DamageConfig.LowFinalDamageMultiplierValue;

	public bool IsAntiCheat
	{
		get
		{
			return Bitwise.GetBit(DamageInfoMaskValue, kAntiCheatMaskValue);
		}
		set
		{
			DamageInfoMaskValue = Bitwise.SetBit(DamageInfoMaskValue, kAntiCheatMaskValue, value);
		}
	}

	private void Init(uint targetEntityID, uint casterEntityID, float damageNum, EDamageWay damageWay, uint damageWayEntityId, int damageWayConfigId, int casterCamp, int fireTokenIndex, EDamageAttributeMarkers damageAttributeMark = EDamageAttributeMarkers.Normal, EDamageType damageType = EDamageType.Direct, List<int>? damageTags = null, int fireIndex = -1, float3 damageStartPosition = default(float3), BDSource BDSource = default(BDSource))
	{
		TargetEntityID = targetEntityID;
		CasterEntityID = casterEntityID;
		DamageNum = damageNum;
		HitTypeMask = 0;
		DamageCfgID = 0;
		HitBodyPartID = 0;
		IsDamageKillEntity = false;
		DamageAttributeMark = damageAttributeMark;
		DamageType = damageType;
		DamageWay = damageWay;
		DamageWayEntityId = damageWayEntityId;
		DamageWayConfigId = damageWayConfigId;
		CasterCamp = casterCamp;
		FireIndex = fireIndex;
		FireTokenIndex = fireTokenIndex;
		FireTokenIndex = fireTokenIndex;
		DamageStartPosition = damageStartPosition;
		IsWeakDamage = false;
		this.BDSource = BDSource;
		if (damageTags != null && damageTags.Count > 0)
		{
			DamageTags = CollectionPool<List<int>, int>.Get();
			DamageTags.AddRange(damageTags);
		}
		BDRaiseValue = CollectionPool<Dictionary<uint, float>, KeyValuePair<uint, float>>.Get();
	}

	public void RegisterBDDamageValue(BDSource BDSource, float value)
	{
		if (BDSource.BDSourceId == 0 || BDSource.SourceType != EBDSourceType.PassiveGroup)
		{
			return;
		}
		uint bDSourceId = BDSource.BDSourceId;
		if (bDSourceId != 0)
		{
			if (BDRaiseValue == null)
			{
				BDRaiseValue = CollectionPool<Dictionary<uint, float>, KeyValuePair<uint, float>>.Get();
			}
			if (!BDRaiseValue.ContainsKey(bDSourceId))
			{
				BDRaiseValue.Add(bDSourceId, 0f);
			}
			BDRaiseValue[bDSourceId] += value;
		}
	}

	protected void Init(uint targetEntityID, uint casterEntityID, int ownerTeamId, NormalDamageBehavior damageBehavior, BDSource BDSource = default(BDSource))
	{
		if (damageBehavior != null)
		{
			TargetEntityID = targetEntityID;
			CasterEntityID = casterEntityID;
			DamageNum = damageBehavior.DamageParams.DamageNum;
			HitTypeMask = 0;
			HitBodyPartID = 0;
			IsDamageKillEntity = false;
			CasterCamp = ownerTeamId;
			IsWeakDamage = false;
			this.BDSource = BDSource;
			BDRaiseValue = CollectionPool<Dictionary<uint, float>, KeyValuePair<uint, float>>.Get();
			DamageWay = EDamageWay.AreaDetailCheck;
			DamageWayEntityId = casterEntityID;
			DamageType = EDamageType.Direct;
			DamageAttributeMark = (damageBehavior.DamageParams.IsRealDamage ? EDamageAttributeMarkers.RealDamage : EDamageAttributeMarkers.Normal);
			if (damageBehavior.TbDamageTag != null && damageBehavior.TbDamageTag.Count > 0)
			{
				DamageTags = CollectionPool<List<int>, int>.Get();
				DamageTags.AddRange(damageBehavior.TbDamageTag);
			}
		}
	}

	public virtual void InitByTakeDamageNotify(ref TakeDamageNotify takeDamageNotify)
	{
		TargetEntityID = takeDamageNotify.takeDamageNotifyStruct.DamagedToEntityId;
		CasterEntityID = takeDamageNotify.takeDamageNotifyStruct.DamagedFromEntityId;
		DamageNum = FDamageNumNet.GetDamageNumStruct(takeDamageNotify.takeDamageNotifyStruct.DamageHpNet);
		HitTypeMask = takeDamageNotify.takeDamageNotifyStruct.HitTypeMask;
		HitBodyPartID = takeDamageNotify.takeDamageNotifyStruct.HitBodyPartID;
		IsDamageKillEntity = takeDamageNotify.takeDamageNotifyStruct.IsKillEntity;
		DamageAttributeMark = takeDamageNotify.takeDamageNotifyStruct.DamageAttributeMark;
		DamageType = takeDamageNotify.takeDamageNotifyStruct.DamageType;
		CasterCamp = takeDamageNotify.takeDamageNotifyStruct.CasterCamp;
		DamageStartPosition = takeDamageNotify.takeDamageNotifyStruct.DamageStartPosition;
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
		BDRaiseValue = CollectionPool<Dictionary<uint, float>, KeyValuePair<uint, float>>.Get();
	}

	public virtual void InitByDamageReq(ref TakeDamageReq takeDamageReq)
	{
		TargetEntityID = takeDamageReq.TakeDamageReqStruct.DamageToEntityId;
		CasterEntityID = takeDamageReq.TakeDamageReqStruct.DamageFromEntityId;
		DamageNum = takeDamageReq.TakeDamageReqStruct.DamageHp;
		HitTypeMask = takeDamageReq.TakeDamageReqStruct.HitTypeMask;
		HitBodyPartID = takeDamageReq.TakeDamageReqStruct.HitBodyPartID;
		DamageAttributeMark = takeDamageReq.TakeDamageReqStruct.DamageAttributeMark;
		DamageType = takeDamageReq.TakeDamageReqStruct.DamageType;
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
		BDRaiseValue = CollectionPool<Dictionary<uint, float>, KeyValuePair<uint, float>>.Get();
		WeaponOverheatMulti = takeDamageReq.TakeDamageReqStruct.MultiOverheat;
		WeaponChargeMulti = takeDamageReq.TakeDamageReqStruct.MultiCharge;
		WeaponEnergyMulti = takeDamageReq.TakeDamageReqStruct.MultiEnergy;
		WeaponInitDamage = takeDamageReq.TakeDamageReqStruct.WeaponInitDamage;
	}

	public static ApplyDamageInfo SpawnNew_ApplyDamageInfo(uint targetEntityID, uint casterEntityID, float damageNum, int fireTokenIndex, EDamageWay damageWay, uint damageWayEntityId, int damageWayConfigId = 0, int casterCamp = 0, EDamageAttributeMarkers damageAttributeMark = EDamageAttributeMarkers.Normal, EDamageType damageType = EDamageType.Direct, List<int>? damageTags = null, int fireIndex = -1, float3 damageStartPosition = default(float3), BDSource BDSource = default(BDSource))
	{
		ApplyDamageInfo oneObject = CommonObjectPool.Instance().GetOneObject<ApplyDamageInfo>();
		oneObject.Init(targetEntityID, casterEntityID, damageNum, damageWay, damageWayEntityId, damageWayConfigId, casterCamp, fireTokenIndex, damageAttributeMark, damageType, damageTags, fireIndex, damageStartPosition, BDSource);
		return oneObject;
	}

	public static void ApplyDamageByID(World world, uint targetEntityID, uint casterEntityID, NormalDamageBehavior damageBehavior, int damageCfgID = 0, BDSource BDSource = default(BDSource))
	{
		ApplyDamageInfo oneObject = CommonObjectPool.Instance().GetOneObject<ApplyDamageInfo>();
		int teamId = (int)TeamUtils.GetGenericTeamId(world, casterEntityID).TeamId;
		oneObject.Init(targetEntityID, casterEntityID, teamId, damageBehavior, BDSource);
		oneObject.DamageCfgID = damageCfgID;
		GamePlayStaticUtils.ApplyDamageTo(world, oneObject);
	}

	public void AddTag(int tag)
	{
		if (DamageTags == null)
		{
			DamageTags = CollectionPool<List<int>, int>.Get();
		}
		DamageTags.Add(tag);
	}

	public void Reset()
	{
		OnReset();
		TargetEntityID = 0u;
		CasterEntityID = 0u;
		DamageNum = 0;
		HitTypeMask = 0;
		HitBodyPartID = 0;
		IsDamageKillEntity = false;
		DamageAttributeMark = EDamageAttributeMarkers.Normal;
		DamageType = EDamageType.Direct;
		DamageNum = default;
		IsWeakDamage = false;
		DamageWayConfigId = 0;
		DamageWayEntityId = 0u;
		HatredEntityID = 0u;
		DistanceAttenuationCoeff = 1f;
		BulletId = -1;
		IsCritical = false;
		HasArmorPiercing = false;
		DidBreakArmor = false;
		IsAlreadyPenetrated = false;
		DamageInfoMaskValue = 0;
		if (DamageTags != null)
		{
			CollectionPool<List<int>, int>.Release(DamageTags);
			DamageTags = null;
		}
		if (BDRaiseValue != null)
		{
			CollectionPool<Dictionary<uint, float>, KeyValuePair<uint, float>>.Release(BDRaiseValue);
			BDRaiseValue = null;
		}
		ArmorApplyCoe = 1f;
		WeaponArmorApplyCoe = 1f;
		WeaponChargeMulti = 1f;
		WeaponOverheatMulti = 1f;
		WeaponEnergyMulti = 1f;
		WeaponInitDamage = 0f;
		IsConvertedElementDamage = false;
	}

	public virtual void OnReset()
	{
	}

	public virtual ApplyDamageInfo CopyOne()
	{
		ApplyDamageInfo oneObject = CommonObjectPool.Instance().GetOneObject<ApplyDamageInfo>();
		oneObject.CopyFrom(this);
		return oneObject;
	}

	protected virtual void CopyFrom(ApplyDamageInfo src)
	{
		TargetEntityID = src.TargetEntityID;
		CasterEntityID = src.CasterEntityID;
		DamageNum = src.DamageNum;
		HitTypeMask = src.HitTypeMask;
		HitBodyPartID = src.HitBodyPartID;
		DamageAttributeMark = src.DamageAttributeMark;
		DamageType = src.DamageType;
		DamageWay = src.DamageWay;
		DamageWayEntityId = src.DamageWayEntityId;
		DamageWayConfigId = src.DamageWayConfigId;
		DistanceAttenuationCoeff = src.DistanceAttenuationCoeff;
		BulletId = src.BulletId;
		CasterCamp = src.CasterCamp;
		FireTokenIndex = src.FireTokenIndex;
		DamageStartPosition = src.DamageStartPosition;
		IsDamageKillEntity = src.IsDamageKillEntity;
		IsCanKillEntity = src.IsCanKillEntity;
		IsWeakDamage = src.IsWeakDamage;
		DamageCfgID = src.DamageCfgID;
		BDSource = src.BDSource;
		isSameHitGroup = src.isSameHitGroup;
		IsConvertedElementDamage = src.IsConvertedElementDamage;
		ArmorApplyCoe = src.ArmorApplyCoe;
		WeaponArmorApplyCoe = src.WeaponArmorApplyCoe;
		WeaponChargeMulti = src.WeaponChargeMulti;
		WeaponOverheatMulti = src.WeaponOverheatMulti;
		WeaponEnergyMulti = src.WeaponEnergyMulti;
		WeaponInitDamage = src.WeaponInitDamage;
		DamageInfoMaskValue = src.DamageInfoMaskValue;
		if (src.DamageTags != null && src.DamageTags.Count > 0)
		{
			DamageTags = CollectionPool<List<int>, int>.Get();
			DamageTags.AddRange(src.DamageTags);
		}
	}
}
