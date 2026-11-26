using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity/技能")]
[Name("当特定类型单位释放特定Tag技能时", 0)]
[Description("检查全场指定类型单位是否正在释放包含任意指定Tag的技能，任意单位满足时返回成功")]
public class CheckEntityTypeCastingSkillTag : ConditionTask
{
	public enum UnitType
	{
		[InspectorName("Hero")]
		Hero,
		[InspectorName("Pet")]
		Pet,
		[InspectorName("Enemy")]
		Enemy
	}

	[Name("单位类型", 0)]
	public UnitType unitType;

	[Name("技能Tag", 0)]
	public List<ESkillTagType> skillTags = new List<ESkillTagType>();

	protected override string info => "检查指定类型单位是否正在释放指定Tag技能";

	protected override bool OnCheck()
	{
		return unitType switch
		{
			UnitType.Hero => HasMatchingSkill(EntityManager.GetAllHeroes()), 
			UnitType.Pet => HasMatchingSkill(EntityManager.GetAllPets()), 
			UnitType.Enemy => HasMatchingSkill(EntityManager.GetAllMonsters()), 
			_ => false, 
		};
	}

	private bool HasMatchingSkill(List<EntityHandle> entities)
	{
		if (entities == null)
		{
			return false;
		}
		for (int i = 0; i < entities.Count; i++)
		{
			AliveEntity aliveEntity = entities.get_Item(i)?.GetEntity<AliveEntity>();
			if (aliveEntity == null || !aliveEntity.IsValid() || aliveEntity.data.aliveState != EEntityAliveState.Alive)
			{
				continue;
			}
			int curSkillId = aliveEntity.data.skillSyncInfo.curSkillId;
			if (curSkillId <= 0)
			{
				continue;
			}
			List<int> skillTag = TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(curSkillId).GetSkillTag();
			for (int j = 0; j < skillTags.Count; j++)
			{
				if (skillTag.Contains((int)skillTags.get_Item(j)))
				{
					return true;
				}
			}
		}
		return false;
	}
}
