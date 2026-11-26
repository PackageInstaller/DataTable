using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Filter;

public class EnemyGroupFilterCollectionLogic : BaseFilterCollectionLogic
{
	public override bool CollectTargets(List<EntityHandle> checkEntityHandles, HashSet<int> globalExcludedEntityIds, ref List<int> entityIds)
	{
		bool result = false;
		foreach (EntityHandle checkEntityHandle in checkEntityHandles)
		{
			MonsterEntity entity = checkEntityHandle.GetEntity<MonsterEntity>();
			if (entity == null)
			{
				continue;
			}
			Func<EntityHandle, bool> func = checkTargetFunc;
			if (func != null && !func(checkEntityHandle))
			{
				continue;
			}
			EnemyGroupUnit belongGroup = entity.data.BelongGroup;
			if (!belongGroup.IsAllEnemyEntityCreated())
			{
				continue;
			}
			bool flag = true;
			for (int i = 0; i < belongGroup.CurrentEnemyCount; i++)
			{
				MonsterEntity entity2 = belongGroup.GetEnemyUnitBySlotIndex(i).Entity.GetEntity<MonsterEntity>();
				if (entity2 != null && BaseFilterTargetLogic.IsOccupied(entity2))
				{
					flag = false;
					break;
				}
			}
			if (!flag)
			{
				continue;
			}
			flag = false;
			for (int j = 0; j < belongGroup.CurrentEnemyCount; j++)
			{
				EnemyUnit enemyUnitBySlotIndex = belongGroup.GetEnemyUnitBySlotIndex(j);
				MonsterEntity entity3 = enemyUnitBySlotIndex.Entity.GetEntity<MonsterEntity>();
				int entityID = enemyUnitBySlotIndex.EntityID;
				if (entity3 != null && !globalExcludedEntityIds.Contains(entityID))
				{
					flag = true;
					entityIds.Add(entityID);
					globalExcludedEntityIds.Add(entityID);
				}
			}
			if (flag)
			{
				result = true;
				break;
			}
		}
		BaseFilterCollectionLogic.ExcludeCollectedTargets(checkEntityHandles, entityIds);
		return result;
	}
}
