using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

internal static class TaiWuXiShuaiViewDataUtility
{
	public const string SingEventName = "EFT_Scene_LianDong_TWHJ_QuanChang";

	public const string RtpcPitchName = "RTPC_EFT_TWHJ_Pitch";

	public const string RtpcVolumeName = "RTPC_EFT_TWHJ_Volume";

	public static int GetCricketSellPrice(TaiWuXiShuaiCricketInfo _1)
	{
		if (_1 == null)
		{
			return 0;
		}
		if (_1.CricketType == TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Normal)
		{
			ConfigDataTaiWuXiShuaiCricketNormalColorInfo configDataTaiWuXiShuaiCricketNormalColorInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCricketNormalColorInfo(_1.ColorId);
			ConfigDataTaiWuXiShuaiCricketPartInfo configDataTaiWuXiShuaiCricketPartInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCricketPartInfo(_1.PartId);
			return Math.Max(0, (configDataTaiWuXiShuaiCricketNormalColorInfo?.SellPrice ?? 0) + (configDataTaiWuXiShuaiCricketPartInfo?.SellPriceAdd ?? 0));
		}
		if (_1.CricketType == TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_TrueColor)
		{
			ConfigDataTaiWuXiShuaiTrueColorCricketInfo configDataTaiWuXiShuaiTrueColorCricketInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiTrueColorCricketInfo(_1.SpecialId);
			if (configDataTaiWuXiShuaiTrueColorCricketInfo != null)
			{
				return Math.Max(0, configDataTaiWuXiShuaiTrueColorCricketInfo.SellPrice);
			}
			return 0;
		}
		ConfigDataTaiWuXiShuaiRareCricketInfo configDataTaiWuXiShuaiRareCricketInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiRareCricketInfo(_1.SpecialId);
		if (configDataTaiWuXiShuaiRareCricketInfo != null)
		{
			return Math.Max(0, configDataTaiWuXiShuaiRareCricketInfo.SellPrice);
		}
		return 0;
	}

	public static int GetCurrencyCount(int _1)
	{
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(_1);
		if (configDataTaiWuXiShuaiEntryInfo == null || configDataTaiWuXiShuaiEntryInfo.CurrencyItemId <= 0)
		{
			return 0;
		}
		return GameStaticVar.gamePlayer._0024MOd(configDataTaiWuXiShuaiEntryInfo.CurrencyItemId, ItemType.ItemType_Item);
	}

	public static int GetToolCount(int _1, int _1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = GameStaticVar.gamePlayer._0024cZD(_1);
		if (taiWuXiShuaiEntryInfo?.ToolInfos == null)
		{
			return 0;
		}
		if (!taiWuXiShuaiEntryInfo.ToolInfos.TryGetValue(_1, out var value))
		{
			return 0;
		}
		return value;
	}

	public static List<ConfigDataTaiWuXiShuaiToolInfo> GetToolConfigs()
	{
		return ConfigDataLoader.Instance.GetAllConfigDataTaiWuXiShuaiToolInfo().Values.OrderBy((ConfigDataTaiWuXiShuaiToolInfo configDataTaiWuXiShuaiToolInfo) => configDataTaiWuXiShuaiToolInfo.ID).ToList();
	}

	public static bool IsMainMapNodeVisible(TaiWuXiShuaiMainNodeViewData _1)
	{
		if (_1 == null)
		{
			return false;
		}
		TaiWuXiShuaiMainNodeDisplayState displayState = _1.GetDisplayState();
		if (displayState == TaiWuXiShuaiMainNodeDisplayState.Locked)
		{
			return false;
		}
		if (_1.NodeType == TaiWuXiShuaiNodeType.TaiWuXiShuaiNodeType_Treasure)
		{
			return displayState != TaiWuXiShuaiMainNodeDisplayState.Completed;
		}
		return true;
	}

	public static bool IsHandbookUnlocked(int _1)
	{
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(_1);
		if (configDataTaiWuXiShuaiEntryInfo == null)
		{
			return false;
		}
		if (configDataTaiWuXiShuaiEntryInfo.HandbookButtonUnlockConditionList.Count == 0)
		{
			return true;
		}
		int _2;
		return GameStaticVar.gamePlayer._0024kkD(configDataTaiWuXiShuaiEntryInfo.HandbookButtonUnlockConditionList, out _2);
	}

