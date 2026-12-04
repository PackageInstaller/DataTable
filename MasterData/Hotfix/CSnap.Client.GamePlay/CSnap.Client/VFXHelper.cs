using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public static class VFXHelper
{
	public static VFXSpawnerTeamFlag GetVFXSpawnerTeamFlag(World world, VFXBaseSpawnParam spawnParam)
	{
		Entity entity = world?.GetEntity(spawnParam.SpawnerEntityId);
		if (entity == null)
		{
			return (VFXSpawnerTeamFlag)0;
		}
		if (entity.HasTag(1005))
		{
			AoeNetDataComponent component = entity.GetComponent<AoeNetDataComponent, Game>();
			entity = world.GetEntity(component.OwnerEntityId);
		}
		else if (entity.HasTag(1006))
		{
			WeaponCurrentStateComponent component2 = entity.GetComponent<WeaponCurrentStateComponent, Game>();
			entity = world.GetEntity(component2.OwnerEntityID);
		}
		else if (entity.HasTag(1007))
		{
			BulletDataComponent component3 = entity.GetComponent<BulletDataComponent, Game>();
			entity = world.GetEntity(component3.OwnerEntityId);
		}
		else if (entity.HasTag(1023))
		{
			ObstacleItemNetDataComponent component4 = entity.GetComponent<ObstacleItemNetDataComponent, Game>();
			entity = world.GetEntity(component4.CasterEntityId);
		}
		if (entity != null)
		{
			if (entity.IsAutonomousEntity(world))
			{
				return VFXSpawnerTeamFlag.Player;
			}
			if (PawnUtil.GetCombatActor(entity) is ITeamAgentGetter)
			{
				if (TeamUtils.IsLocalTeamMate(world, entity))
				{
					return VFXSpawnerTeamFlag.Teammate;
				}
				return VFXSpawnerTeamFlag.Enemy;
			}
		}
		return (VFXSpawnerTeamFlag)0;
	}

	public static VFXSpawnerTeamFlag GetVFXSpawnerTeamFlag(World world, Entity entity)
	{
		if (entity == null)
		{
			return (VFXSpawnerTeamFlag)0;
		}
		if (entity != null)
		{
			if (entity.IsAutonomousEntity(world))
			{
				return VFXSpawnerTeamFlag.Player;
			}
			if (PawnUtil.GetCombatActor(entity) is ITeamAgentGetter)
			{
				if (TeamUtils.IsLocalTeamMate(world, entity))
				{
					return VFXSpawnerTeamFlag.Teammate;
				}
				return VFXSpawnerTeamFlag.Enemy;
			}
		}
		return (VFXSpawnerTeamFlag)0;
	}
}
