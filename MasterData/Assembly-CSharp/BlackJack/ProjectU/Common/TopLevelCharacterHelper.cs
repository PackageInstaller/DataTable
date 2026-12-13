using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common;

public class TopLevelCharacterHelper
{
	public static CharInstanceInfo _0024WIA(int _1, int _1, List<int> _1 = null, List<int> _1 = null, int _1 = 0)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		if (configDataCharacterInfo == null)
		{
			return null;
		}
		CharInstanceInfo charInstanceInfo = new CharInstanceInfo(_1);
		charInstanceInfo.m_ougiSkillId = configDataCharacterInfo.DefaultOugiSkillId;
		charInstanceInfo.m_currentSkin = configDataCharacterInfo.CharacterShowId;
		if (_1 > 0)
		{
			charInstanceInfo.m_currentSkin = _1;
		}
		if (_1 > 0)
		{
			charInstanceInfo.m_currentSkillEffectId = _1;
		}
		_0024xIA(charInstanceInfo);
		_0024XIA(charInstanceInfo.m_charId, charInstanceInfo);
		_0024yIA(charInstanceInfo.m_charId, charInstanceInfo);
		_0024YIA(charInstanceInfo.m_charId, charInstanceInfo);
		_0024zIA(charInstanceInfo.m_charId, charInstanceInfo);
		_0024ZIA(charInstanceInfo.m_charId, charInstanceInfo);
		_0024ajA(charInstanceInfo.m_charId, charInstanceInfo);
		_0024AjA(charInstanceInfo.m_charId, charInstanceInfo);
		charInstanceInfo.m_selectedSkillIds.Clear();
		if (_1 != null && _1.Count > 0)
		{
			charInstanceInfo.m_selectedSkillIds.AddRange(_1);
		}
		charInstanceInfo.m_selectedPassiveSkillIds.Clear();
		if (_1 != null && _1.Count > 0)
		{
			charInstanceInfo.m_selectedPassiveSkillIds.AddRange(_1);
		}
		return charInstanceInfo;
	}

	protected static void _0024xIA(CharInstanceInfo _1)
	{
		int charId = _1.m_charId;
		_1.m_level = ConfigDataCharacterLevelInfo.CharLevelMax;
		ConfigDataCharacterStarGrowInfo configDataCharacterStarGrowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(charId);
		_1.m_star = configDataCharacterStarGrowInfo.FullStarCount;
	}

	protected static void _0024XIA(int _1, CharInstanceInfo _1)
	{
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(_1);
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
				if (_1.m_innerPowerInfo.Branch2Level.TryGetValue(value3, out value2))
				{
					_1.m_innerPowerInfo.Branch2Level.set_Item(value3, needCharLevel);
				}
			}
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_InnerForcePointMax);
		_1.m_innerPowerInfo.InnerForceInfo.Point = configDataConfigableConstInt;
	}

	protected static void _0024yIA(int _1, CharInstanceInfo _1)
	{
		ConfigDataCharacterBaseInfo charConf = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_1);
		int weaponEnhanceMaxLv = ConfigDataWeaponEnhanceInfo.WeaponEnhanceMaxLv;
		_1.m_weapon.EnhanceLevel = weaponEnhanceMaxLv;
		_1.m_weapon.Grade = charConf.Weapon.GradeMax;
		for (int i = 0; i < _1.m_weapon.SoulItemInfos.Length; i++)
		{
			_1.m_weapon.SoulItemInfos[i] = null;
		}
		int section = Enumerable.Count(ConfigDataLoader.Instance.GetAllConfigDataCharacterEquipEnhanceInfo(), (KeyValuePair<int, ConfigDataCharacterEquipEnhanceInfo> keyValuePair) => keyValuePair.Value.EquipId == charConf.EquipIds.FirstOrDefault());
		foreach (CharacterEquipInstanceInfo equip in _1.m_equips)
		{
			equip.m_section = section;
			equip.m_scrollInfo = null;
		}
	}

	protected static void _0024YIA(int _1, CharInstanceInfo _1)
	{
		foreach (CharacterStargazingStepInfo stargazingInfo in _1.m_stargazingInfos)
		{
			ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(stargazingInfo.StepId);
			if (configDataCharacterStargazingStepInfo != null)
			{
				stargazingInfo.Level = configDataCharacterStargazingStepInfo.LevelNum;
			}
		}
	}

	protected static void _0024zIA(int _1, CharInstanceInfo _1)
	{
		ConfigDataDivineWeaponInfo divineWeaponInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_1).Weapon.DivineWeaponInfo;
		if (divineWeaponInfo == null)
		{
			return;
		}
		if (_1.m_divineWeaponUnitInfo == null)
		{
			_1.m_divineWeaponUnitInfo = new CharInstanceDivineWeaponInfo();
		}
		new Dictionary<int, CharacterDivineWeaponEnhanceUnitInfo>();
		foreach (KeyValuePair<DivineWeaponEnhanceGroupType, List<ConfigDataDivineWeaponEnhanceUnitInfo>> item in divineWeaponInfo.EnhanceGroupInfoDic)
		{
			_ = item.Key;
			foreach (ConfigDataDivineWeaponEnhanceUnitInfo u in item.Value)
			{
				CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = _1.m_divineWeaponUnitInfo.UnitInfos.Find((CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo3) => characterDivineWeaponEnhanceUnitInfo3.UnitId == u.ID);
				if (characterDivineWeaponEnhanceUnitInfo == null)
				{
					characterDivineWeaponEnhanceUnitInfo = new CharacterDivineWeaponEnhanceUnitInfo(u.ID, 0);
					_1.m_divineWeaponUnitInfo.UnitInfos.Add(characterDivineWeaponEnhanceUnitInfo);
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
			CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo2 = _1.m_divineWeaponUnitInfo.UnitInfos.Find((CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo3) => characterDivineWeaponEnhanceUnitInfo3.UnitId == u2.ID);
			if (characterDivineWeaponEnhanceUnitInfo2 == null)
			{
				characterDivineWeaponEnhanceUnitInfo2 = new CharacterDivineWeaponEnhanceUnitInfo(characterDivineWeaponEnhanceUnitInfo2.UnitId, 0);
				_1.m_divineWeaponUnitInfo.UnitInfos.Add(characterDivineWeaponEnhanceUnitInfo2);
			}
			if (u2.UnitLevelInfos.Count > 0)
			{
				characterDivineWeaponEnhanceUnitInfo2.Level = u2.UnitLevelInfos.get_Item(u2.UnitLevelInfos.Count - 1).Level;
			}
		}
	}

	protected static void _0024ZIA(int _1, CharInstanceInfo _1)
	{
		ConfigDataDivineWeaponInfo divineWeaponInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_1).Weapon.DivineWeaponInfo;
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
						_1.m_starCrystalInfo.StarCrystalSlot.set_Item(item2.ID, configDataStarCrystalInfo.ID);
					}
				}
			}
		}
	}

	protected static void _0024ajA(int _1, CharInstanceInfo _1)
	{
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(_1);
		if (configDataInnerForceCharacterInfo == null)
		{
			return;
		}
		ConfigDataInnerForceRefinedTemplateInfo configDataInnerForceRefinedTemplateInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceRefinedTemplateInfo(configDataInnerForceCharacterInfo.RefinedTemplateId);
		if (configDataInnerForceRefinedTemplateInfo == null)
		{
			return;
		}
		Dictionary<PropertiesId, int> totalProperties = _1.m_innerPowerInfo.InnerForceInfo.TotalProperties;
		foreach (CommonPropertyInfo totalProperty in configDataInnerForceRefinedTemplateInfo.TotalProperties)
		{
			totalProperties.set_Item(totalProperty.Id, totalProperty.Value);
		}
	}

	protected static void _0024AjA(int _1, CharInstanceInfo _1)
	{
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(_1);
		if (configDataInnerForceCharacterInfo == null || configDataInnerForceCharacterInfo.ArcaneSkills.Count == 0)
		{
			return;
		}
		List<int> activeArcaneSkillIds = _1.m_innerPowerInfo.InnerForceInfo.ActiveArcaneSkillIds;
		activeArcaneSkillIds.Clear();
		List<int> passiveArcaneSkillIds = _1.m_innerPowerInfo.InnerForceInfo.PassiveArcaneSkillIds;
		passiveArcaneSkillIds.Clear();
		for (int i = 0; i < configDataInnerForceCharacterInfo.ArcaneSkills.Count; i++)
		{
			int num = configDataInnerForceCharacterInfo.ArcaneSkills.get_Item(i);
			ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceArcaneSkillInfo(_1, num);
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