	public static bool IsJarUnlocked(int _1)
	{
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(_1);
		if (configDataTaiWuXiShuaiEntryInfo == null)
		{
			return false;
		}
		if (configDataTaiWuXiShuaiEntryInfo.CricketJarButtonUnlockConditionList.Count == 0)
		{
			return true;
		}
		int _2;
		return GameStaticVar.gamePlayer._0024kkD(configDataTaiWuXiShuaiEntryInfo.CricketJarButtonUnlockConditionList, out _2);
	}

	public static int GetToolBuyMaxCount(int _1, ConfigDataTaiWuXiShuaiToolInfo _1)
	{
		if (_1 == null)
		{
			return 0;
		}
		if (_1.CostItemCount <= 0)
		{
			return 99;
		}
		return Math.Max(0, Math.Min(99, GetCurrencyCount(_1) / _1.CostItemCount));
	}

	public static ConfigDataTaiWuXiShuaiIdentifyInfo FindIdentifyConfig(TaiWuXiShuaiCricketInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return (from configDataTaiWuXiShuaiIdentifyInfo in ConfigDataLoader.Instance.GetAllConfigDataTaiWuXiShuaiIdentifyInfo().Values
			where configDataTaiWuXiShuaiIdentifyInfo.SourceGrade == _1.Grade
			orderby configDataTaiWuXiShuaiIdentifyInfo.ID
			select configDataTaiWuXiShuaiIdentifyInfo).FirstOrDefault();
	}

	public static bool CanCricketIdentifyByConfig(TaiWuXiShuaiCricketInfo _1)
	{
		if (_1 != null && _1.CricketType == TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Normal && !_1.Identified)
		{
			return FindIdentifyConfig(_1) != null;
		}
		return false;
	}

	public static int GetCatchNodeRemainCount(int _1, int _1)
	{
		ConfigDataTaiWuXiShuaiCatchNodeInfo configDataTaiWuXiShuaiCatchNodeInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCatchNodeInfo(_1);
		if (configDataTaiWuXiShuaiCatchNodeInfo == null)
		{
			return 0;
		}
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = GameStaticVar.gamePlayer._0024cZD(_1);
		TaiWuXiShuaiCatchNodeState value = null;
		if (taiWuXiShuaiEntryInfo?.CatchNodeStates != null)
		{
			taiWuXiShuaiEntryInfo.CatchNodeStates.TryGetValue(_1, out value);
		}
		int num = value?.CurrentCount ?? configDataTaiWuXiShuaiCatchNodeInfo.InitialCatchCount;
		int num2 = Math.Max(0, configDataTaiWuXiShuaiCatchNodeInfo.MaxCatchCount);
		if (configDataTaiWuXiShuaiCatchNodeInfo.RecoverIntervalOverrideSec > 0 && value != null && value.LastRecoverTime > 0 && num < num2)
		{
			long num3 = GameStaticVar.gamePlayer._0024sXd();
			long num4 = Math.Max(0L, num3 - value.LastRecoverTime) / configDataTaiWuXiShuaiCatchNodeInfo.RecoverIntervalOverrideSec;
			num += (int)num4;
		}
		return Math.Max(0, Math.Min(num2, num));
	}

