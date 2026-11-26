using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.StatisticPoint;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Azur.StatisticPoint;
using Azur.VersionCheck;
using Gameplay.Manager.UIManager;
using Lens.Framework;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using LitJson;
using MJUnionSDK;
using Protocal.Cs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;
using XLua;

namespace Lens.Gameplay.UI.Util;

public static class GameUtil
{
	private static int m_httpMaskIndex;

	public static void RefreshPetSkills(List<HeroAttrModuleInfo> moduleInfo, PetData pet)
	{
		pet.geneSkills.Clear();
		pet.inherentSkills.Clear();
		foreach (HeroAttrModuleInfo item in moduleInfo)
		{
			RefreshOnePetSkillModule(item, pet);
		}
	}

	public static void RefreshOnePetSkillModule(HeroAttrModuleInfo info, PetData pet)
	{
		foreach (HeroAttrSubModuleInfo subModule in info.subModules)
		{
			if (info.moduleType == 5)
			{
				RefreshSkillInfo(subModule.skills.skills, pet.geneSkills);
			}
			if (info.moduleType == 4)
			{
				RefreshSkillInfo(subModule.skills.skills, pet.inherentSkills);
			}
			foreach (UnitSkillInfo skill in subModule.skills.skills)
			{
				RefreshSkill((int)skill.skillId, (int)skill.skillLv, pet.skillDic);
			}
		}
	}

	public static void RefreshSkillInfo(List<UnitSkillInfo> skills, Dictionary<int, InjectData.SkillInfo> skillDict)
	{
		foreach (UnitSkillInfo skill in skills)
		{
			InjectData.SkillInfo skillInfo = new InjectData.SkillInfo
			{
				skillId = (int)skill.skillId,
				level = (int)skill.skillLv,
				skillSlot = (int)skill.skillSlot,
				type = (int)skill.type
			};
			skillDict.set_Item(skillInfo.skillId, skillInfo);
		}
	}

	public static void RefreshInherentSkillInfo(List<UnitSkillInfo> skills, Dictionary<int, InjectData.SkillInfo> inherentSkillDict, Dictionary<int, InjectData.SkillInfo> mountSkillDict)
	{
		foreach (UnitSkillInfo skill in skills)
		{
			int skillSlot = (int)skill.skillSlot;
			InjectData.SkillInfo skillInfo = new InjectData.SkillInfo
			{
				skillId = (int)skill.skillId,
				level = (int)skill.skillLv,
				skillSlot = skillSlot,
				type = (int)skill.type
			};
			((skillSlot == 751) ? mountSkillDict : inherentSkillDict).set_Item(skillInfo.skillId, skillInfo);
		}
	}

	public static void RefreshSkill(int skillId, int lv, Dictionary<int, int> skillDic)
	{
		skillDic.set_Item(skillId, lv);
		List<int> childSkillList = TDSkillTable.GetChildSkillList(skillId);
		if (childSkillList == null)
		{
			return;
		}
		foreach (int item in childSkillList)
		{
			skillDic.set_Item(item, lv);
		}
	}

	public static void PackAttrInfoByFightAttr(FightAttr fa, Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> result)
	{
		if (fa == null)
		{
			return;
		}
		foreach (FightAttrOne attr in fa.attrs)
		{
			if (attr.attrId != 0)
			{
				PackAttrInfoValue(result, attr.attrId, attr.attrVal);
			}
		}
	}

	private static void AddFightAttrsToDisplayCalc(FightAttr fa, Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> attrValues)
	{
		if (fa == null)
		{
			return;
		}
		foreach (FightAttrOne attr in fa.attrs)
		{
			if (attr.attrId != 0)
			{
				AddRawAttrToDisplayCalc(attrValues, attr.attrId, attr.attrVal);
			}
		}
	}

	public static void PackHeroAttrModules(AttrModuleInfo info, Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> result, bool isBattle = false)
	{
		if (info == null)
		{
			return;
		}
		result.Clear();
		foreach (KeyValuePair<int, AttrModule> moduel in info.moduels)
		{
			if (isBattle && moduel.Value.moduleType == 7)
			{
				continue;
			}
			foreach (KeyValuePair<int, HeroAttrSubModuleInfo> subModule in moduel.Value.subModules)
			{
				PackAttrInfoByFightAttr(subModule.Value.attrs, result);
				PackSkillAttrs(subModule.Value.skills, result);
			}
		}
	}

	public static void PackHeroAttrModules(AttrModuleInfo info, Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> result, Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> displayResult, bool isBattle = false)
	{
		if (info == null)
		{
			return;
		}
		if (result == displayResult)
		{
			PackHeroAttrModules(info, result, isBattle);
			PackHeroDisplayAttrModules(info, displayResult, isBattle);
			return;
		}
		result.Clear();
		displayResult.Clear();
		foreach (KeyValuePair<int, AttrModule> moduel in info.moduels)
		{
			if (isBattle && moduel.Value.moduleType == 7)
			{
				continue;
			}
			foreach (KeyValuePair<int, HeroAttrSubModuleInfo> subModule in moduel.Value.subModules)
			{
				FightAttr attrs = subModule.Value.attrs;
				if (attrs != null)
				{
					foreach (FightAttrOne attr in attrs.attrs)
					{
						if (attr.attrId != 0)
						{
							PackAttrInfoValue(result, attr.attrId, attr.attrVal);
							AddRawAttrToDisplayCalc(displayResult, attr.attrId, attr.attrVal);
						}
					}
				}
				PackSkillAttrs(subModule.Value.skills, result);
			}
		}
		CalculateFinalAttrValues(displayResult);
	}

	private static void PackHeroDisplayAttrModules(AttrModuleInfo info, Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> result, bool isBattle = false)
	{
		if (info == null)
		{
			return;
		}
		result.Clear();
		foreach (KeyValuePair<int, AttrModule> moduel in info.moduels)
		{
			if (isBattle && moduel.Value.moduleType == 7)
			{
				continue;
			}
			foreach (KeyValuePair<int, HeroAttrSubModuleInfo> subModule in moduel.Value.subModules)
			{
				AddFightAttrsToDisplayCalc(subModule.Value.attrs, result);
			}
		}
		CalculateFinalAttrValues(result);
	}

	public static void PackHeroWhiteGreenDisplayAttrs(AttrModuleInfo info, Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> result, bool isBattle = false)
	{
		if (result == null)
		{
			return;
		}
		if (info == null)
		{
			result.Clear();
			return;
		}
		result.Clear();
		Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> dictionary = new Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>();
		foreach (KeyValuePair<int, AttrModule> moduel in info.moduels)
		{
			if (isBattle && moduel.Value.moduleType == 7)
			{
				continue;
			}
			HeroAttrModuleType moduleType = (HeroAttrModuleType)moduel.Value.moduleType;
			foreach (KeyValuePair<int, HeroAttrSubModuleInfo> subModule in moduel.Value.subModules)
			{
				AddFightAttrsToDisplayCalc(subModule.Value.attrs, result);
				if (IsWhiteSourceModule(moduleType))
				{
					AddFightAttrsToDisplayCalc(subModule.Value.attrs, dictionary);
				}
			}
		}
		CalculateFinalAttrValues(result);
		CalculateFinalAttrValues(dictionary);
		BuildWhiteGreenDisplayAttrs(result, dictionary);
	}

