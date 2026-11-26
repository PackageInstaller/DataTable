using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Service;
using Lens.Framework;
using Protocal.Cs;
using UnityEngine.Rendering;

namespace Lens.Gameplay.Modules.BigWorld;

public static class SummonPropertyCreateFactory
{
	public static int GetSummonLevel(ESummonInheritType summonInheritType, int ownerLevel, int skillId, bool needSummonLevel, EntityHandle owner)
	{
		int result = ownerLevel;
		switch (summonInheritType)
		{
		case ESummonInheritType.Attribute:
			result = ownerLevel;
			break;
		case ESummonInheritType.Level:
			if (needSummonLevel)
			{
				result = ownerLevel;
			}
			break;
		case ESummonInheritType.SkillLevel:
			result = GetSkillLevel(skillId, owner);
			break;
		}
		return result;
	}

	public static int GetSkillLevel(int skillId, EntityHandle owner)
	{
		AliveEntity entity = owner.GetEntity<AliveEntity>();
		TDSkill data = TDBaseTable<TDSkillTable, TDSkill, int>.GetData(skillId);
		SkillProperty.Skill skill = entity.data.skillProperty.GetSkill(skillId);
		if (skill != null)
		{
			return skill.skillLevel;
		}
		if (data.parentSkill > 0)
		{
			skill = entity.data.skillProperty.GetSkill(data.parentSkill);
			if (skill != null)
			{
				return skill.skillLevel;
			}
		}
		return 1;
	}

	public static void BuildSummonBattleProperty(Dictionary<int, BattlePropertyData> targetProperty, ESummonedEntityType summonedEntityType, int configID, int lv, Dictionary<int, AttrInfo> inheritAttrs = null)
	{
		targetProperty?.Clear();
		switch (summonedEntityType)
		{
		case ESummonedEntityType.Enemy:
			BuildSummonMonsterBattleProperty(targetProperty, configID, lv, inheritAttrs);
			break;
		case ESummonedEntityType.Item:
			BuildSummonItemBattleProperty(targetProperty, inheritAttrs);
			break;
		case ESummonedEntityType.KiBoPet:
			BuildSummonPetBattleProperty(targetProperty, configID, lv, inheritAttrs);
			break;
		case ESummonedEntityType.KiBoMonster:
			BuildSummonMonsterBattleProperty(targetProperty, configID, lv, inheritAttrs);
			break;
		}
	}

	private static void BuildSummonItemBattleProperty(Dictionary<int, BattlePropertyData> targetProperty, Dictionary<int, AttrInfo> inheritAttrs = null)
	{
		Dictionary<int, AttrInfo> dictionary = DictionaryPool<int, AttrInfo>.Get();
		dictionary.Clear();
		if (inheritAttrs != null && inheritAttrs.Count > 0)
		{
			foreach (KeyValuePair<int, AttrInfo> inheritAttr in inheritAttrs)
			{
				dictionary.set_Item(inheritAttr.Key, inheritAttr.Value);
			}
		}
		SetAllBasePropertyValue(dictionary, targetProperty);
		dictionary.Clear();
		DictionaryPool<int, AttrInfo>.Release(dictionary);
	}

	private static void BuildSummonPetBattleProperty(Dictionary<int, BattlePropertyData> targetProperty, int configID, int lv, Dictionary<int, AttrInfo> inheritAttrs = null)
	{
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(configID);
		Dictionary<int, float> baseAttribute = DataPropertyUtility.GetBaseTemplateValueData(data).GetBaseAttribute();
		Dictionary<int, float> baseAttribute2 = DataPropertyUtility.GetGrowTemplateValue(lv).GetBaseAttribute();
		Dictionary<int, AttrInfo> dictionary = DictionaryPool<int, AttrInfo>.Get();
		dictionary.Clear();
		Dictionary<int, float> dictionary2 = DictionaryPool<int, float>.Get();
		dictionary2.Clear();
		DataPropertyUtility.AddBaseAttrConfig(baseAttribute, dictionary2);
		DataPropertyUtility.AddGrowAttrConfig(baseAttribute2, dictionary2, dictionary);
		Dictionary<int, float> kiboBaseAttribute = data.GetKiboBaseAttribute();
		if (kiboBaseAttribute != null)
		{
			foreach (KeyValuePair<int, float> item in kiboBaseAttribute)
			{
				dictionary.set_Item(item.Key, DataPropertyUtility.BuildAttrInfo(item.Key, item.Value));
			}
		}
		int[] battlePropertyRatioFilter = DataPropertyUtility.battlePropertyRatioFilter;
		foreach (int key in battlePropertyRatioFilter)
		{
			if (dictionary.TryGetValue(key, out var value))
			{
				value.baseValue /= 10000.ToFloat();
				dictionary.set_Item(key, value);
			}
		}
		DataPropertyUtility.CalcuateKiBoFinalValue(EBattlePropertyType.MAXHP, EBattlePropertyType.PER_MAXHP, EBattlePropertyType.EXTRA_MAXHP, dictionary);
		DataPropertyUtility.CalcuateKiBoFinalValue(EBattlePropertyType.ATK, EBattlePropertyType.PER_ATK, EBattlePropertyType.EXTRA_ATK, dictionary);
		DataPropertyUtility.CalcuateKiBoFinalValue(EBattlePropertyType.DEF, EBattlePropertyType.PER_DEF, EBattlePropertyType.EXTRA_DEF, dictionary);
		Dictionary<int, float> dict = new Dictionary<int, float>();
		TDGameTable.GetData("KIBO_DUEL_TEMPLATE_PERCENT").value.ToDict(ref dict);
		Dictionary<int, float> dict2 = new Dictionary<int, float>();
		TDGameTable.GetData("KIBO_DUEL_TEMPLATE_FIXED").value.ToDict(ref dict2);
		DataPropertyUtility.ApplyAttrKiBoCoefficient(dictionary, dict, dict2);
		if (inheritAttrs != null && inheritAttrs.Count > 0)
		{
			foreach (KeyValuePair<int, AttrInfo> inheritAttr in inheritAttrs)
			{
				dictionary.set_Item(inheritAttr.Key, inheritAttr.Value);
			}
		}
		SetAllBasePropertyValue(dictionary, targetProperty);
		dictionary.Clear();
		dictionary2.Clear();
		DictionaryPool<int, AttrInfo>.Release(dictionary);
		DictionaryPool<int, float>.Release(dictionary2);
	}

