using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SelfBuildActorHelper
{
	public static bool _0024Vic(IStaticActor p1, out int p2)
	{
		p2 = 0;
		if (p1 == null)
		{
			p2 = 13508;
			return false;
		}
		if (p1._0024aGC() != Rarity.Rarity_SSR)
		{
			p2 = 13539;
			return false;
		}
		if (p1._0024WgC() < 60)
		{
			p2 = 13540;
			return false;
		}
		foreach (InnerPowerBranch value in Enum.GetValues(typeof(InnerPowerBranch)))
		{
			if (value == InnerPowerBranch.InnerPowerBranch_Unknow)
			{
				continue;
			}
			int num = p1._0024XMd(value);
			if (value == InnerPowerBranch.InnerPowerBranch_Main)
			{
				if (num < 10)
				{
					p2 = 13541;
					return false;
				}
			}
			else if (num < 8)
			{
				p2 = 13542;
				return false;
			}
		}
		if (p1._0024MjC() < 60)
		{
			p2 = 13543;
			return false;
		}
		foreach (CharacterEquipInfo item in p1._0024gMd())
		{
			if (item.Section < 11)
			{
				p2 = 13544;
				return false;
			}
		}
		if (p1._0024XLd() < 60)
		{
			p2 = 13545;
			return false;
		}
		if (p1.GetWeaponCurGrade() < 3)
		{
			p2 = 13546;
			return false;
		}
		return true;
	}

	public static SBSectCustomizedActorInfo _0024wic(List<IStaticActor> p1)
	{
		if (p1 == null || p1.Count == 0)
		{
			return null;
		}
		SBSectCustomizedActorInfo sBSectCustomizedActorInfo = new SBSectCustomizedActorInfo();
		bool p2 = true;
		bool p3 = true;
		bool p4 = false;
		bool p5 = false;
		foreach (IStaticActor item in p1)
		{
			_0024Wic(item, sBSectCustomizedActorInfo, ref p2, ref p3);
			_0024xic(item, sBSectCustomizedActorInfo, ref p5, ref p3);
			_0024Xic(item, sBSectCustomizedActorInfo, ref p5, ref p3);
			_0024yic(item, sBSectCustomizedActorInfo, ref p2, ref p3, ref p4);
			_0024Yic(item, sBSectCustomizedActorInfo, ref p2, ref p3);
			p3 = false;
		}
		if (p2)
		{
			int p6 = 2;
			foreach (IStaticActor item2 in p1)
			{
				_0024zic(item2, sBSectCustomizedActorInfo, ref p6);
			}
			sBSectCustomizedActorInfo.InnerArcaneSkills.Clear();
			for (int i = 0; i < 3; i++)
			{
				sBSectCustomizedActorInfo.InnerArcaneSkills.Add(p6);
			}
		}
		_0024Zic(sBSectCustomizedActorInfo);
		return sBSectCustomizedActorInfo;
	}

	protected static void _0024Wic(IStaticActor p1, SBSectCustomizedActorInfo p2, ref bool p3, ref bool p4)
	{
		int num = p1._0024WgC();
		if (p4 || p2.Level > num)
		{
			p2.Level = num;
		}
		int num2 = p1._0024xgC();
		if (p4 || p2.Star > num2)
		{
			p2.Star = num2;
		}
		int num3 = p1._0024XMd(InnerPowerBranch.InnerPowerBranch_Main);
		if (p4 || p2.InnerMainLevel > num3)
		{
			p2.InnerMainLevel = num3;
		}
		int num4 = p1._0024MjC();
		if (p4 || p2.WeaponLevel > num4)
		{
			p2.WeaponLevel = num4;
		}
		int num5 = 0;
		int num6 = 0;
		foreach (CharacterEquipInfo item in p1._0024gMd())
		{
			num5 += item.Section;
			num6++;
		}
		num5 /= num6;
		if (p4 || p2.EquipSectionLevel > num5)
		{
			p2.EquipSectionLevel = num5;
		}
		int num7 = p1._0024XLd();
		if (p4 || p2.StargazingLevel > num7)
		{
			p2.StargazingLevel = num7;
		}
		int weaponCurGrade = p1.GetWeaponCurGrade();
		if (p4 || p2.WeaponGradeLevel > weaponCurGrade)
		{
			p2.WeaponGradeLevel = weaponCurGrade;
		}
		int point = p1._0024Cnd().Point;
		if (p4 || p2.InnerForcePoint > point)
		{
			p2.InnerForcePoint = point;
		}
		int num8 = p1._0024ApC();
		if (p4 || p2.DivineWeaponLevel > num8)
		{
			p2.DivineWeaponLevel = num8;
		}
	}

	protected static void _0024xic(IStaticActor p1, SBSectCustomizedActorInfo p2, ref bool p3, ref bool p4)
	{
		if (p3)
		{
			return;
		}
		CharacterDivineWeaponInfo characterDivineWeaponInfo = p1._0024aMd();
		if (characterDivineWeaponInfo != null && p1.GetWeaponCurGrade() == 4)
		{
			foreach (KeyValuePair<DivineWeaponEnhanceGroupType, List<CharacterDivineWeaponEnhanceUnitInfo>> item in characterDivineWeaponInfo.GroupTypeUnitInfosDict)
			{
				List<CharacterDivineWeaponEnhanceUnitInfo> value = item.Value;
				if (value != null)
				{
					bool flag = false;
					if (!p2.DivineWeapon.ContainsKey(item.Key))
					{
						p2.DivineWeapon.set_Item(item.Key, 0);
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
					int num2 = p2.DivineWeapon.get_Item(item.Key);
					if (flag || num2 > num)
					{
						p2.DivineWeapon.set_Item(item.Key, num);
					}
				}
			}
			return;
		}
		p3 = true;
		p2.DivineWeapon.Clear();
	}

	protected static void _0024Xic(IStaticActor p1, SBSectCustomizedActorInfo p2, ref bool p3, ref bool p4)
	{
		if (p3)
		{
			for (int i = 0; i < p2.StarCrystal.Length; i++)
			{
				p2.StarCrystal[i] = 0;
			}
			return;
		}
		p1._0024ApC();
		if (p1._0024aMd() == null)
		{
			return;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, int> item in p1._0024cPC())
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
		for (int num = 0; num < list.Count && num < p2.StarCrystal.Length; num++)
		{
			int num2 = dictionary.get_Item(list.get_Item(num));
			if (p4 || p2.StarCrystal[num] > num2)
			{
				p2.StarCrystal[num] = num2;
			}
		}
	}

	protected static void _0024yic(IStaticActor p1, SBSectCustomizedActorInfo p2, ref bool p3, ref bool p4, ref bool p5)
	{
		if (p5)
		{
			return;
		}
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(p1._0024IJC());
		ConfigDataInnerForceRefinedTemplateInfo configDataInnerForceRefinedTemplateInfo = null;
		CharacterInnerForceInfo characterInnerForceInfo = p1._0024Cnd();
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
				if (!p2.InnerForceRefined.ContainsKey(id))
				{
					p2.InnerForceRefined.set_Item(id, 0);
					flag = true;
				}
				value = value * 100 / num;
				int num2 = p2.InnerForceRefined.get_Item(id);
				if (flag || num2 > value)
				{
					p2.InnerForceRefined.set_Item(id, value);
				}
			}
			return;
		}
		p5 = true;
		p2.InnerForceRefined.Clear();
	}

	protected static void _0024Yic(IStaticActor p1, SBSectCustomizedActorInfo p2, ref bool p3, ref bool p4)
	{
		int p5 = p1._0024IJC();
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(p5);
		if (configDataInnerForceCharacterInfo != null)
		{
			if (configDataInnerForceCharacterInfo.ArcaneSkills.Count == 0)
			{
				p3 = false;
				return;
			}
			List<int> list = new List<int>();
			list.AddRange(p1.GetInnerForceArcaneSkills(p1: true));
			list.AddRange(p1.GetInnerForceArcaneSkills(p1: false));
			for (int i = 0; i < configDataInnerForceCharacterInfo.ArcaneSkills.Count; i++)
			{
				int p6 = configDataInnerForceCharacterInfo.ArcaneSkills.get_Item(i);
				ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceArcaneSkillInfo(p5, p6);
				if (configDataInnerForceArcaneSkillInfo == null)
				{
					p3 = false;
				}
				else if (!list.Contains(configDataInnerForceArcaneSkillInfo.Skill1) && !list.Contains(configDataInnerForceArcaneSkillInfo.Skill2))
				{
					p3 = false;
				}
			}
		}
		else
		{
			p3 = false;
		}
	}

	protected static void _0024zic(IStaticActor p1, SBSectCustomizedActorInfo p2, ref int p3)
	{
		int p4 = p1._0024IJC();
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(p4);
		List<int> list = new List<int>();
		list.AddRange(p1.GetInnerForceArcaneSkills(p1: true));
		list.AddRange(p1.GetInnerForceArcaneSkills(p1: false));
		for (int i = 0; i < configDataInnerForceCharacterInfo.ArcaneSkills.Count; i++)
		{
			int p5 = configDataInnerForceCharacterInfo.ArcaneSkills.get_Item(i);
			ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceArcaneSkillInfo(p4, p5);
			if (!list.Contains(configDataInnerForceArcaneSkillInfo.Skill2) && list.Contains(configDataInnerForceArcaneSkillInfo.Skill1))
			{
				p3 = 1;
			}
		}
	}

	protected static void _0024Zic(SBSectCustomizedActorInfo p1)
	{
		if (p1.Level < 60)
		{
			p1.Level = 60;
		}
		if (p1.Star < 3)
		{
			p1.Star = 3;
		}
		if (p1.InnerMainLevel < 10)
		{
			p1.InnerMainLevel = 10;
		}
		if (p1.WeaponLevel < 60)
		{
			p1.WeaponLevel = 60;
		}
		if (p1.EquipSectionLevel < 11)
		{
			p1.EquipSectionLevel = 11;
		}
		if (p1.StargazingLevel < 60)
		{
			p1.StargazingLevel = 60;
		}
		if (p1.WeaponGradeLevel < 3)
		{
			p1.WeaponGradeLevel = 3;
		}
		if (p1.InnerForcePoint < 5)
		{
			p1.InnerForcePoint = 5;
		}
	}

	public static IStaticActor _0024aIc(IStaticActor p1, SBSectShiTuType p2, SBSectCustomizedActorInfo p3, SBSectCharacterInfo p4, Func<long, SoulItemInfo> p5, Func<long, InstanceBagItem> p6)
	{
		if (p1 == null || p3 == null || p5 == null || p6 == null)
		{
			return null;
		}
		CharInstanceInfo charInstanceInfo = p1._0024OMD();
		_0024bIc(charInstanceInfo, p3, p2);
		if (p4 != null)
		{
			_0024FIc(charInstanceInfo, p4, p5, p6);
		}
		CharacterInfo characterInfo = CharacterInfo._0024tGb(charInstanceInfo);
		ConfigDataDivineWeaponInfo divineWeaponInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(charInstanceInfo.m_charId).Weapon.DivineWeaponInfo;
		if (divineWeaponInfo != null && p3._0024LLb())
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
		return StaticActor.Builder._0024YOB(soulItemInfos, dictionary, characterInfo, null, StaticActorSourceFromType.SelfBuildSect);
	}

	public static IStaticActor _0024AIc(IStaticActor p1, SBSectCharacterInfo p2, Func<long, SoulItemInfo> p3, Func<long, InstanceBagItem> p4)
	{
		if (p1 == null || p2 == null || p3 == null || p4 == null)
		{
			return null;
		}
		CharInstanceInfo p5 = p1._0024OMD();
		_0024FIc(p5, p2, p3, p4);
		return StaticActor.Builder._0024yOB(p5, null, StaticActorSourceFromType.SelfBuildSect);
	}

	public static void _0024bIc(CharInstanceInfo p1, SBSectCustomizedActorInfo p2, SBSectShiTuType p3)
	{
		if (p1 != null && p2 != null)
		{
			int charId = p1.m_charId;
			_0024BIc(p1, p2, p3);
			_0024cIc(charId, p1, p2);
			_0024CIc(charId, p1, p2);
			_0024dIc(charId, p1, p2);
			_0024DIc(charId, p1, p2);
			_0024eIc(charId, p1, p2);
			_0024EIc(charId, p1, p2);
			_0024fIc(charId, p1, p2);
			p1.m_selectedPassiveSkillIds.Clear();
			p1.m_selectedSkillIds.Clear();
		}
	}

	protected static void _0024BIc(CharInstanceInfo p1, SBSectCustomizedActorInfo p2, SBSectShiTuType p3)
	{
		if (p1.m_level < p2.Level)
		{
			p1.m_level = p2.Level;
		}
		if (p3 == SBSectShiTuType.SBSectShiTuType_FirstDisciple && p1.m_star < p2.Star)
		{
			p1.m_star = p2.Star;
		}
	}

	protected static void _0024cIc(int p1, CharInstanceInfo p2, SBSectCustomizedActorInfo p3)
	{
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(p1);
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
				configDataInnerPowerUnitInfo = ((p3.InnerMainLevel < value.Count) ? value.get_Item(p3.InnerMainLevel - 1) : value.get_Item(value.Count - 1));
				num = configDataInnerPowerUnitInfo.NeedCharLevel;
				int value2 = 0;
				p2.m_innerPowerInfo.Branch2Level.TryGetValue(value3, out value2);
				if (value2 < num)
				{
					p2.m_innerPowerInfo.Branch2Level.set_Item(value3, num);
				}
			}
		}
		int num2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_InnerForcePointMax);
		if (p3.InnerForcePoint < num2)
		{
			num2 = p3.InnerForcePoint;
		}
		if (p2.m_innerPowerInfo.InnerForceInfo.Point < num2)
		{
			p2.m_innerPowerInfo.InnerForceInfo.Point = num2;
		}
	}

	protected static void _0024CIc(int p1, CharInstanceInfo p2, SBSectCustomizedActorInfo p3)
	{
		ConfigDataCharacterBaseInfo charConf = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p1);
		int num = ConfigDataWeaponEnhanceInfo.WeaponEnhanceMaxLv;
		if (p3.WeaponLevel < num)
		{
			num = p3.WeaponLevel;
		}
		if (p2.m_weapon.EnhanceLevel < num)
		{
			p2.m_weapon.EnhanceLevel = num;
		}
		int num2 = charConf.Weapon.GradeMax;
		if (p3.WeaponGradeLevel < num2)
		{
			num2 = p3.WeaponGradeLevel;
		}
		if (p2.m_weapon.Grade < num2)
		{
			p2.m_weapon.Grade = num2;
		}
		for (int i = 0; i < p2.m_weapon.SoulItemInfos.Length; i++)
		{
			p2.m_weapon.SoulItemInfos[i] = null;
		}
		int num3 = Enumerable.Count(ConfigDataLoader.Instance.GetAllConfigDataCharacterEquipEnhanceInfo(), (KeyValuePair<int, ConfigDataCharacterEquipEnhanceInfo> keyValuePair) => keyValuePair.Value.EquipId == charConf.EquipIds.FirstOrDefault());
		if (p3.EquipSectionLevel < num3)
		{
			num3 = p3.EquipSectionLevel;
		}
		foreach (CharacterEquipInstanceInfo equip in p2.m_equips)
		{
			if (equip.m_section < num3)
			{
				equip.m_section = num3;
			}
			equip.m_scrollInfo = null;
		}
	}

	protected static void _0024dIc(int p1, CharInstanceInfo p2, SBSectCustomizedActorInfo p3)
	{
		int num = 0;
		foreach (CharacterStargazingStepInfo stargazingInfo in p2.m_stargazingInfos)
		{
			if (stargazingInfo.Level >= 0)
			{
				num += stargazingInfo.Level;
			}
		}
		if (num >= p3.StargazingLevel)
		{
			return;
		}
		int num2 = p3.StargazingLevel - num;
		foreach (CharacterStargazingStepInfo stargazingInfo2 in p2.m_stargazingInfos)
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

	protected static void _0024DIc(int p1, CharInstanceInfo p2, SBSectCustomizedActorInfo p3)
	{
		if (p3.DivineWeapon.Count == 0)
		{
			return;
		}
		ConfigDataDivineWeaponInfo divineWeaponInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p1).Weapon.DivineWeaponInfo;
		if (divineWeaponInfo == null)
		{
			return;
		}
		if (p2.m_divineWeaponUnitInfo == null)
		{
			p2.m_divineWeaponUnitInfo = new CharInstanceDivineWeaponInfo();
		}
		Dictionary<int, CharacterDivineWeaponEnhanceUnitInfo> dictionary = new Dictionary<int, CharacterDivineWeaponEnhanceUnitInfo>();
		foreach (KeyValuePair<DivineWeaponEnhanceGroupType, List<ConfigDataDivineWeaponEnhanceUnitInfo>> item in divineWeaponInfo.EnhanceGroupInfoDic)
		{
			foreach (ConfigDataDivineWeaponEnhanceUnitInfo item2 in item.Value)
			{
				bool flag = false;
				foreach (CharacterDivineWeaponEnhanceUnitInfo unitInfo in p2.m_divineWeaponUnitInfo.UnitInfos)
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
					p2.m_divineWeaponUnitInfo.UnitInfos.Add(characterDivineWeaponEnhanceUnitInfo);
					dictionary.set_Item(characterDivineWeaponEnhanceUnitInfo.UnitId, characterDivineWeaponEnhanceUnitInfo);
				}
			}
		}
		foreach (KeyValuePair<DivineWeaponEnhanceGroupType, int> item3 in p3.DivineWeapon)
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
		foreach (CharacterDivineWeaponEnhanceUnitInfo unitInfo2 in p2.m_divineWeaponUnitInfo.UnitInfos)
		{
			if (unitInfo2.UnitId == divineWeaponInfo.SkillUnitInfo.ID)
			{
				if (unitInfo2.Level < p3.DivineWeaponLevel)
				{
					unitInfo2.Level = p3.DivineWeaponLevel;
				}
				flag2 = true;
				dictionary.set_Item(unitInfo2.UnitId, unitInfo2);
				break;
			}
		}
		if (!flag2)
		{
			CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo2 = new CharacterDivineWeaponEnhanceUnitInfo(divineWeaponInfo.SkillUnitInfo.ID, p3.DivineWeaponLevel);
			p2.m_divineWeaponUnitInfo.UnitInfos.Add(characterDivineWeaponEnhanceUnitInfo2);
			dictionary.set_Item(characterDivineWeaponEnhanceUnitInfo2.UnitId, characterDivineWeaponEnhanceUnitInfo2);
		}
	}

	protected static void _0024eIc(int p1, CharInstanceInfo p2, SBSectCustomizedActorInfo p3)
	{
		ConfigDataDivineWeaponInfo divineWeaponInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p1).Weapon.DivineWeaponInfo;
		if (divineWeaponInfo == null || !p3._0024nLb())
		{
			return;
		}
		if (p2.m_divineWeaponUnitInfo == null)
		{
			p2.m_divineWeaponUnitInfo = new CharInstanceDivineWeaponInfo();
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
		for (int num = 0; num < p3.StarCrystal.Length && num < list.Count; num++)
		{
			int num2 = p3.StarCrystal[num];
			if (num2 <= 0)
			{
				continue;
			}
			ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = list.get_Item(num);
			int value = 0;
			if (!p2.m_starCrystalInfo.StarCrystalSlot.TryGetValue(configDataDivineWeaponEnhanceUnitInfo.ID, out value))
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
					p2.m_starCrystalInfo.StarCrystalSlot.set_Item(configDataDivineWeaponEnhanceUnitInfo.ID, num3);
				}
			}
		}
	}

	protected static void _0024EIc(int p1, CharInstanceInfo p2, SBSectCustomizedActorInfo p3)
	{
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(p1);
		ConfigDataInnerForceRefinedTemplateInfo configDataInnerForceRefinedTemplateInfo = null;
		if (configDataInnerForceCharacterInfo == null || !p3._0024mLb() || (configDataInnerForceRefinedTemplateInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceRefinedTemplateInfo(configDataInnerForceCharacterInfo.RefinedTemplateId)) == null)
		{
			return;
		}
		Dictionary<PropertiesId, int> dictionary = new Dictionary<PropertiesId, int>(EqualityComparer.m_propertiesIdComparer);
		Dictionary<PropertiesId, int> totalProperties = p2.m_innerPowerInfo.InnerForceInfo.TotalProperties;
		Dictionary<PropertiesId, int> dictionary2 = new Dictionary<PropertiesId, int>(EqualityComparer.m_propertiesIdComparer);
		foreach (CommonPropertyInfo totalProperty in configDataInnerForceRefinedTemplateInfo.TotalProperties)
		{
			if (!totalProperties.ContainsKey(totalProperty.Id))
			{
				totalProperties.set_Item(totalProperty.Id, 0);
			}
			dictionary.set_Item(totalProperty.Id, totalProperty.Value);
			if (!p3.InnerForceRefined.ContainsKey(totalProperty.Id))
			{
				dictionary2.set_Item(totalProperty.Id, totalProperties.get_Item(totalProperty.Id));
			}
		}
		foreach (KeyValuePair<PropertiesId, int> item in p3.InnerForceRefined)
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

	protected static void _0024fIc(int p1, CharInstanceInfo p2, SBSectCustomizedActorInfo p3)
	{
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(p1);
		if (configDataInnerForceCharacterInfo == null || configDataInnerForceCharacterInfo.ArcaneSkills.Count <= 0 || !p3._0024MLb())
		{
			return;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (int activeArcaneSkillId in p2.m_innerPowerInfo.InnerForceInfo.ActiveArcaneSkillIds)
		{
			dictionary.set_Item(activeArcaneSkillId, activeArcaneSkillId);
		}
		foreach (int passiveArcaneSkillId in p2.m_innerPowerInfo.InnerForceInfo.PassiveArcaneSkillIds)
		{
			dictionary.set_Item(passiveArcaneSkillId, 0);
		}
		p2.m_innerPowerInfo.InnerForceInfo.ActiveArcaneSkillIds.Clear();
		p2.m_innerPowerInfo.InnerForceInfo.PassiveArcaneSkillIds.Clear();
		int[] array = new int[configDataInnerForceCharacterInfo.ArcaneSkills.Count];
		for (int i = 0; i < configDataInnerForceCharacterInfo.ArcaneSkills.Count; i++)
		{
			array[i] = 0;
			int p4 = configDataInnerForceCharacterInfo.ArcaneSkills.get_Item(i);
			ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceArcaneSkillInfo(p1, p4);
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
		for (int j = 0; j < array.Length && j < p3.InnerArcaneSkills.Count; j++)
		{
			if (p3.InnerArcaneSkills.get_Item(j) > array[j])
			{
				array[j] = p3.InnerArcaneSkills.get_Item(j);
			}
		}
		for (int k = 0; k < array.Length; k++)
		{
			int p5 = configDataInnerForceCharacterInfo.ArcaneSkills.get_Item(k);
			ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo2 = ConfigDataLoader.Instance.GetConfigDataInnerForceArcaneSkillInfo(p1, p5);
			if (configDataInnerForceArcaneSkillInfo2 == null)
			{
				continue;
			}
			int num = array[k];
			if (num == 0)
			{
				continue;
			}
			if (num == 2)
			{
				if (configDataInnerForceArcaneSkillInfo2.IsActive2)
				{
					p2.m_innerPowerInfo.InnerForceInfo.ActiveArcaneSkillIds.Add(configDataInnerForceArcaneSkillInfo2.Skill2);
				}
				else
				{
					p2.m_innerPowerInfo.InnerForceInfo.PassiveArcaneSkillIds.Add(configDataInnerForceArcaneSkillInfo2.Skill2);
				}
			}
			if (num > 0)
			{
				if (configDataInnerForceArcaneSkillInfo2.IsActive1)
				{
					p2.m_innerPowerInfo.InnerForceInfo.ActiveArcaneSkillIds.Add(configDataInnerForceArcaneSkillInfo2.Skill1);
				}
				else
				{
					p2.m_innerPowerInfo.InnerForceInfo.PassiveArcaneSkillIds.Add(configDataInnerForceArcaneSkillInfo2.Skill1);
				}
			}
		}
	}

	public static void _0024FIc(CharInstanceInfo p1, SBSectCharacterInfo p2, Func<long, SoulItemInfo> p3, Func<long, InstanceBagItem> p4)
	{
		if (p1 == null || p2 == null || p1.GetCharacterId() != p2.CharId || p3 == null || p4 == null)
		{
			return;
		}
		p1.m_selectedSkillIds.Clear();
		if (p2.SelectedActiveSkillIds.Count > 0)
		{
			p1.m_selectedSkillIds.AddRange(p2.SelectedActiveSkillIds);
		}
		p1.m_selectedPassiveSkillIds.Clear();
		if (p2.SelectedPassiveSkillIds.Count > 0)
		{
			p1.m_selectedPassiveSkillIds.AddRange(p2.SelectedPassiveSkillIds);
		}
		if (p1.m_weapon != null)
		{
			for (int i = 0; i < p1.m_weapon.SoulItemInfos.Length; i++)
			{
				p1.m_weapon.SoulItemInfos[i] = null;
				if (i < p2.SoulStoneInstanceIds.Length)
				{
					long num = p2.SoulStoneInstanceIds[i];
					if (num > 0)
					{
						SoulItemInfo soulItemInfo = p3(num);
						p1.m_weapon.SoulItemInfos[i] = soulItemInfo;
					}
				}
			}
		}
		for (int j = 0; j < p1.m_equips.Count; j++)
		{
			CharacterEquipInstanceInfo characterEquipInstanceInfo = p1.m_equips.get_Item(j);
			if (characterEquipInstanceInfo != null)
			{
				characterEquipInstanceInfo.m_scrollInfo = null;
				if (p2.EquipInfos.TryGetValue(characterEquipInstanceInfo.m_equipType, out var value) && value > 0)
				{
					characterEquipInstanceInfo.m_scrollInfo = p4(value);
				}
			}
		}
	}
}
