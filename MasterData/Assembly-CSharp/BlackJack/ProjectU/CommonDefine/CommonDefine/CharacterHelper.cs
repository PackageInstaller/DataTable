using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public static class CharacterHelper
{
	public static IEnumerable<int> GetSkillIds(this ICharacterSkillHelper p1, bool p2, bool p3)
	{
		GetSkillIds(p1, p3, out var p4, out var p5);
		if (!p2)
		{
			return p5;
		}
		return p4;
	}

	public static bool CanSelectSkills(this ICharacterSkillHelper p1, List<int> p2, List<int> p3, bool p4, out int p5)
	{
		if (p2 == null)
		{
			p2 = new List<int>();
		}
		if (p3 == null)
		{
			p3 = new List<int>();
		}
		if (p2.Distinct().Count() != p2.Count || p3.Distinct().Count() != p3.Count)
		{
			p5 = 3206;
			return false;
		}
		List<int> p6 = null;
		List<int> p7 = null;
		GetSkillIds(p1, p4, out p6, out p7);
		foreach (int item in p2)
		{
			if (!p6.Contains(item))
			{
				p5 = 3218;
				return false;
			}
		}
		foreach (int item2 in p3)
		{
			if (!p7.Contains(item2))
			{
				p5 = 3218;
				return false;
			}
		}
		if (IsSkillCountOverflow(p2, p3))
		{
			p5 = 3210;
			return false;
		}
		if (IsSkillPointCostOverflow(p2, p3, p1.IsInnerForcePointReachMax()))
		{
			p5 = 3208;
			return false;
		}
		if (CheckSkillConflict(p1.GetCharacterId(), p2, p3, out p5))
		{
			return false;
		}
		p5 = 0;
		return true;
	}

	public static bool CheckSkillConflict(int p1, int p2, List<int> p3, out int p4)
	{
		p4 = 0;
		if (p3.Count == 0)
		{
			return false;
		}
		p4 = 0;
		ConfigDataInnerForceArcaneSkillInfo innerForceArcaneSkillConf = ConfigDataLoader.Instance.GetInnerForceArcaneSkillConf(p1, p2);
		if (innerForceArcaneSkillConf == null)
		{
			return false;
		}
		if (ConfigDataLoader.Instance.IsInnerForceArcaneSkill(p2))
		{
			if (p3.Contains(innerForceArcaneSkillConf.OriginalSkillId))
			{
				p4 = 11114;
				return true;
			}
			foreach (int item in p3)
			{
				if (ConfigDataLoader.Instance.IsInnerForceArcaneSkill(item))
				{
					p4 = 11115;
					return true;
				}
			}
		}
		else if (p3.Contains(innerForceArcaneSkillConf.Skill1) || p3.Contains(innerForceArcaneSkillConf.Skill2))
		{
			p4 = 11116;
			return true;
		}
		return false;
	}

	public static Rarity GetRarity(int p1, int p2)
	{
		return ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1)?.GetRarity(p2) ?? Rarity.Rarity_None;
	}

	public static int GetRelationalBasicCharacterId(int p1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
		if (configDataCharacterInfo == null)
		{
			return p1;
		}
		if (configDataCharacterInfo.RelationalBasicCharacterId != 0)
		{
			return configDataCharacterInfo.RelationalBasicCharacterId;
		}
		return p1;
	}

	private static void GetSkillIds(ICharacterSkillHelper p1, bool p2, out List<int> p3, out List<int> p4)
	{
		int characterId = p1.GetCharacterId();
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(characterId);
		if (configDataInnerPowerInfo == null)
		{
			DebugUtility._0024WDb("CharacterHelper::GetSkillIds no innerPowerConfig for char:{0}", characterId);
			p3 = new List<int>();
			p4 = new List<int>();
			return;
		}
		p3 = new List<int>(20);
		p4 = new List<int>(20);
		Dictionary<InnerPowerBranch, int> branch2Level = p1.GetBranch2Level();
		foreach (InnerPowerSkillInfo skill in configDataInnerPowerInfo.Skills)
		{
			if (skill.Main <= branch2Level.get_Item(InnerPowerBranch.InnerPowerBranch_Main) && skill.S1 <= branch2Level.get_Item(InnerPowerBranch.InnerPowerBranch_Support1) && skill.S2 <= branch2Level.get_Item(InnerPowerBranch.InnerPowerBranch_Support2))
			{
				if (skill.IsActive)
				{
					p3.Add(skill.Id);
				}
				else
				{
					p4.Add(skill.Id);
				}
			}
		}
		ConfigDataCharacterWeaponInfo configDataCharacterWeaponInfo = ConfigDataLoader.Instance.GetConfigDataCharacterWeaponInfo(p1.GetWeaponId());
		if (configDataCharacterWeaponInfo != null)
		{
			for (int num = p1.GetWeaponCurGrade(); num >= 0; num--)
			{
				bool flag = false;
				if (num < configDataCharacterWeaponInfo.GradeInfos.Count)
				{
					ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = configDataCharacterWeaponInfo.GradeInfos.get_Item(num);
					if (configDataWeaponGradeInfo != null)
					{
						if (configDataWeaponGradeInfo.BeReplaceIsActive && p3.Contains(configDataWeaponGradeInfo.BeReplaceSkillId))
						{
							p3.Remove(configDataWeaponGradeInfo.BeReplaceSkillId);
							flag = true;
						}
						if (!configDataWeaponGradeInfo.BeReplaceIsActive && p4.Contains(configDataWeaponGradeInfo.BeReplaceSkillId))
						{
							p4.Remove(configDataWeaponGradeInfo.BeReplaceSkillId);
							flag = true;
						}
						if (flag)
						{
							if (configDataWeaponGradeInfo.ReplaceIsActive)
							{
								p3.Add(configDataWeaponGradeInfo.ReplaceSkillId);
							}
							else
							{
								p4.Add(configDataWeaponGradeInfo.ReplaceSkillId);
							}
						}
					}
				}
			}
		}
		p3.AddRange(GetHighestInnerForceArcaneSkills(p1, p2: true, p2));
		p4.AddRange(GetHighestInnerForceArcaneSkills(p1, p2: false, p2));
	}

	public static int CalcSkillPointCostCount(List<int> p1, List<int> p2)
	{
		int num = 0;
		if (p1 != null && p1.Count > 0)
		{
			foreach (int item in p1)
			{
				num += ConfigDataLoader.Instance.GetConfigDataSkillInfo(item)?.SkillPointsCost ?? 0;
			}
		}
		if (p2 != null && p2.Count > 0)
		{
			foreach (int item2 in p2)
			{
				num += ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(item2)?.SkillPointsCost ?? 0;
			}
		}
		return num;
	}

	private static int GetTotalEquipSkillPointCount(bool p1)
	{
		ConfigableConstId p2 = ConfigableConstId.ConfigableConstId_TotalEquipSkillPointCount;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p2);
		if (!p1)
		{
			return configDataConfigableConstInt;
		}
		return configDataConfigableConstInt + 1;
	}

	private static bool IsSkillPointCostOverflow(List<int> p1, List<int> p2, bool p3)
	{
		int totalEquipSkillPointCount = GetTotalEquipSkillPointCount(p3);
		return CalcSkillPointCostCount(p1, p2) > totalEquipSkillPointCount;
	}

	private static bool IsSkillCountOverflow(List<int> p1, List<int> p2)
	{
		int num = p1.Count + p2.Count;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CanEquipSkillCountMax);
		return num > configDataConfigableConstInt;
	}

	private static IEnumerable<int> GetHighestInnerForceArcaneSkills(ICharacterSkillHelper p1, bool p2, bool p3)
	{
		List<int> list = new List<int>(p1.GetInnerForceArcaneSkills(p2));
		if (p3)
		{
			return list;
		}
		for (int num = list.Count - 1; num >= 0; num--)
		{
			int innerForceArcaneSkillPreSkill = ConfigDataLoader.Instance.GetInnerForceArcaneSkillPreSkill(list.get_Item(num));
			if (ConfigDataLoader.Instance.IsInnerForceArcaneSkill(innerForceArcaneSkillPreSkill) && list.Contains(innerForceArcaneSkillPreSkill))
			{
				list.Remove(innerForceArcaneSkillPreSkill);
			}
		}
		return list;
	}

	private static bool CheckSkillConflict(int p1, List<int> p2, List<int> p3, out int p4)
	{
		List<int> list = new List<int>();
		foreach (int item in p2)
		{
			if (CheckSkillConflict(p1, item, list, out p4))
			{
				return true;
			}
			list.Add(item);
		}
		foreach (int item2 in p3)
		{
			if (CheckSkillConflict(p1, item2, list, out p4))
			{
				return true;
			}
			list.Add(item2);
		}
		p4 = 0;
		return false;
	}
}