	private static void BuildSummonMonsterBattleProperty(Dictionary<int, BattlePropertyData> targetProperty, int configID, int lv, Dictionary<int, AttrInfo> inheritAttrs = null)
	{
		int val = lv;
		val = MyMath.Max(1, val);
		TDEnemy data = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(configID);
		TDUnitProperty data2 = TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetData(data.propertyId);
		TDEnemyPack data3 = TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetData(configID);
		int num = ((data3.templateID == 0) ? data.enemyType : data3.templateID);
		int key = (3000 + num) * 1000 + val;
		TDTemplateValue data4 = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(data2.baseAttributeId);
		TDTemplateValue data5 = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(key);
		Dictionary<int, AttrInfo> dictionary = FormulaUtility.CalculateAttribute(data4, data5);
		if (inheritAttrs != null && inheritAttrs.Count > 0)
		{
			foreach (AttrInfo value in inheritAttrs.Values)
			{
				dictionary.set_Item(value.id, value);
			}
		}
		SetAllBasePropertyValue(dictionary, targetProperty);
	}

	public static void SyncBuildAttrInfo(List<BattleAttrbuteChangeInfo> attrButeInfos, Dictionary<int, AttrInfo> attrInfos)
	{
		for (int i = 0; i < attrButeInfos.Count; i++)
		{
			AttrInfo value = default;
			BattleAttrbuteChangeInfo battleAttrbuteChangeInfo = attrButeInfos.get_Item(i);
			value.id = (int)battleAttrbuteChangeInfo.attrId;
			for (int j = 0; j < battleAttrbuteChangeInfo.attrValues.Count; j++)
			{
				BattleAttrValue battleAttrValue = battleAttrbuteChangeInfo.attrValues.get_Item(j);
				switch ((EntitySyncBattleProperty.BattleAttrSubType)battleAttrValue.attrType)
				{
				case EntitySyncBattleProperty.BattleAttrSubType.BaseValue:
					value.baseValue = battleAttrValue.value;
					break;
				case EntitySyncBattleProperty.BattleAttrSubType.ExtraValue:
					value.extraValue = battleAttrValue.value;
					break;
				case EntitySyncBattleProperty.BattleAttrSubType.PercentValue:
					value.percent = battleAttrValue.value;
					break;
				}
			}
			attrInfos.Add(value.id, value);
		}
	}

	public static void SetAllBasePropertyValue(Dictionary<int, AttrInfo> baseAttribute, Dictionary<int, BattlePropertyData> targetProperty)
	{
		foreach (KeyValuePair<int, TDBattleInfo> item in TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetInstance())
		{
			TDBattleInfo value = item.Value;
			if (!baseAttribute.ContainsKey(value.attrVal) && value.attrDefault != -10000)
			{
				baseAttribute.Add(value.attrVal, new AttrInfo
				{
					id = value.attrVal,
					baseValue = value.attrDefault,
					extraValue = 0f,
					percent = 0f
				});
			}
		}
		foreach (KeyValuePair<int, AttrInfo> item2 in baseAttribute)
		{
			if (!targetProperty.ContainsKey(item2.Key))
			{
				targetProperty.Add(item2.Key, ClassManager.Get<BattlePropertyData>());
			}
			targetProperty.get_Item(item2.Key).SetPropertyId(item2.Key);
			targetProperty.get_Item(item2.Key).SetExternalBaseProperty(item2.Value.baseValue);
			targetProperty.get_Item(item2.Key).SetExternalExtraValue(item2.Value.extraValue);
			targetProperty.get_Item(item2.Key).SetExternalPercentValue(item2.Value.percent);
		}
	}
}