	public static List<TaiWuXiShuaiMainNodeViewData> BuildMainNodeViewData(int _1, int _1)
	{
		ConfigDataTaiWuXiShuaiMapInfo configDataTaiWuXiShuaiMapInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiMapInfo(_1);
		List<TaiWuXiShuaiMainNodeViewData> list = new List<TaiWuXiShuaiMainNodeViewData>();
		if (configDataTaiWuXiShuaiMapInfo == null)
		{
			return list;
		}
		foreach (int catchNodeId in configDataTaiWuXiShuaiMapInfo.CatchNodeIds)
		{
			ConfigDataTaiWuXiShuaiNodeInfo configDataTaiWuXiShuaiNodeInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiNodeInfo(catchNodeId);
			ConfigDataTaiWuXiShuaiCatchNodeInfo configDataTaiWuXiShuaiCatchNodeInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCatchNodeInfo(catchNodeId);
			if (configDataTaiWuXiShuaiNodeInfo != null && configDataTaiWuXiShuaiNodeInfo.NodeType == TaiWuXiShuaiNodeType.TaiWuXiShuaiNodeType_Catch && configDataTaiWuXiShuaiCatchNodeInfo != null)
			{
				list.Add(new TaiWuXiShuaiMainNodeViewData(_1, _1, catchNodeId, configDataTaiWuXiShuaiNodeInfo.NodeType));
			}
		}
		foreach (int otherNodeId in configDataTaiWuXiShuaiMapInfo.OtherNodeIds)
		{
			ConfigDataTaiWuXiShuaiNodeInfo configDataTaiWuXiShuaiNodeInfo2 = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiNodeInfo(otherNodeId);
			if (configDataTaiWuXiShuaiNodeInfo2 != null && (configDataTaiWuXiShuaiNodeInfo2.NodeType != TaiWuXiShuaiNodeType.TaiWuXiShuaiNodeType_Master || ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiMasterNodeInfo(otherNodeId) != null) && (configDataTaiWuXiShuaiNodeInfo2.NodeType != TaiWuXiShuaiNodeType.TaiWuXiShuaiNodeType_Treasure || ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiTreasureNodeInfo(otherNodeId) != null) && (configDataTaiWuXiShuaiNodeInfo2.NodeType == TaiWuXiShuaiNodeType.TaiWuXiShuaiNodeType_Master || configDataTaiWuXiShuaiNodeInfo2.NodeType == TaiWuXiShuaiNodeType.TaiWuXiShuaiNodeType_Treasure))
			{
				list.Add(new TaiWuXiShuaiMainNodeViewData(_1, _1, otherNodeId, configDataTaiWuXiShuaiNodeInfo2.NodeType));
			}
		}
		return list;
	}

	public static int GetLinkageMapClientId(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiMapInfo(_1)?.LinkageMapClientId ?? 0;
	}

	public static TaiWuXiShuaiBattleCricketSnapshot BuildBattleCricketSnapshot(TaiWuXSBattleCricketInfo _1)
	{
		if (!TaiWuXiShuaiHelper.Instance._0024Qhc(_1, out var _2, out var _))
		{
			return null;
		}
		return BuildBattleCricketSnapshot(_2);
	}

	public static bool TryBuildDisplayBattleCore(TaiWuXiShuaiCricketInfo _1, out TaiWuXiShuaiBattleCore _1)
	{
		_1 = default;
		if (!TaiWuXiShuaiHelper.Instance._0024qhc(_1, out var _2, out var _) || _2 == null)
		{
			return false;
		}
		_1 = _2.Core;
		return true;
	}

	private static TaiWuXiShuaiBattleCricketSnapshot BuildBattleCricketSnapshot(TaiWuXiShuaiBattleCricketRuntimeInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new TaiWuXiShuaiBattleCricketSnapshot
		{
			RuntimeId = _1.RuntimeId,
			CricketUid = _1.CricketUid,
			CricketType = _1.CricketType,
			ColorId = _1.ColorId,
			PartId = _1.PartId,
			SpecialId = _1.SpecialId,
			Grade = _1.Core.Grade,
			SkillType = _1.SkillType,
			IsTrash = _1.IsTrash,
			Core = _1.Core,
			Injury = _1.Injury,
			MaxHp = _1.Core.Hp,
			MaxSp = _1.Core.Sp,
			InitialHp = _1.Hp,
			InitialSp = _1.Sp,
			InitialDurability = _1.Durability,
			MaxDurability = _1.MaxDurability,
			DurabilityInjury = _1.DurabilityInjury,
			Name = string.Empty,
			Icon = string.Empty
		};
	}

