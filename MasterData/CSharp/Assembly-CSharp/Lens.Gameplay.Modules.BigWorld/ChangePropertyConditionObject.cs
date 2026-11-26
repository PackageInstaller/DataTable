using System;
using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Table;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class ChangePropertyConditionObject : IClass
{
	public ConfigChangePropertyConditionData confitionData;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
	}

	public bool CheckCondition(EntityHandle _source, EntityHandle _executeEntity, ref int changeCount)
	{
		bool result = false;
		AliveEntity aliveEntity = _executeEntity?.GetEntity<AliveEntity>();
		if (confitionData.targetType == ChangePropertyConditionData.ETargetType.Self)
		{
			aliveEntity = _source.GetEntity<AliveEntity>();
		}
		if (aliveEntity == null)
		{
			return false;
		}
		switch (confitionData.conditionType)
		{
		case ChangePropertyConditionData.ConditionType.None:
			result = true;
			break;
		case ChangePropertyConditionData.ConditionType.EntityElementType:
			result = aliveEntity.data.elementProperty.HasTargetElementType(confitionData.entityElementalType);
			break;
		case ChangePropertyConditionData.ConditionType.CurSkillId:
			result = aliveEntity.data.skillSyncInfo.curSkillId == confitionData.skillId;
			break;
		case ChangePropertyConditionData.ConditionType.HasElementTag:
			changeCount += aliveEntity.data.elementProperty.hasElementTagCount(confitionData.elementTag);
			changeCount = Math.Min(changeCount, confitionData.maxChangeCount);
			result = changeCount > 0;
			break;
		case ChangePropertyConditionData.ConditionType.HasElementId:
		{
			List<BaseElement> existElements = aliveEntity.data.elementProperty.existElements;
			if (existElements == null)
			{
				break;
			}
			for (int i = 0; i < existElements.Count; i++)
			{
				BaseElement baseElement = existElements.get_Item(i);
				if (baseElement.elementId == confitionData.elementId)
				{
					result = true;
					if (confitionData.subConditionType_Element == ChangePropertyConditionData.SubConditionType_Element.ElementLayerCount)
					{
						changeCount = baseElement.numberLayers;
						changeCount = Math.Min(changeCount, confitionData.maxChangeCount);
						break;
					}
					if (confitionData.subConditionType_Element == ChangePropertyConditionData.SubConditionType_Element.ElementCount)
					{
						changeCount++;
					}
				}
			}
			changeCount = Math.Min(changeCount, confitionData.maxChangeCount);
			break;
		}
		case ChangePropertyConditionData.ConditionType.CurSkillTag:
		{
			int curSkillId = aliveEntity.data.skillSyncInfo.curSkillId;
			if (curSkillId > 0)
			{
				result = aliveEntity.data.skillProperty.GetSkill(curSkillId).config.GetSkillTag().Contains((int)confitionData.skillTag);
			}
			break;
		}
		case ChangePropertyConditionData.ConditionType.TargetType:
		{
			EEntityTypeFilter targetEntityTypeFilter = (EEntityTypeFilter)confitionData.targetEntityTypeFilter;
			result = targetEntityTypeFilter == EEntityTypeFilter.NONE || EntityUtility.CheckAffectedEntityType(aliveEntity.data.entityType, targetEntityTypeFilter);
			break;
		}
		case ChangePropertyConditionData.ConditionType.TargetMonsterType:
		{
			TDEnemy tDEnemy = default;
			if (aliveEntity is MonsterEntity monsterEntity)
			{
				tDEnemy = monsterEntity.data.config;
			}
			if (aliveEntity is KiBoBossEntity kiBoBossEntity)
			{
				tDEnemy = kiBoBossEntity.data.config;
			}
			if (tDEnemy != default(TDEnemy))
			{
				int targetMonsterTypeMask = confitionData.targetMonsterTypeMask;
				int num = 1 << tDEnemy.enemyType;
				result = (targetMonsterTypeMask & num) != 0;
			}
			break;
		}
		}
		return result;
	}
}
