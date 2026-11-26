using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity/单位选择")]
[Description("根据选取规则将符合规则的Entity添加至指定的黑板List变量中")]
[Name("Entity List选择", 0)]
public class SelectEntities : ActionTask
{
	public enum SelectRule
	{
		[InspectorName("所有敌对阵营单位")]
		AllEnemies,
		[InspectorName("在距离内敌方阵营的单位")]
		EnemyEntitiesInRange,
		[InspectorName("所有英雄")]
		AllHeroes,
		[InspectorName("所有宠物")]
		AllPets,
		[InspectorName("所有怪物")]
		AllEnemyEntities
	}

	[Name("选取规则", 0)]
	public SelectRule rule;

	[Name("选取结果", 0)]
	[BlackboardOnly]
	public BBParameter<List<EntityWrap>> result;

	[ShowIf("rule", 1, false)]
	public BBParameter<float> range;

	protected override void OnExecute()
	{
		if (result.value == null)
		{
			result.value = new List<EntityWrap>();
		}
		result.value.Clear();
		switch (rule)
		{
		case SelectRule.AllEnemies:
			foreach (EntityHandle allEntity in EntityManager.GetAllEntities())
			{
				if (allEntity.entity is AliveEntity aliveEntity2 && aliveEntity2.data.campType != entity.GetEntity<AliveEntity>().data.campType)
				{
					EntityWrap item2 = new EntityWrap
					{
						entity = entity
					};
					result.value.Add(item2);
				}
			}
			break;
		case SelectRule.EnemyEntitiesInRange:
			foreach (EntityHandle allEntity2 in EntityManager.GetAllEntities())
			{
				if (allEntity2.entity is AliveEntity aliveEntity && aliveEntity.data.campType != entity.GetEntity<AliveEntity>().data.campType && Vector3.Distance(entity.entity.transform.position, aliveEntity.transform.position) <= range.value)
				{
					EntityWrap item = new EntityWrap
					{
						entity = entity
					};
					result.value.Add(item);
				}
			}
			break;
		case SelectRule.AllHeroes:
			foreach (EntityHandle allHero in EntityManager.GetAllHeroes())
			{
				_ = allHero;
			}
			break;
		case SelectRule.AllPets:
			foreach (EntityHandle allPet in EntityManager.GetAllPets())
			{
				_ = allPet;
			}
			break;
		case SelectRule.AllEnemyEntities:
			foreach (EntityHandle allMonster in EntityManager.GetAllMonsters())
			{
				_ = allMonster;
			}
			break;
		}
		EndAction();
	}
}
