using CSnap.Math;

namespace CustomGamePlay;

public struct FTakeDamageReq
{
	public float DamageHp;

	public EDamageModeType DamageModeType;

	public uint DamageToEntityId;

	public uint DamageFromEntityId;

	public EDamageAttributeMarkers DamageAttributeMark;

	public EDamageType DamageType;

	public EDamageWay DamageWay;

	public uint DamageWayEntityId;

	public int DamageWayConfigId;

	public int CasterCamp;

	public int FireIndex;

	public int FireTokenIndex;

	public float3 DamageStartPosition;

	public int DamageInfoMaskValue;

	public float DistanceAttenuationCoeff;

	public int BulletId;

	public uint WeaponID;

	public int FireMode;

	public EHitGroup HitGroup;

	public float3 HitSourcePos;

	public float3 HitNormal;

	public float3 HitPos;

	public float3 SourcePos;

	public int HitTypeMask;

	public BDSource BDSource;

	public int HitBodyPartID;

	public float MultiOverheat;

	public float MultiCharge;

	public float MultiEnergy;

	public float WeaponInitDamage;
}
