using UnityEngine;

namespace CSnap.Client;

public struct FCreateDamageTextInfo
{
	public Vector3 worldPos;

	public int DamageNum;

	public bool bIsCritical;

	public int damageType;

	public int HitTypeMask;

	public float DamageCorrectCoe;

	public bool bPenetrateArmor;

	public bool IsCritical;

	public bool HasArmorPiercing;

	public bool IsDamageCorrectCoeHigh;

	public bool IsAlreadyPenetrated;

	public bool IsZeroDamage;

	public bool IsLargeDistanceAttenuation;

	public bool IsLowFinalDamageMultiplier;

	public bool IsPartBreak;

	public bool IsAbsorb;
}