	private static void PackSkillAttrs(FightSkillInfo skills, Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> result)
	{
		if (skills?.skills == null)
		{
			return;
		}
		foreach (UnitSkillInfo skill in skills.skills)
		{
			int skillId = (int)skill.skillId;
			int skillLv = (int)skill.skillLv;
			if (skillId <= 0)
			{
				continue;
			}
			TDSkillEntry tDSkillEntry = TDBaseTable<TDSkillEntryTable, TDSkillEntry, int>.GetData(TDSkillEntryTable.GetSkillIndex(skillId, skillLv), showErrorTips: false);
			if (tDSkillEntry.id == 0)
			{
				tDSkillEntry = TDSkillEntryTable.GetTplBySkillEntryIdAndLv(skillId, skillLv);
			}
			if (tDSkillEntry.id == 0)
			{
				continue;
			}
			List<List<int>> mainAttr = tDSkillEntry.mainAttr;
			if (mainAttr == null)
			{
				continue;
			}
			foreach (List<int> item in mainAttr)
			{
				if (item != null && item.Count >= 2)
				{
					PackAttrInfoValue(result, item.get_Item(0), item.get_Item(1));
				}
			}
		}
	}

	private static void PackAttrInfoValue(Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> result, int attrId, float rawAttrVal)
	{
		if (attrId != 0)
		{
			if (!result.TryGetValue(attrId, out var value))
			{
				value = new Lens.Gameplay.Modules.BigWorld.AttrInfo
				{
					id = attrId
				};
			}
			float num = rawAttrVal;
			if (DataPropertyUtility.battlePropertyRatioFilterList.Contains(attrId))
			{
				num = rawAttrVal / 10000f;
			}
			switch (attrId / 1000)
			{
			case 0:
				value.baseValue += num;
				break;
			case 1:
				value.percent += num / 10000f;
				break;
			case 2:
				value.extraValue += num;
				break;
			}
			ExtAttributeAdd(result, value);
			result.set_Item(attrId, value);
		}
	}

	private static bool IsWhiteSourceModule(HeroAttrModuleType moduleType)
	{
		if (moduleType != HeroAttrModuleType.HamtHeroBasic)
		{
			return moduleType == HeroAttrModuleType.HamtSoulessence;
		}
		return true;
	}

	private static bool TryGetAttrGroup(int attrId, out int baseAttrId, out int groupType)
	{
		TDBattleInfoTable.AttrCalculationMetadata attrCalculationMetadata = TDBattleInfoTable.GetAttrCalculationMetadata(attrId);
		baseAttrId = attrCalculationMetadata.BaseAttrId;
		groupType = attrCalculationMetadata.GroupType;
		return attrCalculationMetadata.HasGroup;
	}

	private static bool NeedSplitDisplayAttr(int attrId)
	{
		if (attrId != 1 && attrId != 3)
		{
			return attrId == 5;
		}
		return true;
	}

	private static void CalculateFinalAttrValues(Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> attrValues)
	{
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		List<int> list2 = AzurCollectionPool<List<int>, int>.Get();
		Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> dictionary = AzurCollectionPool<Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>, KeyValuePair<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>>.Get();
		try
		{
			list.AddRange(attrValues.Keys);
			int groupType;
			for (int i = 0; i < list.Count; i++)
			{
				if (TryGetAttrGroup(list.get_Item(i), out var baseAttrId, out groupType) && !dictionary.ContainsKey(baseAttrId))
				{
					list2.Add(baseAttrId);
					dictionary.Add(baseAttrId, new Lens.Gameplay.Modules.BigWorld.AttrInfo
					{
						id = baseAttrId
					});
				}
			}
			for (int j = 0; j < list2.Count; j++)
			{
				int num = list2.get_Item(j);
				if (!TryGetAttrGroup(num, out var baseAttrId2, out groupType) || baseAttrId2 == num)
				{
					continue;
				}
				for (int k = 0; k < list2.Count; k++)
				{
					int num2 = list2.get_Item(k);
					if (!attrValues.TryGetValue(num2, out var value))
					{
						value = new Lens.Gameplay.Modules.BigWorld.AttrInfo
						{
							id = num2
						};
					}
					value.baseValue = CalculateAttrGroupFinalValue(attrValues, num2);
					value.percent = 0f;
					value.extraValue = 0f;
					attrValues.set_Item(num2, value);
					ClearAttrGroupMembers(attrValues, list, num2);
				}
				return;
			}
			for (int l = 0; l < list.Count; l++)
			{
				int num3 = list.get_Item(l);
				Lens.Gameplay.Modules.BigWorld.AttrInfo attrInfo = attrValues.get_Item(num3);
				if (dictionary.TryGetValue(num3, out var value2))
				{
					value2.baseValue += attrInfo.baseValue;
					value2.percent += attrInfo.percent;
					value2.extraValue += attrInfo.extraValue;
					dictionary.set_Item(num3, value2);
				}
				if (TryGetAttrGroup(num3, out var baseAttrId3, out var groupType2) && num3 != baseAttrId3)
				{
					Lens.Gameplay.Modules.BigWorld.AttrInfo value3 = dictionary.get_Item(baseAttrId3);
					switch (groupType2)
					{
					case 1:
						value3.baseValue += attrInfo.baseValue;
						break;
					case 2:
						value3.percent += NormalizePercentAttrValue(num3, attrInfo.percent);
						break;
					case 3:
						value3.extraValue += attrInfo.extraValue;
						break;
					}
					dictionary.set_Item(baseAttrId3, value3);
				}
			}
			for (int m = 0; m < list2.Count; m++)
			{
				int num4 = list2.get_Item(m);
				Lens.Gameplay.Modules.BigWorld.AttrInfo attrInfo2 = dictionary.get_Item(num4);
				if (!attrValues.TryGetValue(num4, out var value4))
				{
					value4 = new Lens.Gameplay.Modules.BigWorld.AttrInfo
					{
						id = num4
					};
				}
				value4.baseValue = NormalizeFlatAttrValue(num4, attrInfo2.baseValue * (1f + attrInfo2.percent)) + attrInfo2.extraValue;
				value4.percent = 0f;
				value4.extraValue = 0f;
				attrValues.set_Item(num4, value4);
			}
			for (int n = 0; n < list.Count; n++)
			{
				int num5 = list.get_Item(n);
				if (TryGetAttrGroup(num5, out var baseAttrId4, out groupType) && num5 != baseAttrId4)
				{
					Lens.Gameplay.Modules.BigWorld.AttrInfo value5 = attrValues.get_Item(num5);
					value5.baseValue = 0f;
					value5.percent = 0f;
					value5.extraValue = 0f;
					attrValues.set_Item(num5, value5);
				}
			}
		}
		finally
		{
			AzurCollectionPool<Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>, KeyValuePair<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>>.Release(dictionary);
			AzurCollectionPool<List<int>, int>.Release(list2);
			AzurCollectionPool<List<int>, int>.Release(list);
		}
	}

