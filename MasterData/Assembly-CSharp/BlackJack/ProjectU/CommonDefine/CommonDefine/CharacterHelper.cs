using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public static class CharacterHelper
{
	public static IEnumerable<int> GetSkillIds(this ICharacterSkillHelper _1, bool _1, bool _1)
	{
		GetSkillIds(_1, _1, out var _2, out var _3);
		if (!_1)
		{
			return _3;
		}
		return _2;
	}

	public static bool CanSelectSkills(this ICharacterSkillHelper _1, List<int> _1, List<int> _1, bool _1, out int _1)
	{
		if (_1 == null)
		{
			_1 = new List<int>();
		}
		if (_1 == null)
		{
			_1 = new List<int>();
		}
		if (_1.Distinct().Count() != _1.Count || _1.Distinct().Count() != _1.Count)
		{
			_1 = 3206;
			return false;
		}
		List<int> _2 = null;
		List<int> _3 = null;
		GetSkillIds(_1, _1, out _2, out _3);
		foreach (int item in _1)
		{
			if (!_2.Contains(item))
			{
				_1 = 3218;
				return false;
			}
		}
		foreach (int item2 in _1)
		{
			if (!_3.Contains(item2))
			{
				_1 = 3218;
				return false;
			}
		}
		if (IsSkillCountOverflow(_1, _1))
		{
			_1 = 3210;
			return false;
		}
		if (IsSkillPointCostOverflow(_1, _1, _1.IsInnerForcePointReachMax()))
		{
			_1 = 3208;
			return false;
		}
		if (CheckSkillConflict(_1.GetCharacterId(), _1, _1, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	public static bool CheckSkillConflict(int _1, int _1, List<int> _1, out int _1)
	{
		_1 = 0;
		if (_1.Count == 0)
		{
			return false;
		}
		_1 = 0;
		ConfigDataInnerForceArcaneSkillInfo innerForceArcaneSkillConf = ConfigDataLoader.Instance.GetInnerForceArcaneSkillConf(_1, _1);
		if (innerForceArcaneSkillConf == null)
		{
			return false;
		}
		if (ConfigDataLoader.Instance.IsInnerForceArcaneSkill(_1))
		{
			if (_1.Contains(innerForceArcaneSkillConf.OriginalSkillId))
			{
				_1 = 11114;
				return true;
			}
			foreach (int item in _1)
			{
				if (ConfigDataLoader.Instance.IsInnerForceArcaneSkill(item))
				{
					_1 = 11115;
					return true;
				}
			}
		}
		else if (_1.Contains(innerForceArcaneSkillConf.Skill1) || _1.Contains(innerForceArcaneSkillConf.Skill2))
		{
			_1 = 11116;
			return true;
		}
		return false;
	}

	public static Rarity GetRarity(int _1, int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1)?.GetRarity(_1) ?? Rarity.Rarity_None;
	}

	public static int GetRelationalBasicCharacterId(int _1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		if (configDataCharacterInfo == null)
		{
			return _1;
		}
		if (configDataCharacterInfo.RelationalBasicCharacterId != 0)
		{
			return configDataCharacterInfo.RelationalBasicCharacterId;
		}
		return _1;
	}

	private static void GetSkillIds(ICharacterSkillHelper _1, bool _1, out List<int> _1, out List<int> _1)
	{
		int characterId = _1.GetCharacterId();
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(characterId);
		if (configDataInnerPowerInfo == null)
		{
			DebugUtility._0024rdb("CharacterHelper::GetSkillIds no innerPowerConfig for char:{0}", characterId);
			_1 = new List<int>();
			_1 = new List<int>();
			return;
		}
		_1 = new List<int>(20);
		_1 = new List<int>(20);
		Dictionary<InnerPowerBranch, int> branch2Level = _1.GetBranch2Level();
		foreach (InnerPowerSkillInfo skill in configDataInnerPowerInfo.Skills)
		{
			if (skill.Main <= branch2Level.get_Item(InnerPowerBranch.InnerPowerBranch_Main) && skill.S1 <= branch2Level.get_Item(InnerPowerBranch.InnerPowerBranch_Support1) && skill.S2 <= branch2Level.get_Item(InnerPowerBranch.InnerPowerBranch_Support2))
			{
				if (skill.IsActive)
				{
					_1.Add(skill.Id);
				}
				else
				{
					_1.Add(skill.Id);
				}
			}
		}
		ConfigDataCharacterWeaponInfo configDataCharacterWeaponInfo = ConfigDataLoader.Instance.GetConfigDataCharacterWeaponInfo(_1.GetWeaponId());
		if (configDataCharacterWeaponInfo != null)
		{
			for (int num = _1.GetWeaponCurGrade(); num >= 0; num--)
			{
				bool flag = false;
				if (num < configDataCharacterWeaponInfo.GradeInfos.Count)
				{
					ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = configDataCharacterWeaponInfo.GradeInfos.get_Item(num);
					if (configDataWeaponGradeInfo != null)
					{
						if (configDataWeaponGradeInfo.BeReplaceIsActive && _1.Contains(configDataWeaponGradeInfo.BeReplaceSkillId))
						{
							_1.Remove(configDataWeaponGradeInfo.BeReplaceSkillId);
							flag = true;
						}
						if (!configDataWeaponGradeInfo.BeReplaceIsActive && _1.Contains(configDataWeaponGradeInfo.BeReplaceSkillId))
						{
							_1.Remove(configDataWeaponGradeInfo.BeReplaceSkillId);
							flag = true;
						}
						if (flag)
						{
							if (configDataWeaponGradeInfo.ReplaceIsActive)
							{
								_1.Add(configDataWeaponGradeInfo.ReplaceSkillId);
							}
							else
							{
								_1.Add(configDataWeaponGradeInfo.ReplaceSkillId);
							}
						}
					}
				}
			}
		}
		_1.AddRange(GetHighestInnerForceArcaneSkills(_1, _1: true, _1));
		_1.AddRange(GetHighestInnerForceArcaneSkills(_1, _1: false, _1));
	}

	public static int CalcSkillPointCostCount(List<int> _1, List<int> _1)
	{
		int num = 0;
		if (_1 != null && _1.Count > 0)
		{
			foreach (int item in _1)
			{
				num += ConfigDataLoader.Instance.GetConfigDataSkillInfo(item)?.SkillPointsCost ?? 0;
			}
		}
		if (_1 != null && _1.Count > 0)
		{
			foreach (int item2 in _1)
			{
				num += ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(item2)?.SkillPointsCost ?? 0;
			}
		}
		return num;
	}

	private static int GetTotalEquipSkillPointCount(bool _1)
	{
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_TotalEquipSkillPointCount;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		if (!_1)
		{
			return configDataConfigableConstInt;
		}
		return configDataConfigableConstInt + 1;
	}

	private static bool IsSkillPointCostOverflow(List<int> _1, List<int> _1, bool _1)
	{
		int totalEquipSkillPointCount = GetTotalEquipSkillPointCount(_1);
		return CalcSkillPointCostCount(_1, _1) > totalEquipSkillPointCount;
	}

	private static bool IsSkillCountOverflow(List<int> _1, List<int> _1)
	{
		int num = _1.Count + _1.Count;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CanEquipSkillCountMax);
		return num > configDataConfigableConstInt;
	}

	private static IEnumerable<int> GetHighestInnerForceArcaneSkills(ICharacterSkillHelper _1, bool _1, bool _1)
	{
		List<int> list = new List<int>(_1.GetInnerForceArcaneSkills(_1));
		if (_1)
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

	private static bool CheckSkillConflict(int _1, List<int> _1, List<int> _1, out int _1)
	{
		List<int> list = new List<int>();
		foreach (int item in _1)
		{
			if (CheckSkillConflict(_1, item, list, out _1))
			{
				return true;
			}
			list.Add(item);
		}
		foreach (int item2 in _1)
		{
			if (CheckSkillConflict(_1, item2, list, out _1))
			{
				return true;
			}
			list.Add(item2);
		}
		_1 = 0;
		return false;
	}
}
