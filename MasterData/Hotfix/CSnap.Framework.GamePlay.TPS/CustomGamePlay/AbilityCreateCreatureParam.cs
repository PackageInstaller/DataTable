using System;
using FluxEnum;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
public struct AbilityCreateCreatureParam
{
	public ECreatureType CreatureType;

	public ESpawnPositionType SpawnPositionType;

	public ESpawnRotationType SpawnRotationType;

	public ETargetPositionType TargetPositionType;

	public string FirePointName;

	public Vector3 StartLocation;

	public Vector3 TargetLocation;

	public Vector3 StartRotationEuler;

	public Vector3 TargetRotationEuler;

	public Vector3 Scale;

	public int BulletTypeId;

	public float AngleOffset;

	public float OverridePitch;

	public bool UseProjectile;

	public float ProjectilePitchAngle;

	public float ProjectileGravity;

	public int AOEId;

	public int MonsterInstanceId;

	public int PatrolSplineIndex;

	public bool DerivedCombat;

	public int SpawnPointDistributionId;

	public int TargetPointDistributionId;

	public int SummonedInstanceId;
}