	private static float CalculateAttrGroupFinalValue(Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> attrValues, int baseId)
	{
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		foreach (KeyValuePair<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> attrValue in attrValues)
		{
			int key = attrValue.Key;
			Lens.Gameplay.Modules.BigWorld.AttrInfo value = attrValue.Value;
			int baseAttrId;
			int groupType;
			if (key == baseId)
			{
				num += value.baseValue;
				num2 += value.percent;
				num3 += value.extraValue;
			}
			else if (TryGetAttrGroup(key, out baseAttrId, out groupType) && baseAttrId == baseId)
			{
				switch (groupType)
				{
				case 1:
					num += value.baseValue;
					break;
				case 2:
					num2 += NormalizePercentAttrValue(key, value.percent);
					break;
				case 3:
					num3 += value.extraValue;
					break;
				}
			}
		}
		return NormalizeFlatAttrValue(baseId, num * (1f + num2)) + num3;
	}

	private static void BuildWhiteGreenDisplayAttrs(Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> totalAttrs, Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> whiteAttrs)
	{
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		List<int> list2 = AzurCollectionPool<List<int>, int>.Get();
		list.AddRange(totalAttrs.Keys);
		foreach (KeyValuePair<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> whiteAttr in whiteAttrs)
		{
			if (!list.Contains(whiteAttr.Key))
			{
				list.Add(whiteAttr.Key);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			int item;
			if (TryGetAttrGroup(item = list.get_Item(i), out var baseAttrId, out var _))
			{
				item = baseAttrId;
			}
			if (!list2.Contains(item))
			{
				list2.Add(item);
			}
		}
		for (int j = 0; j < list2.Count; j++)
		{
			int num = list2.get_Item(j);
			totalAttrs.TryGetValue(num, out var value);
			if (value.id == 0)
			{
				value = new Lens.Gameplay.Modules.BigWorld.AttrInfo
				{
					id = num
				};
			}
			float baseValue = value.baseValue;
			float num2 = (whiteAttrs.TryGetValue(num, out var value2) ? value2.baseValue : 0f);
			value.baseValue = (NeedSplitDisplayAttr(num) ? num2 : baseValue);
			value.percent = 0f;
			value.extraValue = (NeedSplitDisplayAttr(num) ? (Mathf.Floor(baseValue) - Mathf.Floor(num2)) : 0f);
			totalAttrs.set_Item(num, value);
			ClearAttrGroupMembers(totalAttrs, list, num);
		}
		AzurCollectionPool<List<int>, int>.Release(list2);
		AzurCollectionPool<List<int>, int>.Release(list);
	}

	private static void ClearAttrGroupMembers(Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> result, List<int> keys, int baseId)
	{
		for (int i = 0; i < keys.Count; i++)
		{
			int num = keys.get_Item(i);
			if (num != baseId && TryGetAttrGroup(num, out var baseAttrId, out var _) && baseAttrId == baseId)
			{
				Lens.Gameplay.Modules.BigWorld.AttrInfo value = result.get_Item(num);
				value.baseValue = 0f;
				value.percent = 0f;
				value.extraValue = 0f;
				result.set_Item(num, value);
			}
		}
	}

	private static float NormalizeFlatAttrValue(int attrId, float rawVal)
	{
		if (DataPropertyUtility.battlePropertyRatioFilterList.Contains(attrId))
		{
			return rawVal / 10000f;
		}
		return rawVal;
	}

	private static float NormalizePercentAttrValue(int attrId, float rawVal)
	{
		if (IsRatioAttr(attrId))
		{
			return rawVal / 10000f;
		}
		return rawVal;
	}

	private static float NormalizeAttrValue(int attrId, float rawVal)
	{
		if (IsRatioAttr(attrId))
		{
			return rawVal / 10000f;
		}
		return NormalizeFlatAttrValue(attrId, rawVal);
	}

	private static bool IsRatioAttr(int attrId)
	{
		return TDBattleInfoTable.GetAttrCalculationMetadata(attrId).IsRatio;
	}

	private static void AddRawAttrToDisplayCalc(Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> result, int attrId, float rawAttrVal)
	{
		if (!result.TryGetValue(attrId, out var value))
		{
			value = new Lens.Gameplay.Modules.BigWorld.AttrInfo
			{
				id = attrId
			};
		}
		if (TryGetAttrGroup(attrId, out var _, out var groupType))
		{
			switch (groupType)
			{
			case 1:
				value.baseValue += rawAttrVal;
				break;
			case 2:
				value.percent += rawAttrVal;
				break;
			case 3:
				value.extraValue += rawAttrVal;
				break;
			}
		}
		else
		{
			value.baseValue += NormalizeAttrValue(attrId, rawAttrVal);
		}
		result.set_Item(attrId, value);
	}

	private static float ToRatioTenThousandValue(float value)
	{
		if (value <= 0f)
		{
			return 0f;
		}
		if (!(value < 100f))
		{
			return value;
		}
		return value * 10000f;
	}

	public static bool TryGetHeroDisplayAttrTotal(Azur.Gameplay.PlayerModule.HeroData heroData, int battleInfoId, out float totalValue)
	{
		totalValue = 0f;
		if (heroData?.displayAttrInfoDic == null || !heroData.displayAttrInfoDic.TryGetValue(battleInfoId, out var value))
		{
			return false;
		}
		totalValue = GetDisplayAttrTotal(value, battleInfoId);
		return true;
	}

	public static float GetDisplayAttrTotal(Lens.Gameplay.Modules.BigWorld.AttrInfo attrInfo, int battleInfoId)
	{
		if (NeedSplitDisplayAttr(battleInfoId))
		{
			return attrInfo.baseValue + attrInfo.extraValue;
		}
		return attrInfo.baseValue;
	}

	public static int GetDisplayAttrShowValue(int battleInfoId, float value)
	{
		return TDBattleInfoTable.GetValue(battleInfoId, value);
	}

	public static bool TryBuildHeroAttItemNumbers(Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> displayAttrs, int battleInfoId, out string baseNumber, out string extraNumber)
	{
		baseNumber = string.Empty;
		extraNumber = string.Empty;
		TDBattleInfo data = TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetData(battleInfoId, showErrorTips: false);
		if (data.rowOffset == 0)
		{
			return false;
		}
		if (displayAttrs == null || !displayAttrs.TryGetValue(battleInfoId, out var value))
		{
			baseNumber = TDBattleInfoTable.getShowTxt(battleInfoId, 0);
			return true;
		}
		float baseValue = value.baseValue;
		float num = (NeedSplitDisplayAttr(battleInfoId) ? value.extraValue : 0f);
		if (data.isRatio == 1)
		{
			baseNumber = TDBattleInfoTable.getShowTxt(battleInfoId, TDBattleInfoTable.GetValue(battleInfoId, ToRatioTenThousandValue(baseValue)));
			int value2 = TDBattleInfoTable.GetValue(battleInfoId, ToRatioTenThousandValue(num));
			if (value2 > 0)
			{
				extraNumber = "+" + TDBattleInfoTable.getShowTxt(battleInfoId, value2);
			}
			return true;
		}
		baseNumber = TDBattleInfoTable.getShowTxt(battleInfoId, TDBattleInfoTable.GetValue(battleInfoId, baseValue));
		int value3 = TDBattleInfoTable.GetValue(battleInfoId, num);
		if (value3 > 0)
		{
			extraNumber = "+" + TDBattleInfoTable.getShowTxt(battleInfoId, value3);
		}
		return true;
	}

	public static bool TryBuildHeroAttItemNumbers(Azur.Gameplay.PlayerModule.HeroData heroData, int battleInfoId, out string baseNumber, out string extraNumber)
	{
		Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> dictionary = new Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>();
		if (heroData?.attrModuleInfo != null)
		{
			PackHeroWhiteGreenDisplayAttrs(heroData.attrModuleInfo, dictionary, isBattle: true);
		}
		return TryBuildHeroAttItemNumbers(dictionary, battleInfoId, out baseNumber, out extraNumber);
	}

	public static void ExtAttributeAdd(Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> result, Lens.Gameplay.Modules.BigWorld.AttrInfo info)
	{
		TDBattleInfo data = TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetData(info.id);
		if (data == null || data.attrGroup.Count <= 0)
		{
			return;
		}
		int num = data.attrGroup.get_Item(0);
		if (info.id != num)
		{
			if (!result.TryGetValue(num, out var value))
			{
				value = new Lens.Gameplay.Modules.BigWorld.AttrInfo
				{
					id = num
				};
			}
			switch (data.attrGroup.get_Item(1))
			{
			case 2:
				value.percent = info.percent;
				break;
			case 3:
				value.extraValue = info.extraValue;
				break;
			}
			result.set_Item(num, value);
		}
	}

	public static void ShowCommonTip(PageCommonTipParams param)
	{
		if (param.showNoMoreType != EShowNoMoreType.None)
		{
			switch (param.showNoMoreType)
			{
			case EShowNoMoreType.CurLogin:
			{
				if (!string.IsNullOrEmpty(param.showNoMoreKey) && AzurWorld.uiCommonDataMgr.CommonTipShowNoMoreRecord.TryGetValue(param.showNoMoreKey, out var value) && value)
				{
					param.confirmCallback?.Invoke();
					return;
				}
				break;
			}
			case EShowNoMoreType.Today:
			{
				int num = PlayerPrefsUtility.GetInt(param.showNoMoreKey);
				if (TimeUtility.NowServer < (double)num)
				{
					param.confirmCallback?.Invoke();
					return;
				}
				break;
			}
			}
		}
		UIManager.Open(UIPageName.pageCommonTip, param);
	}

	public static void ShowCommonTipCost(PageCommonTipCostParams param)
	{
		if (param.showNoMoreType != EShowNoMoreType.None)
		{
			switch (param.showNoMoreType)
			{
			case EShowNoMoreType.CurLogin:
			{
				if (!string.IsNullOrEmpty(param.showNoMoreKey) && AzurWorld.uiCommonDataMgr.CommonTipShowNoMoreRecord.TryGetValue(param.showNoMoreKey, out var value) && value)
				{
					param.confirmCallback?.Invoke();
					return;
				}
				break;
			}
			case EShowNoMoreType.Today:
			{
				int num = PlayerPrefsUtility.GetInt(param.showNoMoreKey);
				if (TimeUtility.NowServer < (double)num)
				{
					param.confirmCallback?.Invoke();
					return;
				}
				break;
			}
			}
		}
		UIManager.Open(UIPageName.pageCommonTipCost, param);
	}

	public static void ShowCommonTipFLua(LuaTable data)
	{
		PageCommonTipParams param = ClassManager.Get<PageCommonTipParams>();
		if (data.ContainsKey("txtTitle"))
		{
			param.txtTitle = data.Get<string>("txtTitle");
		}
		if (data.ContainsKey("txtConfirm"))
		{
			param.txtConfirm = data.Get<string>("txtConfirm");
		}
		if (data.ContainsKey("txtCancel"))
		{
			param.txtCancel = data.Get<string>("txtCancel");
		}
		if (data.ContainsKey("txtContent"))
		{
			param.txtContent = data.Get<string>("txtContent");
		}
		if (data.ContainsKey("txtSubContent"))
		{
			param.txtSubContent = data.Get<string>("txtSubContent");
		}
		if (data.ContainsKey("txtBottomSubContent"))
		{
			param.txtBottomSubContent = data.Get<string>("txtBottomSubContent");
		}
		if (data.ContainsKey("confirmCallback"))
		{
			param.confirmCallback = data.Get<Action>("confirmCallback");
		}
		if (data.ContainsKey("cancelCallback"))
		{
			param.cancelCallback = data.Get<Action>("cancelCallback");
		}
		if (data.ContainsKey("closeCallback"))
		{
			param.closeCallback = data.Get<Action>("closeCallback");
		}
		if (data.ContainsKey("pageClosedCallback"))
		{
			param.pageClosedCallback = data.Get<Action>("pageClosedCallback");
		}
		if (data.ContainsKey("showNoMoreType"))
		{
			param.showNoMoreType = (EShowNoMoreType)data.Get<int>("showNoMoreType");
		}
		if (data.ContainsKey("showNoMoreKey"))
		{
			param.showNoMoreKey = data.Get<string>("showNoMoreKey");
		}
		if (data.ContainsKey("showNoMoreDefaultValue"))
		{
			param.showNoMoreDefaultValue = data.Get<bool>("showNoMoreDefaultValue");
		}
		if (data.ContainsKey("hideConfirm"))
		{
			param.hideConfirm = data.Get<bool>("hideConfirm");
		}
		if (data.ContainsKey("hideCancel"))
		{
			param.hideCancel = data.Get<bool>("hideCancel");
		}
		if (data.ContainsKey("overrideSortingOrder"))
		{
			param.overrideSortingOrder = data.Get<int>("overrideSortingOrder");
		}
		if (data.ContainsKey("itemList"))
		{
			LuaTable luaTable = data.Get<LuaTable>("itemList");
			param.itemList = new List<CellIconBag.CellIconBagParams>();
			luaTable.ForEach((int index, LuaTable cellData) =>
			{
				CellIconBag.CellIconBagParams cellIconBagParams = new CellIconBag.CellIconBagParams();
				if (cellData.ContainsKey("itemType"))
				{
					cellIconBagParams.itemType = cellData.Get<int>("itemType");
				}
				if (cellData.ContainsKey("itemId"))
				{
					cellIconBagParams.itemId = cellData.Get<int>("itemId");
				}
				if (cellData.ContainsKey("itemNum"))
				{
					cellIconBagParams.itemNum = cellData.Get<int>("itemNum");
				}
				if (cellData.ContainsKey("itemNumTxt"))
				{
					cellIconBagParams.itemNumTxt = cellData.Get<string>("itemNumTxt");
				}
				param.itemList.Add(cellIconBagParams);
			});
		}
		if (data.ContainsKey("refreshItemNumFromBag"))
		{
			param.refreshItemNumFromBag = data.Get<bool>("refreshItemNumFromBag");
		}
		if (data.ContainsKey("onItemNumRefresh"))
		{
			param.onItemNumRefresh = data.Get<Action<List<CellIconBag.CellIconBagParams>>>("onItemNumRefresh");
		}
		ShowCommonTip(param);
	}

	public static void ShowNetCommonTip(PageCommonTipParams param)
	{
		if (param != null)
		{
			UIManager.Open("pageNetCommonTip", param);
		}
	}

	public static string GetLocalStringVal(string str, string defaultVal = "")
	{
		uint myPlayerId = AzurWorld.playerMgr.myPlayerId;
		return PlayerPrefsUtility.GetString($"{myPlayerId}_{str}", defaultVal);
	}

	public static ulong GetLocalUlongVal(string str, ulong defaultVal = 0uL)
	{
		uint myPlayerId = AzurWorld.playerMgr.myPlayerId;
		return PlayerPrefsUtility.GetUlong($"{myPlayerId}_{str}", defaultVal);
	}

	public static int GetLocalIntVal(string str, int defaultVal = 0)
	{
		uint myPlayerId = AzurWorld.playerMgr.myPlayerId;
		return PlayerPrefsUtility.GetInt($"{myPlayerId}_{str}", defaultVal);
	}

	public static bool GetLocalBoolValue(string str, int defaultVal = 0)
	{
		uint myPlayerId = AzurWorld.playerMgr.myPlayerId;
		return PlayerPrefsUtility.GetInt($"{myPlayerId}_{str}", defaultVal) == 1;
	}

	public static void SetLocalValue(string str, string value)
	{
		uint myPlayerId = AzurWorld.playerMgr.myPlayerId;
		PlayerPrefsUtility.SetString($"{myPlayerId}_{str}", value);
	}

	public static void SetLocalValue(string str, ulong value)
	{
		uint myPlayerId = AzurWorld.playerMgr.myPlayerId;
		PlayerPrefsUtility.SetUlong($"{myPlayerId}_{str}", value);
	}

	public static void SetLocalValue(string str, int value)
	{
		uint myPlayerId = AzurWorld.playerMgr.myPlayerId;
		PlayerPrefsUtility.SetInt($"{myPlayerId}_{str}", value);
	}

	public static void SetLocalBoolValue(string str, bool flag)
	{
		uint myPlayerId = AzurWorld.playerMgr.myPlayerId;
		string key = $"{myPlayerId}_{str}";
		int value = (flag ? 1 : 0);
		PlayerPrefsUtility.SetInt(key, value);
	}

	public static void ClearLocalValue(string str)
	{
		uint myPlayerId = AzurWorld.playerMgr.myPlayerId;
		PlayerPrefsUtility.DeleteKey($"{myPlayerId}_{str}");
	}

	private static void SetCommonTipLuaParams(LuaTable luaParam, PageCommonTipParams param)
	{
		if (!string.IsNullOrEmpty(param.txtTitle))
		{
			luaParam.Set("txtTitle", param.txtTitle);
		}
		if (!string.IsNullOrEmpty(param.txtConfirm))
		{
			luaParam.Set("txtConfirm", param.txtConfirm);
		}
		if (!string.IsNullOrEmpty(param.txtCancel))
		{
			luaParam.Set("txtCancel", param.txtCancel);
		}
		if (!string.IsNullOrEmpty(param.txtContent))
		{
			luaParam.Set("txtContent", param.txtContent);
		}
		if (!string.IsNullOrEmpty(param.txtSubContent))
		{
			luaParam.Set("txtSubContent", param.txtSubContent);
		}
		if (param.cancelCallback != null)
		{
			luaParam.Set("cancelCallback", param.cancelCallback);
		}
		if (param.confirmCallback != null)
		{
			luaParam.Set("confirmCallback", param.confirmCallback);
		}
		if (param.closeCallback != null)
		{
			luaParam.Set("closeCallbackTemp", param.closeCallback);
		}
		if (param.pageClosedCallback != null)
		{
			luaParam.Set("pageClosedCallback", param.pageClosedCallback);
		}
		luaParam.Set("hideConfirm", param.hideConfirm);
		luaParam.Set("hideCancel", param.hideCancel);
		luaParam.Set("overrideSortingOrder", param.overrideSortingOrder);
		param.OnReset();
		PoolManager.Instance.FastRecycle(param);
	}

	public static void ShowNormalTextBox(LuaUIOptions options)
	{
		UIManager.Open("pageCommonTextBox", options);
	}

	public static void OpenPageLanguagePack(Action action)
	{
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.Set("title", TDWordsTable.GetData("notice_voice_download_title").words.value);
		luaOptions.Set("content1", TDWordsTable.GetData("notice_voice_download_content").words.value);
		luaOptions.Set<string, Action>("ok", () =>
		{
		});
		luaOptions.Set<string, Action>("cancel", () =>
		{
		});
		luaOptions.Set<string, Action>("deleteCallBack", () =>
		{
			action?.Invoke();
		});
		UIManager.Open("pageLanguagePack", luaOptions);
	}

	public static void HttpMask(bool isMask, string desc)
	{
		if (isMask)
		{
			if (m_httpMaskIndex == 0)
			{
				UIManager.Open("pageHttpWaiting");
			}
			m_httpMaskIndex++;
			return;
		}
		m_httpMaskIndex--;
		m_httpMaskIndex = math.max(m_httpMaskIndex, 0);
		if (m_httpMaskIndex == 0)
		{
			UIManager.Close("pageHttpWaiting");
		}
	}

	public static string FillColor(string key, string colorKey)
	{
		if (string.IsNullOrEmpty(key))
		{
			return key;
		}
		if (string.IsNullOrEmpty(colorKey))
		{
			return key;
		}
		return "<color=" + colorKey + ">" + key + "</color>";
	}

	public static void SetAliveEntityAngle(EntityHandle handle, Vector3 v3)
	{
		if (handle == null)
		{
			return;
		}
		AliveEntity entity = handle.GetEntity<AliveEntity>();
		if (entity != null)
		{
			Quaternion rotation = Quaternion.Euler(v3);
			if (entity.characterMovement != null)
			{
				entity.data.transform.rotation = rotation;
			}
		}
	}

	public static void SetEntityEyeBlink(EntityHandle handle, bool isEyeBlink)
	{
		if (handle != null)
		{
			AliveEntity entity = handle.GetEntity<AliveEntity>();
			if (entity != null && entity.state != null)
			{
				HeroSetEyeBlinkTransmitArgs heroSetEyeBlinkTransmitArgs = ClassManager.Get<HeroSetEyeBlinkTransmitArgs>();
				heroSetEyeBlinkTransmitArgs.enable = isEyeBlink;
				heroSetEyeBlinkTransmitArgs.forceLock = true;
				entity.Transmit(ETransmitType.SetEyeBlink, heroSetEyeBlinkTransmitArgs);
				heroSetEyeBlinkTransmitArgs.Free();
			}
		}
	}

	public static string GetMainHeroPath(int heroConfigId, AvatarData avatarData, int clothId = 0)
	{
		int num = avatarData?.Sex ?? ((int)GetSexByHeroId(heroConfigId));
		if (avatarData == null)
		{
			avatarData = AzurWorld.avatarMgr.GetDefaultData(num);
		}
		string text = ((clothId == 0) ? avatarData.GetModelPath(heroConfigId) : avatarData.GetPartPath(ClothesControl.EClothesRegion.Cloth, clothId));
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return TDGameTable.GetData((num == 1) ? "AVATAR_PREFAB_PATH_MALE" : "AVATAR_PREFAB_PATH_FEMALE").stringVal ?? string.Empty;
	}

	public static Component GetModComponent(Type tType, GameObject go)
	{
		if (go == null || tType == null)
		{
			return null;
		}
		ModelControl component = go.GetComponent<ModelControl>();
		if (component == null)
		{
			return null;
		}
		return component.GetComponentByType(tType);
	}

	public static T GetModComponent<T>(GameObject go) where T : Component
	{
		if (go == null)
		{
			return null;
		}
		ModelControl component = go.GetComponent<ModelControl>();
		if (component == null)
		{
			return null;
		}
		return component.GetComponentByType(typeof(T)) as T;
	}

	public static AvatarData GetPlayerModData(int sex)
	{
		LuaTable table = LuaShitManager.GetTable("L_PlayerStore");
		if (table != null)
		{
			if (table.DoFunc<bool>("getIsNewPlayer"))
			{
				return GetDefaultData(sex);
			}
			table.DoFunc<int>("getPlayerId");
			if (AzurWorld.avatarMgr != null)
			{
				AvatarData selfData = AzurWorld.avatarMgr.GetSelfData();
				if (selfData != null)
				{
					return selfData;
				}
			}
		}
		return GetDefaultData(sex);
	}

	public static AvatarData GetDefaultData(int sex)
	{
		if (sex < 1)
		{
			sex = 2;
		}
		return AzurWorld.avatarMgr.GetDefaultData(sex);
	}

	public static string GetSkillDesc(int skillId, int skillLevel = 1)
	{
		TDSkillLevel skillLevel2 = TDSkillLevelTable.GetSkillLevel(skillId, skillLevel);
		if (string.IsNullOrEmpty(skillLevel2.id))
		{
			return string.Empty;
		}
		return skillLevel2.skillDescribe.value;
	}

	[Obsolete]
	[BlackList]
	public static TDHeroClothing GetClothingData(ulong heroGuid, int heroConfigId)
	{
		int num = AzurWorld.heroMgr.GetUsingClothingId(heroGuid, heroConfigId);
		if (num == 0)
		{
			num = heroConfigId;
		}
		return TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(num);
	}

	public static void ScrollToItemHorizontal(RectTransform viewRect, RectTransform contentRect, RectTransform itemRect, Action<bool> callback = null)
	{
		if (viewRect == null || contentRect == null || itemRect == null)
		{
			callback?.Invoke(obj: false);
			return;
		}
		Vector3 vector = viewRect.InverseTransformPoint(itemRect.position);
		float num = vector.x - itemRect.rect.width * itemRect.pivot.x;
		float num2 = vector.x + itemRect.rect.width * (1f - itemRect.pivot.x);
		float width = viewRect.rect.width;
		float num3 = 0f;
		if (num < 0f)
		{
			num3 = num;
		}
		else if (num2 > width)
		{
			num3 = num2 - width;
		}
		if (!Mathf.Approximately(num3, 0f))
		{
			Vector3 localPosition = contentRect.localPosition;
			localPosition.x -= num3;
			contentRect.localPosition = localPosition;
		}
		callback?.Invoke(!Mathf.Approximately(num3, 0f));
	}

	public static bool IsMainHero(int heroId)
	{
		int num = TDGameTable.QueryInt(ConstType.AVATAR_HERO_ID_MALE);
		int num2 = TDGameTable.QueryInt(ConstType.AVATAR_HERO_ID_FEMALE);
		IReadOnlyList<int> source = TDGameTable.QueryList(ConstType.AVATAR_MALE_MULTI_FORM_HERO_ID);
		IReadOnlyList<int> source2 = TDGameTable.QueryList(ConstType.AVATAR_FEMALE_MULTI_FORM_HERO_ID);
		if (heroId != num && heroId != num2 && !source.Contains(heroId))
		{
			return source2.Contains(heroId);
		}
		return true;
	}

	public static EPlayerSexType GetSexByHeroId(int heroId)
	{
		if (IsMainHero(heroId))
		{
			int num = TDGameTable.QueryInt(ConstType.AVATAR_HERO_ID_MALE);
			IReadOnlyList<int> source = TDGameTable.QueryList(ConstType.AVATAR_MALE_MULTI_FORM_HERO_ID);
			if (heroId == num || source.Contains(heroId))
			{
				return EPlayerSexType.Male;
			}
		}
		return EPlayerSexType.Female;
	}

	public static List<int> GetClothesIds(AzurPlayerData playerData = null)
	{
		List<int> value = null;
		if (playerData != null)
		{
			if (playerData.isMainPlayer)
			{
				value = ((MyPlayerData)playerData).baseInfoData.decoData.decorates;
			}
			else
			{
				((OtherPlayerData)playerData).avatarData.ClothesDict.TryGetValue(5, out value);
			}
		}
		else if (AzurWorld.playerMgr.myPlayerData != null && AzurWorld.playerMgr.myPlayerData.baseInfoData != null && AzurWorld.playerMgr.myPlayerData.baseInfoData.decoData != null)
		{
			value = AzurWorld.playerMgr.myPlayerData.baseInfoData.decoData.decorates;
		}
		return value;
	}

	private static AzurPlayerData GetPlayerData(ulong uuid, out int heroId)
	{
		if (uuid == 0L)
		{
			heroId = 0;
			return null;
		}
		uint playerId = (uint)DataUtil.GetUuid2PlayerId(uuid);
		Azur.Gameplay.PlayerModule.HeroData hero = AzurWorld.heroMgr.GetHero(uuid);
		if (hero != null)
		{
			heroId = hero.configId;
		}
		else if (!(EntityManager.GetAliveEntityByUUID(uuid)?.entity is HeroEntity heroEntity))
		{
			heroId = 0;
		}
		else
		{
			heroId = heroEntity.data.configId;
		}
		AzurPlayerData playerData = AzurWorld.playerMgr.GetPlayerData(playerId);
		if (playerData == null)
		{
			MJLog.LogError("Player data is null uuid:{0}", uuid);
			return null;
		}
		return playerData;
	}

	[BlackList]
	public static string GetReplaceWeaponPathByUUID(ulong uuid)
	{
		AzurPlayerData playerData = GetPlayerData(uuid, out var heroId);
		if (playerData == null)
		{
			return null;
		}
		return GetReplaceWeaponPathByHeroId(heroId, playerData);
	}

	[BlackList]
	public static string GetReplaceWeaponPathByHeroId(int heroId, AzurPlayerData playerData = null)
	{
		if (IsMainHero(heroId))
		{
			List<int> clothesIds = GetClothesIds(playerData);
			if (clothesIds != null)
			{
				for (int i = 0; i < clothesIds.Count; i++)
				{
					TDClothingItem data = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(clothesIds.get_Item(i));
					if (data != null && data.typeId == 5)
					{
						if (GetSexByHeroId(heroId) != EPlayerSexType.Male)
						{
							return data.weaponAvatarF.get_Item(0).get_Item(0);
						}
						return data.weaponAvatarM.get_Item(0).get_Item(0);
					}
				}
			}
		}
		return null;
	}

	public static int GetWeaponClothIdByUUID(ulong uuid)
	{
		AzurPlayerData playerData = GetPlayerData(uuid, out var heroId);
		return GetWeaponClothIdByHeroId(heroId, playerData);
	}

	public static int GetWeaponClothIdByHeroId(int heroId, AzurPlayerData playerData = null)
	{
		if (IsMainHero(heroId))
		{
			List<int> clothesIds = GetClothesIds(playerData);
			if (clothesIds != null)
			{
				for (int i = 0; i < clothesIds.Count; i++)
				{
					int num = clothesIds.get_Item(i);
					TDClothingItem data = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(num);
					if (data != null && data.typeId == 5)
					{
						return num;
					}
				}
			}
		}
		return 0;
	}

	public static bool GetTimelimitById(int id, out double startTime, out double endTime)
	{
		startTime = 0.0;
		endTime = 0.0;
		CommonTimeData commonTimeData = ClassManager.Get<CommonTimeData>();
		bool flag = AzurWorld.CommonTimeManager.TryGetCommonTime(id, ref commonTimeData);
		if (flag)
		{
			startTime = commonTimeData.StartTime;
			endTime = commonTimeData.EndTime;
		}
		ClassManager.Free(commonTimeData);
		return flag;
	}

	public static int GetResourceIdByItemId(int itemId)
	{
		foreach (KeyValuePair<int, TDResourceBarItem> item in TDBaseTable<TDResourceBarItemTable, TDResourceBarItem, int>.GetInstance())
		{
			if (item.Value.resourceID == itemId)
			{
				return item.Value.id;
			}
		}
		return -1;
	}

	public static void OpenMask(LuaUIOptions luaUIOptions, bool notInputLock = false, bool notPauseTime = false)
	{
		bool flag = luaUIOptions.Get<bool>("fadeIn");
		bool flag2 = luaUIOptions.Get<bool>("fadeOut");
		string text = string.Empty;
		if (!(!flag & flag2))
		{
			if (notInputLock)
			{
				text = (notPauseTime ? "pageMaskFree" : "pageMaskNoInputLock");
			}
			else
			{
				text = (notPauseTime ? "pageMaskNoTimePause" : "pageMask");
			}
		}
		else
		{
			Page page = UIManager.GetPage("pageMask");
			string empty = string.Empty;
			if (page != null)
			{
				empty = UIManager.luaMiddleware.GetPageLuaStatus(UIManager.GetPage("pageMask"));
				if (empty == "shown" || empty == "opening")
				{
					text = "pageMask";
				}
			}
			if (string.IsNullOrEmpty(text) && UIManager.GetPage("pageMaskNoTimePause") != null)
			{
				empty = UIManager.luaMiddleware.GetPageLuaStatus(UIManager.GetPage("pageMaskNoTimePause"));
				if (empty == "shown" || empty == "opening")
				{
					text = "pageMaskNoTimePause";
				}
			}
			if (string.IsNullOrEmpty(text) && UIManager.GetPage("pageMaskNoInputLock") != null)
			{
				empty = UIManager.luaMiddleware.GetPageLuaStatus(UIManager.GetPage("pageMaskNoInputLock"));
				if (empty == "shown" || empty == "opening")
				{
					text = "pageMaskNoInputLock";
				}
			}
			if (string.IsNullOrEmpty(text) && UIManager.GetPage("pageMaskFree") != null)
			{
				empty = UIManager.luaMiddleware.GetPageLuaStatus(UIManager.GetPage("pageMaskFree"));
				if (empty == "shown" || empty == "opening")
				{
					text = "pageMaskFree";
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				text = "pageMask";
			}
		}
		UIManager.Open(text, luaUIOptions);
	}

	public static void OpenMask(float coveredTime, bool fadeIn = false, bool fadeOut = false, bool completeClose = true, bool notInputLock = false, bool notPauseTime = false)
	{
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.Set("coverdTime", coveredTime);
		luaOptions.Set("fadeIn", fadeIn);
		luaOptions.Set("fadeOut", fadeOut);
		luaOptions.Set("isCompleteClose", completeClose);
		OpenMask(luaOptions, notInputLock, notPauseTime);
	}

	public static List<Vector3> GetBattleStaticPosList()
	{
		string[] array = TDGameExtend.stringVal(TDGameTable.GetData("MONSTER_BIRTH_LOCATION")).Split('|');
		List<Vector3> list = new List<Vector3>();
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(',');
			if (array2.Length >= 2)
			{
				list.Add(new Vector3(float.Parse(array2[0], NumberStyles.Float, CultureInfo.InvariantCulture), 0f, float.Parse(array2[1], NumberStyles.Float, CultureInfo.InvariantCulture)));
			}
		}
		return list;
	}

	public static string GetGameTblData(string key, string defaultVal = "")
	{
		return TDGameTable.GetStringByDefaultStr(key, defaultVal);
	}

	public static int GetDefaultHeroId(int sexType)
	{
		if (Enum.IsDefined(typeof(DataConst.SexType), sexType))
		{
			return GetDefaultHeroId((DataConst.SexType)sexType);
		}
		return GetDefaultHeroId();
	}

	public static int GetDefaultHeroId(DataConst.SexType? sexType = null)
	{
		switch (sexType)
		{
		case DataConst.SexType.female:
			return TDGameTable.QueryInt(ConstType.AVATAR_HERO_ID_FEMALE);
		case DataConst.SexType.male:
			return TDGameTable.QueryInt(ConstType.AVATAR_HERO_ID_MALE);
		default:
		{
			ulong defaultHeroGuid = AzurWorld.heroMgr.GetDefaultHeroGuid();
			return AzurWorld.heroMgr.GetHero(defaultHeroGuid)?.configId ?? TDGameTable.QueryInt(ConstType.AVATAR_HERO_ID_FEMALE);
		}
		}
	}

	public static string GetAvatarTexturePath(int clothingId, int index)
	{
		TDHeroClothing data = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(clothingId);
		if (data == null)
		{
			return string.Empty;
		}
		return data.avatarTexture.SafeGetDataSlient(index);
	}

	public static string GetPlayerModHeadImgName()
	{
		return AzurWorld.playerMgr.myPlayerData.avatarData.headImgUrl;
	}

	public static string GetAvatarModelPathByUnitId(int unitId, int index)
	{
		if (unitId == TDGameTable.QueryInt(ConstType.AVATAR_HERO_ID_FEMALE))
		{
			return TDGameTable.QueryString(ConstType.AVATAR_PREFAB_PATH_FEMALE);
		}
		if (unitId == TDGameTable.QueryInt(ConstType.AVATAR_HERO_ID_MALE))
		{
			return TDGameTable.QueryString(ConstType.AVATAR_PREFAB_PATH_MALE);
		}
		return TDBaseTable<TDUnitTable, TDUnit, int>.GetData(unitId).getModel(index);
	}

	public static void ForceRebuildLayout(RectTransform trans)
	{
		LayoutRebuilder.ForceRebuildLayoutImmediate(trans);
		Action forceRebuild = null;
		forceRebuild = () =>
		{
			UpdateSource.RemoveUpdateEventHandler(forceRebuild);
			if (!(trans == null))
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(trans);
			}
		};
		UpdateSource.AddUpdateEventHandler(forceRebuild, null);
	}

