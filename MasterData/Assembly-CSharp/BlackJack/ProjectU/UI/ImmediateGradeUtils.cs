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
	public static bool IsSpeicalChar(int _1, int _1)
	{
		ConfigDataShenlinjindanInfo configDataShenlinjindanInfo = ConfigDataLoader.Instance.GetConfigDataShenlinjindanInfo(_1);
		if (configDataShenlinjindanInfo == null)
		{
			return false;
		}
		if (configDataShenlinjindanInfo.IsCommon())
		{
			foreach (BagItem item in GameStaticVar.gamePlayer._0024LcD<BagItem>(ItemType.ItemType_Shenlinjindan))
			{
				ConfigDataShenlinjindanInfo configDataShenlinjindanInfo2 = ConfigDataLoader.Instance.GetConfigDataShenlinjindanInfo(item.m_itemId);
				if (configDataShenlinjindanInfo2 != null && configDataShenlinjindanInfo2.IsSpecificForCharacter(_1))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static void GetFunItemInfos(StaticActor _1, ConfigDataShenlinjindanInfo _1, List<FuncItemInfo> _1)
	{
		CreateLvItemInfo(_1, _1.CharLevel, _1);
		CreateWeaponInfo(_1, _1, _1);
		CreateEquipInfo(_1, _1, _1);
		CreateInnerInfo(_1, _1, _1);
		CreateStarInfo(_1, _1, _1);
	}

	public static void CreateLvItemInfo(StaticActor _1, int _1, List<FuncItemInfo> _1)
	{
		FuncItemInfo funcItemInfo = new FuncItemInfo(GameFunctionType.GameFunctionType_CharacterAddExpLevelUP);
		funcItemInfo.m_showNameStr = ConfigDataUtils._0024KGb(StringTableId.StringTableId_ShenlinTip11);
		funcItemInfo.m_curValue = _1._0024fbC();
		funcItemInfo.m_aimValue = ((_1 > _1._0024fbC()) ? _1 : _1._0024fbC());
		funcItemInfo.m_showEvaluateLv = false;
		_1.Add(funcItemInfo);
	}

	public static void CreateWeaponInfo(StaticActor _1, ConfigDataShenlinjindanInfo _1, List<FuncItemInfo> _1)
	{
		FuncItemInfo funcItemInfo = new FuncItemInfo(GameFunctionType.GameFunctionType_WeaponEnhance);
		funcItemInfo.m_showNameStr = ConfigDataUtils._0024KGb(StringTableId.StringTableId_ShenlinTip1);
		funcItemInfo.m_curValue = _1._0024vDC();
		int weaponEnhanceLevel = _1.WeaponEnhanceLevel;
		funcItemInfo.m_aimValue = ((weaponEnhanceLevel > funcItemInfo.m_curValue) ? weaponEnhanceLevel : funcItemInfo.m_curValue);
		ConfigDataCharacterEvaluateInfo characterEvaluateInfoById = CharacterUtil.GetCharacterEvaluateInfoById(_1._0024QeC());
		ConfigDataCharacterEvaluateInfo characterEvaluateInfoByJindan = GetCharacterEvaluateInfoByJindan(_1, _1);
		int _2 = 0;
		funcItemInfo.m_evaluateLv = CharacterUtil.GetCharacterEvaluateWeaponEnhance(_1._0024QeC(), characterEvaluateInfoById, ref _2);
		funcItemInfo.m_nextEvaluateLv = GetCharacterEvaluateWeaponEnhance(_1._0024QeC(), characterEvaluateInfoByJindan, funcItemInfo.m_aimValue);
		_1.Add(funcItemInfo);
	}

	public static ConfigDataCharacterEvaluateInfo GetCharacterEvaluateInfoByJindan(StaticActor _1, ConfigDataShenlinjindanInfo _1)
	{
		int num = ((_1.CharLevel > GameStaticVar.gamePlayer._0024VdD()) ? _1.CharLevel : GameStaticVar.gamePlayer._0024VdD());
		return GetCharacterEvaluateInfoById(_1._0024QeC(), num);
	}

	public static void CreateEquipInfo(StaticActor _1, ConfigDataShenlinjindanInfo _1, List<FuncItemInfo> _1)
	{
		FuncItemInfo equipByType = GetEquipByType(_1, _1, CharacterEquipType.CharacterEquipType_Cuirass);
		_1.Add(equipByType);
		FuncItemInfo equipByType2 = GetEquipByType(_1, _1, CharacterEquipType.CharacterEquipType_Helmet);
		_1.Add(equipByType2);
		FuncItemInfo equipByType3 = GetEquipByType(_1, _1, CharacterEquipType.CharacterEquipType_Hangings);
		_1.Add(equipByType3);
		FuncItemInfo equipByType4 = GetEquipByType(_1, _1, CharacterEquipType.CharacterEquipType_Utensil);
		_1.Add(equipByType4);
	}

	public static FuncItemInfo GetEquipByType(StaticActor _1, ConfigDataShenlinjindanInfo _1, CharacterEquipType _1)
	{
		FuncItemInfo funcItemInfo = new FuncItemInfo(GameFunctionType.GameFunctionType_EquipEnhance);
		CharacterEquipInfo characterEquipInfo = _1._0024bhd(_1);
		CharacterUtil.GetConfEquipRarityInfo(characterEquipInfo);
		funcItemInfo.m_curValue = characterEquipInfo.Section;
		int equipEnhanceLevel = _1.EquipEnhanceLevel;
		funcItemInfo.m_aimValue = ((equipEnhanceLevel > funcItemInfo.m_curValue) ? equipEnhanceLevel : funcItemInfo.m_curValue);
		switch (_1)
		{
		case CharacterEquipType.CharacterEquipType_Cuirass:
			funcItemInfo.m_showNameStr = ConfigDataUtils._0024KGb(StringTableId.StringTableId_ShenlinTipHead);
			break;
		case CharacterEquipType.CharacterEquipType_Hangings:
			funcItemInfo.m_showNameStr = ConfigDataUtils._0024KGb(StringTableId.StringTableId_ShenlinTip4);
			break;
		case CharacterEquipType.CharacterEquipType_Helmet:
			funcItemInfo.m_showNameStr = ConfigDataUtils._0024KGb(StringTableId.StringTableId_ShenlinTip5);
			break;
		default:
			funcItemInfo.m_showNameStr = ConfigDataUtils._0024KGb(StringTableId.StringTableId_ShenlinTip6);
			break;
		}
		ConfigDataCharacterEvaluateInfo characterEvaluateInfoById = CharacterUtil.GetCharacterEvaluateInfoById(_1._0024QeC());
		int _2 = 0;
		funcItemInfo.m_evaluateLv = CharacterUtil.GetCharacterEvaluateEquipLv(_1._0024QeC(), characterEvaluateInfoById, ref _2);
		ConfigDataCharacterEvaluateInfo characterEvaluateInfoByJindan = GetCharacterEvaluateInfoByJindan(_1, _1);
		funcItemInfo.m_nextEvaluateLv = GetCharacterEvaluateEquipLv(_1._0024QeC(), characterEvaluateInfoByJindan, funcItemInfo.m_aimValue * 4);
		return funcItemInfo;
	}

	public static void CreateInnerInfo(StaticActor _1, ConfigDataShenlinjindanInfo _1, List<FuncItemInfo> _1)
	{
		FuncItemInfo funcItemInfo = new FuncItemInfo(GameFunctionType.GameFunctionType_InnerPower);
		funcItemInfo.m_showNameStr = ConfigDataUtils._0024KGb(StringTableId.StringTableId_ShenlinTip2);
		funcItemInfo.m_curValue = _1._0024thd(InnerPowerBranch.InnerPowerBranch_Main);
		int innerPowerMainLevel = _1.InnerPowerMainLevel;
		funcItemInfo.m_aimValue = ((innerPowerMainLevel > funcItemInfo.m_curValue) ? innerPowerMainLevel : funcItemInfo.m_curValue);
		ConfigDataCharacterEvaluateInfo characterEvaluateInfoById = CharacterUtil.GetCharacterEvaluateInfoById(_1._0024QeC());
		ConfigDataCharacterEvaluateInfo characterEvaluateInfoByJindan = GetCharacterEvaluateInfoByJindan(_1, _1);
		int _2 = 0;
		funcItemInfo.m_evaluateLv = CharacterUtil.GetCharacterInnerMain(_1._0024QeC(), characterEvaluateInfoById, ref _2);
		funcItemInfo.m_nextEvaluateLv = GetCharacterInnerMain(_1._0024QeC(), characterEvaluateInfoByJindan, funcItemInfo.m_aimValue);
		_1.Add(funcItemInfo);
	}

	public static void CreateStarInfo(StaticActor _1, ConfigDataShenlinjindanInfo _1, List<FuncItemInfo> _1)
	{
		FuncItemInfo info = new FuncItemInfo(GameFunctionType.GameFunctionType_CharacterStargazingUI);
		int charId = _1._0024QeC();
		ConfigDataCharacterStargazingInfo configDataCharacterStargazingInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingInfo(charId);
		if (configDataCharacterStargazingInfo == null)
		{
			Debug.LogError("In CreateStarInfo,confStarInfo is null~~~");
			return;
		}
		RepeatedField<int> stepKey = configDataCharacterStargazingInfo.StepKey;
		List<int> stargazingStarLevel = _1.StargazingStarLevel;
		RepeatedField<int> starStepKey = configDataCharacterStargazingInfo.StarStepKey;
		List<int> stargazingBigStarLevel = _1.StargazingBigStarLevel;
		List<CharacterStargazingStepInfo> arg = _1._0024hjC().ToList();
		List<CharacterStargazingStepInfo> arg2 = _1._0024ijC().ToList();
		ConfigDataCharacterEvaluateInfo cfg = CharacterUtil.GetCharacterEvaluateInfoById(_1._0024QeC());
		int curlv = 0;
		Action<List<int>, List<int>, List<CharacterStargazingStepInfo>, bool> action = (List<int> list, List<int> list2, List<CharacterStargazingStepInfo> list3, bool flag) =>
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
						FuncItemInfo funcItemInfo = CreateItemInfo(_1, characterStargazingStepInfo, num, flag);
						funcItemInfo.m_evaluateLv = CharacterUtil.GetCharacterEvaluateDestinyLevel(charId, cfg, ref curlv);
						ConfigDataCharacterEvaluateInfo characterEvaluateInfoByJindan = GetCharacterEvaluateInfoByJindan(_1, _1);
						info.m_nextEvaluateLv = GetCharacterEvaluateDestinyLevel(_1._0024QeC(), characterEvaluateInfoByJindan, _1);
						_1.Add(funcItemInfo);
					}
				}
			}
		};
		action(stargazingStarLevel, stepKey, arg, arg4: false);
		action(stargazingBigStarLevel, starStepKey, arg2, arg4: true);
	}

	public static FuncItemInfo CreateItemInfo(StaticActor _1, CharacterStargazingStepInfo _1, int _1, bool _1 = false)
	{
		FuncItemInfo funcItemInfo = new FuncItemInfo(GameFunctionType.GameFunctionType_CharacterStargazingUI);
		string text = ((!_1) ? ConfigDataUtils._0024KGb(StringTableId.StringTableId_ShenlinTip13) : ConfigDataUtils._0024KGb(StringTableId.StringTableId_ShenlinTip7));
		funcItemInfo.m_showNameStr = text + ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(_1.StepId).Name;
		funcItemInfo.m_curValue = ((_1.Level >= 0) ? _1.Level : 0);
		funcItemInfo.m_aimValue = ((_1 > funcItemInfo.m_curValue) ? _1 : funcItemInfo.m_curValue);
		return funcItemInfo;
	}

	public static void CalculateExpMat(StaticActor _1, int _1, List<ItemInfo> _1)
	{
		int num = _1._0024fbC();
		int num2 = ((num < _1) ? GameStaticVar.gamePlayer._0024gPd(_1._0024QeC()) : 0);
		foreach (KeyValuePair<int, ConfigDataCharacterLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCharacterLevelInfo())
		{
			if (item.Value.ID > num && item.Value.ID < _1)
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
			_1.Insert(0, itemInfo);
		}
	}

	public static void CalculateWeaponMat(StaticActor _1, int _1, List<ItemInfo> _1)
	{
		for (int i = _1._0024vDC(); i < _1; i++)
		{
			foreach (ItemInfo item in _1._0024gid(i))
			{
				_1.Add(item);
			}
		}
	}

	public static void CalculateEquipMat(StaticActor _1, int _1, CharacterEquipType _1, List<ItemInfo> _1)
	{
		int section = _1._0024bhd(_1).Section;
		int num = 0;
		for (int i = section; i < _1; i++)
		{
			ConfigDataCharacterEquipEnhanceInfo confEquipEnhanceInfoByIdAndType = CharacterUtil.GetConfEquipEnhanceInfoByIdAndType(_1._0024QeC(), _1, i);
			foreach (ItemInfo needItem in confEquipEnhanceInfoByIdAndType.NeedItems)
			{
				_1.Add(needItem);
			}
			num += confEquipEnhanceInfoByIdAndType.MoneyCost;
		}
		if (num > 0)
		{
			ItemInfo itemInfo = new ItemInfo();
			itemInfo.Count = num;
			itemInfo.ItemId = 1;
			itemInfo.ItemType = ItemType.ItemType_Currency;
			_1.Insert(0, itemInfo);
		}
	}

	public static void CalculateInnerMat(StaticActor _1, int _1, List<ItemInfo> _1)
	{
		int num = _1._0024QeC();
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(num);
		configDataInnerPowerInfo.GetMaxInnerPowerUnitLevel(InnerPowerBranch.InnerPowerBranch_Main);
		Dictionary<int, Dictionary<int, ConfigDataInnerPowerLearnNeedItemInfo>> charId2Infos = ConfigDataInnerPowerLearnNeedItemInfo.CharId2Infos;
		RepeatedField<int> mainUnits = configDataInnerPowerInfo.MainUnits;
		int num2 = _1._0024thd(InnerPowerBranch.InnerPowerBranch_Main);
		for (int i = 0; i < mainUnits.Count; i++)
		{
			ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerUnitInfo(mainUnits.get_Item(i));
			if (i >= num2 && i < _1)
			{
				ConfigDataInnerPowerLearnNeedItemInfo configDataInnerPowerLearnNeedItemInfo = charId2Infos.get_Item(num).get_Item(configDataInnerPowerUnitInfo.NeedCharLevel);
				_1.AddRange(configDataInnerPowerLearnNeedItemInfo.MainNeedItems);
			}
		}
	}

	public static void CalculateDestinyMat(StaticActor _1, ConfigDataShenlinjindanInfo _1, List<ItemInfo> _1)
	{
		int num = _1._0024QeC();
		List<CharacterStargazingStepInfo> arg = _1._0024hjC().ToList();
		List<CharacterStargazingStepInfo> arg2 = _1._0024ijC().ToList();
		Action<List<int>, List<int>, List<CharacterStargazingStepInfo>> action = (List<int> list, List<int> list2, List<CharacterStargazingStepInfo> list3) =>
		{
			for (int i = 0; i < list.Count; i++)
			{
				int num2 = list.get_Item(i);
				if (num2 > 0)
				{
					int stepId = list2.get_Item(i);
					CharacterStargazingStepInfo characterStargazingStepInfo = list3.Find((CharacterStargazingStepInfo characterStargazingStepInfo2) => characterStargazingStepInfo2.StepId == stepId);
					if (characterStargazingStepInfo != null)
					{
						CalculateDestinyMat(_1, characterStargazingStepInfo, num2, _1);
					}
				}
			}
		};
		ConfigDataCharacterStargazingInfo configDataCharacterStargazingInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingInfo(num);
		RepeatedField<int> stepKey = configDataCharacterStargazingInfo.StepKey;
		List<int> stargazingStarLevel = _1.StargazingStarLevel;
		RepeatedField<int> starStepKey = configDataCharacterStargazingInfo.StarStepKey;
		List<int> stargazingBigStarLevel = _1.StargazingBigStarLevel;
		action(stargazingStarLevel, stepKey, arg);
		action(stargazingBigStarLevel, starStepKey, arg2);
	}

	public static void CalculateDestinyMat(StaticActor _1, CharacterStargazingStepInfo _1, int _1, List<ItemInfo> _1)
	{
		_1._0024QeC();
		ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(_1.StepId);
		int level = _1.Level;
		foreach (KeyValuePair<int, ConfigDataCharacterStargazingLevelInfo> item2 in ConfigDataLoader.Instance.GetCharacterStargazingAllLevelInfo(_1.StepId))
		{
			if (item2.Key > level && item2.Key <= _1)
			{
				_1.AddRange(item2.Value.Materials);
				int footprint = item2.Value.Footprint;
				if (footprint != 0)
				{
					ItemInfo item = new ItemInfo
					{
						Count = footprint,
						ItemId = 405000033,
						ItemType = ItemType.ItemType_SpecialItem
					};
					_1.Add(item);
				}
			}
		}
	}

	public static void SetELvState(Text _1, CharacterUtil.EvaluateLv _1)
	{
		switch (_1)
		{
		case CharacterUtil.EvaluateLv.A:
			_1.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_ShenlinTipA);
			break;
		case CharacterUtil.EvaluateLv.B:
			_1.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_ShenlinTipB);
			break;
		case CharacterUtil.EvaluateLv.C:
			_1.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_ShenlinTipC);
			break;
		default:
			_1.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_ShenlinTipD);
			break;
		}
	}

	public static ConfigDataShenlinjindanInfo GetLevelShenlinInfo(int _1, int _1 = 0)
	{
		foreach (KeyValuePair<int, ConfigDataShenlinjindanInfo> item in ConfigDataLoader.Instance.GetAllConfigDataShenlinjindanInfo())
		{
			if (item.Value.CharLevel == _1)
			{
				return item.Value;
			}
		}
		return null;
	}

	public static ConfigDataCharacterEvaluateInfo GetCharacterEvaluateInfoById(int _1, int _1)
	{
		foreach (KeyValuePair<int, ConfigDataCharacterEvaluateInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCharacterEvaluateInfo())
		{
			ConfigDataCharacterEvaluateInfo value = item.Value;
			if (_1 >= value.CharMinLevel && _1 <= value.CharMaxLevel)
			{
				return value;
			}
		}
		return null;
	}

	public static CharacterUtil.EvaluateLv GetCharacterEvaluateWeaponEnhance(int _1, ConfigDataCharacterEvaluateInfo _1, int _1)
	{
		if (_1 == null)
		{
			return CharacterUtil.EvaluateLv.D;
		}
		for (int i = 0; i < _1.WeaponEnhanceList.Count; i++)
		{
			if (_1 >= _1.WeaponEnhanceList.get_Item(i))
			{
				return (CharacterUtil.EvaluateLv)i;
			}
		}
		return CharacterUtil.EvaluateLv.D;
	}

	public static CharacterUtil.EvaluateLv GetCharacterEvaluateWeaponQuality(int _1, ConfigDataCharacterEvaluateInfo _1, Rarity _1, int _1)
	{
		if (_1 == null)
		{
			return CharacterUtil.EvaluateLv.D;
		}
		if (_1 >= Rarity.Rarity_SR)
		{
			for (int i = 0; i < _1.WeaponQuality.Count; i++)
			{
				if (_1 >= _1.WeaponQuality.get_Item(i))
				{
					return (CharacterUtil.EvaluateLv)i;
				}
			}
		}
		else
		{
			for (int j = 0; j < _1.WeaponQualityR.Count; j++)
			{
				if (_1 >= _1.WeaponQualityR.get_Item(j))
				{
					return (CharacterUtil.EvaluateLv)j;
				}
			}
		}
		return CharacterUtil.EvaluateLv.D;
	}

	public static CharacterUtil.EvaluateLv GetCharacterInnerMain(int _1, ConfigDataCharacterEvaluateInfo _1, int _1)
	{
		if (_1 == null)
		{
			return CharacterUtil.EvaluateLv.D;
		}
		for (int i = 0; i < _1.InnerMainBranch.Count; i++)
		{
			if (_1 >= _1.InnerMainBranch.get_Item(i))
			{
				return (CharacterUtil.EvaluateLv)i;
			}
		}
		return CharacterUtil.EvaluateLv.D;
	}

	public static CharacterUtil.EvaluateLv GetCharacterEvaluateEquipLv(int _1, ConfigDataCharacterEvaluateInfo _1, int _1)
	{
		if (_1 == null)
		{
			return CharacterUtil.EvaluateLv.D;
		}
		for (int i = 0; i < _1.EquipLevel.Count; i++)
		{
			if (_1 >= _1.EquipLevel.get_Item(i))
			{
				return (CharacterUtil.EvaluateLv)i;
			}
		}
		return CharacterUtil.EvaluateLv.D;
	}

	public static CharacterUtil.EvaluateLv GetCharacterEvaluateDestinyLevel(int _1, ConfigDataCharacterEvaluateInfo _1, ConfigDataShenlinjindanInfo _1)
	{
		if (_1 == null)
		{
			return CharacterUtil.EvaluateLv.D;
		}
		int num = 0;
		foreach (int item in _1.StargazingStarLevel)
		{
			num += Math.Max(0, item);
		}
		for (int i = 0; i < _1.DestinyLevel.Count; i++)
		{
			if (num >= _1.DestinyLevel.get_Item(i))
			{
				return (CharacterUtil.EvaluateLv)i;
			}
		}
		return CharacterUtil.EvaluateLv.D;
	}
}
