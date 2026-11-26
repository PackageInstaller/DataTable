using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Cysharp.Text;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.BattleSimulator;
using Lens.Gameplay.Modules.BigWorld.KiboDuelSimulator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public static class DataPropertyUtility
{
	public struct TowerPropertyInitInfo
	{
		public int configID;

		public Vector3 position;

		public Quaternion rotation;

		public ECampType campType;

		public int level;
	}

	public struct KiBoPropertyInitInfo
	{
		public int configID;

		public int level;

		public Vector3 position;

		public Quaternion rotation;

		public ECampType campType;

		public List<AttrInfo> injectAttrs;

		public Dictionary<int, int> skillLevels;

		public Dictionary<int, InjectData.SkillInfo> skillsFromServer;

		public uint kiboSimulatorSolt;
	}

	private const string s_grow_id = "PETGROW_ID";

	private const int i_kiboring_offset = 1000;

	public static int[] battlePropertyRatioFilter = new int[6] { 1, 3, 5, 201, 229, 230 };

	public static List<int> battlePropertyRatioFilterList = new List<int> { 1, 3, 5, 201, 229, 230 };

	private const int petSkillTagMountCraftAxe = 503;

	private const int petSkillTagMountCraftPickaxe = 504;

	private static readonly Dictionary<int, HashSet<int>> s_mountCraftTagToolTypes = new Dictionary<int, HashSet<int>>
	{
		{
			503,
			new HashSet<int> { 1 }
		},
		{
			504,
			new HashSet<int> { 2, 3, 4 }
		}
	};

	public static TDTemplateValue GetGrowTemplateValue(int level)
	{
		int num = TDGameExtend.intVal(TDGameTable.GetData("PETGROW_ID"));
		if (Macro.IsKiboRingSimulator || KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVP || KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVE)
		{
			num += 1000;
		}
		return TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(num + level);
	}

	public static TDTemplateValue GetBaseTemplateValueData(TDPet config)
	{
		int key = config.propertyId;
		if ((Macro.IsKiboRingSimulator || KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVP || KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVE) && config.kiboArenaBaseTemplateID > 0)
		{
			key = config.kiboArenaBaseTemplateID;
		}
		return TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(key);
	}

	public static void InitTowerData(TowerData data, TowerPropertyInitInfo info)
	{
		TDPet data2 = TDBaseTable<TDPetTable, TDPet, int>.GetData(info.configID);
		TDUnit data3 = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(data2.unitId);
		TDUnitProperty data4 = TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetData(data2.propertyId);
		data.SetConfigId(info.configID);
		data.SetConfigName(data2.name.value);
		data.SetCampType(info.campType);
		data.SetCollisionType(data2.collisionType);
		data.SetCorpseTime(data3.corpseTime);
		data.SetBehaviorTreeID(data4.behavior);
		data.SetUnitConfig(data3);
		data.SetUnitPropertyConfig(data4);
		data.SetLevel(info.level);
		data.aiProperty.SetConfrontDistance(data4.confrontDistance.ToFloat().ToFloat());
		string aiPath = TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetData(data4.behavior).kiboBehaviorTree[0];
		data.SetAiPath(aiPath);
		int towerSkillLevel = GetTowerSkillLevel(info);
		List<List<int>> kiboSkillList = data2.kiboSkillList;
		for (int i = 0; i < kiboSkillList.Count; i++)
		{
			int skillSlot = kiboSkillList.get_Item(i).get_Item(0);
			int skillId = kiboSkillList.get_Item(i).get_Item(1);
			data.skillProperty.skillInitData.skillList.Add(new SkillBaseData
			{
				skillId = skillId,
				skillSlot = skillSlot,
				skillLevel = towerSkillLevel
			});
		}
		foreach (KeyValuePair<int, int> bPropertyskill in data2.bPropertyskillList)
		{
			data.skillProperty.skillInitData.passiveSkillList.Add(new SkillBaseData
			{
				skillId = bPropertyskill.Value,
				skillSlot = bPropertyskill.Key,
				skillLevel = towerSkillLevel
			});
		}
		foreach (KeyValuePair<int, int> kiboBPropertyskill in data2.kiboBPropertyskillList)
		{
			data.skillProperty.skillInitData.passiveSkillList.Add(new SkillBaseData
			{
				skillId = kiboBPropertyskill.Value,
				skillSlot = kiboBPropertyskill.Key,
				skillLevel = towerSkillLevel
			});
		}
		Dictionary<int, float> baseAttribute = GetBaseTemplateValueData(data2).GetBaseAttribute();
		Dictionary<int, AttrInfo> dictionary = new Dictionary<int, AttrInfo>();
		Dictionary<int, float> baseAttribute2 = GetGrowTemplateValue(info.level).GetBaseAttribute();
		Dictionary<int, float> dictionary2 = new Dictionary<int, float>();
		AddBaseAttrConfig(baseAttribute, dictionary2);
		AddSkillBaseAttrConfig(data.skillProperty.skillInitData.skillList, dictionary2);
		AddSkillBaseAttrConfig(data.skillProperty.skillInitData.passiveSkillList, dictionary2);
		AddGrowAttrConfig(baseAttribute2, dictionary2, dictionary);
		Dictionary<int, float> kiboBaseAttribute = data2.GetKiboBaseAttribute();
		if (kiboBaseAttribute != null)
		{
			foreach (KeyValuePair<int, float> item in kiboBaseAttribute)
			{
				dictionary.set_Item(item.Key, BuildAttrInfo(item.Key, item.Value));
			}
		}
		int[] array = battlePropertyRatioFilter;
		foreach (int key in array)
		{
			if (dictionary.TryGetValue(key, out var value))
			{
				value.baseValue /= 10000.ToFloat();
				dictionary.set_Item(key, value);
			}
		}
		CalcuateKiBoFinalValue(EBattlePropertyType.MAXHP, EBattlePropertyType.PER_MAXHP, EBattlePropertyType.EXTRA_MAXHP, dictionary);
		CalcuateKiBoFinalValue(EBattlePropertyType.ATK, EBattlePropertyType.PER_ATK, EBattlePropertyType.EXTRA_ATK, dictionary);
		CalcuateKiBoFinalValue(EBattlePropertyType.DEF, EBattlePropertyType.PER_DEF, EBattlePropertyType.EXTRA_DEF, dictionary);
		if (!Macro.IsKiboRingSimulator && KiboDuelAPI.kiboDuelType != ClientKiboDuelType.KiboRing_PVP && KiboDuelAPI.kiboDuelType != ClientKiboDuelType.KiboRing_PVE)
		{
			Dictionary<int, float> dict = new Dictionary<int, float>();
			TDGameTable.GetData("KIBO_DUEL_TEMPLATE_PERCENT").value.ToDict(ref dict);
			Dictionary<int, float> dict2 = new Dictionary<int, float>();
			TDGameTable.GetData("KIBO_DUEL_TEMPLATE_FIXED").value.ToDict(ref dict2);
			ApplyAttrKiBoCoefficient(dictionary, dict, dict2, isTower: true);
		}
		data.SetAllBasePropertyValue(dictionary);
		data.aliveProperty.GetBattlePropertyData(113)?.SetIsReadOnly(_isReadOnly: true);
	}

	public static int GetTowerSkillLevel(TowerPropertyInitInfo info)
	{
		return GetKiBoSkillLevel(info.configID, info.level);
	}

	public static int GetKiBoSkillLevel(EntityManager.CreateRobotKiBoData info)
	{
		return GetKiBoSkillLevel(info.petID, info.level);
	}

	public static int GetKiBoSkillLevel(int petID, int level)
	{
		int result = 1;
		foreach (KeyValuePair<int, TDPetSkill> item in TDBaseTable<TDPetSkillTable, TDPetSkill, int>.GetInstance())
		{
			TDPetSkill value = item.Value;
			if (petID == value.petId && level >= value.petLevel)
			{
				result = value.skillLevel;
			}
		}
		return result;
	}

	public static void InitRobotKiBoData(KiBoData data, EntityManager.CreateRobotKiBoData info)
	{
		TDPet data2 = TDBaseTable<TDPetTable, TDPet, int>.GetData(info.petID);
		TDUnit data3 = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(data2.unitId);
		TDUnitProperty data4 = TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetData(data2.propertyId);
		data.SetConfig(data2);
		data.SetConfigId(info.petID);
		data.SetConfigName(data2.name.value);
		data.SetCampType(info.campType);
		data.SetCollisionType(data2.collisionType);
		data.SetCorpseTime(data3.corpseTime);
		data.SetBehaviorTreeID(data4.behavior);
		data.SetUnitConfig(data3);
		data.SetUnitPropertyConfig(data4);
		data.SetLevel(info.level);
		data.source_pet_guid = data.source_pet_guid;
		data.aiProperty.SetConfrontDistance(data4.confrontDistance.ToFloat().ToFloat());
		TDBattleBehaviortree data5 = TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetData(data4.behavior);
		string aiPath = data5.kiboBehaviorTree[0];
		if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVE || KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVP)
		{
			aiPath = data5.kiboArenaBehaviorTree[0];
		}
		data.SetAiPath(aiPath);
		if (info.useSimulatorData)
		{
			KiboDuelSimulatorEntityData kiboDuelSimulatorEntityData = null;
			kiboDuelSimulatorEntityData = ((info.campType != ECampType.Red) ? ((KiboDuelSimulatorEntityData)KiboDuelSimulatorManager.instance.kiboDuelTeam.heroData) : ((KiboDuelSimulatorEntityData)KiboDuelSimulatorManager.instance.kiboDuelTeam.enemyData));
			data.source_pet_guid = kiboDuelSimulatorEntityData.kiboTeamList.get_Item(info.kiboSimulatorSolt).source_pet_guid;
			List<List<SkillBaseData>> skillInfo = kiboDuelSimulatorEntityData.GetSkillInfo(info.kiboSimulatorSolt);
			for (int i = 0; i < skillInfo.get_Item(0).Count; i++)
			{
				SkillBaseData skillBaseData = skillInfo.get_Item(0).get_Item(i);
				data.skillProperty.skillInitData.passiveSkillList.Add(new SkillBaseData
				{
					skillId = skillBaseData.skillId,
					skillSlot = skillBaseData.skillSlot,
					skillLevel = skillBaseData.skillLevel
				});
			}
			for (int j = 0; j < skillInfo.get_Item(1).Count; j++)
			{
				SkillBaseData skillBaseData2 = skillInfo.get_Item(1).get_Item(j);
				data.skillProperty.skillInitData.skillList.Add(new SkillBaseData
				{
					skillId = skillBaseData2.skillId,
					skillSlot = skillBaseData2.skillSlot,
					skillLevel = skillBaseData2.skillLevel
				});
			}
		}
		else
		{
			int kiBoSkillLevel = GetKiBoSkillLevel(info);
			List<List<int>> kiboSkillList = data2.kiboSkillList;
			for (int k = 0; k < kiboSkillList.Count; k++)
			{
				int skillSlot = kiboSkillList.get_Item(k).get_Item(0);
				int skillId = kiboSkillList.get_Item(k).get_Item(1);
				data.skillProperty.skillInitData.skillList.Add(new SkillBaseData
				{
					skillId = skillId,
					skillSlot = skillSlot,
					skillLevel = kiBoSkillLevel
				});
			}
			foreach (KeyValuePair<int, int> bPropertyskill in data2.bPropertyskillList)
			{
				data.skillProperty.skillInitData.passiveSkillList.Add(new SkillBaseData
				{
					skillId = bPropertyskill.Value,
					skillSlot = bPropertyskill.Key,
					skillLevel = kiBoSkillLevel
				});
			}
			foreach (KeyValuePair<int, int> kiboBPropertyskill in data2.kiboBPropertyskillList)
			{
				data.skillProperty.skillInitData.passiveSkillList.Add(new SkillBaseData
				{
					skillId = kiboBPropertyskill.Value,
					skillSlot = kiboBPropertyskill.Key,
					skillLevel = kiBoSkillLevel
				});
			}
			foreach (int kiboDna in data2.kiboDnaList)
			{
				data.skillProperty.skillInitData.passiveSkillList.Add(new SkillBaseData
				{
					skillId = kiboDna,
					skillSlot = 0,
					skillLevel = kiBoSkillLevel
				});
			}
		}
		Dictionary<int, float> baseAttribute = GetBaseTemplateValueData(data2).GetBaseAttribute();
		Dictionary<int, float> baseAttribute2 = GetGrowTemplateValue(info.level).GetBaseAttribute();
		Dictionary<int, AttrInfo> dictionary = new Dictionary<int, AttrInfo>();
		Dictionary<int, float> dictionary2 = new Dictionary<int, float>();
		AddBaseAttrConfig(baseAttribute, dictionary2);
		AddSkillBaseAttrConfig(data.skillProperty.skillInitData.skillList, dictionary2);
		AddSkillBaseAttrConfig(data.skillProperty.skillInitData.passiveSkillList, dictionary2);
		AddGrowAttrConfig(baseAttribute2, dictionary2, dictionary);
		Dictionary<int, float> kiboBaseAttribute = data2.GetKiboBaseAttribute();
		if (kiboBaseAttribute != null)
		{
			foreach (KeyValuePair<int, float> item in kiboBaseAttribute)
			{
				dictionary.set_Item(item.Key, BuildAttrInfo(item.Key, item.Value));
			}
		}
		dictionary.set_Item(110, BuildAttrInfo(110, 0f));
		dictionary.set_Item(226, BuildAttrInfo(226, 0f));
		dictionary.set_Item(227, BuildAttrInfo(227, 0f));
		dictionary.set_Item(105, BuildAttrInfo(105, 0f));
		int[] array = battlePropertyRatioFilter;
		foreach (int key in array)
		{
			if (dictionary.TryGetValue(key, out var value))
			{
				value.baseValue /= 10000.ToFloat();
				dictionary.set_Item(key, value);
			}
		}
		CalcuateKiBoFinalValue(EBattlePropertyType.MAXHP, EBattlePropertyType.PER_MAXHP, EBattlePropertyType.EXTRA_MAXHP, dictionary);
		CalcuateKiBoFinalValue(EBattlePropertyType.ATK, EBattlePropertyType.PER_ATK, EBattlePropertyType.EXTRA_ATK, dictionary);
		CalcuateKiBoFinalValue(EBattlePropertyType.DEF, EBattlePropertyType.PER_DEF, EBattlePropertyType.EXTRA_DEF, dictionary);
		if (!Macro.IsKiboRingSimulator && KiboDuelAPI.kiboDuelType != ClientKiboDuelType.KiboRing_PVP && KiboDuelAPI.kiboDuelType != ClientKiboDuelType.KiboRing_PVE)
		{
			Dictionary<int, float> dict = new Dictionary<int, float>();
			TDGameTable.GetData("KIBO_DUEL_TEMPLATE_PERCENT").value.ToDict(ref dict);
			Dictionary<int, float> dict2 = new Dictionary<int, float>();
			TDGameTable.GetData("KIBO_DUEL_TEMPLATE_FIXED").value.ToDict(ref dict2);
			ApplyAttrKiBoCoefficient(dictionary, dict, dict2);
		}
		if (info.injectAttrs != null)
		{
			foreach (AttrInfo injectAttr in info.injectAttrs)
			{
				dictionary.set_Item(injectAttr.id, injectAttr);
			}
		}
		data.SetAllBasePropertyValue(dictionary);
		data.aliveProperty.GetBattlePropertyData(113)?.SetIsReadOnly(_isReadOnly: true);
	}

	public static Dictionary<int, AttrInfo> GetSimulatorAttribute(int kiboId, int level, List<SkillBaseData> skillList, List<SkillBaseData> passiveList)
	{
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(kiboId);
		Dictionary<int, float> baseAttribute = GetBaseTemplateValueData(data).GetBaseAttribute();
		Dictionary<int, float> baseAttribute2 = GetGrowTemplateValue(level).GetBaseAttribute();
		Dictionary<int, AttrInfo> dictionary = new Dictionary<int, AttrInfo>();
		Dictionary<int, float> dictionary2 = new Dictionary<int, float>();
		AddBaseAttrConfig(baseAttribute, dictionary2);
		AddSkillBaseAttrConfig(skillList, dictionary2);
		AddSkillBaseAttrConfig(passiveList, dictionary2);
		AddGrowAttrConfig(baseAttribute2, dictionary2, dictionary);
		Dictionary<int, float> kiboBaseAttribute = data.GetKiboBaseAttribute();
		if (kiboBaseAttribute != null)
		{
			foreach (KeyValuePair<int, float> item in kiboBaseAttribute)
			{
				dictionary.set_Item(item.Key, BuildAttrInfo(item.Key, item.Value));
			}
		}
		dictionary.set_Item(110, BuildAttrInfo(110, 0f));
		dictionary.set_Item(226, BuildAttrInfo(226, 0f));
		dictionary.set_Item(227, BuildAttrInfo(227, 0f));
		dictionary.set_Item(105, BuildAttrInfo(105, 0f));
		int[] array = battlePropertyRatioFilter;
		foreach (int key in array)
		{
			if (dictionary.TryGetValue(key, out var value))
			{
				value.baseValue /= 10000.ToFloat();
				dictionary.set_Item(key, value);
			}
		}
		CalcuateKiBoFinalValue(EBattlePropertyType.MAXHP, EBattlePropertyType.PER_MAXHP, EBattlePropertyType.EXTRA_MAXHP, dictionary);
		CalcuateKiBoFinalValue(EBattlePropertyType.ATK, EBattlePropertyType.PER_ATK, EBattlePropertyType.EXTRA_ATK, dictionary);
		CalcuateKiBoFinalValue(EBattlePropertyType.DEF, EBattlePropertyType.PER_DEF, EBattlePropertyType.EXTRA_DEF, dictionary);
		if (!Macro.IsKiboRingSimulator && KiboDuelAPI.kiboDuelType != ClientKiboDuelType.KiboRing_PVP && KiboDuelAPI.kiboDuelType != ClientKiboDuelType.KiboRing_PVE)
		{
			Dictionary<int, float> dict = new Dictionary<int, float>();
			TDGameTable.GetData("KIBO_DUEL_TEMPLATE_PERCENT").value.ToDict(ref dict);
			Dictionary<int, float> dict2 = new Dictionary<int, float>();
			TDGameTable.GetData("KIBO_DUEL_TEMPLATE_FIXED").value.ToDict(ref dict2);
			ApplyAttrKiBoCoefficient(dictionary, dict, dict2);
		}
		return dictionary;
	}

	public static void ApplyAttrKiBoCoefficient(Dictionary<int, AttrInfo> attribute, Dictionary<int, float> coefficient, Dictionary<int, float> fixedCoefficient, bool isTower = false)
	{
		if (coefficient != null)
		{
			foreach (KeyValuePair<int, float> item in coefficient)
			{
				if ((!isTower || item.Key != 1) && attribute.TryGetValue(item.Key, out var value))
				{
					value.baseValue *= item.Value;
					attribute.set_Item(value.id, value);
				}
			}
		}
		if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboDuel_PVE)
		{
			int currentLevel = KiboDuelAPI.GetCurrentLevel();
			if (currentLevel != 0 && !isTower)
			{
				TDKiboDuel data = TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(currentLevel);
				if (null != data)
				{
					float potentialValue = data.potentialValue;
					if (potentialValue > 0.001f)
					{
						SetAttrInfo(attribute, EBattlePropertyType.ATK, potentialValue);
						SetAttrInfo(attribute, EBattlePropertyType.DEF, potentialValue);
						SetAttrInfo(attribute, EBattlePropertyType.MAXHP, potentialValue);
					}
				}
			}
		}
		if (fixedCoefficient != null)
		{
			foreach (KeyValuePair<int, float> item2 in fixedCoefficient)
			{
				if ((!isTower || item2.Key != 1) && attribute.TryGetValue(item2.Key, out var value2))
				{
					value2.baseValue += item2.Value;
					attribute.set_Item(value2.id, value2);
				}
			}
		}
		if (isTower)
		{
			float num = TDGameExtend.floatVal(TDGameTable.GetData("KIBO_DUEL_TOWER_ATK_PERCENT"));
			float num2 = TDGameExtend.floatVal(TDGameTable.GetData("KIBO_DUEL_TOWER_ATK_FIXED"));
			attribute.TryGetValue(1, out var value3);
			value3.baseValue = num * value3.baseValue + num2;
			attribute.set_Item(1, value3);
		}
	}

	private static void SetAttrInfo(Dictionary<int, AttrInfo> attribute, EBattlePropertyType type, float potentialValue)
	{
		attribute.TryGetValue((int)type, out var value);
		value.baseValue = potentialValue * value.baseValue;
		attribute.set_Item((int)type, value);
	}

	private static void ApplyAttrKiBoCoefficient(Dictionary<int, AttrInfo> attribute, int attributeID, float rate, float fixedCoefficient)
	{
		if (attribute.TryGetValue(attributeID, out var value))
		{
			value.baseValue = rate * value.baseValue + fixedCoefficient;
			attribute.set_Item(value.id, value);
		}
	}

	public static void CalcuateKiBoFinalValue(EBattlePropertyType baseVaule, EBattlePropertyType perValue, EBattlePropertyType extraValue, Dictionary<int, AttrInfo> attribute)
	{
		if (attribute.ContainsKey((int)baseVaule))
		{
			MyFloat myFloat = 0;
			if (attribute.ContainsKey((int)extraValue))
			{
				myFloat += (MyFloat)CalcuateExternalProperty(attribute.get_Item((int)extraValue));
			}
			MyFloat myFloat2 = 0;
			if (attribute.ContainsKey((int)perValue))
			{
				myFloat2 += (MyFloat)(CalcuateExternalProperty(attribute.get_Item((int)perValue)) / 10000f);
			}
			AttrInfo value = attribute.get_Item((int)baseVaule);
			value.extraValue = myFloat;
			value.percent = myFloat2;
			attribute.set_Item((int)baseVaule, value);
		}
	}

	public static AttrInfo BuildAttrInfo(int attrId, float attrValue)
	{
		return new AttrInfo
		{
			id = attrId,
			baseValue = attrValue,
			extraValue = 0f,
			percent = 0f
		};
	}

	private static void AddSkillBaseAttrConfig(List<SkillBaseData> skillList, Dictionary<int, float> attribute)
	{
		if (skillList == null)
		{
			return;
		}
		foreach (SkillBaseData skill in skillList)
		{
			if (TDBaseTable<TDSkillTable, TDSkill, int>.GetData(skill.skillId).skillType == 2)
			{
				TDSkillsubAttrup data = TDBaseTable<TDSkillsubAttrupTable, TDSkillsubAttrup, int>.GetData(skill.skillId);
				if (!(data == null))
				{
					AddBaseAttrConfig(data.GetAttributeList(), attribute);
				}
			}
		}
	}

	public static void AddBaseAttrConfig(Dictionary<int, float> baseAttribute, Dictionary<int, float> targetBaseAttr)
	{
		if (baseAttribute == null)
		{
			return;
		}
		foreach (KeyValuePair<int, float> item in baseAttribute)
		{
			if (targetBaseAttr.TryGetValue(item.Key, out var value))
			{
				targetBaseAttr.set_Item(item.Key, value + item.Value);
			}
			else
			{
				targetBaseAttr.Add(item.Key, item.Value);
			}
		}
	}

	public static void AddGrowAttrConfig(Dictionary<int, float> growAttribute, Dictionary<int, float> baseAttribute, Dictionary<int, AttrInfo> attribute)
	{
		if (growAttribute == null)
		{
			return;
		}
		foreach (KeyValuePair<int, float> item in growAttribute)
		{
			if (!attribute.TryGetValue(item.Key, out var value))
			{
				value = new AttrInfo
				{
					id = item.Key,
					extraValue = 0f,
					percent = 0f
				};
				if (baseAttribute.TryGetValue(item.Key, out var value2))
				{
					value.baseValue = item.Value * value2;
				}
				else
				{
					value.baseValue = item.Value;
				}
				attribute.set_Item(value.id, value);
			}
		}
	}

	public static void InitKiBoData(KiBoData data, KiBoPropertyInitInfo info)
	{
		TDPet data2 = TDBaseTable<TDPetTable, TDPet, int>.GetData(info.configID);
		TDUnit data3 = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(data2.unitId);
		TDUnitProperty data4 = TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetData(data2.propertyId);
		data.SetConfig(data2);
		data.SetConfigId(info.configID);
		data.SetConfigName(data2.name.value);
		data.SetCampType(info.campType);
		data.SetCollisionType(data2.collisionType);
		data.SetCorpseTime(data3.corpseTime);
		data.SetBehaviorTreeID(data4.behavior);
		data.SetUnitConfig(data3);
		data.SetUnitPropertyConfig(data4);
		data.SetLevel(info.level);
		data.aiProperty.SetConfrontDistance(data4.confrontDistance.ToFloat().ToFloat());
		TDBattleBehaviortree data5 = TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetData(data4.behavior);
		string aiPath = data5.kiboBehaviorTree[0];
		if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVE || KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVP)
		{
			aiPath = data5.kiboArenaBehaviorTree[0];
		}
		data.SetAiPath(aiPath);
		if (info.skillsFromServer != null && info.skillsFromServer.Count > 0)
		{
			int value = 1;
			foreach (KeyValuePair<int, InjectData.SkillInfo> item in info.skillsFromServer)
			{
				int skillSlot = item.Value.skillSlot;
				int skillId = item.Value.skillId;
				info.skillLevels?.TryGetValue(skillId, out value);
				List<List<int>> rPropertyskillList = data2.rPropertyskillList;
				Dictionary<int, int> fPropertyskillList = data2.fPropertyskillList;
				if (IsRpropertyskill(rPropertyskillList, skillId) || IsFpropertyskill(fPropertyskillList, skillId))
				{
					data.skillProperty.skillInitData.passiveSkillList.Add(new SkillBaseData
					{
						skillId = skillId,
						skillSlot = skillSlot,
						skillLevel = value
					});
				}
				else if (TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(skillId).skillLogicType == 6)
				{
					data.skillProperty.skillInitData.passiveSkillList.Add(new SkillBaseData
					{
						skillId = skillId,
						skillSlot = skillSlot,
						skillLevel = value
					});
				}
				else
				{
					data.skillProperty.skillInitData.skillList.Add(new SkillBaseData
					{
						skillId = skillId,
						skillSlot = skillSlot,
						skillLevel = value
					});
				}
			}
		}
		else if (Macro.IsKiboDuelSimulator)
		{
			List<List<SkillBaseData>> skillInfo = KiboDuelSimulatorManager.instance.kiboDuelTeam.heroData.GetSkillInfo((int)info.kiboSimulatorSolt);
			foreach (SkillBaseData item2 in skillInfo.get_Item(0))
			{
				data.skillProperty.skillInitData.passiveSkillList.Add(new SkillBaseData
				{
					skillId = item2.skillId,
					skillSlot = item2.skillSlot,
					skillLevel = item2.skillLevel
				});
			}
			foreach (SkillBaseData item3 in skillInfo.get_Item(1))
			{
				data.skillProperty.skillInitData.skillList.Add(new SkillBaseData
				{
					skillId = item3.skillId,
					skillSlot = item3.skillSlot,
					skillLevel = item3.skillLevel
				});
			}
		}
		if (info.injectAttrs != null && info.injectAttrs.Count > 0)
		{
			Dictionary<int, AttrInfo> dictionary = new Dictionary<int, AttrInfo>();
			foreach (AttrInfo injectAttr in info.injectAttrs)
			{
				dictionary.Add(injectAttr.id, injectAttr);
			}
			data.SetAllBasePropertyValue(dictionary);
		}
		data.aliveProperty.GetBattlePropertyData(113)?.SetIsReadOnly(_isReadOnly: true);
	}

	public static void InitKiBoDataMonster(KiBoData data, KiBoPropertyInitInfo info)
	{
		TDPet data2 = TDBaseTable<TDPetTable, TDPet, int>.GetData(info.configID);
		TDUnit data3 = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(data2.unitId);
		TDUnitProperty data4 = TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetData(data2.propertyId);
		data.SetConfig(data2);
		data.SetConfigId(info.configID);
		data.SetConfigName(data2.name.value);
		data.SetCampType(info.campType);
		data.SetCollisionType(data2.collisionType);
		data.SetCorpseTime(data3.corpseTime);
		data.SetBehaviorTreeID(data4.behavior);
		data.SetUnitConfig(data3);
		data.SetUnitPropertyConfig(data4);
		data.SetLevel(info.level);
		data.aiProperty.SetConfrontDistance(data4.confrontDistance.ToFloat().ToFloat());
		string aiPath = TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetData(data4.behavior).kiboBehaviorTree[0];
		data.SetAiPath(aiPath);
		if (info.skillsFromServer != null && info.skillsFromServer.Count > 0)
		{
			int value = 1;
			foreach (KeyValuePair<int, InjectData.SkillInfo> item in info.skillsFromServer)
			{
				int skillSlot = item.Value.skillSlot;
				int skillId = item.Value.skillId;
				info.skillLevels?.TryGetValue(skillId, out value);
				List<List<int>> rPropertyskillList = data2.rPropertyskillList;
				Dictionary<int, int> fPropertyskillList = data2.fPropertyskillList;
				if (IsRpropertyskill(rPropertyskillList, skillId) || IsFpropertyskill(fPropertyskillList, skillId))
				{
					data.skillProperty.skillInitData.passiveSkillList.Add(new SkillBaseData
					{
						skillId = skillId,
						skillSlot = skillSlot,
						skillLevel = value
					});
				}
				else if (TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(skillId).skillLogicType == 6)
				{
					data.skillProperty.skillInitData.passiveSkillList.Add(new SkillBaseData
					{
						skillId = skillId,
						skillSlot = skillSlot,
						skillLevel = value
					});
				}
				else
				{
					data.skillProperty.skillInitData.skillList.Add(new SkillBaseData
					{
						skillId = skillId,
						skillSlot = skillSlot,
						skillLevel = value
					});
				}
			}
		}
		else if (Macro.IsKiboDuelSimulator)
		{
			List<List<SkillBaseData>> skillInfo = KiboDuelSimulatorManager.instance.kiboDuelTeam.heroData.GetSkillInfo((int)info.kiboSimulatorSolt);
			foreach (SkillBaseData item2 in skillInfo.get_Item(0))
			{
				data.skillProperty.skillInitData.passiveSkillList.Add(new SkillBaseData
				{
					skillId = item2.skillId,
					skillSlot = item2.skillSlot,
					skillLevel = item2.skillLevel
				});
			}
			foreach (SkillBaseData item3 in skillInfo.get_Item(1))
			{
				data.skillProperty.skillInitData.skillList.Add(new SkillBaseData
				{
					skillId = item3.skillId,
					skillSlot = item3.skillSlot,
					skillLevel = item3.skillLevel
				});
			}
		}
		if (info.injectAttrs != null && info.injectAttrs.Count > 0)
		{
			Dictionary<int, AttrInfo> dictionary = new Dictionary<int, AttrInfo>();
			foreach (AttrInfo injectAttr in info.injectAttrs)
			{
				dictionary.Add(injectAttr.id, injectAttr);
			}
			data.SetAllBasePropertyValue(dictionary);
		}
		data.aliveProperty.GetBattlePropertyData(113)?.SetIsReadOnly(_isReadOnly: true);
	}

	public static void InitTowerData(TowerData data, KiBoPropertyInitInfo info)
	{
		TDPet data2 = TDBaseTable<TDPetTable, TDPet, int>.GetData(info.configID);
		TDUnit data3 = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(data2.unitId);
		TDUnitProperty data4 = TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetData(data2.propertyId);
		data.SetConfig(data2);
		data.SetConfigId(info.configID);
		data.SetConfigName(data2.name.value);
		data.SetCampType(info.campType);
		data.SetCollisionType(data2.collisionType);
		data.SetCorpseTime(data3.corpseTime);
		data.SetBehaviorTreeID(data4.behavior);
		data.SetUnitConfig(data3);
		data.SetUnitPropertyConfig(data4);
		data.SetLevel(info.level);
		data.aiProperty.SetConfrontDistance(data4.confrontDistance.ToFloat().ToFloat());
		string aiPath = TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetData(data4.behavior).kiboBehaviorTree[0];
		data.SetAiPath(aiPath);
		if (info.skillsFromServer != null && info.skillsFromServer.Count > 0)
		{
			int value = 1;
			foreach (KeyValuePair<int, InjectData.SkillInfo> item in info.skillsFromServer)
			{
				int skillSlot = item.Value.skillSlot;
				int skillId = item.Value.skillId;
				info.skillLevels?.TryGetValue(skillId, out value);
				List<List<int>> rPropertyskillList = data2.rPropertyskillList;
				Dictionary<int, int> fPropertyskillList = data2.fPropertyskillList;
				if (IsRpropertyskill(rPropertyskillList, skillId) || IsFpropertyskill(fPropertyskillList, skillId))
				{
					data.skillProperty.skillInitData.passiveSkillList.Add(new SkillBaseData
					{
						skillId = skillId,
						skillSlot = skillSlot,
						skillLevel = value
					});
				}
				else if (TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(skillId).skillLogicType == 6)
				{
					data.skillProperty.skillInitData.passiveSkillList.Add(new SkillBaseData
					{
						skillId = skillId,
						skillSlot = skillSlot,
						skillLevel = value
					});
				}
				else
				{
					data.skillProperty.skillInitData.skillList.Add(new SkillBaseData
					{
						skillId = skillId,
						skillSlot = skillSlot,
						skillLevel = value
					});
				}
			}
		}
		if (info.injectAttrs != null && info.injectAttrs.Count > 0)
		{
			Dictionary<int, AttrInfo> dictionary = new Dictionary<int, AttrInfo>();
			foreach (AttrInfo injectAttr in info.injectAttrs)
			{
				dictionary.Add(injectAttr.id, injectAttr);
			}
			data.SetAllBasePropertyValue(dictionary);
		}
		data.aliveProperty.GetBattlePropertyData(113)?.SetIsReadOnly(_isReadOnly: true);
	}

	private static void CollectSkinSkillIds(Dictionary<int, int> skillDict, List<int> target)
	{
		if (skillDict == null)
		{
			return;
		}
		foreach (KeyValuePair<int, int> item in skillDict)
		{
			target.Add(item.Value);
		}
	}

	private static void CollectSkinSkillIds(List<int> skillList, List<int> target)
	{
		if (skillList != null)
		{
			target.AddRange(skillList);
		}
	}

	public static Dictionary<int, int> GetSimulatorSkillList(Dictionary<int, int> skillDict, SkillProperty property)
	{
		if (skillDict == null || skillDict.Count <= 0)
		{
			return null;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (KeyValuePair<int, int> item in skillDict)
		{
			int key = item.Key;
			int value = item.Value;
			int mappedSkillId = property.GetMappedSkillId(value, out var _);
			dictionary.Add(key, mappedSkillId);
		}
		return dictionary;
	}

	public static List<int> GetSimulatorSkillList(List<int> skillDict, SkillProperty property)
	{
		if (skillDict == null || skillDict.Count <= 0)
		{
			return null;
		}
		List<int> list = new List<int>();
		foreach (int item in skillDict)
		{
			int mappedSkillId = property.GetMappedSkillId(item, out var _);
			list.Add(mappedSkillId);
		}
		return list;
	}

	public static void InitBaseSkillData(Dictionary<int, int> skillList, Dictionary<int, int> skillLevels, SkillProperty property)
	{
		if (skillList == null)
		{
			return;
		}
		int value = 1;
		foreach (KeyValuePair<int, int> skill in skillList)
		{
			int value2 = skill.Value;
			if (skillLevels != null && !skillLevels.TryGetValue(skill.Value, out value))
			{
				value = 1;
			}
			property.skillInitData.skillList.Add(new SkillBaseData
			{
				skillId = value2,
				skillSlot = skill.Key,
				skillLevel = value
			});
		}
	}

	public static void InitBaseSkillDataBySlot(Dictionary<int, int> skillList, Dictionary<int, Dictionary<int, int>> skillLevels, SkillProperty property)
	{
		if (skillList == null)
		{
			return;
		}
		int value = 1;
		foreach (KeyValuePair<int, int> skill in skillList)
		{
			if (skillLevels != null && skillLevels.TryGetValue(skill.Key, out var value2))
			{
				value2.TryGetValue(skill.Value, out value);
			}
			property.skillInitData.skillList.Add(new SkillBaseData
			{
				skillId = skill.Value,
				skillSlot = skill.Key,
				skillLevel = value
			});
		}
	}

	public static void InitBasePassiveSkillData(List<int> skillList, Dictionary<int, int> skillLevels, SkillProperty skillProperty, List<int> slotList = null)
	{
		if (skillList == null)
		{
			return;
		}
		int value = 1;
		for (int i = 0; i < skillList.Count; i++)
		{
			int skillSlot = slotList?.get_Item(i) ?? 0;
			int num = skillList.get_Item(i);
			if (skillLevels != null && !skillLevels.TryGetValue(num, out value))
			{
				value = 1;
			}
			skillProperty.skillInitData.passiveSkillList.Add(new SkillBaseData
			{
				skillId = num,
				skillSlot = skillSlot,
				skillLevel = value
			});
		}
	}

	public static void InitKiBoVersusSkillDataBySlot(List<int> skillList, List<int> skillSlotList, List<int> skillLevels, SkillProperty skillProperty)
	{
		if (skillList != null)
		{
			for (int i = 0; i < skillList.Count; i++)
			{
				int skillId = skillList.get_Item(i);
				int skillSlot = skillSlotList.get_Item(i);
				int skillLevel = skillLevels.get_Item(i);
				skillProperty.skillInitData.kiBoVersusSkillList.Add(new SkillBaseData
				{
					skillId = skillId,
					skillSlot = skillSlot,
					skillLevel = skillLevel
				});
			}
		}
	}

	public static void InitPopperPartySkillDataBySlot(Dictionary<int, int> skillDict, SkillProperty skillProperty)
	{
		if (skillDict == null)
		{
			return;
		}
		foreach (KeyValuePair<int, int> item in skillDict)
		{
			skillProperty.skillInitData.popperPartySkillList.Add(new SkillBaseData
			{
				skillId = item.Key,
				skillLevel = 1,
				skillSlot = item.Value
			});
		}
	}

	public static void InitBaseBackupSkillData(List<int> skillList, Dictionary<int, int> skillLevels, SkillProperty skillProperty)
	{
		if (skillList == null)
		{
			return;
		}
		int value = 1;
		for (int i = 0; i < skillList.Count; i++)
		{
			int num = skillList.get_Item(i);
			if (skillLevels != null && !skillLevels.TryGetValue(num, out value))
			{
				value = 1;
			}
			skillProperty.skillInitData.backupSkillList.Add(new SkillBaseData
			{
				skillId = num,
				skillSlot = 0,
				skillLevel = value
			});
		}
	}

	public static void InitMonsterData(MonsterData data, MonsterPropertyInitInfo info)
	{
		TDEnemy data2 = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(info.configID);
		TDUnit data3 = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(data2.unitId);
		TDUnitProperty data4 = TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetData(data2.propertyId);
		TDEnemyPack data5 = TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetData(data.EnemyPackId);
		if (data5 != null)
		{
			int propertyId = data5.propertyId;
			if (propertyId != 0)
			{
				data4 = TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetData(propertyId);
			}
		}
		data.SetConfig(data2);
		data.SetCollisionType(data2.collisionType);
		data.SetUnitConfig(data3);
		data.SetUnitPropertyConfig(data4);
		data.SetConfigId(info.configID);
		data.SetConfigName(data2.name.value);
		data.SetEntityType(EEntityType.Monster);
		data.SetCampType(info.campType);
		data.SetCorpseTime(data3.corpseTime);
		int num = data4.behavior;
		if (data.IsWorldMonster && data.AIId != 0)
		{
			TDWorldAi data6 = TDBaseTable<TDWorldAiTable, TDWorldAi, int>.GetData(data.AIId);
			if (data6 != null && data6.changeBattleTreeId != 0)
			{
				num = data6.changeBattleTreeId;
			}
		}
		data.SetBehaviorTreeID(num);
		string aiPath = TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetData(num).behaviorTree[0];
		data.SetAiPath(aiPath);
		data.SetEnemyType((EMonsterType)data2.enemyType);
		data.aiProperty.SetConfrontDistance(data4.confrontDistance.ToFloat().ToFloat());
		data.SetLevel(info.level);
		int attackSkillIdLevel = 1;
		data.skillProperty.skillInitData.attackSkillId = data2.attackSkill;
		data.skillProperty.skillInitData.attackSkillIdLevel = attackSkillIdLevel;
		InitBaseSkillData(data2.GetSkillList(), info.skillLevels, data.skillProperty);
		InitBasePassiveSkillData(data2.GetPassiveSkillList(), info.skillLevels, data.skillProperty);
		InitBaseBackupSkillData(data2.GetPBackupSkillList(), info.skillLevels, data.skillProperty);
		int level = info.level;
		level = MyMath.Max(1, level);
		TDEnemyPack data7 = TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetData((data.EnemyPackId == 0) ? data.configId : data.EnemyPackId);
		int num2 = ((data7.templateID == 0) ? data.config.enemyType : data7.templateID);
		int key = (3000 + num2) * 1000 + level;
		TDTemplateValue data8 = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(data4.baseAttributeId);
		TDTemplateValue data9 = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(key);
		Dictionary<int, AttrInfo> dictionary = FormulaUtility.CalculateAttribute(data8, data9);
		if (info.injectAttrs != null && info.injectAttrs.Count > 0)
		{
			foreach (AttrInfo value4 in info.injectAttrs.Values)
			{
				dictionary.set_Item(value4.id, value4);
			}
		}
		if (info.attScale != null && info.attScale.Count > 0)
		{
			foreach (KeyValuePair<int, int> item in info.attScale)
			{
				if (dictionary.TryGetValue(item.Key, out var value))
				{
					value.baseValue *= (float)item.Value / 10000f;
					dictionary.set_Item(item.Key, value);
				}
			}
		}
		if (data2.IsMultipleHp())
		{
			data.aliveProperty.SetHpCount(data2.GetHpIndex().Count);
			if (AzurWorld.service.entity.TryGetEntityFightInfo(data.UUID, out var entityFightInfo))
			{
				data.aliveProperty.SetHpIndex((int)entityFightInfo.phase);
				if (dictionary.TryGetValue(5, out var value2))
				{
					data.SetMultipleHpInfo(value2, data2.GetHpIndex());
					dictionary.set_Item(5, data.GetMultipleHpByHpIndex((int)entityFightInfo.phase));
				}
			}
			else
			{
				data.aliveProperty.SetHpIndex(0);
				if (dictionary.TryGetValue(5, out var value3))
				{
					data.SetMultipleHpInfo(value3, data2.GetHpIndex());
					dictionary.set_Item(5, data.GetMultipleHpByHpIndex(0));
				}
			}
		}
		data.SetAllBasePropertyValue(dictionary);
	}

	public static void InitControllableData(ControllableData data, ControllablePropertyInitInfo info)
	{
		TDEnemy data2 = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(info.configID);
		TDUnit data3 = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(data2.unitId);
		TDUnitProperty data4 = TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetData(data2.propertyId);
		data.SetConfig(data2);
		data.SetCollisionType(2);
		data.SetUnitConfig(data3);
		data.SetUnitPropertyConfig(data4);
		data.SetConfigId(info.configID);
		data.SetConfigName(data2.name.value);
		data.SetEntityType(EEntityType.ControllableEntity);
		data.SetCampType(ECampType.Player);
		data.SetCorpseTime(data3.corpseTime);
		data.SetBehaviorTreeID(data4.behavior);
		string aiPath = TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetData(data4.behavior).behaviorTree[0];
		data.SetAiPath(aiPath);
		data.aiProperty.SetConfrontDistance(data4.confrontDistance.ToFloat().ToFloat());
		data.SetLevel(info.level);
		int attackSkillIdLevel = 1;
		data.skillProperty.skillInitData.attackSkillId = data2.attackSkill;
		data.skillProperty.skillInitData.attackSkillIdLevel = attackSkillIdLevel;
		InitBaseSkillData(data2.GetChangeSkillListCache(), info.skillLevels, data.skillProperty);
		InitBasePassiveSkillData(data2.GetPassiveSkillList(), info.skillLevels, data.skillProperty);
		InitBaseBackupSkillData(data2.GetPBackupSkillList(), info.skillLevels, data.skillProperty);
		int level = info.level;
		level = MyMath.Max(1, level);
		TDEnemyPack data5 = TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetData((data.EnemyPackId == 0) ? data.configId : data.EnemyPackId);
		int num = ((null != data5) ? data5.templateID : data.config.enemyType);
		int key = (3000 + num) * 1000 + level;
		TDTemplateValue data6 = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(data4.baseAttributeId);
		TDTemplateValue data7 = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(key);
		Dictionary<int, AttrInfo> dictionary = FormulaUtility.CalculateAttribute(data6, data7);
		if (info.injectAttrs != null && info.injectAttrs.Count > 0)
		{
			foreach (AttrInfo value in info.injectAttrs.Values)
			{
				dictionary.set_Item(value.id, value);
			}
		}
		data.SetAllBasePropertyValue(dictionary);
	}

	public static bool IsRpropertyskill(List<List<int>> rPropertyskillList, int skillId)
	{
		if (rPropertyskillList != null)
		{
			return rPropertyskillList.FindIndex((List<int> skillConfig) => skillConfig.get_Item(1) == skillId) > 0;
		}
		return false;
	}

	public static bool IsFpropertyskill(Dictionary<int, int> fPropertyskillList, int skillId)
	{
		foreach (int value in fPropertyskillList.Values)
		{
			if (value == skillId)
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsMountPassiveSkill(int skillId)
	{
		if (TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(skillId).skillLogicType == 6)
		{
			return true;
		}
		return false;
	}

	public static bool IsDisMountSkill(int skillId)
	{
		if (TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(skillId).skillLogicType == 8)
		{
			return true;
		}
		return false;
	}

	public static bool IsMountCraftSkill(int skillId)
	{
		Dictionary<int, float> petSkillLogicTag = TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(skillId).GetPetSkillLogicTag();
		foreach (int key in s_mountCraftTagToolTypes.Keys)
		{
			if (petSkillLogicTag.ContainsKey(key))
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsMountCraftSkillValid(int skillId, int toolTypeId)
	{
		Dictionary<int, float> petSkillLogicTag = TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(skillId).GetPetSkillLogicTag();
		foreach (KeyValuePair<int, HashSet<int>> s_mountCraftTagToolType in s_mountCraftTagToolTypes)
		{
			if (petSkillLogicTag.ContainsKey(s_mountCraftTagToolType.Key) && s_mountCraftTagToolType.Value.Contains(toolTypeId))
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsMountCastBiuBiuSkill(int skillId)
	{
		if (TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(skillId).skillLogicType == 9)
		{
			return true;
		}
		return false;
	}

	public static void InitMountData(MountData data, MountPropertyInitInfo info)
	{
		InitMountSkill(data, ref info);
		TDTemplateValue data2 = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(data.baseAttributeId);
		TDTemplateValue data3 = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(TDBaseTable<TDTemplateDifficultyTable, TDTemplateDifficulty, int>.GetData(5001001).baseAttribute);
		Dictionary<int, AttrInfo> dictionary = FormulaUtility.CalculateAttribute(data2, data3);
		Dictionary<int, float> dictionary2 = new Dictionary<int, float>();
		AddSkillBaseAttrConfig(data.skillProperty.skillInitData.skillList, dictionary2);
		AddSkillBaseAttrConfig(data.skillProperty.skillInitData.passiveSkillList, dictionary2);
		foreach (KeyValuePair<int, float> item in dictionary2)
		{
			if (dictionary.ContainsKey(item.Key))
			{
				AttrInfo value = new AttrInfo
				{
					id = item.Key,
					baseValue = item.Value + dictionary.get_Item(item.Key).baseValue,
					extraValue = dictionary.get_Item(item.Key).extraValue,
					percent = dictionary.get_Item(item.Key).percent
				};
				dictionary.Remove(item.Key);
				dictionary.Add(item.Key, value);
			}
		}
		if (info.injectAttrs != null && info.injectAttrs.Count > 0)
		{
			foreach (AttrInfo injectAttr in info.injectAttrs)
			{
				dictionary.set_Item(injectAttr.id, injectAttr);
			}
		}
		data.SetAllBasePropertyValue(dictionary);
	}

	public static void InitPetData(PetData data, PetPropertyInitInfo info)
	{
		TDPet data2 = TDBaseTable<TDPetTable, TDPet, int>.GetData(info.configID);
		TDUnit data3 = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(data2.unitId);
		TDUnitProperty data4 = TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetData(data2.propertyId);
		data.SetConfig(data2);
		data.SetConfigId(info.configID);
		data.SetPlayerId(info.playerEntityID);
		data.SetConfigName(data2.name.value);
		data.SetCampType(info.campType);
		data.SetCollisionType(data2.collisionType);
		data.SetCorpseTime(data3.corpseTime);
		data.SetBehaviorTreeID(data4.behavior);
		data.SetUnitConfig(data3);
		data.SetUnitPropertyConfig(data4);
		data.aiProperty.SetConfrontDistance(data4.confrontDistance.ToFloat().ToFloat());
		string aiPath = TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetData(data4.behavior).behaviorTree[0];
		data.SetAiPath(aiPath);
		if (data2.petStayType == 3)
		{
			data.banishProperty.SetCanBeSelected(b: false);
		}
		InitNormalPetSkill(data, ref info, data2, data4);
		if (info.injectAttrs != null && info.injectAttrs.Count > 0)
		{
			Dictionary<int, AttrInfo> dictionary = new Dictionary<int, AttrInfo>();
			foreach (AttrInfo injectAttr in info.injectAttrs)
			{
				dictionary.Add(injectAttr.id, injectAttr);
			}
			data.SetAllBasePropertyValue(dictionary);
			return;
		}
		TDTemplateValue data5 = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(data4.baseAttributeId);
		TDTemplateValue data6 = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(TDBaseTable<TDTemplateDifficultyTable, TDTemplateDifficulty, int>.GetData(5001001).baseAttribute);
		Dictionary<int, AttrInfo> dictionary2 = FormulaUtility.CalculateAttribute(data5, data6);
		Dictionary<int, float> dictionary3 = new Dictionary<int, float>();
		AddSkillBaseAttrConfig(data.skillProperty.skillInitData.skillList, dictionary3);
		AddSkillBaseAttrConfig(data.skillProperty.skillInitData.passiveSkillList, dictionary3);
		foreach (KeyValuePair<int, float> item in dictionary3)
		{
			if (dictionary2.ContainsKey(item.Key))
			{
				AttrInfo value = new AttrInfo
				{
					id = item.Key,
					baseValue = item.Value + dictionary2.get_Item(item.Key).baseValue,
					extraValue = dictionary2.get_Item(item.Key).extraValue,
					percent = dictionary2.get_Item(item.Key).percent
				};
				dictionary2.Remove(item.Key);
				dictionary2.Add(item.Key, value);
			}
		}
		data.SetAllBasePropertyValue(dictionary2);
	}

	private static void InitMountSkill(MountData data, ref MountPropertyInitInfo info)
	{
		if (info.skillsFromServer != null && info.skillsFromServer.Count > 0)
		{
			int value = 1;
			{
				foreach (KeyValuePair<int, int> item in info.skillsFromServer)
				{
					int key = item.Key;
					int value2 = item.Value;
					if (info.skillLevels != null && info.skillLevels.TryGetValue(key, out var value3))
					{
						value3.TryGetValue(value2, out value);
					}
					if (IsMountPassiveSkill(value2))
					{
						data.skillProperty.skillInitData.passiveSkillList.Add(new SkillBaseData
						{
							skillId = value2,
							skillSlot = key,
							skillLevel = value
						});
					}
					else
					{
						data.skillProperty.skillInitData.skillList.Add(new SkillBaseData
						{
							skillId = value2,
							skillSlot = key,
							skillLevel = value
						});
					}
				}
				return;
			}
		}
		if (data.mountSkill == null)
		{
			return;
		}
		foreach (KeyValuePair<int, int> item2 in data.mountSkill)
		{
			if (IsMountPassiveSkill(item2.Value))
			{
				data.skillProperty.skillInitData.passiveSkillList.Add(new SkillBaseData
				{
					skillId = item2.Value,
					skillSlot = item2.Key,
					skillLevel = 1
				});
			}
			else if (item2.Key == 751)
			{
				data.skillProperty.skillInitData.skillList.Add(new SkillBaseData
				{
					skillId = item2.Value,
					skillSlot = 3,
					skillLevel = 1
				});
			}
			else
			{
				data.skillProperty.skillInitData.skillList.Add(new SkillBaseData
				{
					skillId = item2.Value,
					skillSlot = item2.Key,
					skillLevel = 1
				});
			}
		}
	}

	private static void InitNormalPetSkill(PetData data, ref PetPropertyInitInfo info, TDPet config, TDUnitProperty propertyConfig)
	{
		if (info.skillsFromServer != null && info.skillsFromServer.Count > 0)
		{
			int value = 1;
			foreach (KeyValuePair<int, int> item2 in info.skillsFromServer)
			{
				int key = item2.Key;
				int value2 = item2.Value;
				_ = data.configId;
				_ = 500296;
				if (info.skillLevels != null && info.skillLevels.TryGetValue(key, out var value3))
				{
					value3.TryGetValue(value2, out value);
				}
				List<List<int>> rPropertyskillList = config.rPropertyskillList;
				Dictionary<int, int> fPropertyskillList = config.fPropertyskillList;
				if (IsRpropertyskill(rPropertyskillList, value2) || IsFpropertyskill(fPropertyskillList, value2))
				{
					data.skillProperty.skillInitData.passiveSkillList.Add(new SkillBaseData
					{
						skillId = value2,
						skillSlot = key,
						skillLevel = value
					});
				}
				else
				{
					data.skillProperty.skillInitData.skillList.Add(new SkillBaseData
					{
						skillId = value2,
						skillSlot = key,
						skillLevel = value
					});
				}
			}
			{
				foreach (KeyValuePair<int, List<int>> noneSlotSkill in info.noneSlotSkills)
				{
					_ = data.configId;
					_ = 500296;
					if (TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(noneSlotSkill.Key).skillLogicType == 6)
					{
						data.skillProperty.skillInitData.passiveSkillList.Add(new SkillBaseData
						{
							skillId = noneSlotSkill.Key,
							skillSlot = noneSlotSkill.Value.get_Item(0),
							skillLevel = noneSlotSkill.Value.get_Item(1)
						});
					}
					else
					{
						data.skillProperty.skillInitData.backupSkillList.Add(new SkillBaseData
						{
							skillId = noneSlotSkill.Key,
							skillSlot = noneSlotSkill.Value.get_Item(0),
							skillLevel = noneSlotSkill.Value.get_Item(1)
						});
					}
				}
				return;
			}
		}
		if (info.heroId > 0)
		{
			BattleTeam battleTeam = BattleSimulatorManager.instance.battleTeam;
			int heroIndexByHeroId = battleTeam.GetHeroIndexByHeroId(info.heroId);
			int value4 = 1;
			Lens.Gameplay.Modules.BigWorld.BattleSimulator.TeamHeroData heroSimulateDataByConfigId = battleTeam.GetHeroSimulateDataByConfigId(info.heroId);
			int num = 0;
			if (heroSimulateDataByConfigId != null && heroSimulateDataByConfigId.teamPetData != null)
			{
				num = battleTeam.GetHeroSimulateDataByConfigId(info.heroId).teamPetData.templateId;
			}
			if (num != 0)
			{
				data.SetLevel(TDBaseTable<TDTemplatePetlevelTable, TDTemplatePetlevel, int>.GetData(num).skillLevel);
				value4 = GetKiBoSkillLevel(info.configID, data.level);
				foreach (KeyValuePair<int, int> basePetDNA in TDBaseTable<TDTemplatePetlevelTable, TDTemplatePetlevel, int>.GetData(num).basePetDNAList)
				{
					if (TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(basePetDNA.Key).skillLogicType == 6)
					{
						data.skillProperty.skillInitData.passiveSkillList.Add(new SkillBaseData
						{
							skillId = basePetDNA.Key,
							skillSlot = 0,
							skillLevel = basePetDNA.Value
						});
					}
					else
					{
						data.skillProperty.skillInitData.backupSkillList.Add(new SkillBaseData
						{
							skillId = basePetDNA.Key,
							skillSlot = 0,
							skillLevel = basePetDNA.Value
						});
					}
				}
			}
			List<int> petSkillList = battleTeam.GetPetSkillList(heroIndexByHeroId);
			List<int> petSmallSkillList = battleTeam.GetPetSmallSkillList(heroIndexByHeroId);
			List<int> fPropertySkill = battleTeam.GetFPropertySkill(heroIndexByHeroId);
			List<int> rPropertySkill = battleTeam.GetRPropertySkill(heroIndexByHeroId);
			List<List<int>> list = new List<List<int>>();
			if (petSkillList != null)
			{
				List<List<int>> list2 = new List<List<int>>();
				Dictionary<int, int> dictionary = new Dictionary<int, int>();
				Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
				foreach (List<int> signatureSkill in config.signatureSkillList)
				{
					if (petSkillList.Contains(signatureSkill.get_Item(1)))
					{
						list2.Add(signatureSkill);
					}
				}
				foreach (List<int> blinkSkill in config.blinkSkillList)
				{
					if (petSkillList.Contains(blinkSkill.get_Item(1)))
					{
						list.Add(blinkSkill);
					}
				}
				foreach (KeyValuePair<int, int> breakSkill in config.breakSkillList)
				{
					if (petSkillList.Contains(breakSkill.Value))
					{
						dictionary.Add(breakSkill.Key, breakSkill.Value);
					}
				}
				foreach (KeyValuePair<int, int> fixedSkill in config.fixedSkillList)
				{
					if (petSkillList.Contains(fixedSkill.Value))
					{
						dictionary2.Add(fixedSkill.Key, fixedSkill.Value);
					}
				}
				Dictionary<int, int> dictionary3 = new Dictionary<int, int>();
				if (list2.Count > 0)
				{
					dictionary3.Add(206, list2.get_Item(0).get_Item(1));
					info.skillLevels.Add(206, new Dictionary<int, int>());
					info.skillLevels.get_Item(206).Add(list2.get_Item(0).get_Item(1), value4);
					InitBaseSkillDataBySlot(dictionary3, info.skillLevels, data.skillProperty);
				}
				dictionary3.Clear();
				if (list.Count > 0)
				{
					dictionary3.Add(205, list.get_Item(0).get_Item(1));
					info.skillLevels.Add(205, new Dictionary<int, int>());
					info.skillLevels.get_Item(205).Add(list.get_Item(0).get_Item(1), value4);
					InitBaseSkillDataBySlot(dictionary3, info.skillLevels, data.skillProperty);
				}
				dictionary3.Clear();
				if (petSmallSkillList != null)
				{
					for (int i = 0; i < petSmallSkillList.Count; i++)
					{
						int key2 = i + 1;
						int value5 = petSmallSkillList.get_Item(i);
						dictionary3.Add(key2, value5);
					}
				}
				foreach (KeyValuePair<int, int> item3 in dictionary3)
				{
					if (!info.skillLevels.ContainsKey(item3.Key))
					{
						info.skillLevels.Add(item3.Key, new Dictionary<int, int>());
						info.skillLevels.get_Item(item3.Key).Add(item3.Value, value4);
					}
				}
				foreach (KeyValuePair<int, int> item4 in dictionary2)
				{
					if (!info.skillLevels.ContainsKey(item4.Key))
					{
						info.skillLevels.Add(item4.Key, new Dictionary<int, int>());
						info.skillLevels.get_Item(item4.Key).Add(item4.Value, value4);
					}
				}
				foreach (KeyValuePair<int, int> item5 in dictionary)
				{
					if (!info.skillLevels.ContainsKey(item5.Key))
					{
						info.skillLevels.Add(item5.Key, new Dictionary<int, int>());
						info.skillLevels.get_Item(item5.Key).Add(item5.Value, value4);
					}
				}
				InitBaseSkillDataBySlot(dictionary3, info.skillLevels, data.skillProperty);
				dictionary3.Clear();
				InitBaseSkillDataBySlot(dictionary2, info.skillLevels, data.skillProperty);
				InitBaseSkillDataBySlot(dictionary, info.skillLevels, data.skillProperty);
				if (fPropertySkill != null)
				{
					for (int j = 0; j < fPropertySkill.Count; j++)
					{
						data.skillProperty.skillInitData.passiveSkillList.Add(new SkillBaseData
						{
							skillId = fPropertySkill.get_Item(j),
							skillSlot = 101 + j,
							skillLevel = GetKiBoSkillLevel(data.configId, data.level)
						});
					}
				}
				foreach (KeyValuePair<int, int> fPropertyskill in config.fPropertyskillList)
				{
					if (petSkillList.Contains(fPropertyskill.Value))
					{
						data.skillProperty.skillInitData.passiveSkillList.Add(new SkillBaseData
						{
							skillId = fPropertyskill.Value,
							skillSlot = fPropertyskill.Key,
							skillLevel = GetKiBoSkillLevel(data.configId, data.level)
						});
					}
				}
				if (rPropertySkill != null)
				{
					for (int k = 0; k < rPropertySkill.Count; k++)
					{
						data.skillProperty.skillInitData.passiveSkillList.Add(new SkillBaseData
						{
							skillId = rPropertySkill.get_Item(k),
							skillSlot = 103 + k,
							skillLevel = GetKiBoSkillLevel(data.configId, data.level)
						});
					}
				}
				foreach (List<int> rPropertyskill in config.rPropertyskillList)
				{
					if (petSkillList.Contains(rPropertyskill.get_Item(1)))
					{
						data.skillProperty.skillInitData.passiveSkillList.Add(new SkillBaseData
						{
							skillId = rPropertyskill.get_Item(1),
							skillSlot = rPropertyskill.get_Item(0),
							skillLevel = GetKiBoSkillLevel(data.configId, data.level)
						});
					}
				}
			}
			info.injectAttrs = new List<AttrInfo>();
			Dictionary<int, float> baseAttribute = TDBaseTable<TDTemplatePetlevelTable, TDTemplatePetlevel, int>.GetData(num).GetBaseAttribute();
			Dictionary<int, float> extraAttribute = TDBaseTable<TDTemplatePetlevelTable, TDTemplatePetlevel, int>.GetData(num).GetExtraAttribute();
			TDTemplateValue data2 = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(propertyConfig.baseAttributeId);
			TDTemplateValue data3 = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(TDBaseTable<TDTemplateDifficultyTable, TDTemplateDifficulty, int>.GetData(5001001).baseAttribute);
			Dictionary<int, AttrInfo> dictionary4 = FormulaUtility.CalculateAttribute(data2, data3);
			Dictionary<int, float> dictionary5 = new Dictionary<int, float>();
			AddSkillBaseAttrConfig(data.skillProperty.skillInitData.skillList, dictionary5);
			AddSkillBaseAttrConfig(data.skillProperty.skillInitData.passiveSkillList, dictionary5);
			foreach (KeyValuePair<int, AttrInfo> item6 in dictionary4)
			{
				info.injectAttrs.Add(item6.Value);
			}
			{
				foreach (KeyValuePair<int, float> attr in baseAttribute)
				{
					float num2 = attr.Value;
					if (dictionary5.TryGetValue(attr.Key, out var value6))
					{
						num2 += value6;
					}
					AttrInfo item = new AttrInfo
					{
						id = attr.Key,
						baseValue = num2,
						percent = 0f
					};
					if (extraAttribute.TryGetValue(attr.Key, out var value7))
					{
						item.extraValue = value7;
					}
					info.injectAttrs.RemoveAll((AttrInfo attrInfo) => attrInfo.id == attr.Key);
					info.injectAttrs.Add(item);
				}
				return;
			}
		}
		List<List<int>> signatureSkillList = config.signatureSkillList;
		List<List<int>> blinkSkillList = config.blinkSkillList;
		List<List<int>> skillList = config.skillList;
		List<List<int>> rPropertyskillList2 = config.rPropertyskillList;
		Dictionary<int, int> dictionary6 = new Dictionary<int, int>();
		if (signatureSkillList.Count > 0)
		{
			dictionary6.Add(206, signatureSkillList.get_Item(0).get_Item(1));
			InitBaseSkillDataBySlot(dictionary6, info.skillLevels, data.skillProperty);
		}
		dictionary6.Clear();
		if (blinkSkillList.Count > 0)
		{
			dictionary6.Add(205, blinkSkillList.get_Item(0).get_Item(1));
			InitBaseSkillDataBySlot(dictionary6, info.skillLevels, data.skillProperty);
		}
		dictionary6.Clear();
		for (int num3 = 0; num3 < skillList.Count; num3++)
		{
			int key3 = num3 + 1;
			int value8 = skillList.get_Item(num3).get_Item(1);
			dictionary6.Add(key3, value8);
		}
		if (Macro.IsBattleSimulator && !dictionary6.ContainsKey(3) && skillList.Count > 0)
		{
			dictionary6.Add(3, skillList.get_Item(1).get_Item(1));
		}
		InitBaseSkillDataBySlot(dictionary6, info.skillLevels, data.skillProperty);
		dictionary6.Clear();
		for (int num4 = 0; num4 < rPropertyskillList2.Count; num4++)
		{
			int key4 = num4 + 51;
			int value9 = rPropertyskillList2.get_Item(num4).get_Item(1);
			dictionary6.Add(key4, value9);
		}
		InitBaseSkillDataBySlot(dictionary6, info.skillLevels, data.skillProperty);
		InitBaseSkillDataBySlot(config.fixedSkillList, info.skillLevels, data.skillProperty);
		InitBaseSkillDataBySlot(config.fPropertyskillList, info.skillLevels, data.skillProperty);
		InitBaseSkillDataBySlot(config.breakSkillList, info.skillLevels, data.skillProperty);
	}

	public static void ResetPetAttr(PetData data, PetPropertyInitInfo info)
	{
		TDPet data2 = TDBaseTable<TDPetTable, TDPet, int>.GetData(info.configID);
		TDUnitProperty data3 = TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetData(data2.propertyId);
		data.SetConfigId(info.configID);
		data.SetPlayerId(info.playerEntityID);
		data.SetCampType(info.campType);
		int skillLevel = 1;
		foreach (KeyValuePair<int, int> item in info.skillsFromServer)
		{
			int value = item.Key;
			int value2 = item.Value;
			if (info.skillLevels != null && info.skillLevels.TryGetValue(value2, out var value3))
			{
				value3.TryGetValue(value2, out value);
			}
			List<List<int>> rPropertyskillList = data2.rPropertyskillList;
			Dictionary<int, int> fPropertyskillList = data2.fPropertyskillList;
			if (IsRpropertyskill(rPropertyskillList, value2) || IsFpropertyskill(fPropertyskillList, value2) || (IsMountPassiveSkill(value2) && data.entityType == EEntityType.Mount))
			{
				data.skillProperty.skillInitData.passiveSkillList.Add(new SkillBaseData
				{
					skillId = value2,
					skillSlot = value,
					skillLevel = skillLevel
				});
			}
			else
			{
				data.skillProperty.skillInitData.skillList.Add(new SkillBaseData
				{
					skillId = value2,
					skillSlot = value,
					skillLevel = skillLevel
				});
			}
		}
		if (info.injectAttrs != null && info.injectAttrs.Count > 0)
		{
			Dictionary<int, AttrInfo> dictionary = new Dictionary<int, AttrInfo>();
			foreach (AttrInfo injectAttr in info.injectAttrs)
			{
				dictionary.Add(injectAttr.id, injectAttr);
			}
			data.SetAllBasePropertyValue(dictionary);
		}
		else
		{
			TDTemplateValue data4 = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(data3.baseAttributeId);
			TDTemplateValue data5 = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(TDBaseTable<TDTemplateDifficultyTable, TDTemplateDifficulty, int>.GetData(5001001).baseAttribute);
			Dictionary<int, AttrInfo> baseAttritube = FormulaUtility.CalculateAttribute(data4, data5);
			data.SetAllBasePropertyValue(baseAttritube);
		}
	}

	public static void CalcuateFinalValue(EBattlePropertyType baseVaule, EBattlePropertyType perValue, EBattlePropertyType extraValue, Dictionary<int, AttrInfo> attribute)
	{
		if (attribute.ContainsKey((int)baseVaule))
		{
			float num = 0f;
			if (attribute.ContainsKey((int)extraValue))
			{
				num += CalcuateExternalProperty(attribute.get_Item((int)extraValue));
			}
			float num2 = 1f;
			if (attribute.ContainsKey((int)perValue))
			{
				num2 += CalcuateExternalProperty(attribute.get_Item((int)perValue)) / 10000f;
			}
			AttrInfo value = attribute.get_Item((int)baseVaule);
			value.extraValue = num;
			value.percent = num2;
			attribute.set_Item((int)baseVaule, value);
		}
	}

	public static float CalcuateExternalProperty(AttrInfo attrInfo)
	{
		return attrInfo.baseValue * (1f + attrInfo.percent) + attrInfo.extraValue;
	}

	public static void InitHeroData(HeroData data, HeroPropertyInitInfo info)
	{
		data.SetPlayerId(info.playerEntityID);
		TDHero heroConfig = data.heroConfig;
		TDUnit unitConfig = data.unitConfig;
		TDUnitProperty data2 = TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetData(heroConfig.propertyId);
		data.SetConfigId(info.configID);
		data.SetConfigName(heroConfig.name.value);
		data.SetEntityType(EEntityType.Hero);
		if (KiboDuelAPI.IsInKiBoDuel())
		{
			data.SetCampType(KiboDuelDefine.SelfCamp);
		}
		else
		{
			data.SetCampType(ECampType.Player);
		}
		data.SetCollisionType(heroConfig.collisionType);
		data.SetPlayerIndex(info.playerIndex);
		data.SetGuid(info.guid);
		data.SetStar(info.star);
		data.SetLevel(info.level);
		data.weaponProperty.SetMainWeaponId(info.weaponID);
		bool flag = info.aiId != 0;
		data.SetIsWorldAI(flag);
		int num = ((!flag) ? heroConfig.leaveBehaviorId : info.aiId);
		if (!flag)
		{
			data.SetBehaviorTreeID(num);
			TDBattleBehaviortree data3 = TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetData(num);
			if (data3 != null)
			{
				string text = data3.behaviorTree[0];
				data.SetLeaveBehaviorPath(text);
				if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVE || KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVP || KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_Simulator)
				{
					string[] kiboArenaBehaviorTree = data3.kiboArenaBehaviorTree;
					if (kiboArenaBehaviorTree != null && kiboArenaBehaviorTree.Length > 0)
					{
						text = data3.kiboArenaBehaviorTree[0];
					}
				}
				else if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboDuel_PVE || KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboDuel_PVP)
				{
					string[] kiboArenaBehaviorTree = data3.kiboBehaviorTree;
					if (kiboArenaBehaviorTree != null && kiboArenaBehaviorTree.Length > 0)
					{
						text = data3.kiboBehaviorTree[0];
					}
				}
				else if (KiboDuelAPI.kiboDuelType != ClientKiboDuelType.NestCoop_PVE)
				{
					_ = KiboDuelAPI.kiboDuelType;
					_ = 4;
				}
				data.SetAiPath(text);
			}
		}
		else
		{
			TDWorldAi data4 = TDBaseTable<TDWorldAiTable, TDWorldAi, int>.GetData(num);
			if (data4 != null)
			{
				string path = data4.GetPath();
				if (!string.IsNullOrEmpty(path))
				{
					data.SetAiPath(path);
				}
			}
		}
		MyMath.Max(info.level, 1);
		if (Macro.IsKiboDuelSimulator)
		{
			data.SetIsLocalLogic(flag: true);
			List<int> playerSkillList = KiboDuelSimulatorManager.instance.kiboDuelTeam.heroData.GetPlayerSkillList();
			int skillId = playerSkillList.get_Item(0);
			int skillSlot = 701;
			int skillLevel = 1;
			data.skillProperty.skillInitData.kiBoVersusSkillList.Add(new SkillBaseData
			{
				skillId = skillId,
				skillSlot = skillSlot,
				skillLevel = skillLevel
			});
			int skillId2 = playerSkillList.get_Item(1);
			int skillSlot2 = 702;
			int skillLevel2 = 1;
			data.skillProperty.skillInitData.kiBoVersusSkillList.Add(new SkillBaseData
			{
				skillId = skillId2,
				skillSlot = skillSlot2,
				skillLevel = skillLevel2
			});
		}
		else
		{
			InitKiBoVersusSkillDataBySlot(info.kiBoSkillIds, info.kiBoSkillSlots, info.kiBoSkillLevels, data.skillProperty);
		}
		if (KiboDuelAPI.IsInKiBoDuel())
		{
			data.skillProperty.skillInitData.kiBoVersusSkillList.Add(new SkillBaseData
			{
				skillId = TDGameTable.GetData("KIBO_DUEL_SUMMON_KEY_TIMELINE_SKILL").intVal,
				skillSlot = 0,
				skillLevel = 1
			});
			data.skillProperty.skillInitData.kiBoVersusSkillList.Add(new SkillBaseData
			{
				skillId = TDGameTable.GetData("KIBO_DUEL_SUMMON_NORM_TIMELINE_SKILL").intVal,
				skillSlot = 0,
				skillLevel = 1
			});
		}
		InitPopperPartySkillDataBySlot(info.popperPartySkillIds, data.skillProperty);
		foreach (KeyValuePair<int, int> item in info.weaponSkill)
		{
			data.weaponProperty.AddSkill(item.Key, item.Value);
		}
		foreach (int item2 in info.accessorySetSkill)
		{
			data.accessoryProperty.AddSkill(item2);
		}
		Lens.Gameplay.Modules.BigWorld.BattleSimulator.TeamHeroData teamHeroData = (Macro.IsBattleSimulator ? BattleSimulatorManager.instance.battleTeam.GetHeroSimulateDataByConfigId(data.configId) : null);
		if (teamHeroData != null)
		{
			data.SetStar(teamHeroData.grade);
		}
		ApplySkinSkillIdMapping(data);
		if (Macro.IsBattleSimulator || info.isAiControl || data.isPhantomHero || data.isClientOnly)
		{
			int num2 = 1;
			if (Macro.IsBattleSimulator)
			{
				int num3 = teamHeroData?.templateId ?? 0;
				if (num3 != 0)
				{
					num2 = TDBaseTable<TDTemplateHerolevelTable, TDTemplateHerolevel, int>.GetData(num3).skillLevel;
				}
			}
			Dictionary<int, float> dictionary = null;
			for (int num4 = data.star; num4 >= 0; num4--)
			{
				TDHeroGrade dataByHero = TDHeroGradeTable.GetDataByHero(data.configId, num4);
				if (!(dataByHero == null) && dataByHero.mainAttr.Count > 0)
				{
					if (dictionary == null)
					{
						dictionary = new Dictionary<int, float>();
					}
					foreach (List<int> item3 in dataByHero.mainAttr)
					{
						if (!dictionary.TryAdd(item3.get_Item(0), item3.get_Item(1)))
						{
							dictionary.get_Item(item3.get_Item(0)) += item3.get_Item(1);
						}
					}
				}
			}
			data.SetIsLocalLogic(flag: true);
			int usingClothingId = AzurWorld.heroMgr.GetUsingClothingId(data.UUID, data.configId);
			TDHeroBattleInfo data5 = TDBaseTable<TDHeroBattleInfoTable, TDHeroBattleInfo, int>.GetData(TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData((usingClothingId == 0) ? data.configId : usingClothingId).battleInfo);
			data.skillProperty.skillInitData.attackSkillId = data.skillProperty.GetMappedSkillId(data5.attackSkill, out var _);
			data.skillProperty.skillInitData.attackSkillIdLevel = num2;
			Dictionary<int, int> simulatorSkillList = GetSimulatorSkillList(data5.GetSkillList(), data.skillProperty);
			Dictionary<int, int> simulatorSkillList2 = GetSimulatorSkillList(data5.GetAerialSkillList(), data.skillProperty);
			List<int> simulatorSkillList3 = GetSimulatorSkillList(data5.GetPassiveSkillList(), data.skillProperty);
			List<int> simulatorSkillList4 = GetSimulatorSkillList(data5.GetBackupSkillList(), data.skillProperty);
			List<int> simulatorSkillList5 = GetSimulatorSkillList(data5.GetHomeSkillList(), data.skillProperty);
			InitBaseSkillData(simulatorSkillList, info.skillLevels, data.skillProperty);
			InitBaseSkillData(simulatorSkillList2, info.skillLevels, data.skillProperty);
			InitBasePassiveSkillData(simulatorSkillList3, info.skillLevels, data.skillProperty);
			InitBaseBackupSkillData(simulatorSkillList4, info.skillLevels, data.skillProperty);
			InitBaseBackupSkillData(simulatorSkillList5, info.skillLevels, data.skillProperty);
			if (num2 != 1)
			{
				data.skillProperty.skillInitData.attackSkillIdLevel = num2;
				for (int i = 0; i < data.skillProperty.skillInitData.skillList.Count; i++)
				{
					SkillBaseData value = data.skillProperty.skillInitData.skillList.get_Item(i);
					value.skillLevel = num2;
					data.skillProperty.skillInitData.skillList.set_Item(i, value);
				}
				for (int j = 0; j < data.skillProperty.skillInitData.passiveSkillList.Count; j++)
				{
					SkillBaseData value2 = data.skillProperty.skillInitData.passiveSkillList.get_Item(j);
					value2.skillLevel = num2;
					data.skillProperty.skillInitData.passiveSkillList.set_Item(j, value2);
				}
				for (int k = 0; k < data.skillProperty.skillInitData.backupSkillList.Count; k++)
				{
					SkillBaseData value3 = data.skillProperty.skillInitData.backupSkillList.get_Item(k);
					value3.skillLevel = num2;
					data.skillProperty.skillInitData.backupSkillList.set_Item(k, value3);
				}
				for (int l = 0; l < data.skillProperty.skills.Count; l++)
				{
					data.skillProperty.skills.get_Item(l).SetLevel(num2);
				}
			}
			if (Macro.IsBattleSimulator)
			{
				int num5 = teamHeroData?.templateId ?? 0;
				if (num5 != 0)
				{
					Dictionary<int, int> baseWeaponSkillList = TDBaseTable<TDTemplateHerolevelTable, TDTemplateHerolevel, int>.GetData(num5).baseWeaponSkillList;
					InitTemplatePassiveSkill(TDBaseTable<TDTemplateHerolevelTable, TDTemplateHerolevel, int>.GetData(num5).baseEquipSkillList, data.skillProperty);
					InitTemplatePassiveSkill(baseWeaponSkillList, data.skillProperty);
				}
			}
			TDTemplateValue data6 = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(data2.baseAttributeId);
			TDTemplateValue data7 = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(TDBaseTable<TDTemplateHeroTable, TDTemplateHero, int>.GetData(1).baseAttribute);
			Dictionary<int, AttrInfo> dictionary2 = FormulaUtility.CalculateAttribute(data6, data7);
			if (dictionary != null)
			{
				foreach (KeyValuePair<int, float> item4 in dictionary)
				{
					if (dictionary2.ContainsKey(item4.Key))
					{
						AttrInfo value4 = new AttrInfo
						{
							id = item4.Key,
							baseValue = item4.Value + dictionary2.get_Item(item4.Key).baseValue,
							extraValue = dictionary2.get_Item(item4.Key).extraValue,
							percent = dictionary2.get_Item(item4.Key).percent
						};
						dictionary2.Remove(item4.Key);
						dictionary2.Add(item4.Key, value4);
					}
				}
			}
			Dictionary<int, float> dictionary3 = new Dictionary<int, float>();
			AddSkillBaseAttrConfig(data.skillProperty.skillInitData.skillList, dictionary3);
			AddSkillBaseAttrConfig(data.skillProperty.skillInitData.passiveSkillList, dictionary3);
			foreach (KeyValuePair<int, float> item5 in dictionary3)
			{
				if (dictionary2.ContainsKey(item5.Key))
				{
					AttrInfo value5 = new AttrInfo
					{
						id = item5.Key,
						baseValue = item5.Value + dictionary2.get_Item(item5.Key).baseValue,
						extraValue = dictionary2.get_Item(item5.Key).extraValue,
						percent = dictionary2.get_Item(item5.Key).percent
					};
					dictionary2.Remove(item5.Key);
					dictionary2.Add(item5.Key, value5);
				}
			}
			data.SetAllBasePropertyValue(dictionary2);
			data.aliveProperty.SetHp(dictionary2.get_Item(5).baseValue, fromServer: true);
			if (info.attrs != null && info.attrs.Count > 0)
			{
				foreach (KeyValuePair<int, AttrInfo> item6 in dictionary2)
				{
					if (!info.attrs.TryGetValue(item6.Key, out var _))
					{
						info.attrs.Add(item6.Key, item6.Value);
					}
				}
				if (dictionary != null)
				{
					foreach (KeyValuePair<int, float> item7 in dictionary)
					{
						bool flag2 = info.attrs.ContainsKey(item7.Key);
						AttrInfo value7 = new AttrInfo
						{
							id = item7.Key,
							baseValue = item7.Value + (flag2 ? info.attrs.get_Item(item7.Key).baseValue : 0f),
							extraValue = (flag2 ? info.attrs.get_Item(item7.Key).extraValue : 0f),
							percent = (flag2 ? info.attrs.get_Item(item7.Key).percent : 0f)
						};
						info.attrs.Remove(item7.Key);
						info.attrs.Add(item7.Key, value7);
					}
				}
				data.SetAllBasePropertyValue(info.attrs);
				data.aliveProperty.SetHp(data.aliveProperty.GetBattlePropertyCurrentValue(5), fromServer: true);
			}
		}
		else
		{
			if (info.skillLevels != null)
			{
				foreach (KeyValuePair<int, int> skillLevel4 in info.skillLevels)
				{
					if (!info.skillSlots.TryGetValue(skillLevel4.Key, out var value8))
					{
						continue;
					}
					switch (value8)
					{
					case 1:
						data.skillProperty.skillInitData.attackSkillId = skillLevel4.Key;
						data.skillProperty.skillInitData.attackSkillIdLevel = skillLevel4.Value;
						break;
					default:
						data.skillProperty.skillInitData.skillList.Add(new SkillBaseData
						{
							skillId = skillLevel4.Key,
							skillSlot = value8,
							skillLevel = skillLevel4.Value
						});
						break;
					case 0:
					{
						TDSkillLevel skillLevel3 = TDSkillLevelTable.GetSkillLevel(skillLevel4.Key, skillLevel4.Value);
						if (skillLevel3 == null)
						{
							skillLevel3 = TDSkillLevelTable.GetSkillLevel(skillLevel4.Key, 1);
						}
						if (!(skillLevel3 != null))
						{
							break;
						}
						TDSkillsubLogic data8 = TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(skillLevel3.skillId);
						if (!(data8 == null))
						{
							if (data8.skillLogicType == 6)
							{
								data.skillProperty.skillInitData.passiveSkillList.Add(new SkillBaseData
								{
									skillId = skillLevel4.Key,
									skillSlot = value8,
									skillLevel = skillLevel4.Value
								});
							}
							else
							{
								data.skillProperty.skillInitData.backupSkillList.Add(new SkillBaseData
								{
									skillId = skillLevel4.Key,
									skillSlot = value8,
									skillLevel = skillLevel4.Value
								});
							}
						}
						break;
					}
					}
				}
			}
			data.SetAllBasePropertyValue(info.attrs);
			float hp = info.hp;
			data.aliveProperty.SetHp(hp, fromServer: true);
			data.aliveProperty.SetSp(info.sp, fromServer: true);
		}
		data.moveProperty.logicPosition = info.pos;
		data.SetCorpseTime(unitConfig.corpseTime);
	}

	private static void ApplySkinSkillIdMapping(HeroData data)
	{
		int usingClothingId = AzurWorld.heroMgr.GetUsingClothingId(data.UUID, data.configId);
		int battleInfo = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(usingClothingId).battleInfo;
		TDHeroBattleInfo data2 = TDBaseTable<TDHeroBattleInfoTable, TDHeroBattleInfo, int>.GetData(battleInfo);
		if (HeroSkinHelper.IsSkinActive(usingClothingId, data.configId))
		{
			List<int> list = new List<int>();
			if (data2.attackSkill > 0)
			{
				list.Add(data2.attackSkill);
			}
			CollectSkinSkillIds(data2.GetSkillList(), list);
			CollectSkinSkillIds(data2.GetAerialSkillList(), list);
			CollectSkinSkillIds(data2.GetPassiveSkillList(), list);
			CollectSkinSkillIds(data2.GetBackupSkillList(), list);
			CollectSkinSkillIds(data2.GetHomeSkillList(), list);
			foreach (int item in list)
			{
				if (HeroSkinHelper.IsSkinnedSkill(battleInfo, item, out var originalSkillId))
				{
					data.skillProperty.AddSkinSkillIdMapping(originalSkillId, item);
				}
			}
		}
		TDHeroGrade dataByHero = TDHeroGradeTable.GetDataByHero(data.configId, data.star);
		if (!(dataByHero != null) || dataByHero.mainSkill.Count <= 0)
		{
			return;
		}
		foreach (int item2 in dataByHero.mainSkill)
		{
			TDHeroGradeEffect data3 = TDBaseTable<TDHeroGradeEffectTable, TDHeroGradeEffect, int>.GetData(item2);
			if (data3 == null || data3.switchSkill.Count <= 0)
			{
				continue;
			}
			foreach (KeyValuePair<int, int> item3 in data3.switchSkill)
			{
				data.skillProperty.AddGradeSkillIdMapping(item3.Key, item3.Value);
				if (data.skillProperty.TryGetSkinSkillId(item3.Key, out var skinSkillId) && data.skillProperty.TryGetSkinSkillId(item3.Value, out var skinSkillId2))
				{
					data.skillProperty.AddGradeSkillIdMapping(skinSkillId, skinSkillId2);
				}
			}
		}
	}

	private static void InitTemplatePassiveSkill(Dictionary<int, int> skillList, SkillProperty dataSkillProperty)
	{
		foreach (KeyValuePair<int, int> skill in skillList)
		{
			TDSkillLevel skillLevel = TDSkillLevelTable.GetSkillLevel(skill.Key, skill.Value);
			if (skillLevel == null)
			{
				skillLevel = TDSkillLevelTable.GetSkillLevel(skill.Key, 1);
			}
			if (!(skillLevel != null))
			{
				continue;
			}
			TDSkillsubLogic data = TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(skillLevel.skillId);
			if (!(data == null))
			{
				if (data.skillLogicType == 6)
				{
					dataSkillProperty.skillInitData.passiveSkillList.Add(new SkillBaseData
					{
						skillId = skill.Key,
						skillSlot = 0,
						skillLevel = skill.Value
					});
				}
				else
				{
					MJLog.LogError("策划模版配置表 这个技能怎么不是被动技？ ： 技能id：{0}", skillLevel.skillId);
				}
			}
		}
	}

	public static void ResetHeroAttr(HeroData data, HeroPropertyInitInfo info)
	{
		TDUnitProperty data2 = TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetData(data.heroConfig.propertyId);
		data.SetGuid(info.guid);
		data.SetStar(info.star);
		data.SetLevel(info.level);
		data.weaponProperty.SetMainWeaponId(info.weaponID);
		bool flag = info.attrs != null;
		data.skillProperty.skillInitData.skillList.Clear();
		data.skillProperty.skillInitData.passiveSkillList.Clear();
		data.skillProperty.skillInitData.backupSkillList.Clear();
		data.weaponProperty.weaponList.Clear();
		foreach (KeyValuePair<int, int> item in info.weaponSkill)
		{
			data.weaponProperty.AddSkill(item.Key, item.Value);
		}
		data.accessoryProperty.skills.Clear();
		foreach (int item2 in info.accessorySetSkill)
		{
			data.accessoryProperty.AddSkill(item2);
		}
		int key = MyMath.Max(info.level, 1);
		if (!flag)
		{
			int value = 1;
			TDHeroBattleInfo data3 = TDBaseTable<TDHeroBattleInfoTable, TDHeroBattleInfo, int>.GetData(TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(AzurWorld.heroMgr.GetUsingClothingId(data.UUID, data.configId)).battleInfo);
			data.skillProperty.skillInitData.attackSkillId = data3.attackSkill;
			if (!info.skillLevels.TryGetValue(data3.attackSkill, out value))
			{
				value = 1;
			}
			data.skillProperty.skillInitData.attackSkillIdLevel = value;
			InitBaseSkillData(data3.GetSkillList(), info.skillLevels, data.skillProperty);
			InitBaseSkillData(data3.GetAerialSkillList(), info.skillLevels, data.skillProperty);
			InitBasePassiveSkillData(data3.GetPassiveSkillList(), info.skillLevels, data.skillProperty);
			InitBaseBackupSkillData(data3.GetBackupSkillList(), info.skillLevels, data.skillProperty);
			InitBaseBackupSkillData(data3.GetHomeSkillList(), info.skillLevels, data.skillProperty);
			TDTemplateValue data4 = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(data2.baseAttributeId);
			TDTemplateValue data5 = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(TDBaseTable<TDTemplateHeroTable, TDTemplateHero, int>.GetData(key).baseAttribute);
			Dictionary<int, AttrInfo> baseAttritube = FormulaUtility.CalculateAttribute(data4, data5);
			data.SetAllBasePropertyValue(baseAttritube);
			return;
		}
		if (info.skillLevels != null)
		{
			foreach (KeyValuePair<int, int> skillLevel2 in info.skillLevels)
			{
				if (!info.skillSlots.TryGetValue(skillLevel2.Key, out var value2))
				{
					continue;
				}
				switch (value2)
				{
				case 1:
					data.skillProperty.skillInitData.attackSkillId = skillLevel2.Key;
					data.skillProperty.skillInitData.attackSkillIdLevel = skillLevel2.Value;
					break;
				default:
					data.skillProperty.skillInitData.skillList.Add(new SkillBaseData
					{
						skillId = skillLevel2.Key,
						skillSlot = value2,
						skillLevel = skillLevel2.Value
					});
					break;
				case 0:
				{
					TDSkillLevel skillLevel = TDSkillLevelTable.GetSkillLevel(skillLevel2.Key, skillLevel2.Value);
					if (skillLevel != null)
					{
						if (TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(skillLevel.skillId).skillLogicType == 6)
						{
							data.skillProperty.skillInitData.passiveSkillList.Add(new SkillBaseData
							{
								skillId = skillLevel2.Key,
								skillSlot = value2,
								skillLevel = skillLevel2.Value
							});
						}
						else
						{
							data.skillProperty.skillInitData.backupSkillList.Add(new SkillBaseData
							{
								skillId = skillLevel2.Key,
								skillSlot = value2,
								skillLevel = skillLevel2.Value
							});
						}
					}
					break;
				}
				}
			}
		}
		data.SetAllBasePropertyValue(info.attrs);
		float hp = info.hp;
		data.aliveProperty.SetHp(hp, fromServer: true);
		data.aliveProperty.SetSp(info.sp, fromServer: true);
	}

	public static void InitIndependentData(AliveData data, AliveData owner, int skillId)
	{
		data.SetConfigId(owner.configId);
		data.SetEntityType(EEntityType.Independent);
		data.SetCampType(owner.campType);
		data.SetLevel(owner.level);
		bool flag = false;
		if (skillId == owner.skillProperty.skillInitData.attackSkillId)
		{
			data.skillProperty.skillInitData.attackSkillId = owner.skillProperty.skillInitData.attackSkillId;
			data.skillProperty.skillInitData.attackSkillIdLevel = owner.skillProperty.skillInitData.attackSkillIdLevel;
			flag = true;
		}
		SkillInitData skillInitData = owner.skillProperty.skillInitData;
		foreach (SkillBaseData skill in skillInitData.skillList)
		{
			if (skillId == skill.skillId)
			{
				data.skillProperty.skillInitData.skillList.Add(new SkillBaseData
				{
					skillId = skill.skillId,
					skillSlot = skill.skillSlot,
					skillLevel = skill.skillLevel
				});
				flag = true;
			}
		}
		foreach (SkillBaseData backupSkill in skillInitData.backupSkillList)
		{
			if (skillId == backupSkill.skillId)
			{
				data.skillProperty.skillInitData.backupSkillList.Add(new SkillBaseData
				{
					skillId = backupSkill.skillId,
					skillSlot = backupSkill.skillSlot,
					skillLevel = backupSkill.skillLevel
				});
				flag = true;
			}
		}
		foreach (SkillBaseData passiveSkill in skillInitData.passiveSkillList)
		{
			if (skillId == passiveSkill.skillId)
			{
				data.skillProperty.skillInitData.passiveSkillList.Add(new SkillBaseData
				{
					skillId = passiveSkill.skillId,
					skillSlot = passiveSkill.skillSlot,
					skillLevel = passiveSkill.skillLevel
				});
			}
		}
		if (!flag)
		{
			foreach (SkillProperty.Skill skill2 in owner.skillProperty.skills)
			{
				if (skillId == skill2.id && skill2.isPassive)
				{
					data.skillProperty.skillInitData.passiveSkillList.Add(new SkillBaseData
					{
						skillId = skill2.config.skillId,
						skillSlot = 0,
						skillLevel = skill2.skillLevel
					});
				}
			}
		}
		owner.aliveProperty.CloneBattlePropertyTo(data.aliveProperty);
		data.aliveProperty.SetHp(owner.aliveProperty.GetBattlePropertyData(5).baseValue, fromServer: true);
		data.aliveProperty.SetWeaknessPoint(0f);
		data.moveProperty.logicPosition = owner.transform.position;
	}

	public static void InitItemData(ItemData data, int entityId, ItemPropertyInitInfo info)
	{
		data.Init(entityId);
		if (info.owner != null)
		{
			data.SetOwner(info.owner);
		}
		data.SetConfigId(info.configID);
		data.SetEntityType(EEntityType.Item);
		data.SetCampType(info.CampType);
		data.SetLevel(Mathf.Max(1, info.itemLevel));
		TDBattlefieldItem data2 = TDBaseTable<TDBattlefieldItemTable, TDBattlefieldItem, int>.GetData(info.configID);
		data.SetConfigName(data2.displayName.value);
		InitBaseSkillData(data2.skillList, null, data.skillProperty);
		for (int i = 0; i < data.skillProperty.skillInitData.skillList.Count; i++)
		{
			SkillBaseData value = data.skillProperty.skillInitData.skillList.get_Item(i);
			int skillLevel = ((info.skillLevel > 0) ? info.skillLevel : info.itemLevel);
			value.skillLevel = skillLevel;
			data.skillProperty.skillInitData.skillList.set_Item(i, value);
		}
	}

	public static void InitItemData(WorldItemData data, int entityId, WorldItemPropertyInitInfo info)
	{
		data.Init(entityId);
		if (info.owner != null)
		{
			data.SetOwner(info.owner);
		}
		data.SetCampType(info.CampType);
		data.SetLevel(Mathf.Max(1, info.itemLevel));
		TDWorldSpawner data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnerId);
		if (data2 != null)
		{
			TDWorldItem data3 = TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetData(data2.resourceId);
			if (data3 != null)
			{
				InitBaseSkillData(data3.GetSkillList(), null, data.skillProperty);
			}
			if (data2.damageSourceElements != null && data2.damageSourceElements.Count > 0)
			{
				string gameTblData = WorldAdapter.GetGameTblData("WORLD_ITEM_DEFAULT_PROPERTY", string.Empty);
				if (string.IsNullOrEmpty(gameTblData))
				{
					return;
				}
				Dictionary<int, AttrInfo> defaultAttribute = FormulaUtility.GetDefaultAttribute(TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(int.Parse(gameTblData)));
				data.SetAllBasePropertyValue(defaultAttribute);
			}
		}
		if (info.blueprintId != 0)
		{
			TDWorldBlueprint data4 = TDBaseTable<TDWorldBlueprintTable, TDWorldBlueprint, int>.GetData(info.blueprintId);
			if (null != data4)
			{
				data.SetConfigName(ZString.Format("Blueprint[{0}]", data4.id));
			}
		}
	}

	public static List<int> AnalysisMonsterSkillList(int configId)
	{
		TDEnemy data = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(configId);
		if (data == null)
		{
			return null;
		}
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, int> skill in data.GetSkillList())
		{
			list.Add(skill.Value);
		}
		foreach (int passiveSkill in data.GetPassiveSkillList())
		{
			list.Add(passiveSkill);
		}
		foreach (int pBackupSkill in data.GetPBackupSkillList())
		{
			list.Add(pBackupSkill);
		}
		return list;
	}

	public static List<int> AnalysisKiboPetSkillList(int configId)
	{
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(configId);
		if (data == null)
		{
			return null;
		}
		List<int> list = new List<int>();
		foreach (List<int> kiboSkill in data.kiboSkillList)
		{
			for (int i = 0; i < kiboSkill.Count; i++)
			{
				list.Add(kiboSkill.get_Item(1));
			}
		}
		return list;
	}

	public static List<int> AnalysisItemSkillList(int configId)
	{
		TDBattlefieldItem data = TDBaseTable<TDBattlefieldItemTable, TDBattlefieldItem, int>.GetData(configId);
		if (data == null)
		{
			return null;
		}
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, int> skill in data.skillList)
		{
			list.Add(skill.Value);
		}
		return list;
	}
}
