using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SelfBuildActorHelper
{
	public static bool _0024ifc(IStaticActor _1, out int _1)
	{
		_1 = 0;
		if (_1 == null)
		{
			_1 = 13508;
			return false;
		}
		if (_1._0024IbC() != Rarity.Rarity_SSR)
		{
			_1 = 13539;
			return false;
		}
		if (_1._0024fbC() < 60)
		{
			_1 = 13540;
			return false;
		}
		foreach (InnerPowerBranch value in Enum.GetValues(typeof(InnerPowerBranch)))
		{
			if (value == InnerPowerBranch.InnerPowerBranch_Unknow)
			{
				continue;
			}
			int num = _1._0024thd(value);
			if (value == InnerPowerBranch.InnerPowerBranch_Main)
			{
				if (num < 10)
				{
					_1 = 13541;
					return false;
				}
			}
			else if (num < 8)
			{
				_1 = 13542;
				return false;
			}
		}
		if (_1._0024vDC() < 60)
		{
			_1 = 13543;
			return false;
		}
		foreach (CharacterEquipInfo item in _1._0024Bhd())
		{
			if (item.Section < 11)
			{
				_1 = 13544;
				return false;
			}
		}
		if (_1._0024tgd() < 60)
		{
			_1 = 13545;
			return false;
		}
		if (_1.GetWeaponCurGrade() < 3)
		{
			_1 = 13546;
			return false;
		}
		return true;
	}

	public static SBSectCustomizedActorInfo _0024Ifc(List<IStaticActor> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return null;
		}
		SBSectCustomizedActorInfo sBSectCustomizedActorInfo = new SBSectCustomizedActorInfo();
		bool _2 = true;
		bool _3 = true;
		bool _4 = false;
		bool _5 = false;
		foreach (IStaticActor item in _1)
		{
			_0024jfc(item, sBSectCustomizedActorInfo, ref _2, ref _3);
			_0024Jfc(item, sBSectCustomizedActorInfo, ref _5, ref _3);
			_0024kfc(item, sBSectCustomizedActorInfo, ref _5, ref _3);
			_0024Kfc(item, sBSectCustomizedActorInfo, ref _2, ref _3, ref _4);
			_0024lfc(item, sBSectCustomizedActorInfo, ref _2, ref _3);
			_3 = false;
		}
		if (_2)
		{
			int _6 = 2;
			foreach (IStaticActor item2 in _1)
			{
				_0024Lfc(item2, sBSectCustomizedActorInfo, ref _6);
			}
			sBSectCustomizedActorInfo.InnerArcaneSkills.Clear();
			for (int i = 0; i < 3; i++)
			{
				sBSectCustomizedActorInfo.InnerArcaneSkills.Add(_6);
			}
		}
		_0024mfc(sBSectCustomizedActorInfo);
		return sBSectCustomizedActorInfo;
	}

	protected static void _0024jfc(IStaticActor _1, SBSectCustomizedActorInfo _1, ref bool _1, ref bool _1)
	{
		int num = _1._0024fbC();
		if (_1 || _1.Level > num)
		{
			_1.Level = num;
		}
		int num2 = _1._0024FbC();
		if (_1 || _1.Star > num2)
		{
			_1.Star = num2;
		}
		int num3 = _1._0024thd(InnerPowerBranch.InnerPowerBranch_Main);
		if (_1 || _1.InnerMainLevel > num3)
		{
			_1.InnerMainLevel = num3;
		}
		int num4 = _1._0024vDC();
		if (_1 || _1.WeaponLevel > num4)
		{
			_1.WeaponLevel = num4;
		}
		int num5 = 0;
		int num6 = 0;
		foreach (CharacterEquipInfo item in _1._0024Bhd())
		{
			num5 += item.Section;
			num6++;
		}
		num5 /= num6;
		if (_1 || _1.EquipSectionLevel > num5)
		{
			_1.EquipSectionLevel = num5;
		}
		int num7 = _1._0024tgd();
		if (_1 || _1.StargazingLevel > num7)
		{
			_1.StargazingLevel = num7;
		}
		int weaponCurGrade = _1.GetWeaponCurGrade();
		if (_1 || _1.WeaponGradeLevel > weaponCurGrade)
		{
			_1.WeaponGradeLevel = weaponCurGrade;
		}
		int point = _1._0024yhd().Point;
		if (_1 || _1.InnerForcePoint > point)
		{
			_1.InnerForcePoint = point;
		}
		int num8 = _1._0024FJC();
		if (_1 || _1.DivineWeaponLevel > num8)
		{
			_1.DivineWeaponLevel = num8;
		}
	}

	protected static void _0024Jfc(IStaticActor _1, SBSectCustomizedActorInfo _1, ref bool _1, ref bool _1)
	{
		if (_1)
		{
			return;
		}
		CharacterDivineWeaponInfo characterDivineWeaponInfo = _1._0024VGd();
		if (characterDivineWeaponInfo != null && _1.GetWeaponCurGrade() == 4)
		{
			foreach (KeyValuePair<DivineWeaponEnhanceGroupType, List<CharacterDivineWeaponEnhanceUnitInfo>> item in characterDivineWeaponInfo.GroupTypeUnitInfosDict)
			{
				List<CharacterDivineWeaponEnhanceUnitInfo> value = item.Value;
				if (value != null)
				{
					bool flag = false;
					if (!_1.DivineWeapon.ContainsKey(item.Key))
					{
						_1.DivineWeapon.set_Item(item.Key, 0);
						flag = true;
					}
					int num = 0;
					foreach (CharacterDivineWeaponEnhanceUnitInfo item2 in value)
					{
						if (item2.Level > 0)
						{
							num++;
						}
					}
					int num2 = _1.DivineWeapon.get_Item(item.Key);
					if (flag || num2 > num)
					{
						_1.DivineWeapon.set_Item(item.Key, num);
					}
				}
			}
			return;
		}
		_1 = true;
		_1.DivineWeapon.Clear();
	}

	protected static void _0024kfc(IStaticActor _1, SBSectCustomizedActorInfo _1, ref bool _1, ref bool _1)
	{
		if (_1)
		{
			for (int i = 0; i < _1.StarCrystal.Length; i++)
			{
				_1.StarCrystal[i] = 0;
			}
			return;
		}
		_1._0024FJC();
		if (_1._0024VGd() == null)
		{
			return;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, int> item in _1._0024hkC())
		{
			int value = 0;
			int value2 = item.Value;
			if (value2 > 0)
			{
				ConfigDataStarCrystalInfo configDataStarCrystalInfo = ConfigDataLoader.Instance.GetConfigDataStarCrystalInfo(value2);
				if (configDataStarCrystalInfo != null)
				{
					value = configDataStarCrystalInfo.Level;
				}
			}
			dictionary.Add(item.Key, value);
			list.Add(item.Key);
		}
		list.Sort((int num3, int num4) => num3 - num4);
		for (int num = 0; num < list.Count && num < _1.StarCrystal.Length; num++)
		{
			int num2 = dictionary.get_Item(list.get_Item(num));
			if (_1 || _1.StarCrystal[num] > num2)
			{
				_1.StarCrystal[num] = num2;
			}
		}
	}

	protected static void _0024Kfc(IStaticActor _1, SBSectCustomizedActorInfo _1, ref bool _1, ref bool _1, ref bool _1)
	{
		if (_1)
		{
			return;
		}
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(_1._0024QeC());
		ConfigDataInnerForceRefinedTemplateInfo configDataInnerForceRefinedTemplateInfo = null;
		CharacterInnerForceInfo characterInnerForceInfo = _1._0024yhd();
		if (configDataInnerForceCharacterInfo != null && characterInnerForceInfo != null && characterInnerForceInfo.TotalProperties.Count != 0 && (configDataInnerForceRefinedTemplateInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceRefinedTemplateInfo(configDataInnerForceCharacterInfo.RefinedTemplateId)) != null)
		{
			foreach (CommonPropertyInfo totalProperty in configDataInnerForceRefinedTemplateInfo.TotalProperties)
			{
				PropertiesId id = totalProperty.Id;
				int num = totalProperty.Value;
				if (num <= 0)
				{
					num = 1;
				}
				if (!characterInnerForceInfo.TotalProperties.TryGetValue(id, out var value))
				{
					value = 0;
				}
				bool flag = false;
				if (!_1.InnerForceRefined.ContainsKey(id))
				{
					_1.InnerForceRefined.set_Item(id, 0);
					flag = true;
				}
				value = value * 100 / num;
				int num2 = _1.InnerForceRefined.get_Item(id);
				if (flag || num2 > value)
				{
					_1.InnerForceRefined.set_Item(id, value);
				}
			}
			return;
		}
		_1 = true;
		_1.InnerForceRefined.Clear();
	}

	protected static void _0024lfc(IStaticActor _1, SBSectCustomizedActorInfo _1, ref bool _1, ref bool _1)
	{
		int num = _1._0024QeC();
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(num);
		if (configDataInnerForceCharacterInfo != null)
		{
			if (configDataInnerForceCharacterInfo.ArcaneSkills.Count == 0)
			{
				_1 = false;
				return;
			}
			List<int> list = new List<int>();
			list.AddRange(_1.GetInnerForceArcaneSkills(_1: true));
			list.AddRange(_1.GetInnerForceArcaneSkills(_1: false));
			for (int i = 0; i < configDataInnerForceCharacterInfo.ArcaneSkills.Count; i++)
			{
				int num2 = configDataInnerForceCharacterInfo.ArcaneSkills.get_Item(i);
				ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceArcaneSkillInfo(num, num2);
				if (configDataInnerForceArcaneSkillInfo == null)
				{
					_1 = false;
				}
				else if (!list.Contains(configDataInnerForceArcaneSkillInfo.Skill1) && !list.Contains(configDataInnerForceArcaneSkillInfo.Skill2))
				{
					_1 = false;
				}
			}
		}
		else
		{
			_1 = false;
		}
	}

	protected static void _0024Lfc(IStaticActor _1, SBSectCustomizedActorInfo _1, ref int _1)
	{
		int num = _1._0024QeC();
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(num);
		List<int> list = new List<int>();
		list.AddRange(_1.GetInnerForceArcaneSkills(_1: true));
		list.AddRange(_1.GetInnerForceArcaneSkills(_1: false));
		for (int i = 0; i < configDataInnerForceCharacterInfo.ArcaneSkills.Count; i++)
		{
			int num2 = configDataInnerForceCharacterInfo.ArcaneSkills.get_Item(i);
			ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceArcaneSkillInfo(num, num2);
			if (!list.Contains(configDataInnerForceArcaneSkillInfo.Skill2) && list.Contains(configDataInnerForceArcaneSkillInfo.Skill1))
			{
				_1 = 1;
			}
		}
	}

	protected static void _0024mfc(SBSectCustomizedActorInfo _1)
	{
		if (_1.Level < 60)
		{
			_1.Level = 60;
		}
		if (_1.Star < 3)
		{
			_1.Star = 3;
		}
		if (_1.InnerMainLevel < 10)
		{
			_1.InnerMainLevel = 10;
		}
		if (_1.WeaponLevel < 60)
		{
			_1.WeaponLevel = 60;
		}
		if (_1.EquipSectionLevel < 11)
		{
			_1.EquipSectionLevel = 11;
		}
		if (_1.StargazingLevel < 60)
		{
			_1.StargazingLevel = 60;
		}
		if (_1.WeaponGradeLevel < 3)
		{
			_1.WeaponGradeLevel = 3;
		}
		if (_1.InnerForcePoint < 5)
		{
			_1.InnerForcePoint = 5;
		}
	}

	public static IStaticActor _0024Mfc(IStaticActor _1, SBSectShiTuType _1, SBSectCustomizedActorInfo _1, SBSectCharacterInfo _1, Func<long, SoulItemInfo> _1, Func<long, InstanceBagItem> _1)
	{
		if (_1 == null || _1 == null || _1 == null || _1 == null)
		{
			return null;
		}
		CharInstanceInfo charInstanceInfo = _1._0024oGD();
		_0024Nfc(charInstanceInfo, _1, _1);
		if (_1 != null)
		{
			_0024sfc(charInstanceInfo, _1, _1, _1);
		}
		CharacterInfo characterInfo = CharacterInfo._0024Kgb(charInstanceInfo);
		ConfigDataDivineWeaponInfo divineWeaponInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(charInstanceInfo.m_charId).Weapon.DivineWeaponInfo;
		if (divineWeaponInfo != null && _1._0024clb())
		{
			foreach (int achievement in divineWeaponInfo.Achievements)
			{
				CharacterAchievementInfo characterAchievementInfo = new CharacterAchievementInfo();
				characterAchievementInfo.AchievementId = achievement;
				characterAchievementInfo.IsCompleted = true;
				characterAchievementInfo.IsGetReward = true;
				characterInfo.m_listStarInfo.AchievementInfos.Add(characterAchievementInfo);
			}
		}
		SoulItemInfo[] soulItemInfos = charInstanceInfo.m_weapon.SoulItemInfos;
		Dictionary<CharacterEquipType, InstanceBagItem> dictionary = new Dictionary<CharacterEquipType, InstanceBagItem>(EqualityComparer.m_characterEquipTypeComparer);
		foreach (CharacterEquipInstanceInfo equip in charInstanceInfo.m_equips)
		{
			dictionary.set_Item(equip.m_equipType, equip.m_scrollInfo);
		}
		return StaticActor.Builder._0024vnB(soulItemInfos, dictionary, characterInfo, null, StaticActorSourceFromType.SelfBuildSect);
	}

	public static IStaticActor _0024nfc(IStaticActor _1, SBSectCharacterInfo _1, Func<long, SoulItemInfo> _1, Func<long, InstanceBagItem> _1)
	{
		if (_1 == null || _1 == null || _1 == null || _1 == null)
		{
			return null;
		}
		CharInstanceInfo charInstanceInfo = _1._0024oGD();
		_0024sfc(charInstanceInfo, _1, _1, _1);
		return StaticActor.Builder._0024UnB(charInstanceInfo, null, StaticActorSourceFromType.SelfBuildSect);
	}

	public static void _0024Nfc(CharInstanceInfo _1, SBSectCustomizedActorInfo _1, SBSectShiTuType _1)
	{
		if (_1 != null && _1 != null)
		{
			int charId = _1.m_charId;
			_0024ofc(_1, _1, _1);
			_0024Ofc(charId, _1, _1);
			_0024pfc(charId, _1, _1);
			_0024Pfc(charId, _1, _1);
			_0024qfc(charId, _1, _1);
			_0024Qfc(charId, _1, _1);
			_0024rfc(charId, _1, _1);
			_0024Rfc(charId, _1, _1);
			_1.m_selectedPassiveSkillIds.Clear();
			_1.m_selectedSkillIds.Clear();
		}
	}

	protected static void _0024ofc(CharInstanceInfo _1, SBSectCustomizedActorInfo _1, SBSectShiTuType _1)
	{
		if (_1.m_level < _1.Level)
		{
			_1.m_level = _1.Level;
		}
		if (_1 == SBSectShiTuType.SBSectShiTuType_FirstDisciple && _1.m_star < _1.Star)
		{
			_1.m_star = _1.Star;
		}
	}

	protected static void _0024Ofc(int _1, CharInstanceInfo _1, SBSectCustomizedActorInfo _1)
	{
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(_1);
		if (configDataInnerPowerInfo == null)
		{
			return;
		}
		int num = 0;
		foreach (InnerPowerBranch value3 in Enum.GetValues(typeof(InnerPowerBranch)))
		{
			if (value3 != InnerPowerBranch.InnerPowerBranch_Unknow && configDataInnerPowerInfo.Branch2Units.TryGetValue(value3, out var value) && value.Count != 0)
			{
				ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo = null;
				configDataInnerPowerUnitInfo = ((_1.InnerMainLevel < value.Count) ? value.get_Item(_1.InnerMainLevel - 1) : value.get_Item(value.Count - 1));
				num = configDataInnerPowerUnitInfo.NeedCharLevel;
				int value2 = 0;
				_1.m_innerPowerInfo.Branch2Level.TryGetValue(value3, out value2);
				if (value2 < num)
				{
					_1.m_innerPowerInfo.Branch2Level.set_Item(value3, num);
				}
			}
		}
		int num2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_InnerForcePointMax);
		if (_1.InnerForcePoint < num2)
		{
			num2 = _1.InnerForcePoint;
		}
		if (_1.m_innerPowerInfo.InnerForceInfo.Point < num2)
		{
			_1.m_innerPowerInfo.InnerForceInfo.Point = num2;
		}
	}

	protected static void _0024pfc(int _1, CharInstanceInfo _1, SBSectCustomizedActorInfo _1)
	{
		ConfigDataCharacterBaseInfo charConf = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_1);
		int num = ConfigDataWeaponEnhanceInfo.WeaponEnhanceMaxLv;
		if (_1.WeaponLevel < num)
		{
			num = _1.WeaponLevel;
		}
		if (_1.m_weapon.EnhanceLevel < num)
		{
			_1.m_weapon.EnhanceLevel = num;
		}
		int num2 = charConf.Weapon.GradeMax;
		if (_1.WeaponGradeLevel < num2)
		{
			num2 = _1.WeaponGradeLevel;
		}
		if (_1.m_weapon.Grade < num2)
		{
			_1.m_weapon.Grade = num2;
		}
		for (int i = 0; i < _1.m_weapon.SoulItemInfos.Length; i++)
		{
			_1.m_weapon.SoulItemInfos[i] = null;
		}
		int num3 = Enumerable.Count(ConfigDataLoader.Instance.GetAllConfigDataCharacterEquipEnhanceInfo(), (KeyValuePair<int, ConfigDataCharacterEquipEnhanceInfo> keyValuePair) => keyValuePair.Value.EquipId == charConf.EquipIds.FirstOrDefault());
		if (_1.EquipSectionLevel < num3)
		{
			num3 = _1.EquipSectionLevel;
		}
		foreach (CharacterEquipInstanceInfo equip in _1.m_equips)
		{
			if (equip.m_section < num3)
			{
				equip.m_section = num3;
			}
			equip.m_scrollInfo = null;
		}
	}

	protected static void _0024Pfc(int _1, CharInstanceInfo _1, SBSectCustomizedActorInfo _1)
	{
		int num = 0;
		foreach (CharacterStargazingStepInfo stargazingInfo in _1.m_stargazingInfos)
		{
			if (stargazingInfo.Level >= 0)
			{
				num += stargazingInfo.Level;
			}
		}
		if (num >= _1.StargazingLevel)
		{
			return;
		}
		int num2 = _1.StargazingLevel - num;
		foreach (CharacterStargazingStepInfo stargazingInfo2 in _1.m_stargazingInfos)
		{
			if (num2 <= 0)
			{
				break;
			}
			ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(stargazingInfo2.StepId);
			if (configDataCharacterStargazingStepInfo == null)
			{
				continue;
			}
			if (stargazingInfo2.Level < 0)
			{
				if (num2 <= configDataCharacterStargazingStepInfo.LevelNum)
				{
					stargazingInfo2.Level = num2;
					num2 = 0;
				}
				else
				{
					stargazingInfo2.Level = configDataCharacterStargazingStepInfo.LevelNum;
					num2 -= configDataCharacterStargazingStepInfo.LevelNum;
				}
			}
			else if (stargazingInfo2.Level != configDataCharacterStargazingStepInfo.LevelNum)
			{
				int num3 = configDataCharacterStargazingStepInfo.LevelNum - stargazingInfo2.Level;
				if (num2 > num3)
				{
					num2 -= num3;
					stargazingInfo2.Level += num3;
				}
				else
				{
					num2 = 0;
					stargazingInfo2.Level += num2;
				}
			}
		}
	}

	protected static void _0024qfc(int _1, CharInstanceInfo _1, SBSectCustomizedActorInfo _1)
	{
		if (_1.DivineWeapon.Count == 0)
		{
			return;
		}
		ConfigDataDivineWeaponInfo divineWeaponInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_1).Weapon.DivineWeaponInfo;
		if (divineWeaponInfo == null)
		{
			return;
		}
		if (_1.m_divineWeaponUnitInfo == null)
		{
			_1.m_divineWeaponUnitInfo = new CharInstanceDivineWeaponInfo();
		}
		Dictionary<int, CharacterDivineWeaponEnhanceUnitInfo> dictionary = new Dictionary<int, CharacterDivineWeaponEnhanceUnitInfo>();
		foreach (KeyValuePair<DivineWeaponEnhanceGroupType, List<ConfigDataDivineWeaponEnhanceUnitInfo>> item in divineWeaponInfo.EnhanceGroupInfoDic)
		{
			foreach (ConfigDataDivineWeaponEnhanceUnitInfo item2 in item.Value)
			{
				bool flag = false;
				foreach (CharacterDivineWeaponEnhanceUnitInfo unitInfo in _1.m_divineWeaponUnitInfo.UnitInfos)
				{
					if (unitInfo.UnitId == item2.ID)
					{
						flag = true;
						dictionary.set_Item(unitInfo.UnitId, unitInfo);
						break;
					}
				}
				if (!flag)
				{
					CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = new CharacterDivineWeaponEnhanceUnitInfo(item2.ID, 0);
					_1.m_divineWeaponUnitInfo.UnitInfos.Add(characterDivineWeaponEnhanceUnitInfo);
					dictionary.set_Item(characterDivineWeaponEnhanceUnitInfo.UnitId, characterDivineWeaponEnhanceUnitInfo);
				}
			}
		}
		foreach (KeyValuePair<DivineWeaponEnhanceGroupType, int> item3 in _1.DivineWeapon)
		{
			int value = item3.Value;
			if (value <= 0 || !divineWeaponInfo.EnhanceGroupInfoDic.TryGetValue(item3.Key, out var value2))
			{
				continue;
			}
			for (int i = 0; i < value2.Count && i < value; i++)
			{
				ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = value2.get_Item(i);
				int num = 0;
				int iD = configDataDivineWeaponEnhanceUnitInfo.ID;
				if (configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.Count > 0)
				{
					num = configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.get_Item(configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.Count - 1).Level;
				}
				if (dictionary.TryGetValue(iD, out var value3) && value3.Level < num)
				{
					value3.Level = num;
				}
			}
		}
		if (divineWeaponInfo.SkillUnitInfo == null)
		{
			return;
		}
		bool flag2 = false;
		foreach (CharacterDivineWeaponEnhanceUnitInfo unitInfo2 in _1.m_divineWeaponUnitInfo.UnitInfos)
		{
			if (unitInfo2.UnitId == divineWeaponInfo.SkillUnitInfo.ID)
			{
				if (unitInfo2.Level < _1.DivineWeaponLevel)
				{
					unitInfo2.Level = _1.DivineWeaponLevel;
				}
				flag2 = true;
				dictionary.set_Item(unitInfo2.UnitId, unitInfo2);
				break;
			}
		}
		if (!flag2)
		{
			CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo2 = new CharacterDivineWeaponEnhanceUnitInfo(divineWeaponInfo.SkillUnitInfo.ID, _1.DivineWeaponLevel);
			_1.m_divineWeaponUnitInfo.UnitInfos.Add(characterDivineWeaponEnhanceUnitInfo2);
			dictionary.set_Item(characterDivineWeaponEnhanceUnitInfo2.UnitId, characterDivineWeaponEnhanceUnitInfo2);
		}
	}

	protected static void _0024Qfc(int _1, CharInstanceInfo _1, SBSectCustomizedActorInfo _1)
	{
		ConfigDataDivineWeaponInfo divineWeaponInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_1).Weapon.DivineWeaponInfo;
		if (divineWeaponInfo == null || !_1._0024Dlb())
		{
			return;
		}
		if (_1.m_divineWeaponUnitInfo == null)
		{
			_1.m_divineWeaponUnitInfo = new CharInstanceDivineWeaponInfo();
		}
		List<ConfigDataDivineWeaponEnhanceUnitInfo> list = new List<ConfigDataDivineWeaponEnhanceUnitInfo>();
		foreach (KeyValuePair<DivineWeaponEnhanceGroupType, List<ConfigDataDivineWeaponEnhanceUnitInfo>> item in divineWeaponInfo.EnhanceGroupInfoDic)
		{
			foreach (ConfigDataDivineWeaponEnhanceUnitInfo item2 in item.Value)
			{
				if (item2.UnitType == DivineWeaponEnhanceUnitType.DivineWeaponEnhanceUnitType_StarCrystalUnit)
				{
					list.Add(item2);
				}
			}
		}
		list.Sort((ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo2, ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo3) => configDataDivineWeaponEnhanceUnitInfo2.ID - configDataDivineWeaponEnhanceUnitInfo3.ID);
		for (int num = 0; num < _1.StarCrystal.Length && num < list.Count; num++)
		{
			int num2 = _1.StarCrystal[num];
			if (num2 <= 0)
			{
				continue;
			}
			ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = list.get_Item(num);
			int value = 0;
			if (!_1.m_starCrystalInfo.StarCrystalSlot.TryGetValue(configDataDivineWeaponEnhanceUnitInfo.ID, out value))
			{
				continue;
			}
			if (value > 0)
			{
				ConfigDataStarCrystalInfo configDataStarCrystalInfo = ConfigDataLoader.Instance.GetConfigDataStarCrystalInfo(value);
				if (configDataStarCrystalInfo != null && configDataStarCrystalInfo.Level > num2)
				{
					continue;
				}
			}
			ConfigDataSBSectStarCrystalFix configDataSBSectStarCrystalFix = ConfigDataLoader.Instance.GetConfigDataSBSectStarCrystalFix((int)configDataDivineWeaponEnhanceUnitInfo.SlotType);
			if (configDataSBSectStarCrystalFix != null && configDataSBSectStarCrystalFix.CrystalIds != null && configDataSBSectStarCrystalFix.CrystalIds.Count >= num2)
			{
				int num3 = configDataSBSectStarCrystalFix.CrystalIds.get_Item(num2 - 1);
				if (ConfigDataLoader.Instance.GetConfigDataStarCrystalInfo(num3) != null)
				{
					_1.m_starCrystalInfo.StarCrystalSlot.set_Item(configDataDivineWeaponEnhanceUnitInfo.ID, num3);
				}
			}
		}
	}

	protected static void _0024rfc(int _1, CharInstanceInfo _1, SBSectCustomizedActorInfo _1)
	{
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(_1);
		ConfigDataInnerForceRefinedTemplateInfo configDataInnerForceRefinedTemplateInfo = null;
		if (configDataInnerForceCharacterInfo == null || !_1._0024Clb() || (configDataInnerForceRefinedTemplateInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceRefinedTemplateInfo(configDataInnerForceCharacterInfo.RefinedTemplateId)) == null)
		{
			return;
		}
		Dictionary<PropertiesId, int> dictionary = new Dictionary<PropertiesId, int>(EqualityComparer.m_propertiesIdComparer);
		Dictionary<PropertiesId, int> totalProperties = _1.m_innerPowerInfo.InnerForceInfo.TotalProperties;
		Dictionary<PropertiesId, int> dictionary2 = new Dictionary<PropertiesId, int>(EqualityComparer.m_propertiesIdComparer);
		foreach (CommonPropertyInfo totalProperty in configDataInnerForceRefinedTemplateInfo.TotalProperties)
		{
			if (!totalProperties.ContainsKey(totalProperty.Id))
			{
				totalProperties.set_Item(totalProperty.Id, 0);
			}
			dictionary.set_Item(totalProperty.Id, totalProperty.Value);
			if (!_1.InnerForceRefined.ContainsKey(totalProperty.Id))
			{
				dictionary2.set_Item(totalProperty.Id, totalProperties.get_Item(totalProperty.Id));
			}
		}
		foreach (KeyValuePair<PropertiesId, int> item in _1.InnerForceRefined)
		{
			PropertiesId key = item.Key;
			if (!totalProperties.ContainsKey(item.Key))
			{
				if (dictionary2.Count == 0)
				{
					continue;
				}
				using Dictionary<PropertiesId, int>.Enumerator enumerator3 = dictionary2.GetEnumerator();
				if (enumerator3.MoveNext())
				{
					KeyValuePair<PropertiesId, int> current3 = enumerator3.Current;
					key = current3.Key;
					dictionary2.Remove(current3.Key);
				}
			}
			int num = 0;
			int value = 0;
			totalProperties.TryGetValue(key, out value);
			int value2 = 0;
			dictionary.TryGetValue(key, out value2);
			if (value2 > 0)
			{
				num = value * 100 / value2;
			}
			if (num < item.Value)
			{
				value = item.Value * value2 / 100;
				totalProperties.set_Item(key, value);
			}
		}
	}

	protected static void _0024Rfc(int _1, CharInstanceInfo _1, SBSectCustomizedActorInfo _1)
	{
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(_1);
		if (configDataInnerForceCharacterInfo == null || configDataInnerForceCharacterInfo.ArcaneSkills.Count <= 0 || !_1._0024dlb())
		{
			return;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (int activeArcaneSkillId in _1.m_innerPowerInfo.InnerForceInfo.ActiveArcaneSkillIds)
		{
			dictionary.set_Item(activeArcaneSkillId, activeArcaneSkillId);
		}
		foreach (int passiveArcaneSkillId in _1.m_innerPowerInfo.InnerForceInfo.PassiveArcaneSkillIds)
		{
			dictionary.set_Item(passiveArcaneSkillId, 0);
		}
		_1.m_innerPowerInfo.InnerForceInfo.ActiveArcaneSkillIds.Clear();
		_1.m_innerPowerInfo.InnerForceInfo.PassiveArcaneSkillIds.Clear();
		int[] array = new int[configDataInnerForceCharacterInfo.ArcaneSkills.Count];
		for (int i = 0; i < configDataInnerForceCharacterInfo.ArcaneSkills.Count; i++)
		{
			array[i] = 0;
			int num = configDataInnerForceCharacterInfo.ArcaneSkills.get_Item(i);
			ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceArcaneSkillInfo(_1, num);
			if (configDataInnerForceArcaneSkillInfo != null)
			{
				if (dictionary.ContainsKey(configDataInnerForceArcaneSkillInfo.Skill1))
				{
					array[i] = 1;
				}
				if (dictionary.ContainsKey(configDataInnerForceArcaneSkillInfo.Skill2))
				{
					array[i] = 2;
				}
			}
		}
		for (int j = 0; j < array.Length && j < _1.InnerArcaneSkills.Count; j++)
		{
			if (_1.InnerArcaneSkills.get_Item(j) > array[j])
			{
				array[j] = _1.InnerArcaneSkills.get_Item(j);
			}
		}
		for (int k = 0; k < array.Length; k++)
		{
			int num2 = configDataInnerForceCharacterInfo.ArcaneSkills.get_Item(k);
			ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo2 = ConfigDataLoader.Instance.GetConfigDataInnerForceArcaneSkillInfo(_1, num2);
			if (configDataInnerForceArcaneSkillInfo2 == null)
			{
				continue;
			}
			int num3 = array[k];
			if (num3 == 0)
			{
				continue;
			}
			if (num3 == 2)
			{
				if (configDataInnerForceArcaneSkillInfo2.IsActive2)
				{
					_1.m_innerPowerInfo.InnerForceInfo.ActiveArcaneSkillIds.Add(configDataInnerForceArcaneSkillInfo2.Skill2);
				}
				else
				{
					_1.m_innerPowerInfo.InnerForceInfo.PassiveArcaneSkillIds.Add(configDataInnerForceArcaneSkillInfo2.Skill2);
				}
			}
			if (num3 > 0)
			{
				if (configDataInnerForceArcaneSkillInfo2.IsActive1)
				{
					_1.m_innerPowerInfo.InnerForceInfo.ActiveArcaneSkillIds.Add(configDataInnerForceArcaneSkillInfo2.Skill1);
				}
				else
				{
					_1.m_innerPowerInfo.InnerForceInfo.PassiveArcaneSkillIds.Add(configDataInnerForceArcaneSkillInfo2.Skill1);
				}
			}
		}
	}

	public static void _0024sfc(CharInstanceInfo _1, SBSectCharacterInfo _1, Func<long, SoulItemInfo> _1, Func<long, InstanceBagItem> _1)
	{
		if (_1 == null || _1 == null || _1.GetCharacterId() != _1.CharId || _1 == null || _1 == null)
		{
			return;
		}
		_1.m_selectedSkillIds.Clear();
		if (_1.SelectedActiveSkillIds.Count > 0)
		{
			_1.m_selectedSkillIds.AddRange(_1.SelectedActiveSkillIds);
		}
		_1.m_selectedPassiveSkillIds.Clear();
		if (_1.SelectedPassiveSkillIds.Count > 0)
		{
			_1.m_selectedPassiveSkillIds.AddRange(_1.SelectedPassiveSkillIds);
		}
		if (_1.m_weapon != null)
		{
			for (int i = 0; i < _1.m_weapon.SoulItemInfos.Length; i++)
			{
				_1.m_weapon.SoulItemInfos[i] = null;
				if (i < _1.SoulStoneInstanceIds.Length)
				{
					long num = _1.SoulStoneInstanceIds[i];
					if (num > 0)
					{
						SoulItemInfo soulItemInfo = _1(num);
						_1.m_weapon.SoulItemInfos[i] = soulItemInfo;
					}
				}
			}
		}
		for (int j = 0; j < _1.m_equips.Count; j++)
		{
			CharacterEquipInstanceInfo characterEquipInstanceInfo = _1.m_equips.get_Item(j);
			if (characterEquipInstanceInfo != null)
			{
				characterEquipInstanceInfo.m_scrollInfo = null;
				if (_1.EquipInfos.TryGetValue(characterEquipInstanceInfo.m_equipType, out var value) && value > 0)
				{
					characterEquipInstanceInfo.m_scrollInfo = _1(value);
				}
			}
		}
	}
}