	public static List<TaiWuXiShuaiBattleCricketSnapshot> BuildBattleCricketSnapshots(ConfigDataTaiWuXiShuaiMasterNodeInfo _1)
	{
		List<TaiWuXiShuaiBattleCricketSnapshot> list = new List<TaiWuXiShuaiBattleCricketSnapshot>();
		if (_1 == null || _1.BattleCrickets == null)
		{
			return list;
		}
		foreach (TaiWuXSBattleCricketInfo battleCricket in _1.BattleCrickets)
		{
			TaiWuXiShuaiBattleCricketSnapshot taiWuXiShuaiBattleCricketSnapshot = BuildBattleCricketSnapshot(battleCricket);
			if (taiWuXiShuaiBattleCricketSnapshot != null)
			{
				list.Add(taiWuXiShuaiBattleCricketSnapshot);
			}
		}
		return list;
	}

	public static TaiWuXiShuaiCricketInfo BuildDisplayCricketInfo(TaiWuXiShuaiBattleCricketSnapshot _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new TaiWuXiShuaiCricketInfo
		{
			CricketUid = _1.CricketUid,
			CricketType = _1.CricketType,
			ColorId = _1.ColorId,
			PartId = _1.PartId,
			SpecialId = _1.SpecialId,
			Grade = _1.Grade,
			Identified = true
		};
	}

	public static TaiWuXiShuaiCricketInfo BuildDisplayCricketInfo(ConfigDataTaiWuXiShuaiMasterNodeInfo _1)
	{
		return BuildDisplayCricketInfo(BuildDisplayBattleCricketSnapshot(_1));
	}

	public static TaiWuXiShuaiCricketInfo BuildHandbookDisplayCricketInfo(TaiWuXiShuaiHandbookDisplayItem _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new TaiWuXiShuaiCricketInfo
		{
			CricketType = _1.Key.CricketType,
			ColorId = _1.Key.ColorId,
			PartId = _1.Key.PartId,
			SpecialId = _1.Key.SpecialId,
			Grade = _1.GetGrade(),
			Identified = true
		};
	}

	public static List<TaiWuXiShuaiCricketInfo> BuildBattleCricketDisplayInfos(ConfigDataTaiWuXiShuaiMasterNodeInfo _1)
	{
		List<TaiWuXiShuaiCricketInfo> list = new List<TaiWuXiShuaiCricketInfo>();
		foreach (TaiWuXiShuaiBattleCricketSnapshot item in BuildBattleCricketSnapshots(_1))
		{
			TaiWuXiShuaiCricketInfo taiWuXiShuaiCricketInfo = BuildDisplayCricketInfo(item);
			if (taiWuXiShuaiCricketInfo != null)
			{
				list.Add(taiWuXiShuaiCricketInfo);
			}
		}
		return list;
	}

	public static TaiWuXiShuaiBattleCricketSnapshot BuildDisplayBattleCricketSnapshot(ConfigDataTaiWuXiShuaiMasterNodeInfo _1)
	{
		if (_1 == null || _1.BattleCrickets == null)
		{
			return null;
		}
		int displayCricketIndex = _1.DisplayCricketIndex;
		if (displayCricketIndex < 0 || displayCricketIndex >= _1.BattleCrickets.Count)
		{
			return null;
		}
		return BuildBattleCricketSnapshot(_1.BattleCrickets.get_Item(displayCricketIndex));
	}

	public static List<TaiWuXiShuaiHandbookDisplayItem> BuildHandbookDisplayItems(int _1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = GameStaticVar.gamePlayer._0024cZD(_1);
		if (taiWuXiShuaiEntryInfo?.HandbookInfos == null)
		{
			return new List<TaiWuXiShuaiHandbookDisplayItem>();
		}
		return (from taiWuXiShuaiHandbookInfo in taiWuXiShuaiEntryInfo.HandbookInfos
			select new TaiWuXiShuaiHandbookDisplayItem(TaiWuXiShuaiHandbookKey.FromHandbookInfo(taiWuXiShuaiHandbookInfo), taiWuXiShuaiHandbookInfo) into taiWuXiShuaiHandbookDisplayItem
			orderby taiWuXiShuaiHandbookDisplayItem.GetGrade() descending, taiWuXiShuaiHandbookDisplayItem.GetSortId()
			select taiWuXiShuaiHandbookDisplayItem).ToList();
	}

