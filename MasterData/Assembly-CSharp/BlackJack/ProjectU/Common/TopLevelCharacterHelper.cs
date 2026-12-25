using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common;

public class TopLevelCharacterHelper
{
	public static CharInstanceInfo _0024MjA(int p1, int p2, List<int> p3 = null, List<int> p4 = null, int p5 = 0)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
		if (configDataCharacterInfo == null)
		{
			return null;
		}
		CharInstanceInfo charInstanceInfo = new CharInstanceInfo(p1);
		charInstanceInfo.m_ougiSkillId = configDataCharacterInfo.DefaultOugiSkillId;
		charInstanceInfo.m_currentSkin = configDataCharacterInfo.CharacterShowId;
		if (p2 > 0)
		{
			charInstanceInfo.m_currentSkin = p2;
		}
		if (p5 > 0)
		{
			charInstanceInfo.m_currentSkillEffectId = p5;
		}
		_0024njA(charInstanceInfo);
		_0024NjA(charInstanceInfo.m_charId, charInstanceInfo);
		_0024ojA(charInstanceInfo.m_charId, charInstanceInfo);
		_0024OjA(charInstanceInfo.m_charId, charInstanceInfo);
		_0024pjA(charInstanceInfo.m_charId, charInstanceInfo);
		_0024PjA(charInstanceInfo.m_charId, charInstanceInfo);
		_0024qjA(charInstanceInfo.m_charId, charInstanceInfo);
		_0024QjA(charInstanceInfo.m_charId, charInstanceInfo);
		charInstanceInfo.m_selectedSkillIds.Clear();
		if (p3 != null && p3.Count > 0)
		{
			charInstanceInfo.m_selectedSkillIds.AddRange(p3);
		}
		charInstanceInfo.m_selectedPassiveSkillIds.Clear();
		if (p4 != null && p4.Count > 0)
		{
			charInstanceInfo.m_selectedPassiveSkillIds.AddRange(p4);
		}
		return charInstanceInfo;
	}

	protected static void _0024njA(CharInstanceInfo p1)
	{
		int charId = p1.m_charId;
		p1.m_level = ConfigDataCharacterLevelInfo.CharLevelMax;
		ConfigDataCharacterStarGrowInfo configDataCharacterStarGrowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(charId);
		p1.m_star = configDataCharacterStarGrowInfo.FullStarCount;
	}

	protected static void _0024NjA(int p1, CharInstanceInfo p2)
	{
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(p1);
		if (configDataInnerPowerInfo == null)
		{
			return;
		}
		foreach (InnerPowerBranch value3 in Enum.GetValues(typeof(InnerPowerBranch)))
		{
			if (value3 != InnerPowerBranch.InnerPowerBranch_Unknow && configDataInnerPowerInfo.Branch2Units.TryGetValue(value3, out var value) && value.Count != 0)
			{
				int needCharLevel = value.get_Item(value.Count - 1).NeedCharLevel;
				int value2 = 0;
				if (p2.m_innerPowerInfo.Branch2Level.TryGetValue(value3, out value2))
				{
					p2.m_innerPowerInfo.Branch2Level.set_Item(value3, needCharLevel);
				}
			}
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_InnerForcePointMax);
		p2.m_innerPowerInfo.InnerForceInfo.Point = configDataConfigableConstInt;
	}

	protected static void _0024ojA(int p1, CharInstanceInfo p2)
	{
		ConfigDataCharacterBaseInfo charConf = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p1);
		int weaponEnhanceMaxLv = ConfigDataWeaponEnhanceInfo.WeaponEnhanceMaxLv;
		p2.m_weapon.EnhanceLevel = weaponEnhanceMaxLv;
		p2.m_weapon.Grade = charConf.Weapon.GradeMax;
		for (int i = 0; i < p2.m_weapon.SoulItemInfos.Length; i++)
		{
			p2.m_weapon.SoulItemInfos[i] = null;
		}
		int section = Enumerable.Count(ConfigDataLoader.Instance.GetAllConfigDataCharacterEquipEnhanceInfo(), (KeyValuePair<int, ConfigDataCharacterEquipEnhanceInfo> keyValuePair) => keyValuePair.Value.EquipId == charConf.EquipIds.FirstOrDefault());
		foreach (CharacterEquipInstanceInfo equip in p2.m_equips)
		{
			equip.m_section = section;
			equip.m_scrollInfo = null;
		}
	}

	protected static void _0024OjA(int p1, CharInstanceInfo p2)
	{
		foreach (CharacterStargazingStepInfo stargazingInfo in p2.m_stargazingInfos)
		{
			ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(stargazingInfo.StepId);
			if (configDataCharacterStargazingStepInfo != null)
			{
				stargazingInfo.Level = configDataCharacterStargazingStepInfo.LevelNum;
			}
		}
	}

	protected static void _0024pjA(int p1, CharInstanceInfo p2)
	{
		ConfigDataDivineWeaponInfo divineWeaponInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p1).Weapon.DivineWeaponInfo;
		if (divineWeaponInfo == null)
		{
			return;
		}
		if (p2.m_divineWeaponUnitInfo == null)
		{
			p2.m_divineWeaponUnitInfo = new CharInstanceDivineWeaponInfo();
		}
		new Dictionary<int, CharacterDivineWeaponEnhanceUnitInfo>();
		foreach (KeyValuePair<DivineWeaponEnhanceGroupType, List<ConfigDataDivineWeaponEnhanceUnitInfo>> item in divineWeaponInfo.EnhanceGroupInfoDic)
		{
			_ = item.Key;
			foreach (ConfigDataDivineWeaponEnhanceUnitInfo u in item.Value)
			{
				CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = p2.m_divineWeaponUnitInfo.UnitInfos.Find((CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo3) => characterDivineWeaponEnhanceUnitInfo3.UnitId == u.ID);
				if (characterDivineWeaponEnhanceUnitInfo == null)
				{
					characterDivineWeaponEnhanceUnitInfo = new CharacterDivineWeaponEnhanceUnitInfo(u.ID, 0);
					p2.m_divineWeaponUnitInfo.UnitInfos.Add(characterDivineWeaponEnhanceUnitInfo);
				}
				if (u.UnitLevelInfos.Count > 0)
				{
					characterDivineWeaponEnhanceUnitInfo.Level = u.UnitLevelInfos.get_Item(u.UnitLevelInfos.Count - 1).Level;
				}
			}
		}
		if (divineWeaponInfo.SkillUnitInfo != null)
		{
			ConfigDataDivineWeaponEnhanceUnitInfo u2 = divineWeaponInfo.SkillUnitInfo;
			CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo2 = p2.m_divineWeaponUnitInfo.UnitInfos.Find((CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo3) => characterDivineWeaponEnhanceUnitInfo3.UnitId == u2.ID);
			if (characterDivineWeaponEnhanceUnitInfo2 == null)
			{
				characterDivineWeaponEnhanceUnitInfo2 = new CharacterDivineWeaponEnhanceUnitInfo(characterDivineWeaponEnhanceUnitInfo2.UnitId, 0);
				p2.m_divineWeaponUnitInfo.UnitInfos.Add(characterDivineWeaponEnhanceUnitInfo2);
			}
			if (u2.UnitLevelInfos.Count > 0)
			{
				characterDivineWeaponEnhanceUnitInfo2.Level = u2.UnitLevelInfos.get_Item(u2.UnitLevelInfos.Count - 1).Level;
			}
		}
	}

	protected static void _0024PjA(int p1, CharInstanceInfo p2)
	{
		ConfigDataDivineWeaponInfo divineWeaponInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p1).Weapon.DivineWeaponInfo;
		if (divineWeaponInfo == null)
		{
			return;
		}
		foreach (KeyValuePair<DivineWeaponEnhanceGroupType, List<ConfigDataDivineWeaponEnhanceUnitInfo>> item in divineWeaponInfo.EnhanceGroupInfoDic)
		{
			foreach (ConfigDataDivineWeaponEnhanceUnitInfo item2 in item.Value)
			{
				if (item2.UnitType == DivineWeaponEnhanceUnitType.DivineWeaponEnhanceUnitType_StarCrystalUnit)
				{
					ConfigDataStarCrystalInfo configDataStarCrystalInfo = ConfigDataLoader.Instance.GetConfigDataStarCrystalInfo(item2.SlotRecommend1);
					if (configDataStarCrystalInfo != null)
					{
						p2.m_starCrystalInfo.StarCrystalSlot.set_Item(item2.ID, configDataStarCrystalInfo.ID);
					}
				}
			}
		}
	}

	protected static void _0024qjA(int p1, CharInstanceInfo p2)
	{
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(p1);
		if (configDataInnerForceCharacterInfo == null)
		{
			return;
		}
		ConfigDataInnerForceRefinedTemplateInfo configDataInnerForceRefinedTemplateInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceRefinedTemplateInfo(configDataInnerForceCharacterInfo.RefinedTemplateId);
		if (configDataInnerForceRefinedTemplateInfo == null)
		{
			return;
		}
		Dictionary<PropertiesId, int> totalProperties = p2.m_innerPowerInfo.InnerForceInfo.TotalProperties;
		foreach (CommonPropertyInfo totalProperty in configDataInnerForceRefinedTemplateInfo.TotalProperties)
		{
			totalProperties.set_Item(totalProperty.Id, totalProperty.Value);
		}
	}

	protected static void _0024QjA(int p1, CharInstanceInfo p2)
	{
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(p1);
		if (configDataInnerForceCharacterInfo == null || configDataInnerForceCharacterInfo.ArcaneSkills.Count == 0)
		{
			return;
		}
		List<int> activeArcaneSkillIds = p2.m_innerPowerInfo.InnerForceInfo.ActiveArcaneSkillIds;
		activeArcaneSkillIds.Clear();
		List<int> passiveArcaneSkillIds = p2.m_innerPowerInfo.InnerForceInfo.PassiveArcaneSkillIds;
		passiveArcaneSkillIds.Clear();
		for (int i = 0; i < configDataInnerForceCharacterInfo.ArcaneSkills.Count; i++)
		{
			int num = configDataInnerForceCharacterInfo.ArcaneSkills.get_Item(i);
			ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceArcaneSkillInfo(p1, num);
			if (configDataInnerForceArcaneSkillInfo == null)
			{
				continue;
			}
			if (configDataInnerForceArcaneSkillInfo.Skill2 > 0)
			{
				if (configDataInnerForceArcaneSkillInfo.IsActive2)
				{
					activeArcaneSkillIds.Add(configDataInnerForceArcaneSkillInfo.Skill2);
				}
				else
				{
					passiveArcaneSkillIds.Add(configDataInnerForceArcaneSkillInfo.Skill2);
				}
			}
			if (configDataInnerForceArcaneSkillInfo.Skill1 > 0)
			{
				if (configDataInnerForceArcaneSkillInfo.IsActive1)
				{
					activeArcaneSkillIds.Add(configDataInnerForceArcaneSkillInfo.Skill1);
				}
				else
				{
					passiveArcaneSkillIds.Add(configDataInnerForceArcaneSkillInfo.Skill1);
				}
			}
			if (configDataInnerForceArcaneSkillInfo.Skill2 <= 0 && configDataInnerForceArcaneSkillInfo.Skill1 <= 0)
			{
				if (configDataInnerForceArcaneSkillInfo.IsActive)
				{
					activeArcaneSkillIds.Add(num);
				}
				else
				{
					passiveArcaneSkillIds.Add(num);
				}
			}
		}
	}
}
