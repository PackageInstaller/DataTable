using System;
using CSnap.Math;

namespace CustomGamePlay;

[Serializable]
public struct FBulletDynamicParam
{
	public float3 EndPosition;

	public uint TargetEntityId;

	public int FireIndex;

	public float ProjectilePitchAngle;

	public float ProjectileGravity;

	public float3 ProjectileInitVelocity;

	public float3 InitialForwardVector;

	public BDSource BDSource;

	public int RankFactorThousand;
}
