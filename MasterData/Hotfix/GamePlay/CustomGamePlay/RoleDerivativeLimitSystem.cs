#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg;

namespace CustomGamePlay;

public class RoleDerivativeLimitSystem : ReactiveSystemBase<Game>
{
	protected override void OnCreate()
	{
		base.OnCreate();
		IMatcher matcher = Matcher.AllOf(ComponentIndex<Game, RoleDerivativeBindComponent>.value);
		IGroup obj = GetContext<Game>().GetGroup(matcher);
		monitors += obj.OnModified(OnModified);
	}

	public void OnModified(List<Entity> entities)
	{
		ProcessedConfigSingletonComponent singletonComponent = GetWorld().GetSingletonComponent<ProcessedConfigSingletonComponent>();
		AllObstacleItemDataComponent singletonComponent2 = GetWorld().GetSingletonComponent<AllObstacleItemDataComponent>();
		if (entities.Count <= 0)
		{
			return;
		}
		foreach (Entity entity in entities)
		{
			RoleDerivativeBindComponent component = entity.GetComponent<RoleDerivativeBindComponent>();
			if (component != null)
			{
				HandleMinionLimit(component, singletonComponent);
				HandleObstacleItemLimit(component, singletonComponent, singletonComponent2);
				HandleObstacleItemSpawnLimit(entity.ID, component, singletonComponent2);
			}
		}
	}

	private void HandleMinionLimit(RoleDerivativeBindComponent roleDerivativeBindComponent, ProcessedConfigSingletonComponent processedConfigSingletonComponent)
	{
		int roleMinionLimit = processedConfigSingletonComponent.RoleMinionLimit;
		if (roleDerivativeBindComponent.MinionEntityIdList.Count <= roleMinionLimit)
		{
			return;
		}
		int num = 0;
		for (int num2 = roleDerivativeBindComponent.MinionEntityIdList.Count - 1; num2 >= 0; num2--)
		{
			uint id = roleDerivativeBindComponent.MinionEntityIdList.get_Item(num2);
			Entity entity = GetWorld().GetEntity(id);
			if (entity != null && !entity.HasTag(17))
			{
				if (num < roleMinionLimit)
				{
					num++;
				}
				else
				{
					entity.GetComponent<BaseCombatActorComponent>().BaseCombatActor?.KillActorImmediately(EntityDeathType.NormalKill);
				}
			}
		}
	}

	private void HandleObstacleItemLimit(RoleDerivativeBindComponent roleDerivativeBindComponent, ProcessedConfigSingletonComponent processedConfigSingletonComponent, AllObstacleItemDataComponent allObstacleItemDataComponent)
	{
		int roleObstacleItemLimit = processedConfigSingletonComponent.RoleObstacleItemLimit;
		if (roleDerivativeBindComponent.ObstacleEntityIdList.Count <= roleObstacleItemLimit)
		{
			return;
		}
		int num = 0;
		for (int num2 = roleDerivativeBindComponent.ObstacleEntityIdList.Count - 1; num2 >= 0; num2--)
		{
			uint entityID = roleDerivativeBindComponent.ObstacleEntityIdList.get_Item(num2);
			ObstacleItemDataInfo obstacleItemDataInfoWithEntity = allObstacleItemDataComponent.GetObstacleItemDataInfoWithEntity(entityID);
			if (!obstacleItemDataInfoWithEntity.bIsNeedForceRemove)
			{
				if (num < roleObstacleItemLimit)
				{
					num++;
				}
				else
				{
					obstacleItemDataInfoWithEntity.bIsNeedForceRemove = true;
				}
			}
		}
	}

	private void HandleObstacleItemSpawnLimit(uint ownerEntityId, RoleDerivativeBindComponent roleDerivativeBindComponent, AllObstacleItemDataComponent allObstacleItemDataComponent)
	{
		Tables tables = GetWorld().GetService<IPbConfigService>(EServiceType.PbConfig).GetTables();
		int num = 2;
		foreach (KeyValuePair<int, List<uint>> item in roleDerivativeBindComponent.SpawnedObstacleItemDict)
		{
			int key = item.Key;
			List<uint> value = item.Value;
			num = tables.TbObstacleItem.Get(key).LimitCount;
			while (value.Count > num)
			{
				uint num2 = value[0];
				int num3 = roleDerivativeBindComponent.ObstacleEntityIdList.IndexOf(num2);
				if (num3 >= 0)
				{
					roleDerivativeBindComponent.ObstacleEntityIdList.RemoveAt(num3);
				}
				ObstacleItemDataInfo obstacleItemDataInfoWithEntity = allObstacleItemDataComponent.GetObstacleItemDataInfoWithEntity(num2);
				if (obstacleItemDataInfoWithEntity != null)
				{
					obstacleItemDataInfoWithEntity.bIsNeedForceRemove = true;
				}
				else
				{
					Log.Error($"[RoleDerivativeLimitSystem][HandleObstacleItemSpawnLimit] dynData == null for removeId:{num2}");
				}
				value.RemoveAt(0);
			}
		}
	}
}
