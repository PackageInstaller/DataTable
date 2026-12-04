using System;
using CSnap.Core;
using CustomGamePlay;
using CustomGamePlay.Math;
using FluxEnum;
using UnityEngine;

namespace Flux;

[Serializable]
public class XCCreatureEventV2 : XCEvent
{
	public ECreatureType CreatureType;

	public ESpawnPositionType SpawnPositionType;

	public ESpawnRotationType SpawnRotationType;

	public ETargetPositionType TargetPositionType;

	public string FirePointName = string.Empty;

	public Vector3 StartLocation = Vector3.zero;

	public Vector3 TargetLocation = Vector3.zero;

	public Vector3 StartRotationEuler = Vector3.zero;

	public Vector3 TargetRotationEuler = Vector3.zero;

	public Vector3 Scale = Vector3.one;

	public int BulletTypeId;

	public float AngleOffset;

	public float OverridePitch;

	public bool UseProjectile;

	public float ProjectilePitchAngle;

	public float ProjectileGravity = 9.81f;

	public int AOEId;

	public int MonsterInstanceId;

	public int PatrolSplineIndex = -1;

	public bool DerivedCombat;

	public int SpawnPointDistributionId;

	[Tooltip("出生点选择")]
	public int SpawnSelectPoint;

	public int TargetPointDistributionId;

	[Tooltip("目标点选择")]
	public int TargetSelectPoint;

	public int SummonedInstanceId;

	public XCCreatureEventV2(FCreatureEventV2 fevent)
	{
		CreatureType = fevent.CreatureType;
		SpawnPositionType = fevent.SpawnPositionType;
		SpawnRotationType = fevent.SpawnRotationType;
		TargetPositionType = fevent.TargetPositionType;
		FirePointName = fevent.FirePointName;
		StartLocation = fevent.Location;
		TargetLocation = fevent.TargetLocation;
		StartRotationEuler = fevent.Rotation;
		TargetRotationEuler = fevent.TargetRotationEuler;
		Scale = fevent.Scale;
		BulletTypeId = fevent.BulletTypeId;
		AngleOffset = fevent.AngleOffset;
		OverridePitch = fevent.OverridePitch;
		UseProjectile = fevent.UseProjectile;
		ProjectilePitchAngle = fevent.ProjectilePitchAngle;
		ProjectileGravity = fevent.ProjectileGravity;
		AOEId = fevent.AOEId;
		MonsterInstanceId = fevent.MonsterInstanceId;
		PatrolSplineIndex = fevent.PatrolSplineIndex;
		DerivedCombat = fevent.DerivedCombat;
		SpawnPointDistributionId = fevent.PointDistributionId;
		SpawnSelectPoint = fevent.SpawnSelectPoint;
		TargetPointDistributionId = fevent.TargetPointDistributionId;
		TargetSelectPoint = fevent.TargetSelectPoint;
		SummonedInstanceId = fevent.SummonedInstanceId;
	}

	public override void Init(SkillOwner owner, XCEventsTrack eventOwner)
	{
		base.Init(owner, eventOwner);
		_ = XCEvent.IsDebugMode;
	}

	public override void OnTrigger(float timeSinceTrigger, XCEventsRunnerContext context)
	{
		base.OnTrigger(timeSinceTrigger, context);
		GameObject gameObject = null;
		_ = XCEvent.IsDebugMode;
		TransformTypeHelper.GetTransformInfo(context, SpawnPositionType, SpawnRotationType, TargetPositionType, skillOwner.EventOwnerTF, skillOwner, StartLocation, StartRotationEuler, TargetLocation, TargetRotationEuler, out var location, out var rotationEuler, out var optionalTargetPosition, out var optionalTargetEntityId, FirePointName, SpawnPointDistributionId, TargetPointDistributionId, SpawnSelectPoint, TargetSelectPoint, ContextEventBehavior);
		float x = RandomUtil.worldRandomFloat(0f - AngleOffset, AngleOffset);
		float y = RandomUtil.worldRandomFloat(0f - AngleOffset, AngleOffset);
		Quaternion quaternion2 = Quaternion.Euler(x, y, 0f);
		Vector3 vector = Vector3.zero;
		if (UseProjectile && skillOwner.OwnerWorld.GetService<IPhysicsService>(EServiceType.PhysicsService).LaunchProjectile(out var velocity, location.ToFloat3(), optionalTargetPosition.ToFloat3(), ProjectilePitchAngle, ProjectileGravity))
		{
			vector = velocity.ToVector3();
		}
		if (vector == Vector3.zero)
		{
			if (OverridePitch != 0f)
			{
				rotationEuler = new Vector3(-1f * OverridePitch % 180f, rotationEuler.y, rotationEuler.z);
				vector = Quaternion.Euler(rotationEuler) * Vector3.forward;
			}
			else
			{
				vector = quaternion2 * Quaternion.Euler(rotationEuler) * Vector3.forward;
			}
		}
		switch (CreatureType)
		{
		case ECreatureType.Bullet:
		{
			FBulletDynamicParam dynamicParam = new FBulletDynamicParam
			{
				TargetEntityId = optionalTargetEntityId,
				EndPosition = optionalTargetPosition.ToFloat3(),
				ProjectileGravity = ProjectileGravity,
				ProjectilePitchAngle = ProjectilePitchAngle,
				ProjectileInitVelocity = vector.ToFloat3()
			};
			BulletFromParams bulletFromParams = new BulletFromParams
			{
				spawnPosition = location.ToFloat3(),
				spawnRotation = Quaternion.identity.eulerAngles.ToFloat3(),
				forwardVector = vector.ToFloat3(),
				casterId = skillOwner.OwnerEntityId,
				ownerId = skillOwner.OwnerEntityId,
				bulletId = BulletTypeId,
				dynamicParam = dynamicParam,
				bIsClientEntity = true,
				isAiSpawnClientOnlyBullet = true
			};
			EntitySpawnUtil.SpawnBulletEntity(skillOwner.OwnerWorld, bulletFromParams);
			break;
		}
		case ECreatureType.AOE:
		case ECreatureType.AreaCheckDetail:
		{
			AOEFromParams aoeFromParams = new AOEFromParams
			{
				AOEId = AOEId,
				OwnerId = skillOwner.OwnerEntityId,
				CasterId = skillOwner.OwnerEntityId,
				CreateType = ((CreatureType == ECreatureType.AreaCheckDetail) ? AOECreateType.AreaDetailCheck : AOECreateType.Normal),
				CreateFromType = AOECreateFromType.FromXCCreatureEventV2,
				spawnPosition = location.ToFloat3(),
				spawnRotation = Quaternion.Euler(rotationEuler).ToQuaternion(),
				forwardVector = vector.ToFloat3()
			};
			EntitySpawnUtil.SpawnAoeEntity(skillOwner.OwnerWorld, aoeFromParams);
			break;
		}
		case ECreatureType.Summoned:
			EntitySpawnUtil.SpawnSummonedEntity(skillOwner.OwnerWorld, location.ToFloat3(), rotationEuler.ToFloat3(), vector.ToFloat3(), skillOwner.OwnerEntityId, skillOwner.OwnerEntityId, SummonedInstanceId, _bindBullet: false);
			break;
		}
		_ = gameObject == null;
	}

	public override void OnFinish()
	{
		_ = XCEvent.IsDebugMode;
		base.OnFinish();
	}

	public override void OnReset()
	{
		_ = XCEvent.IsDebugMode;
		base.OnReset();
	}
}
