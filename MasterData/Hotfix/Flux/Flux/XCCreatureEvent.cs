using System;
using CustomGamePlay;
using CustomGamePlay.Math;
using FluxEnum;
using UnityEngine;

namespace Flux;

[Serializable]
[Obsolete]
public class XCCreatureEvent : XCEvent
{
	public ECreatureType CreatureType;

	public ETransformType CreatureBindType;

	public string FirePointName = string.Empty;

	public ECreatureSpawnProjectionType CreatureSpawnProjectionType;

	public Vector3 Location = Vector3.zero;

	public Vector3 Rotation = Vector3.zero;

	public Vector3 Scale = Vector3.one;

	public int BulletTypeId;

	public float AngleOffset;

	public float OverridePitch;

	public int AOEId;

	public int MonsterInstanceId;

	public int PatrolSplineIndex = -1;

	public bool DerivedCombat;

	public int PointDistributionId;

	public int SummonedInstanceId;

	public XCCreatureEvent(FCreatureEvent fe)
	{
		CreatureType = fe.CreatureType;
		CreatureBindType = fe.CreatureBindType;
		CreatureSpawnProjectionType = fe.CreatureSpawnProjectionType;
		Location = fe.Location;
		Rotation = fe.Rotation;
		Scale = fe.Scale;
		BulletTypeId = fe.BulletTypeId;
		AOEId = fe.AOEId;
		AngleOffset = fe.AngleOffset;
		MonsterInstanceId = fe.MonsterInstanceId;
		PatrolSplineIndex = fe.PatrolSplineIndex;
		DerivedCombat = fe.DerivedCombat;
		SummonedInstanceId = fe.SummonedInstanceId;
	}

	public override void Init(SkillOwner owner, XCEventsTrack eventOwner)
	{
		base.Init(owner, eventOwner);
	}

	public override void OnTrigger(float timeSinceTrigger, XCEventsRunnerContext context)
	{
		base.OnTrigger(timeSinceTrigger, context);
		GameObject gameObject = null;
		TransformTypeHelper.GetLocationAndRotation(context, CreatureBindType, skillOwner.EventOwnerTF, skillOwner, Location, Rotation, out var location, out var rotationEuler, out var optionalTargetPosition, out var optionalTargetEntityId, FirePointName, PointDistributionId, ContextEventBehavior);
		float x = UnityEngine.Random.Range(0f - AngleOffset, AngleOffset);
		float y = UnityEngine.Random.Range(0f - AngleOffset, AngleOffset);
		Quaternion quaternion2 = Quaternion.Euler(x, y, 0f);
		Vector3 v;
		if (OverridePitch != 0f)
		{
			rotationEuler = new Vector3(-1f * OverridePitch % 180f, rotationEuler.y, rotationEuler.z);
			v = Quaternion.Euler(rotationEuler) * Vector3.forward;
		}
		else
		{
			v = quaternion2 * Quaternion.Euler(rotationEuler) * Vector3.forward;
		}
		switch (CreatureType)
		{
		case ECreatureType.Bullet:
		{
			FBulletDynamicParam dynamicParam = new FBulletDynamicParam
			{
				TargetEntityId = optionalTargetEntityId,
				EndPosition = optionalTargetPosition.ToFloat3(),
				ProjectileInitVelocity = v.ToFloat3()
			};
			BulletFromParams bulletFromParams = new BulletFromParams
			{
				spawnPosition = location.ToFloat3(),
				spawnRotation = Quaternion.identity.eulerAngles.ToFloat3(),
				forwardVector = v.ToFloat3(),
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
				CreateFromType = AOECreateFromType.FromXCCreatureEvent,
				spawnPosition = location.ToFloat3(),
				spawnRotation = Quaternion.Euler(rotationEuler).ToQuaternion(),
				forwardVector = v.ToFloat3()
			};
			EntitySpawnUtil.SpawnAoeEntity(skillOwner.OwnerWorld, aoeFromParams);
			break;
		}
		case ECreatureType.Summoned:
			EntitySpawnUtil.SpawnSummonedEntity(skillOwner.OwnerWorld, location.ToFloat3(), rotationEuler.ToFloat3(), v.ToFloat3(), skillOwner.OwnerEntityId, skillOwner.OwnerEntityId, SummonedInstanceId, _bindBullet: false);
			break;
		}
		_ = gameObject == null;
	}

	public override void OnFinish()
	{
		base.OnFinish();
	}
}