	public static List<TaiWuXiShuaiHandbookDisplayItem> BuildAllHandbookDisplayItems(int _1)
	{
		HashSet<TaiWuXiShuaiHandbookKey> hashSet = new HashSet<TaiWuXiShuaiHandbookKey>();
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(_1);
		if (configDataTaiWuXiShuaiEntryInfo == null)
		{
			return new List<TaiWuXiShuaiHandbookDisplayItem>();
		}
		foreach (int mapId in configDataTaiWuXiShuaiEntryInfo.MapIdList)
		{
			ConfigDataTaiWuXiShuaiMapInfo configDataTaiWuXiShuaiMapInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiMapInfo(mapId);
			if (configDataTaiWuXiShuaiMapInfo == null)
			{
				continue;
			}
			foreach (int catchNodeId in configDataTaiWuXiShuaiMapInfo.CatchNodeIds)
			{
				AddCatchNodeHandbookKeys(hashSet, catchNodeId);
			}
		}
		Dictionary<TaiWuXiShuaiHandbookKey, TaiWuXiShuaiHandbookInfo> runtimeInfos = BuildRuntimeHandbookInfoMap(_1);
		return (from taiWuXiShuaiHandbookKey in hashSet
			select (!runtimeInfos.TryGetValue(taiWuXiShuaiHandbookKey, out var value)) ? new TaiWuXiShuaiHandbookDisplayItem(taiWuXiShuaiHandbookKey, default, _1: false) : new TaiWuXiShuaiHandbookDisplayItem(taiWuXiShuaiHandbookKey, value) into taiWuXiShuaiHandbookDisplayItem
			orderby taiWuXiShuaiHandbookDisplayItem.GetGrade() descending, taiWuXiShuaiHandbookDisplayItem.GetSortId()
			select taiWuXiShuaiHandbookDisplayItem).ToList();
	}

	public static int GetCollectedHandbookCount(int _1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = GameStaticVar.gamePlayer._0024cZD(_1);
		if (taiWuXiShuaiEntryInfo?.HandbookInfos == null)
		{
			return 0;
		}
		return taiWuXiShuaiEntryInfo.HandbookInfos.Count;
	}

	public static TaiWuXiShuaiHandbookRewardState GetHandbookRewardState(int _1, TaiWuXSHandBookInfo _1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = GameStaticVar.gamePlayer._0024cZD(_1);
		if (taiWuXiShuaiEntryInfo != null && taiWuXiShuaiEntryInfo.HandbookRewardOfNum >= _1.XiShuaiNum)
		{
			return TaiWuXiShuaiHandbookRewardState.Received;
		}
		if (GetCollectedHandbookCount(_1) < _1.XiShuaiNum)
		{
			return TaiWuXiShuaiHandbookRewardState.Normal;
		}
		return TaiWuXiShuaiHandbookRewardState.CanReceive;
	}

	public static bool HasHandbookRewardCanReceive(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(_1)?.HandbookRewards.Any((TaiWuXSHandBookInfo taiWuXSHandBookInfo) => GetHandbookRewardState(_1, taiWuXSHandBookInfo) == TaiWuXiShuaiHandbookRewardState.CanReceive) ?? false;
	}

	private static Dictionary<TaiWuXiShuaiHandbookKey, TaiWuXiShuaiHandbookInfo> BuildRuntimeHandbookInfoMap(int _1)
	{
		Dictionary<TaiWuXiShuaiHandbookKey, TaiWuXiShuaiHandbookInfo> dictionary = new Dictionary<TaiWuXiShuaiHandbookKey, TaiWuXiShuaiHandbookInfo>();
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = GameStaticVar.gamePlayer._0024cZD(_1);
		if (taiWuXiShuaiEntryInfo?.HandbookInfos == null)
		{
			return dictionary;
		}
		foreach (TaiWuXiShuaiHandbookInfo handbookInfo in taiWuXiShuaiEntryInfo.HandbookInfos)
		{
			TaiWuXiShuaiHandbookKey key = TaiWuXiShuaiHandbookKey.FromHandbookInfo(handbookInfo);
			if (!dictionary.TryGetValue(key, out var value) || value.Grade < handbookInfo.Grade)
			{
				dictionary.set_Item(key, handbookInfo);
			}
		}
		return dictionary;
	}

