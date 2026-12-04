#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Framework.PrefabPool;
using CSnap.Gameplay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class EntityActorFactory_Client : CSnapEntityActorFactory
{
	private Dictionary<short, string> ArchetypeId2Prefab = new Dictionary<short, string>();

	private void InitArchetypeId2PrefabDict()
	{
		ArchetypeId2Prefab.Add(2, "BasePlayerEntityActor");
		ArchetypeId2Prefab.Add(3, "CameraActor");
		ArchetypeId2Prefab.Add(4, "WeaponEntityActor");
		ArchetypeId2Prefab.Add((short)World.EntityTypeNameToArchetype("Projectile"), "ProjectileEntityActor");
		ArchetypeId2Prefab.Add((short)World.EntityTypeNameToArchetype("Monster"), "MonsterEntityActor");
		ArchetypeId2Prefab.Add((short)World.EntityTypeNameToArchetype("Interact"), "InteractEntityActor");
		ArchetypeId2Prefab.Add((short)World.EntityTypeNameToArchetype("Bullet"), "BulletEntityActor");
		ArchetypeId2Prefab.Add((short)World.EntityTypeNameToArchetype("Aoe"), "AoeEntityActor");
		ArchetypeId2Prefab.Add((short)World.EntityTypeNameToArchetype("DropItem"), "DropItemEntityActor");
		ArchetypeId2Prefab.Add((short)World.EntityTypeNameToArchetype("Summoned"), "SummonedEntityActor");
		ArchetypeId2Prefab.Add((short)World.EntityTypeNameToArchetype("Laser"), "LaserEntityActor");
		ArchetypeId2Prefab.Add((short)World.EntityTypeNameToArchetype("Role"), "RoleEntityActor");
		ArchetypeId2Prefab.Add((short)World.EntityTypeNameToArchetype("DriftPlatform"), "DriftPlatformEntityActor");
		ArchetypeId2Prefab.Add((short)World.EntityTypeNameToArchetype("MonsterStandalone"), "MonsterEntityActorStandalone");
		ArchetypeId2Prefab.Add((short)World.EntityTypeNameToArchetype("InteractStandalone"), "InteractEntityActorStandalone");
		ArchetypeId2Prefab.Add((short)World.EntityTypeNameToArchetype("Turret"), "TurretEntityActor");
		ArchetypeId2Prefab.Add((short)World.EntityTypeNameToArchetype("CompositeOrgan"), "CompositeOrganEntityActor");
		ArchetypeId2Prefab.Add((short)World.EntityTypeNameToArchetype("Vehicle"), "VehicleEntityActor");
		ArchetypeId2Prefab.Add((short)World.EntityTypeNameToArchetype("ObstacleItem"), "ObstacleItemEntityActor");
	}

	protected override IEntityActor CreateEntityActor(World world, Entity entity)
	{
		if (ArchetypeId2Prefab.Count == 0)
		{
			InitArchetypeId2PrefabDict();
		}
		EntityIdentity entityIdentity = entity.ID;
		if (entityIdentity.ArchetypeId == 0)
		{
			return null;
		}
		ArchetypeId2Prefab.TryGetValue(entityIdentity.ArchetypeId, out var value);
		if (string.IsNullOrEmpty(value))
		{
			return null;
		}
		GameObject gameObject = LoadGo(value);
		if (gameObject == null)
		{
			Log.Error("[EntityFactoryClient] CreateEntityProxy failed,entity assetName is " + value);
			return null;
		}
		return gameObject.GetComponent<EntityActor>();
	}

	private GameObject LoadGo(string assetName)
	{
		if (world?.GetService<IService>("NewPoolService") is PoolService poolService)
		{
			GameObject gameObject = poolService.GetDefault().Spawn(assetName, null, worldPositionStays: true).GetGameObject();
			if (gameObject == null)
			{
				Log.Error("load " + assetName + " failed");
			}
			else
			{
				gameObject.transform.position = Vector3.zero;
			}
			return gameObject;
		}
		return null;
	}
}
