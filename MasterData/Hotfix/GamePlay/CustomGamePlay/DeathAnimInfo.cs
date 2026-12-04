using System;
using CSnap.Math;

namespace CustomGamePlay;

[Serializable]
public struct DeathAnimInfo
{
	public bool Init;

	public bool hasHitFromDir;

	public float3 HitFromDir;

	public EHitGroup HitGroup;

	public float3 DeathAnimDir;

	public float fromAnimToRealAngle;

	public float DamageValue;

	public void Reset()
	{
		Init = false;
		hasHitFromDir = false;
		HitFromDir = float3.forward;
		HitGroup = EHitGroup.Default;
		DeathAnimDir = float3.zero;
		fromAnimToRealAngle = 0f;
		DamageValue = 0f;
	}
}
