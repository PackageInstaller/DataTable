using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Name("根据怪物组内下标获取目标entity", 0)]
[Description("获取同怪物组内指定下标怪物的entity")]
public class GetTargetEntityByEnemyIndex : EntityOneBaseAction
{
	[Name("指定的怪物组内下标", 0)]
	[Tooltip("非正常的下标（如-1）表示不指定，而使用默认规则")]
	public BBParameter<int> specifiedEnemyIndex = -1;

	[RequiredField]
	[BlackboardOnly]
	[Name("获取到的entity", 0)]
	public BBParameter<EntityWrap> targetEntity;

	protected override bool OnPlay()
	{
		if (entity == null || !entity.IsValid())
		{
			return false;
		}
		EntityHandle entityHandle = GetSpecifiedEnemyEntity();
		if (entityHandle == null)
		{
			entityHandle = GetDefaultTarget();
		}
		if (entityHandle != null)
		{
			targetEntity.value = new EntityWrap
			{
				entity = entityHandle
			};
			return true;
		}
		return false;
	}

	protected EntityHandle GetSpecifiedEnemyEntity()
	{
		int value = specifiedEnemyIndex.value;
		if (value < 0)
		{
			return null;
		}
		MonsterEntity monsterEntity = entity.GetEntity<MonsterEntity>();
		if (monsterEntity == null)
		{
			return null;
		}
		EnemyGroupUnit belongGroup = monsterEntity.data.BelongGroup;
		if (belongGroup == null || value >= belongGroup.CurrentEnemyCount)
		{
			return null;
		}
		EnemyUnit enemyUnitBySlotIndex = belongGroup.GetEnemyUnitBySlotIndex(value);
		if (enemyUnitBySlotIndex == null || !enemyUnitBySlotIndex.IsAlive())
		{
			return null;
		}
		EntityHandle entityHandle = enemyUnitBySlotIndex.Entity;
		if (entityHandle == null || !entityHandle.IsValid())
		{
			return null;
		}
		MonsterEntity monsterEntity2 = entityHandle?.GetEntity<MonsterEntity>();
		if (monsterEntity2 == null || !monsterEntity2.isAlive)
		{
			return null;
		}
		return entityHandle;
	}

	protected virtual EntityHandle GetDefaultTarget()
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
		for (int i = 0; i < belongGroup.CurrentEnemyCount; i++)
		{
			EnemyUnit enemyUnitBySlotIndex = belongGroup.GetEnemyUnitBySlotIndex(i);
			if (enemyUnitBySlotIndex == null || !enemyUnitBySlotIndex.IsAlive())
			{
				continue;
			}
			EntityHandle entityHandle = enemyUnitBySlotIndex.Entity;
			if (entityHandle != null && entityHandle.IsValid())
			{
				MonsterEntity monsterEntity2 = entityHandle?.GetEntity<MonsterEntity>();
				if (monsterEntity2 != null && monsterEntity2.isAlive)
				{
					return entityHandle;
				}
			}
		}
		return null;
	}
}