	public static bool GetIsDetectSkillOn()
	{
		return LuaShitManager.GuideManager.DoFunc<bool>("getIsDetectSkill");
	}

	public static bool IsInDungeon()
	{
		if (!(AzurWorld.DungeonMgr.CheckIsDungeonScene() | (AzurWorld.proxyCenter.curProxy.proxyType == EWorldType.MultiDungeon)) && !AzurWorld.abyssMgr.isInAbyss && AzurWorld.proxyCenter.curWorldType != EWorldType.CulTrial)
		{
			return AzurWorld.proxyCenter.curWorldType == EWorldType.CulMain;
		}
		return true;
	}

	public static bool CheckGameCondition(string key)
	{
		TDGame data = TDGameTable.GetData(key);
		if (data == null)
		{
			MJLog.LogError("game表找不到id: {0}", key, ELogModule.Config);
			return false;
		}
		List<int> cond = AzurWorld.ConditionMgr.ParseConditionStr(data.stringVal);
		int condId = AzurWorld.ConditionMgr.CreateCond(cond, null);
		return AzurWorld.ConditionMgr.GetCond(condId).CheckCond();
	}

	public static void LogEvent(string eventName, JsonData evenData)
	{
		LogEvent(eventName, evenData?.ToJson());
	}

	public static void LogEvent(string eventName, string evenData = null)
	{
		StatisticBase statisticBase = new StatisticBase();
		statisticBase.InitData(eventName);
		StatisticPointMgr.LogEvent(eventName, Azur.Gameplay.Core.Misc.Converter.ToJson(statisticBase), evenData ?? string.Empty);
	}

