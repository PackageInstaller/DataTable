using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public static class SummonDataCreateFactory
{
	public static MonsterData BuildSummonMonsterData(int entityId, CreateSummonMonsterData data, Dictionary<int, BattlePropertyData> attrInfos)
	{
		MonsterData monsterData = ClassManager.Get<MonsterData>();
		monsterData.Init(entityId);
		monsterData.SetPlayerNetworkState(data.networkState);
		monsterData.SetEntityType(EEntityType.Monster);
		monsterData.SetConfigId(data.configID);
		monsterData.SetBornPos(data.position);
		monsterData.SetBornRot(data.rotation);
		monsterData.SetSpecialParam(data.specialTypeParam, data.specialColorParam, data.colorfulId);
		monsterData.SetSpawnerId(0);
		TDEnemy data2 = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(data.configID);
		monsterData.SetConfig(data2);
		TDUnit data3 = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(data2.unitId);
		TDUnitProperty data4 = TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetData(data2.propertyId);
		monsterData.SetConfig(data2);
		monsterData.SetCollisionType(data2.collisionType);
		monsterData.SetUnitConfig(data3);
		monsterData.SetUnitPropertyConfig(data4);
		monsterData.SetConfigId(data.configID);
		monsterData.SetConfigName(data2.name.value);
		monsterData.SetEntityType(EEntityType.Monster);
		monsterData.SetCampType(data.campType);
		monsterData.SetCorpseTime(data3.corpseTime);
		monsterData.SetBehaviorTreeID(data4.behavior);
		string aiPath = TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetData(data4.behavior).behaviorTree[0];
		monsterData.SetAiPath(aiPath);
		monsterData.SetEnemyType((EMonsterType)data2.enemyType);
		monsterData.aiProperty.SetConfrontDistance(data4.confrontDistance.ToFloat().ToFloat());
		monsterData.SetLevel(data.lv);
		CommonSummonAgent summonAgent = ClassManager.Get<CommonSummonAgent>();
		monsterData.summonProperty.SetSummonAgent(summonAgent);
		monsterData.skillProperty.skillInitData.attackSkillId = data2.attackSkill;
		monsterData.skillProperty.skillInitData.attackSkillIdLevel = data.skillLevel;
		DataPropertyUtility.InitBaseSkillData(data2.GetSkillList(), null, monsterData.skillProperty);
		DataPropertyUtility.InitBasePassiveSkillData(data2.GetPassiveSkillList(), null, monsterData.skillProperty);
		DataPropertyUtility.InitBaseBackupSkillData(data2.GetPBackupSkillList(), null, monsterData.skillProperty);
		for (int i = 0; i < monsterData.skillProperty.skillInitData.skillList.Count; i++)
		{
			SkillBaseData value = monsterData.skillProperty.skillInitData.skillList.get_Item(i);
			value.skillLevel = data.skillLevel;
			monsterData.skillProperty.skillInitData.skillList.set_Item(i, value);
		}
		for (int j = 0; j < monsterData.skillProperty.skillInitData.passiveSkillList.Count; j++)
		{
			SkillBaseData value2 = monsterData.skillProperty.skillInitData.passiveSkillList.get_Item(j);
			value2.skillLevel = data.skillLevel;
			monsterData.skillProperty.skillInitData.passiveSkillList.set_Item(j, value2);
		}
		for (int k = 0; k < monsterData.skillProperty.skillInitData.backupSkillList.Count; k++)
		{
			SkillBaseData value3 = monsterData.skillProperty.skillInitData.backupSkillList.get_Item(k);
			value3.skillLevel = data.skillLevel;
			monsterData.skillProperty.skillInitData.backupSkillList.set_Item(k, value3);
		}
		if (data.skillid != 0 && data.skillTrackId != 0L)
		{
			monsterData.summonProperty.InitSummonPropertyBySkillConfig(data.skillid, data.skillTrackId);
		}
		else if (data.elementId != 0)
		{
			monsterData.summonProperty.InitSummonPropertyByElementConfig(data.elementId);
		}
		monsterData.SetAllPropertyValue(attrInfos);
		return monsterData;
	}

	public static KiBoMonsterData BuildSummonKiBoMonsterData(int entityId, EntityManager.CreateKiBoMonsterSummonData data, Dictionary<int, BattlePropertyData> attrInfos)
	{
		KiBoMonsterData kiBoMonsterData = ClassManager.Get<KiBoMonsterData>();
		kiBoMonsterData.Init(entityId);
		kiBoMonsterData.SetPlayerNetworkState(data.networkState);
		kiBoMonsterData.SetEntityType(EEntityType.Monster);
		kiBoMonsterData.SetConfigId(data.configID);
		kiBoMonsterData.SetBornPos(data.position);
		kiBoMonsterData.SetBornRot(data.rotation);
		TDEnemy data2 = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(data.configID);
		kiBoMonsterData.SetConfig(data2);
		TDUnit data3 = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(data2.unitId);
		TDUnitProperty data4 = TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetData(data2.propertyId);
		kiBoMonsterData.SetConfig(data2);
		kiBoMonsterData.SetCollisionType(data2.collisionType);
		kiBoMonsterData.SetUnitConfig(data3);
		kiBoMonsterData.SetUnitPropertyConfig(data4);
		kiBoMonsterData.SetConfigId(data.configID);
		kiBoMonsterData.SetConfigName(data2.name.value);
		kiBoMonsterData.SetEntityType(EEntityType.Monster);
		kiBoMonsterData.SetCampType(data.campType);
		kiBoMonsterData.SetCorpseTime(data3.corpseTime);
		kiBoMonsterData.SetBehaviorTreeID(data4.behavior);
		CommonSummonAgent summonAgent = ClassManager.Get<CommonSummonAgent>();
		kiBoMonsterData.summonProperty.SetSummonAgent(summonAgent);
		string aiPath = TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetData(data4.behavior).behaviorTree[0];
		kiBoMonsterData.SetAiPath(aiPath);
		kiBoMonsterData.aiProperty.SetConfrontDistance(data4.confrontDistance.ToFloat().ToFloat());
		int level = data.level;
		level = MyMath.Max(1, level);
		kiBoMonsterData.SetLevel(level);
		int attackSkillIdLevel = 1;
		kiBoMonsterData.skillProperty.skillInitData.attackSkillId = data2.attackSkill;
		kiBoMonsterData.skillProperty.skillInitData.attackSkillIdLevel = attackSkillIdLevel;
		DataPropertyUtility.InitBaseSkillData(data2.GetSkillList(), null, kiBoMonsterData.skillProperty);
		DataPropertyUtility.InitBasePassiveSkillData(data2.GetPassiveSkillList(), null, kiBoMonsterData.skillProperty);
		DataPropertyUtility.InitBaseBackupSkillData(data2.GetPBackupSkillList(), null, kiBoMonsterData.skillProperty);
		if (data.skillid != 0 && data.skillTrackId != 0L)
		{
			kiBoMonsterData.summonProperty.InitSummonPropertyBySkillConfig(data.skillid, data.skillTrackId);
		}
		else if (data.elementId != 0)
		{
			kiBoMonsterData.summonProperty.InitSummonPropertyByElementConfig(data.elementId);
		}
		kiBoMonsterData.SetAllPropertyValue(attrInfos);
		return kiBoMonsterData;
	}

	public static ItemData BuildSummonItemData(int entityId, EntityManager.CreateItemData data, Dictionary<int, BattlePropertyData> targetProperty)
	{
		TDBattlefieldItem data2 = TDBaseTable<TDBattlefieldItemTable, TDBattlefieldItem, int>.GetData(data.configID);
		ItemData itemData = ClassManager.Get<ItemData>();
		RelativeTransform transform = ClassManager.Get<RelativeTransform>();
		itemData.Init(entityId);
		itemData.SetTransform(transform);
		itemData.SetPlayerNetworkState(data.networkState);
		itemData.SetEntityType(EEntityType.Item);
		itemData.SetConfigName(data2.displayName.value);
		itemData.SetConfigId(data.configID);
		itemData.itemConfig = data2;
		itemData.elementProperty.SetElementType(data2.element);
		itemData.SetCampType(data.campType);
		itemData.SetCollisionType(data2.collisionType);
		itemData.graphPath = data2.path.SafeGetDataSlient(0);
		itemData.SetCanBeCollisionChecked(data2.lockCheck);
		itemData.banishProperty.SetCanBeSelected(data2.aiLockCheck);
		itemData.damageRecordProperty.SetRisingDamageText(data2.risingDamageText);
		itemData.damageRecordProperty.SetIndependenceRisingDamageText(data2.independenceRisingDamageText);
		itemData.SetBornPos(data.position);
		itemData.SetBornRot(data.rotation);
		itemData.SetConfigId(data.configID);
		itemData.SetEntityType(EEntityType.Item);
		CommonSummonAgent summonAgent = ClassManager.Get<CommonSummonAgent>();
		itemData.summonProperty.SetSummonAgent(summonAgent);
		int num = Mathf.Max(1, data.level);
		itemData.SetLevel(num);
		TDBattlefieldItem data3 = TDBaseTable<TDBattlefieldItemTable, TDBattlefieldItem, int>.GetData(data.configID);
		itemData.SetConfigName(data3.displayName.value);
		DataPropertyUtility.InitBaseSkillData(data3.skillList, null, itemData.skillProperty);
		for (int i = 0; i < itemData.skillProperty.skillInitData.skillList.Count; i++)
		{
			SkillBaseData value = itemData.skillProperty.skillInitData.skillList.get_Item(i);
			int skillLevel = ((data.skillLevel > 0) ? data.skillLevel : num);
			value.skillLevel = skillLevel;
			itemData.skillProperty.skillInitData.skillList.set_Item(i, value);
		}
		if (data.skillid != 0 && data.skillTrackId != 0L)
		{
			itemData.summonProperty.InitSummonPropertyBySkillConfig(data.skillid, data.skillTrackId);
		}
		else if (data.elementId != 0)
		{
			itemData.summonProperty.InitSummonPropertyByElementConfig(data.elementId);
		}
		itemData.SetAllPropertyValue(targetProperty);
		return itemData;
	}

	public static KiBoData BuildSummonKiBoPetData(int entityId, EntityManager.CreateKiBoPetSummonData data)
	{
		KiBoData kiBoData = ClassManager.Get<KiBoData>();
		kiBoData.Init(entityId);
		kiBoData.SetEntityType(EEntityType.KiBo);
		kiBoData.SetFlashParam(flashParam: false);
		kiBoData.SetSpecialParam(0);
		kiBoData.KiboBornPosition = data.position;
		kiBoData.KiboBornRotation = data.rotation;
		RelativeTransform transform = ClassManager.Get<RelativeTransform>();
		kiBoData.SetTransform(transform);
		TDPet data2 = TDBaseTable<TDPetTable, TDPet, int>.GetData(data.petID);
		TDUnit data3 = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(data2.unitId);
		TDUnitProperty data4 = TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetData(data2.propertyId);
		kiBoData.SetEntityType(EEntityType.KiBo);
		kiBoData.KiboBornPosition = data.position;
		kiBoData.KiboBornRotation = data.rotation;
		kiBoData.SetPlayerNetworkState(data.playerNetworkState);
		kiBoData.SetConfig(data2);
		kiBoData.SetConfigId(data.petID);
		kiBoData.SetConfigName(data2.name.value);
		kiBoData.SetCampType(data.campType);
		kiBoData.SetCollisionType(data2.collisionType);
		kiBoData.SetCorpseTime(data3.corpseTime);
		kiBoData.SetBehaviorTreeID(data4.behavior);
		kiBoData.SetUnitConfig(data3);
		kiBoData.SetUnitPropertyConfig(data4);
		kiBoData.SetLevel(data.level);
		CommonSummonAgent summonAgent = ClassManager.Get<CommonSummonAgent>();
		kiBoData.summonProperty.SetSummonAgent(summonAgent);
		kiBoData.aiProperty.SetConfrontDistance(data4.confrontDistance.ToFloat().ToFloat());
		string aiPath = TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetData(data4.behavior).kiboBehaviorTree[0];
		kiBoData.SetAiPath(aiPath);
		int kiBoSkillLevel = DataPropertyUtility.GetKiBoSkillLevel(data.petID, data.level);
		List<List<int>> kiboSkillList = data2.kiboSkillList;
		for (int i = 0; i < kiboSkillList.Count; i++)
		{
			int skillSlot = kiboSkillList.get_Item(i).get_Item(0);
			int skillId = kiboSkillList.get_Item(i).get_Item(1);
			kiBoData.skillProperty.skillInitData.skillList.Add(new SkillBaseData
			{
				skillId = skillId,
				skillSlot = skillSlot,
				skillLevel = kiBoSkillLevel
			});
		}
		foreach (KeyValuePair<int, int> bPropertyskill in data2.bPropertyskillList)
		{
			kiBoData.skillProperty.skillInitData.passiveSkillList.Add(new SkillBaseData
			{
				skillId = bPropertyskill.Value,
				skillSlot = bPropertyskill.Key,
				skillLevel = kiBoSkillLevel
			});
		}
		foreach (KeyValuePair<int, int> kiboBPropertyskill in data2.kiboBPropertyskillList)
		{
			kiBoData.skillProperty.skillInitData.passiveSkillList.Add(new SkillBaseData
			{
				skillId = kiboBPropertyskill.Value,
				skillSlot = kiboBPropertyskill.Key,
				skillLevel = kiBoSkillLevel
			});
		}
		foreach (int kiboDna in data2.kiboDnaList)
		{
			kiBoData.skillProperty.skillInitData.passiveSkillList.Add(new SkillBaseData
			{
				skillId = kiboDna,
				skillSlot = 0,
				skillLevel = kiBoSkillLevel
			});
		}
		if (data.skillid != 0 && data.skillTrackId != 0L)
		{
			kiBoData.summonProperty.InitSummonPropertyBySkillConfig(data.skillid, data.skillTrackId);
		}
		else if (data.elementId != 0)
		{
			kiBoData.summonProperty.InitSummonPropertyByElementConfig(data.elementId);
		}
		return kiBoData;
	}
}
