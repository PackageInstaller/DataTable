using CSnap.Math;

namespace CustomGamePlay;

public struct FTakeDamageNotify
{
	public uint DamagedToEntityId;

	public uint DamagedFromEntityId;

	public FDamageNumNet DamageHpNet;

	public uint DamageWayEntityId;

	public int CasterCamp;

	public int FireIndex;

	public int FireTokenIndex;

	public float3 DamageStartPosition;

	public int DamageInfoMaskValue;

	public float DistanceAttenuationCoeff;

	public int BulletId;

	public uint WeaponID;

	public float3 HitSourcePos;

	public float3 HitNormal;

	public float3 HitPos;

	public float3 SourcePos;

	public int HitTypeMask;

	public int HitBodyPartID;

	public BDSource BDSource;

	public EDamageModeType DamageModeType;

	public EDamageAttributeMarkers DamageAttributeMark;

	public EDamageType DamageType;

	public EDamageWay DamageWay;

	public EHitGroup HitGroup;

	public bool IsKillEntity;

	public bool IsCanKillEntity;

	public static void ClientMerge(ref FTakeDamageNotify src, ref FTakeDamageNotify dst)
	{
		dst.DamagedToEntityId = src.DamagedToEntityId;
		dst.DamagedFromEntityId = src.DamagedFromEntityId;
		dst.DamageHpNet.InitTotalDamageNum += src.DamageHpNet.InitTotalDamageNum;
		dst.DamageHpNet.TotalDamageNum += src.DamageHpNet.TotalDamageNum;
		dst.DamageHpNet.NormalDamageNum += src.DamageHpNet.NormalDamageNum;
		dst.DamageHpNet.PenetrateArmorDamageNum = math.max(dst.DamageHpNet.PenetrateArmorDamageNum, src.DamageHpNet.PenetrateArmorDamageNum);
		dst.DamageHpNet.WeaponDamageRate = math.max(dst.DamageHpNet.WeaponDamageRate, src.DamageHpNet.WeaponDamageRate);
		dst.DamageHpNet.DamageCorrectCoe = math.max(dst.DamageHpNet.DamageCorrectCoe, src.DamageHpNet.DamageCorrectCoe);
		dst.DamageWayEntityId = src.DamageWayEntityId;
		dst.CasterCamp = src.CasterCamp;
		dst.FireIndex = src.FireIndex;
		dst.FireTokenIndex = src.FireTokenIndex;
		dst.DamageStartPosition = src.DamageStartPosition;
		dst.DamageInfoMaskValue = src.DamageInfoMaskValue;
		dst.DistanceAttenuationCoeff = math.max(dst.DistanceAttenuationCoeff, src.DistanceAttenuationCoeff);
		dst.BulletId = src.BulletId;
		dst.WeaponID = src.WeaponID;
		dst.HitTypeMask |= src.HitTypeMask;
		dst.HitBodyPartID = src.HitBodyPartID;
		dst.BDSource = src.BDSource;
		if ((int)src.DamageModeType >= (int)dst.DamageModeType)
		{
			dst.DamageModeType = src.DamageModeType;
			dst.HitSourcePos = src.HitSourcePos;
			dst.HitNormal = src.HitNormal;
			dst.HitPos = src.HitPos;
			dst.SourcePos = src.SourcePos;
		}
		dst.DamageAttributeMark = src.DamageAttributeMark;
		dst.DamageType = src.DamageType;
		dst.DamageWay = src.DamageWay;
		dst.HitGroup = src.HitGroup;
		dst.IsKillEntity = dst.IsKillEntity || src.IsKillEntity;
		dst.IsCanKillEntity = dst.IsCanKillEntity || src.IsCanKillEntity;
	}
}
