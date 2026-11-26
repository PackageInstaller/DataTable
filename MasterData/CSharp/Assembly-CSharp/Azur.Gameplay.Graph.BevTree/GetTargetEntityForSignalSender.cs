using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Name("信号发送者获取目标entity", 0)]
[Description("信号发送者获取目标entity")]
public class GetTargetEntityForSignalSender : GetTargetEntityByEnemyIndex
{
	protected override EntityHandle GetDefaultTarget()
	{
		MonsterEntity monsterEntity = entity.GetEntity<MonsterEntity>();
		if (monsterEntity == null)
		{
			return null;
		}
		EnemyGroupUnit belongGroup = monsterEntity.data.BelongGroup;
		if (belongGroup == null)
		{
			return null;
		}
		List<EntityHandle> list = AzurCollectionPool<List<EntityHandle>, EntityHandle>.Get();
		for (int i = 0; i < belongGroup.CurrentEnemyCount; i++)
		{
			EnemyUnit enemyUnitBySlotIndex = belongGroup.GetEnemyUnitBySlotIndex(i);
			if (enemyUnitBySlotIndex == null || !enemyUnitBySlotIndex.IsAlive() || enemyUnitBySlotIndex.EntityID == monsterEntity.data.entityId)
			{
				continue;
			}
			EntityHandle entityHandle = enemyUnitBySlotIndex.Entity;
			if (entityHandle != null && entityHandle.IsValid())
			{
				MonsterEntity monsterEntity2 = entityHandle?.GetEntity<MonsterEntity>();
				if (monsterEntity2 != null && monsterEntity2.isAlive)
				{
					list.Add(entityHandle);
				}
			}
		}
		EntityHandle result = null;
		if (list.Count > 0)
		{
			result = list.get_Item(Random.Range(0, list.Count));
		}
		AzurCollectionPool<List<EntityHandle>, EntityHandle>.Release(list);
		return result;
	}
}