	public static void LogClientADEvent(string eventName, object customData = null)
	{
		string customData2 = Azur.Gameplay.Core.Misc.Converter.ToJson(new
		{
			channels = new
			{
				SolarEngine = new
				{
					custom_data = customData
				}
			}
		});
		MJSDKManager.LogEvent(eventName, string.Empty, string.Empty, customData2);
	}

	public static void EnterLoginResourceCheckPrecheck()
	{
		LoginResCheckSession.EnterPrecheck();
	}

	public static void CancelLoginResourceCheckPrecheck(Action onComplete = null)
	{
		LoginResCheckSession.CancelPrecheck(onComplete);
	}

	public static void BeginLoginResourceCheck(Action<float> onProgress, Action<int> onVerifyComplete)
	{
		LoginResCheckSession.BeginVerify(onProgress, onVerifyComplete);
	}

	public static void StartVerifyAllPackages(Action<float> onProgress, Action<int> onComplete)
	{
		BeginLoginResourceCheck(onProgress, onComplete);
	}

	public static void EndLoginResourceCheck(Action onComplete = null)
	{
		LoginResCheckSession.EndAfterResultDialog(onComplete);
	}

	public static bool IsLoginResourceCheckFlowActive()
	{
		return LoginResCheckSession.IsFlowActive;
	}

