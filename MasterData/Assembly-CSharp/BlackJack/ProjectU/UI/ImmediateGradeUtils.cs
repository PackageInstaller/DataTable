using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using Google.Protobuf.Collections;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public static class ImmediateGradeUtils
{
	public static bool IsSpeicalChar(int p1, int p2)
	{
		ConfigDataShenlinjindanInfo configDataShenlinjindanInfo = ConfigDataLoader.Instance.GetConfigDataShenlinjindanInfo(p2);
		if (configDataShenlinjindanInfo == null)
		{
			return false;
		}
		if (configDataShenlinjindanInfo.IsCommon())
		{
			foreach (BagItem item in GameStaticVar.gamePlayer._0024miD<BagItem>(ItemType.ItemType_Shenlinjindan))
			{
				ConfigDataShenlinjindanInfo configDataShenlinjindanInfo2 = ConfigDataLoader.Instance.GetConfigDataShenlinjindanInfo(item.m_itemId);
				if (configDataShenlinjindanInfo2 != null && configDataShenlinjindanInfo2.IsSpecificForCharacter(p1))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static void GetFunItemInfos(StaticActor p1, ConfigDataShenlinjindanInfo p2, List<FuncItemInfo> p3)
	{
		CreateLvItemInfo(p1, p2.CharLevel, p3);
		CreateWeaponInfo(p1, p2, p3);
		CreateEquipInfo(p1, p2, p3);
		CreateInnerInfo(p1, p2, p3);
		CreateStarInfo(p1, p2, p3);
	}

	public static void CreateLvItemInfo(StaticActor p1, int p2, List<FuncItemInfo> p3)
	{
		FuncItemInfo funcItemInfo = new FuncItemInfo(GameFunctionType.GameFunctionType_CharacterAddExpLevelUP);
		funcItemInfo.m_showNameStr = ConfigDataUtils._0024thb(StringTableId.StringTableId_ShenlinTip11);
		funcItemInfo.m_curValue = p1._0024WgC();
		funcItemInfo.m_aimValue = ((p2 > p1._0024WgC()) ? p2 : p1._0024WgC());
		funcItemInfo.m_showEvaluateLv = false;
		p3.Add(funcItemInfo);
	}

	public static void CreateWeaponInfo(StaticActor p1, ConfigDataShenlinjindanInfo p2, List<FuncItemInfo> p3)
	{
		FuncItemInfo funcItemInfo = new FuncItemInfo(GameFunctionType.GameFunctionType_WeaponEnhance);
		funcItemInfo.m_showNameStr = ConfigDataUtils._0024thb(StringTableId.StringTableId_ShenlinTip1);
		funcItemInfo.m_curValue = p1._0024MjC();
		int weaponEnhanceLevel = p2.WeaponEnhanceLevel;
		funcItemInfo.m_aimValue = ((weaponEnhanceLevel > funcItemInfo.m_curValue) ? weaponEnhanceLevel : funcItemInfo.m_curValue);
		ConfigDataCharacterEvaluateInfo characterEvaluateInfoById = CharacterUtil.GetCharacterEvaluateInfoById(p1._0024IJC());
		ConfigDataCharacterEvaluateInfo characterEvaluateInfoByJindan = GetCharacterEvaluateInfoByJindan(p1, p2);
		int p4 = 0;
		funcItemInfo.m_evaluateLv = CharacterUtil.GetCharacterEvaluateWeaponEnhance(p1._0024IJC(), characterEvaluateInfoById, ref p4);
		funcItemInfo.m_nextEvaluateLv = GetCharacterEvaluateWeaponEnhance(p1._0024IJC(), characterEvaluateInfoByJindan, funcItemInfo.m_aimValue);
		p3.Add(funcItemInfo);
	}

	public static ConfigDataCharacterEvaluateInfo GetCharacterEvaluateInfoByJindan(StaticActor p1, ConfigDataShenlinjindanInfo p2)
	{
		int p3 = ((p2.CharLevel > GameStaticVar.gamePlayer._0024wjD()) ? p2.CharLevel : GameStaticVar.gamePlayer._0024wjD());
		return GetCharacterEvaluateInfoById(p1._0024IJC(), p3);
	}

	public static void CreateEquipInfo(StaticActor p1, ConfigDataShenlinjindanInfo p2, List<FuncItemInfo> p3)
	{
		FuncItemInfo equipByType = GetEquipByType(p1, p2, CharacterEquipType.CharacterEquipType_Cuirass);
		p3.Add(equipByType);
		FuncItemInfo equipByType2 = GetEquipByType(p1, p2, CharacterEquipType.CharacterEquipType_Helmet);
		p3.Add(equipByType2);
		FuncItemInfo equipByType3 = GetEquipByType(p1, p2, CharacterEquipType.CharacterEquipType_Hangings);
		p3.Add(equipByType3);
		FuncItemInfo equipByType4 = GetEquipByType(p1, p2, CharacterEquipType.CharacterEquipType_Utensil);
		p3.Add(equipByType4);
	}

	public static FuncItemInfo GetEquipByType(StaticActor p1, ConfigDataShenlinjindanInfo p2, CharacterEquipType p3)
	{
		FuncItemInfo funcItemInfo = new FuncItemInfo(GameFunctionType.GameFunctionType_EquipEnhance);
		CharacterEquipInfo characterEquipInfo = p1._0024FMd(p3);
		CharacterUtil.GetConfEquipRarityInfo(characterEquipInfo);
		funcItemInfo.m_curValue = characterEquipInfo.Section;
		int equipEnhanceLevel = p2.EquipEnhanceLevel;
		funcItemInfo.m_aimValue = ((equipEnhanceLevel > funcItemInfo.m_curValue) ? equipEnhanceLevel : funcItemInfo.m_curValue);
		switch (p3)
		{
		case CharacterEquipType.CharacterEquipType_Cuirass:
			funcItemInfo.m_showNameStr = ConfigDataUtils._0024thb(StringTableId.StringTableId_ShenlinTipHead);
			break;
		case CharacterEquipType.CharacterEquipType_Hangings:
			funcItemInfo.m_showNameStr = ConfigDataUtils._0024thb(StringTableId.StringTableId_ShenlinTip4);
			break;
		case CharacterEquipType.CharacterEquipType_Helmet:
			funcItemInfo.m_showNameStr = ConfigDataUtils._0024thb(StringTableId.StringTableId_ShenlinTip5);
			break;
		default:
			funcItemInfo.m_showNameStr = ConfigDataUtils._0024thb(StringTableId.StringTableId_ShenlinTip6);
			break;
		}
		ConfigDataCharacterEvaluateInfo characterEvaluateInfoById = CharacterUtil.GetCharacterEvaluateInfoById(p1._0024IJC());
		int p4 = 0;
		funcItemInfo.m_evaluateLv = CharacterUtil.GetCharacterEvaluateEquipLv(p1._0024IJC(), characterEvaluateInfoById, ref p4);
		ConfigDataCharacterEvaluateInfo characterEvaluateInfoByJindan = GetCharacterEvaluateInfoByJindan(p1, p2);
		funcItemInfo.m_nextEvaluateLv = GetCharacterEvaluateEquipLv(p1._0024IJC(), characterEvaluateInfoByJindan, funcItemInfo.m_aimValue * 4);
		return funcItemInfo;
	}

	public static void CreateInnerInfo(StaticActor p1, ConfigDataShenlinjindanInfo p2, List<FuncItemInfo> p3)
	{
		FuncItemInfo funcItemInfo = new FuncItemInfo(GameFunctionType.GameFunctionType_InnerPower);
		funcItemInfo.m_showNameStr = ConfigDataUtils._0024thb(StringTableId.StringTableId_ShenlinTip2);
		funcItemInfo.m_curValue = p1._0024XMd(InnerPowerBranch.InnerPowerBranch_Main);
		int innerPowerMainLevel = p2.InnerPowerMainLevel;
		funcItemInfo.m_aimValue = ((innerPowerMainLevel > funcItemInfo.m_curValue) ? innerPowerMainLevel : funcItemInfo.m_curValue);
		ConfigDataCharacterEvaluateInfo characterEvaluateInfoById = CharacterUtil.GetCharacterEvaluateInfoById(p1._0024IJC());
		ConfigDataCharacterEvaluateInfo characterEvaluateInfoByJindan = GetCharacterEvaluateInfoByJindan(p1, p2);
		int p4 = 0;
		funcItemInfo.m_evaluateLv = CharacterUtil.GetCharacterInnerMain(p1._0024IJC(), characterEvaluateInfoById, ref p4);
		funcItemInfo.m_nextEvaluateLv = GetCharacterInnerMain(p1._0024IJC(), characterEvaluateInfoByJindan, funcItemInfo.m_aimValue);
		p3.Add(funcItemInfo);
	}

	public static void CreateStarInfo(StaticActor p1, ConfigDataShenlinjindanInfo p2, List<FuncItemInfo> p3)
	{
		FuncItemInfo info = new FuncItemInfo(GameFunctionType.GameFunctionType_CharacterStargazingUI);
		int charId = p1._0024IJC();
		ConfigDataCharacterStargazingInfo configDataCharacterStargazingInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingInfo(charId);
		if (configDataCharacterStargazingInfo == null)
		{
			Debug.LogError("In CreateStarInfo,confStarInfo is null~~~");
			return;
		}
		RepeatedField<int> stepKey = configDataCharacterStargazingInfo.StepKey;
		List<int> stargazingStarLevel = p2.StargazingStarLevel;
		RepeatedField<int> starStepKey = configDataCharacterStargazingInfo.StarStepKey;
		List<int> stargazingBigStarLevel = p2.StargazingBigStarLevel;
		List<CharacterStargazingStepInfo> arg = p1._0024cOC().ToList();
		List<CharacterStargazingStepInfo> arg2 = p1._0024dOC().ToList();
		ConfigDataCharacterEvaluateInfo cfg = CharacterUtil.GetCharacterEvaluateInfoById(p1._0024IJC());
		int curlv = 0;
		Action<List<int>, List<int>, List<CharacterStargazingStepInfo>, bool> action = (List<int> list, List<int> list2, List<CharacterStargazingStepInfo> list3, bool p4) =>
		{
			for (int i = 0; i < list.Count; i++)
			{
				int num = list.get_Item(i);
				if (num > 0)
				{
					int stepId = list2.get_Item(i);
					CharacterStargazingStepInfo characterStargazingStepInfo = list3.Find((CharacterStargazingStepInfo characterStargazingStepInfo2) => characterStargazingStepInfo2.StepId == stepId);
					if (characterStargazingStepInfo != null)
					{
						FuncItemInfo funcItemInfo = CreateItemInfo(p1, characterStargazingStepInfo, num, p4);
						funcItemInfo.m_evaluateLv = CharacterUtil.GetCharacterEvaluateDestinyLevel(charId, cfg, ref curlv);
						ConfigDataCharacterEvaluateInfo characterEvaluateInfoByJindan = GetCharacterEvaluateInfoByJindan(p1, p2);
						info.m_nextEvaluateLv = GetCharacterEvaluateDestinyLevel(p1._0024IJC(), characterEvaluateInfoByJindan, p2);
						p3.Add(funcItemInfo);
					}
				}
			}
		};
		action(stargazingStarLevel, stepKey, arg, arg4: false);
		action(stargazingBigStarLevel, starStepKey, arg2, arg4: true);
	}

	public static FuncItemInfo CreateItemInfo(StaticActor p1, CharacterStargazingStepInfo p2, int p3, bool p4 = false)
	{
		FuncItemInfo funcItemInfo = new FuncItemInfo(GameFunctionType.GameFunctionType_CharacterStargazingUI);
		string text = ((!p4) ? ConfigDataUtils._0024thb(StringTableId.StringTableId_ShenlinTip13) : ConfigDataUtils._0024thb(StringTableId.StringTableId_ShenlinTip7));
		funcItemInfo.m_showNameStr = text + ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(p2.StepId).Name;
		funcItemInfo.m_curValue = ((p2.Level >= 0) ? p2.Level : 0);
		funcItemInfo.m_aimValue = ((p3 > funcItemInfo.m_curValue) ? p3 : funcItemInfo.m_curValue);
		return funcItemInfo;
	}

	public static void CalculateExpMat(StaticActor p1, int p2, List<ItemInfo> p3)
	{
		int num = p1._0024WgC();
		int num2 = ((num < p2) ? GameStaticVar.gamePlayer._0024mvd(p1._0024IJC()) : 0);
		foreach (KeyValuePair<int, ConfigDataCharacterLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCharacterLevelInfo())
		{
			if (item.Value.ID > num && item.Value.ID < p2)
			{
				num2 += item.Value.Exp;
			}
		}
		Dictionary<int, ConfigDataItemInfo>.ValueCollection values = ConfigDataLoader.Instance.GetAllConfigDataItemInfo().Values;
		List<ConfigDataItemInfo> list = new List<ConfigDataItemInfo>();
		foreach (ConfigDataItemInfo item2 in values)
		{
			if (item2.FunType == ItemFunType.ItemFunType_AddCharacterExp)
			{
				list.Add(item2);
			}
		}
		ConfigDataItemInfo configDataItemInfo = list.get_Item(list.Count - 1);
		int num3 = configDataItemInfo.FunParams.get_Item(0);
		int num4 = num2 / num3;
		if (num2 % num3 > 0)
		{
			num4++;
		}
		if (num4 > 0)
		{
			ItemInfo itemInfo = new ItemInfo();
			itemInfo.Count = num4;
			itemInfo.ItemId = configDataItemInfo.ID;
			itemInfo.ItemType = configDataItemInfo.ItemType;
			p3.Insert(0, itemInfo);
		}
	}

	public static void CalculateWeaponMat(StaticActor p1, int p2, List<ItemInfo> p3)
	{
		for (int i = p1._0024MjC(); i < p2; i++)
		{
			foreach (ItemInfo item in p1._0024KNd(i))
			{
				p3.Add(item);
			}
		}
	}

	public static void CalculateEquipMat(StaticActor p1, int p2, CharacterEquipType p3, List<ItemInfo> p4)
	{
		int section = p1._0024FMd(p3).Section;
		int num = 0;
		for (int i = section; i < p2; i++)
		{
			ConfigDataCharacterEquipEnhanceInfo confEquipEnhanceInfoByIdAndType = CharacterUtil.GetConfEquipEnhanceInfoByIdAndType(p1._0024IJC(), p3, i);
			foreach (ItemInfo needItem in confEquipEnhanceInfoByIdAndType.NeedItems)
			{
				p4.Add(needItem);
			}
			num += confEquipEnhanceInfoByIdAndType.MoneyCost;
		}
		if (num > 0)
		{
			ItemInfo itemInfo = new ItemInfo();
			itemInfo.Count = num;
			itemInfo.ItemId = 1;
			itemInfo.ItemType = ItemType.ItemType_Currency;
			p4.Insert(0, itemInfo);
		}
	}

	public static void CalculateInnerMat(StaticActor p1, int p2, List<ItemInfo> p3)
	{
		int num = p1._0024IJC();
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(num);
		configDataInnerPowerInfo.GetMaxInnerPowerUnitLevel(InnerPowerBranch.InnerPowerBranch_Main);
		Dictionary<int, Dictionary<int, ConfigDataInnerPowerLearnNeedItemInfo>> charId2Infos = ConfigDataInnerPowerLearnNeedItemInfo.CharId2Infos;
		RepeatedField<int> mainUnits = configDataInnerPowerInfo.MainUnits;
		int num2 = p1._0024XMd(InnerPowerBranch.InnerPowerBranch_Main);
		for (int i = 0; i < mainUnits.Count; i++)
		{
			ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerUnitInfo(mainUnits.get_Item(i));
			if (i >= num2 && i < p2)
			{
				ConfigDataInnerPowerLearnNeedItemInfo configDataInnerPowerLearnNeedItemInfo = charId2Infos.get_Item(num).get_Item(configDataInnerPowerUnitInfo.NeedCharLevel);
				p3.AddRange(configDataInnerPowerLearnNeedItemInfo.MainNeedItems);
			}
		}
	}

	public static void CalculateDestinyMat(StaticActor p1, ConfigDataShenlinjindanInfo p2, List<ItemInfo> p3)
	{
		int p4 = p1._0024IJC();
		List<CharacterStargazingStepInfo> arg = p1._0024cOC().ToList();
		List<CharacterStargazingStepInfo> arg2 = p1._0024dOC().ToList();
		Action<List<int>, List<int>, List<CharacterStargazingStepInfo>> action = (List<int> list, List<int> list2, List<CharacterStargazingStepInfo> list3) =>
		{
			for (int i = 0; i < list.Count; i++)
			{
				int num = list.get_Item(i);
				if (num > 0)
				{
					int stepId = list2.get_Item(i);
					CharacterStargazingStepInfo characterStargazingStepInfo = list3.Find((CharacterStargazingStepInfo characterStargazingStepInfo2) => characterStargazingStepInfo2.StepId == stepId);
					if (characterStargazingStepInfo != null)
					{
						CalculateDestinyMat(p1, characterStargazingStepInfo, num, p3);
					}
				}
			}
		};
		ConfigDataCharacterStargazingInfo configDataCharacterStargazingInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingInfo(p4);
		RepeatedField<int> stepKey = configDataCharacterStargazingInfo.StepKey;
		List<int> stargazingStarLevel = p2.StargazingStarLevel;
		RepeatedField<int> starStepKey = configDataCharacterStargazingInfo.StarStepKey;
		List<int> stargazingBigStarLevel = p2.StargazingBigStarLevel;
		action(stargazingStarLevel, stepKey, arg);
		action(stargazingBigStarLevel, starStepKey, arg2);
	}

	public static void CalculateDestinyMat(StaticActor p1, CharacterStargazingStepInfo p2, int p3, List<ItemInfo> p4)
	{
		p1._0024IJC();
		ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(p2.StepId);
		int level = p2.Level;
		foreach (KeyValuePair<int, ConfigDataCharacterStargazingLevelInfo> item2 in ConfigDataLoader.Instance.GetCharacterStargazingAllLevelInfo(p2.StepId))
		{
			if (item2.Key > level && item2.Key <= p3)
			{
				p4.AddRange(item2.Value.Materials);
				int footprint = item2.Value.Footprint;
				if (footprint != 0)
				{
					ItemInfo item = new ItemInfo
					{
						Count = footprint,
						ItemId = 405000033,
						ItemType = ItemType.ItemType_SpecialItem
					};
					p4.Add(item);
				}
			}
		}
	}

	public static void SetELvState(Text p1, CharacterUtil.EvaluateLv p2)
	{
		switch (p2)
		{
		case CharacterUtil.EvaluateLv.A:
			p1.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_ShenlinTipA);
			break;
		case CharacterUtil.EvaluateLv.B:
			p1.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_ShenlinTipB);
			break;
		case CharacterUtil.EvaluateLv.C:
			p1.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_ShenlinTipC);
			break;
		default:
			p1.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_ShenlinTipD);
			break;
		}
	}

	public static ConfigDataShenlinjindanInfo GetLevelShenlinInfo(int p1, int p2 = 0)
	{
		foreach (KeyValuePair<int, ConfigDataShenlinjindanInfo> item in ConfigDataLoader.Instance.GetAllConfigDataShenlinjindanInfo())
		{
			if (item.Value.CharLevel == p1)
			{
				return item.Value;
			}
		}
		return null;
	}

	public static ConfigDataCharacterEvaluateInfo GetCharacterEvaluateInfoById(int p1, int p2)
	{
		foreach (KeyValuePair<int, ConfigDataCharacterEvaluateInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCharacterEvaluateInfo())
		{
			ConfigDataCharacterEvaluateInfo value = item.Value;
			if (p2 >= value.CharMinLevel && p2 <= value.CharMaxLevel)
			{
				return value;
			}
		}
		return null;
	}

	public static CharacterUtil.EvaluateLv GetCharacterEvaluateWeaponEnhance(int p1, ConfigDataCharacterEvaluateInfo p2, int p3)
	{
		if (p2 == null)
		{
			return CharacterUtil.EvaluateLv.D;
		}
		for (int i = 0; i < p2.WeaponEnhanceList.Count; i++)
		{
			if (p3 >= p2.WeaponEnhanceList.get_Item(i))
			{
				return (CharacterUtil.EvaluateLv)i;
			}
		}
		return CharacterUtil.EvaluateLv.D;
	}

	public static CharacterUtil.EvaluateLv GetCharacterEvaluateWeaponQuality(int p1, ConfigDataCharacterEvaluateInfo p2, Rarity p3, int p4)
	{
		if (p2 == null)
		{
			return CharacterUtil.EvaluateLv.D;
		}
		if (p3 >= Rarity.Rarity_SR)
		{
			for (int i = 0; i < p2.WeaponQuality.Count; i++)
			{
				if (p4 >= p2.WeaponQuality.get_Item(i))
				{
					return (CharacterUtil.EvaluateLv)i;
				}
			}
		}
		else
		{
			for (int j = 0; j < p2.WeaponQualityR.Count; j++)
			{
				if (p4 >= p2.WeaponQualityR.get_Item(j))
				{
					return (CharacterUtil.EvaluateLv)j;
				}
			}
		}
		return CharacterUtil.EvaluateLv.D;
	}

	public static CharacterUtil.EvaluateLv GetCharacterInnerMain(int p1, ConfigDataCharacterEvaluateInfo p2, int p3)
	{
		if (p2 == null)
		{
			return CharacterUtil.EvaluateLv.D;
		}
		for (int i = 0; i < p2.InnerMainBranch.Count; i++)
		{
			if (p3 >= p2.InnerMainBranch.get_Item(i))
			{
				return (CharacterUtil.EvaluateLv)i;
			}
		}
		return CharacterUtil.EvaluateLv.D;
	}

	public static CharacterUtil.EvaluateLv GetCharacterEvaluateEquipLv(int p1, ConfigDataCharacterEvaluateInfo p2, int p3)
	{
		if (p2 == null)
		{
			return CharacterUtil.EvaluateLv.D;
		}
		for (int i = 0; i < p2.EquipLevel.Count; i++)
		{
			if (p3 >= p2.EquipLevel.get_Item(i))
			{
				return (CharacterUtil.EvaluateLv)i;
			}
		}
		return CharacterUtil.EvaluateLv.D;
	}

	public static CharacterUtil.EvaluateLv GetCharacterEvaluateDestinyLevel(int p1, ConfigDataCharacterEvaluateInfo p2, ConfigDataShenlinjindanInfo p3)
	{
		if (p2 == null)
		{
			return CharacterUtil.EvaluateLv.D;
		}
		int num = 0;
		foreach (int item in p3.StargazingStarLevel)
		{
			num += Math.Max(0, item);
		}
		for (int i = 0; i < p2.DestinyLevel.Count; i++)
		{
			if (num >= p2.DestinyLevel.get_Item(i))
			{
				return (CharacterUtil.EvaluateLv)i;
			}
		}
		return CharacterUtil.EvaluateLv.D;
	}
}
