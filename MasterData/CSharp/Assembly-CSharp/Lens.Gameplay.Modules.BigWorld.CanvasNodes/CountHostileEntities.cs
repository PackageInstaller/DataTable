using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity/单位选择")]
[Description("检测全场和玩家敌对的、符合检测条件的单位数量，并将数量存入黑板值")]
[Name("敌对单位数量检测", 0)]
[Icon("Search", false, "")]
public class CountHostileEntities : ActionTask
{
	public enum DetectTarget
	{
		[InspectorName("所有敌人")]
		AllEnemies,
		[InspectorName("仅自身召唤物")]
		OnlySelfSummons
	}

	public enum DetectMethod
	{
		[InspectorName("自定义列表")]
		CustomIdList,
		[InspectorName("敌人类型")]
		EnemyType
	}

	[Flags]
	public enum EnemyTypeFilter
	{
		[InspectorName("小怪")]
		Normal = 1,
		[InspectorName("精英")]
		Elite = 2,
		[InspectorName("Boss")]
		Boss = 4,
		[InspectorName("Item")]
		Item = 8
	}

	[Name("检测对象", 0)]
	public DetectTarget detectTarget;

	[Name("检测方式", 0)]
	public DetectMethod detectMethod;

	[ShowIf("detectMethod", 0, false)]
	[Name("自定义ID列表", 0)]
	public List<int> customIdList = new List<int>();

	[ShowIf("detectMethod", 1, false)]
	[Name("敌人类型筛选", 0)]
	public EnemyTypeFilter enemyTypeFilter;

	[RequiredField]
	[BlackboardOnly]
	[Name("黑板参数(存储数量)", 0)]
	public BBParameter<int> resultCount;

	protected override void OnExecute()
	{
		int num = 0;
		AliveEntity aliveEntity = EntityManager.ControllingEntity?.GetEntity<AliveEntity>();
		if (aliveEntity == null || !aliveEntity.IsValid())
		{
			resultCount.value = 0;
			EndAction();
			return;
		}
		ECampType campType = aliveEntity.data.campType;
		AliveEntity btOwnerEntity = entity.GetEntity<AliveEntity>();
		num = ((detectMethod != DetectMethod.CustomIdList) ? CountByEnemyType(btOwnerEntity, campType) : CountByCustomIdList(btOwnerEntity, campType));
		resultCount.value = num;
		EndAction();
	}

	private int CountByCustomIdList(AliveEntity btOwnerEntity, ECampType playerCampType)
	{
		if (customIdList == null || customIdList.Count == 0)
		{
			return 0;
		}
		int num = 0;
		List<EntityHandle> allEntities = EntityManager.GetAllEntities();
		for (int i = 0; i < allEntities.Count; i++)
		{
			MonsterEntity monsterEntity = allEntities.get_Item(i).GetEntity<MonsterEntity>();
			if (monsterEntity != null && monsterEntity.IsValid() && monsterEntity.isAlive && LockUtility.IsEnemy(playerCampType, monsterEntity.data.campType) && MatchDetectTarget(btOwnerEntity, monsterEntity) && customIdList.Contains(monsterEntity.data.configId))
			{
				num++;
			}
		}
		List<EntityHandle> allItems = EntityManager.GetAllItems();
		for (int j = 0; j < allItems.Count; j++)
		{
			ItemEntity itemEntity = allItems.get_Item(j).GetEntity<ItemEntity>();
			if (itemEntity != null && itemEntity.IsValid() && LockUtility.IsEnemy(playerCampType, itemEntity.data.campType) && MatchDetectTarget(btOwnerEntity, itemEntity) && customIdList.Contains(itemEntity.data.configId))
			{
				num++;
			}
		}
		return num;
	}

	private int CountByEnemyType(AliveEntity btOwnerEntity, ECampType playerCampType)
	{
		int num = 0;
		bool flag = (enemyTypeFilter & EnemyTypeFilter.Normal) != 0;
		bool flag2 = (enemyTypeFilter & EnemyTypeFilter.Elite) != 0;
		bool flag3 = (enemyTypeFilter & EnemyTypeFilter.Boss) != 0;
		bool flag4 = (enemyTypeFilter & EnemyTypeFilter.Item) != 0;
		if (flag | flag2 | flag3)
		{
			List<EntityHandle> allEntities = EntityManager.GetAllEntities();
			for (int i = 0; i < allEntities.Count; i++)
			{
				MonsterEntity monsterEntity = allEntities.get_Item(i).GetEntity<MonsterEntity>();
				if (monsterEntity != null && monsterEntity.IsValid() && monsterEntity.isAlive && LockUtility.IsEnemy(playerCampType, monsterEntity.data.campType) && MatchDetectTarget(btOwnerEntity, monsterEntity))
				{
					EMonsterType monsterType = monsterEntity.data.monsterType;
					if ((flag && monsterType == EMonsterType.Normal) || (flag2 && monsterType == EMonsterType.Elite) || (flag3 && monsterType == EMonsterType.BOSS))
					{
						num++;
					}
				}
			}
		}
		if (flag4)
		{
			List<EntityHandle> allItems = EntityManager.GetAllItems();
			for (int j = 0; j < allItems.Count; j++)
			{
				ItemEntity itemEntity = allItems.get_Item(j).GetEntity<ItemEntity>();
				if (itemEntity != null && itemEntity.IsValid() && LockUtility.IsEnemy(playerCampType, itemEntity.data.campType) && MatchDetectTarget(btOwnerEntity, itemEntity))
				{
					num++;
				}
			}
		}
		return num;
	}

	private bool MatchDetectTarget(AliveEntity btOwnerEntity, AliveEntity target)
	{
		if (detectTarget == DetectTarget.AllEnemies)
		{
			return true;
		}
		if (target.data.summonProperty != null && target.data.summonProperty.IsSummon() && target.data.summonProperty.owner != null && target.data.summonProperty.owner.IsValid())
		{
			return target.data.summonProperty.owner.entity.data.entityId == btOwnerEntity.data.entityId;
		}
		return false;
	}
}