	public static void SetLoginResourceCheckSkipRestore(bool skip)
	{
		LoginResCheckSession.SetSkipRestoreOnEnd(skip);
	}

	public static void QuitAndRestartAppFromLogin()
	{
		ResCheckHelper.QuitAndRestartApp();
	}

	public static bool CheckClothingBlocked()
	{
		if (BattleManager.IsInBattle(EntityManager.MainPlayer))
		{
			string value = TDBaseTable<TDFightProhibitTable, TDFightProhibit, int>.GetData(1029).words.value;
			AzurWorld.FlymsgManager.ShowNormalMsg(value);
			return true;
		}
		if (AzurWorld.playerMgr.myPlayerData.GetPlayerIsInRidingFlow())
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_clothing_change_ride_limit"));
			return true;
		}
		return false;
	}

	public static string FormatLargeNumberCN(long value, bool useNumber = true)
	{
		ulong num = (ulong)((value < 0) ? (-(value + 1) + 1) : value);
		if (num < 10000)
		{
			return value.ToString();
		}
		bool isNegative = value < 0;
		if (!useNumber)
		{
			return FormatLargeNumberCNMagnitude(isNegative, num);
		}
		if (num >= 10000000000000000L)
		{
			return FormatLargeNumberCNUnit(isNegative, num, 10000000000000000uL, TDWordsTable.Get("util_number_unit_jing_1"));
		}
		if (num >= 1000000000000L)
		{
			return FormatLargeNumberCNUnit(isNegative, num, 1000000000000uL, TDWordsTable.Get("util_number_unit_zhao"));
		}
		if (num >= 100000000)
		{
			return FormatLargeNumberCNUnit(isNegative, num, 100000000uL, TDWordsTable.Get("util_number_unit_hundred_million_1"));
		}
		return FormatLargeNumberCNUnit(isNegative, num, 10000uL, TDWordsTable.Get("util_number_unit_ten_thousand_1"));
	}

	private static string FormatLargeNumberCNUnit(bool isNegative, ulong absValue, ulong unit, string unitName)
	{
		ulong arg = absValue / unit;
		ulong num = absValue % unit * 10 / unit;
		string arg2 = (isNegative ? "-" : string.Empty);
		if (num == 0L)
		{
			return StringTool.Concat(arg2, arg, unitName);
		}
		return StringTool.Concat(arg2, arg, ".", num, unitName);
	}

	private static string FormatLargeNumberCNMagnitude(bool isNegative, ulong absValue)
	{
		int num = 0;
		ulong num2 = 1uL;
		while (absValue / num2 >= 10)
		{
			num2 *= 10;
			num++;
		}
		ulong num3 = absValue / num2;
		string arg = (isNegative ? "-" : string.Empty);
		string arg2 = ((num3 > 1) ? GetChineseDigitName(num3) : string.Empty);
		return StringTool.Concat(arg, arg2, GetChineseMagnitudeUnitName(num));
	}

	private static string GetChineseDigitName(ulong value)
	{
		ulong num = value - 2;
		if (num <= 7)
		{
			switch ((uint)num)
			{
			case 0u:
				return TDWordsTable.Get("util_number_chinese_two");
			case 1u:
				return TDWordsTable.Get("util_number_chinese_three");
			case 2u:
				return TDWordsTable.Get("util_number_chinese_four");
			case 3u:
				return TDWordsTable.Get("util_number_chinese_five");
			case 4u:
				return TDWordsTable.Get("util_number_chinese_six");
			case 5u:
				return TDWordsTable.Get("util_number_chinese_seven");
			case 6u:
				return TDWordsTable.Get("util_number_chinese_eight");
			case 7u:
				return TDWordsTable.Get("util_number_chinese_nine");
			}
		}
		return string.Empty;
	}

	private static string GetChineseMagnitudeUnitName(int exponent)
	{
		return exponent switch
		{
			4 => TDWordsTable.Get("util_number_unit_ten_thousand_2"), 
			5 => TDWordsTable.Get("util_number_unit_hundred_thousand"), 
			6 => TDWordsTable.Get("util_number_unit_million"), 
			7 => TDWordsTable.Get("util_number_unit_ten_million"), 
			8 => TDWordsTable.Get("util_number_unit_hundred_million_2"), 
			9 => TDWordsTable.Get("util_number_unit_billion"), 
			10 => TDWordsTable.Get("util_number_unit_ten_billion"), 
			11 => TDWordsTable.Get("util_number_unit_hundred_billion"), 
			12 => TDWordsTable.Get("util_number_unit_trillion"), 
			13 => TDWordsTable.Get("util_number_unit_ten_trillion"), 
			14 => TDWordsTable.Get("util_number_unit_hundred_trillion"), 
			15 => TDWordsTable.Get("util_number_unit_quadrillion"), 
			16 => TDWordsTable.Get("util_number_unit_jing_2"), 
			17 => TDWordsTable.Get("util_number_unit_ten_jing"), 
			18 => TDWordsTable.Get("util_number_unit_hundred_jing"), 
			_ => string.Empty, 
		};
	}
}