	private static void AddCatchNodeHandbookKeys(HashSet<TaiWuXiShuaiHandbookKey> _1, int _1)
	{
		ConfigDataTaiWuXiShuaiCatchNodeInfo configDataTaiWuXiShuaiCatchNodeInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCatchNodeInfo(_1);
		if (configDataTaiWuXiShuaiCatchNodeInfo == null)
		{
			return;
		}
		foreach (int catchPointId in configDataTaiWuXiShuaiCatchNodeInfo.CatchPointIds)
		{
			ConfigDataTaiWuXiShuaiCatchPointInfo configDataTaiWuXiShuaiCatchPointInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCatchPointInfo(catchPointId);
			if (configDataTaiWuXiShuaiCatchPointInfo != null)
			{
				AddNormalHandbookKeys(_1, configDataTaiWuXiShuaiCatchPointInfo.NormalColorGroupId, configDataTaiWuXiShuaiCatchPointInfo.NormalPartGroupId);
				AddTrueColorHandbookKeys(_1, configDataTaiWuXiShuaiCatchPointInfo.TrueColorGroupId);
				AddRareHandbookKeys(_1, configDataTaiWuXiShuaiCatchPointInfo.RareCricketGroupId);
			}
		}
	}

	private static void AddNormalHandbookKeys(HashSet<TaiWuXiShuaiHandbookKey> _1, int _1, int _1)
	{
		if (_1 <= 0 || _1 <= 0)
		{
			return;
		}
		List<ConfigDataTaiWuXiShuaiCricketNormalColorInfo> list = ConfigDataLoader.Instance.GetAllConfigDataTaiWuXiShuaiCricketNormalColorInfo().Values.Where((ConfigDataTaiWuXiShuaiCricketNormalColorInfo configDataTaiWuXiShuaiCricketNormalColorInfo) => configDataTaiWuXiShuaiCricketNormalColorInfo.GroupID == _1 && configDataTaiWuXiShuaiCricketNormalColorInfo.ColorType != TaiWuXiShuaiCricketColorType.TaiWuXiShuaiCricketColorType_All).ToList();
		List<ConfigDataTaiWuXiShuaiCricketPartInfo> list2 = ConfigDataLoader.Instance.GetAllConfigDataTaiWuXiShuaiCricketPartInfo().Values.Where((ConfigDataTaiWuXiShuaiCricketPartInfo configDataTaiWuXiShuaiCricketPartInfo) => configDataTaiWuXiShuaiCricketPartInfo.GroupID == _1).ToList();
		foreach (ConfigDataTaiWuXiShuaiCricketNormalColorInfo item in list)
		{
			foreach (ConfigDataTaiWuXiShuaiCricketPartInfo item2 in list2)
			{
				_1.Add(new TaiWuXiShuaiHandbookKey(TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Normal, item.ID, item2.ID, 0));
			}
		}
	}

	private static void AddTrueColorHandbookKeys(HashSet<TaiWuXiShuaiHandbookKey> _1, int _1)
	{
		if (_1 <= 0)
		{
			return;
		}
		foreach (ConfigDataTaiWuXiShuaiTrueColorCricketInfo item in ConfigDataLoader.Instance.GetAllConfigDataTaiWuXiShuaiTrueColorCricketInfo().Values.Where((ConfigDataTaiWuXiShuaiTrueColorCricketInfo configDataTaiWuXiShuaiTrueColorCricketInfo) => configDataTaiWuXiShuaiTrueColorCricketInfo.GroupID == _1))
		{
			_1.Add(new TaiWuXiShuaiHandbookKey(TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_TrueColor, 0, 0, item.ID));
		}
	}

	private static void AddRareHandbookKeys(HashSet<TaiWuXiShuaiHandbookKey> _1, int _1)
	{
		if (_1 <= 0)
		{
			return;
		}
		foreach (ConfigDataTaiWuXiShuaiRareCricketInfo item in ConfigDataLoader.Instance.GetAllConfigDataTaiWuXiShuaiRareCricketInfo().Values.Where((ConfigDataTaiWuXiShuaiRareCricketInfo configDataTaiWuXiShuaiRareCricketInfo) => configDataTaiWuXiShuaiRareCricketInfo.GroupID == _1))
		{
			_1.Add(new TaiWuXiShuaiHandbookKey(TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Rare, 0, 0, item.ID));
		}
	}
}
