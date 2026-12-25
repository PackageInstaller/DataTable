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

	public static int GetCricketSellPrice(TaiWuXiShuaiCricketInfo p1)
	{
		if (p1 == null)
		{
			return 0;
		}
		if (p1.CricketType == TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Normal)
		{
			ConfigDataTaiWuXiShuaiCricketNormalColorInfo configDataTaiWuXiShuaiCricketNormalColorInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCricketNormalColorInfo(p1.ColorId);
			ConfigDataTaiWuXiShuaiCricketPartInfo configDataTaiWuXiShuaiCricketPartInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCricketPartInfo(p1.PartId);
			return Math.Max(0, (configDataTaiWuXiShuaiCricketNormalColorInfo?.SellPrice ?? 0) + (configDataTaiWuXiShuaiCricketPartInfo?.SellPriceAdd ?? 0));
		}
		if (p1.CricketType == TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_TrueColor)
		{
			ConfigDataTaiWuXiShuaiTrueColorCricketInfo configDataTaiWuXiShuaiTrueColorCricketInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiTrueColorCricketInfo(p1.SpecialId);
			if (configDataTaiWuXiShuaiTrueColorCricketInfo != null)
			{
				return Math.Max(0, configDataTaiWuXiShuaiTrueColorCricketInfo.SellPrice);
			}
			return 0;
		}
		ConfigDataTaiWuXiShuaiRareCricketInfo configDataTaiWuXiShuaiRareCricketInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiRareCricketInfo(p1.SpecialId);
		if (configDataTaiWuXiShuaiRareCricketInfo != null)
		{
			return Math.Max(0, configDataTaiWuXiShuaiRareCricketInfo.SellPrice);
		}
		return 0;
	}

	public static int GetCurrencyCount(int p1)
	{
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(p1);
		if (configDataTaiWuXiShuaiEntryInfo == null || configDataTaiWuXiShuaiEntryInfo.CurrencyItemId <= 0)
		{
			return 0;
		}
		return GameStaticVar.gamePlayer._0024Sud(configDataTaiWuXiShuaiEntryInfo.CurrencyItemId, ItemType.ItemType_Item);
	}

	public static int GetToolCount(int p1, int p2)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = GameStaticVar.gamePlayer._0024Ige(p1);
		if (taiWuXiShuaiEntryInfo?.ToolInfos == null)
		{
			return 0;
		}
		if (!taiWuXiShuaiEntryInfo.ToolInfos.TryGetValue(p2, out var value))
		{
			return 0;
		}
		return value;
	}

	public static List<ConfigDataTaiWuXiShuaiToolInfo> GetToolConfigs()
	{
		return ConfigDataLoader.Instance.GetAllConfigDataTaiWuXiShuaiToolInfo().Values.OrderBy((ConfigDataTaiWuXiShuaiToolInfo p1) => p1.ID).ToList();
	}

	public static bool IsMainMapNodeVisible(TaiWuXiShuaiMainNodeViewData p1)
	{
		if (p1 == null)
		{
			return false;
		}
		TaiWuXiShuaiMainNodeDisplayState displayState = p1.GetDisplayState();
		if (displayState == TaiWuXiShuaiMainNodeDisplayState.Locked)
		{
			return false;
		}
		if (p1.NodeType == TaiWuXiShuaiNodeType.TaiWuXiShuaiNodeType_Treasure)
		{
			return displayState != TaiWuXiShuaiMainNodeDisplayState.Completed;
		}
		return true;
	}

	public static bool IsHandbookUnlocked(int p1)
	{
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(p1);
		if (configDataTaiWuXiShuaiEntryInfo == null)
		{
			return false;
		}
		if (configDataTaiWuXiShuaiEntryInfo.HandbookButtonUnlockConditionList.Count == 0)
		{
			return true;
		}
		int p2;
		return GameStaticVar.gamePlayer._0024cQD(configDataTaiWuXiShuaiEntryInfo.HandbookButtonUnlockConditionList, out p2);
	}

	public static bool IsJarUnlocked(int p1)
	{
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(p1);
		if (configDataTaiWuXiShuaiEntryInfo == null)
		{
			return false;
		}
		if (configDataTaiWuXiShuaiEntryInfo.CricketJarButtonUnlockConditionList.Count == 0)
		{
			return true;
		}
		int p2;
		return GameStaticVar.gamePlayer._0024cQD(configDataTaiWuXiShuaiEntryInfo.CricketJarButtonUnlockConditionList, out p2);
	}

	public static int GetToolBuyMaxCount(int p1, ConfigDataTaiWuXiShuaiToolInfo p2)
	{
		if (p2 == null)
		{
			return 0;
		}
		if (p2.CostItemCount <= 0)
		{
			return 99;
		}
		return Math.Max(0, Math.Min(99, GetCurrencyCount(p1) / p2.CostItemCount));
	}

	public static ConfigDataTaiWuXiShuaiIdentifyInfo FindIdentifyConfig(TaiWuXiShuaiCricketInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return (from configDataTaiWuXiShuaiIdentifyInfo in ConfigDataLoader.Instance.GetAllConfigDataTaiWuXiShuaiIdentifyInfo().Values
			where configDataTaiWuXiShuaiIdentifyInfo.SourceGrade == p1.Grade
			orderby configDataTaiWuXiShuaiIdentifyInfo.ID
			select configDataTaiWuXiShuaiIdentifyInfo).FirstOrDefault();
	}

	public static bool CanCricketIdentifyByConfig(TaiWuXiShuaiCricketInfo p1)
	{
		if (p1 != null && p1.CricketType == TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Normal && !p1.Identified)
		{
			return FindIdentifyConfig(p1) != null;
		}
		return false;
	}

	public static int GetCatchNodeRemainCount(int p1, int p2)
	{
		ConfigDataTaiWuXiShuaiCatchNodeInfo configDataTaiWuXiShuaiCatchNodeInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCatchNodeInfo(p2);
		if (configDataTaiWuXiShuaiCatchNodeInfo == null)
		{
			return 0;
		}
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = GameStaticVar.gamePlayer._0024Ige(p1);
		TaiWuXiShuaiCatchNodeState value = null;
		if (taiWuXiShuaiEntryInfo?.CatchNodeStates != null)
		{
			taiWuXiShuaiEntryInfo.CatchNodeStates.TryGetValue(p2, out value);
		}
		int num = value?.CurrentCount ?? configDataTaiWuXiShuaiCatchNodeInfo.InitialCatchCount;
		int num2 = Math.Max(0, configDataTaiWuXiShuaiCatchNodeInfo.MaxCatchCount);
		if (configDataTaiWuXiShuaiCatchNodeInfo.RecoverIntervalOverrideSec > 0 && value != null && value.LastRecoverTime > 0 && num < num2)
		{
			long num3 = GameStaticVar.gamePlayer._0024eDD();
			long num4 = Math.Max(0L, num3 - value.LastRecoverTime) / configDataTaiWuXiShuaiCatchNodeInfo.RecoverIntervalOverrideSec;
			num += (int)num4;
		}
		return Math.Max(0, Math.Min(num2, num));
	}

	public static List<TaiWuXiShuaiMainNodeViewData> BuildMainNodeViewData(int p1, int p2)
	{
		ConfigDataTaiWuXiShuaiMapInfo configDataTaiWuXiShuaiMapInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiMapInfo(p2);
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
				list.Add(new TaiWuXiShuaiMainNodeViewData(p1, p2, catchNodeId, configDataTaiWuXiShuaiNodeInfo.NodeType));
			}
		}
		foreach (int otherNodeId in configDataTaiWuXiShuaiMapInfo.OtherNodeIds)
		{
			ConfigDataTaiWuXiShuaiNodeInfo configDataTaiWuXiShuaiNodeInfo2 = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiNodeInfo(otherNodeId);
			if (configDataTaiWuXiShuaiNodeInfo2 != null && (configDataTaiWuXiShuaiNodeInfo2.NodeType != TaiWuXiShuaiNodeType.TaiWuXiShuaiNodeType_Master || ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiMasterNodeInfo(otherNodeId) != null) && (configDataTaiWuXiShuaiNodeInfo2.NodeType != TaiWuXiShuaiNodeType.TaiWuXiShuaiNodeType_Treasure || ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiTreasureNodeInfo(otherNodeId) != null) && (configDataTaiWuXiShuaiNodeInfo2.NodeType == TaiWuXiShuaiNodeType.TaiWuXiShuaiNodeType_Master || configDataTaiWuXiShuaiNodeInfo2.NodeType == TaiWuXiShuaiNodeType.TaiWuXiShuaiNodeType_Treasure))
			{
				list.Add(new TaiWuXiShuaiMainNodeViewData(p1, p2, otherNodeId, configDataTaiWuXiShuaiNodeInfo2.NodeType));
			}
		}
		return list;
	}

	public static int GetLinkageMapClientId(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiMapInfo(p1)?.LinkageMapClientId ?? 0;
	}

	public static TaiWuXiShuaiBattleCricketSnapshot BuildBattleCricketSnapshot(TaiWuXSBattleCricketInfo p1)
	{
		if (!TaiWuXiShuaiHelper.Instance._0024eKc(p1, out var p2, out var _))
		{
			return null;
		}
		return BuildBattleCricketSnapshot(p2);
	}

	public static bool TryBuildDisplayBattleCore(TaiWuXiShuaiCricketInfo p1, out TaiWuXiShuaiBattleCore p2)
	{
		p2 = default;
		if (!TaiWuXiShuaiHelper.Instance._0024DKc(p1, out var p3, out var _) || p3 == null)
		{
			return false;
		}
		p2 = p3.Core;
		return true;
	}

	private static TaiWuXiShuaiBattleCricketSnapshot BuildBattleCricketSnapshot(TaiWuXiShuaiBattleCricketRuntimeInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new TaiWuXiShuaiBattleCricketSnapshot
		{
			RuntimeId = p1.RuntimeId,
			CricketUid = p1.CricketUid,
			CricketType = p1.CricketType,
			ColorId = p1.ColorId,
			PartId = p1.PartId,
			SpecialId = p1.SpecialId,
			Grade = p1.Core.Grade,
			SkillType = p1.SkillType,
			IsTrash = p1.IsTrash,
			Core = p1.Core,
			Injury = p1.Injury,
			MaxHp = p1.Core.Hp,
			MaxSp = p1.Core.Sp,
			InitialHp = p1.Hp,
			InitialSp = p1.Sp,
			InitialDurability = p1.Durability,
			MaxDurability = p1.MaxDurability,
			DurabilityInjury = p1.DurabilityInjury,
			Name = string.Empty,
			Icon = string.Empty
		};
	}

	public static List<TaiWuXiShuaiBattleCricketSnapshot> BuildBattleCricketSnapshots(ConfigDataTaiWuXiShuaiMasterNodeInfo p1)
	{
		List<TaiWuXiShuaiBattleCricketSnapshot> list = new List<TaiWuXiShuaiBattleCricketSnapshot>();
		if (p1 == null || p1.BattleCrickets == null)
		{
			return list;
		}
		foreach (TaiWuXSBattleCricketInfo battleCricket in p1.BattleCrickets)
		{
			TaiWuXiShuaiBattleCricketSnapshot taiWuXiShuaiBattleCricketSnapshot = BuildBattleCricketSnapshot(battleCricket);
			if (taiWuXiShuaiBattleCricketSnapshot != null)
			{
				list.Add(taiWuXiShuaiBattleCricketSnapshot);
			}
		}
		return list;
	}

	public static TaiWuXiShuaiCricketInfo BuildDisplayCricketInfo(TaiWuXiShuaiBattleCricketSnapshot p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new TaiWuXiShuaiCricketInfo
		{
			CricketUid = p1.CricketUid,
			CricketType = p1.CricketType,
			ColorId = p1.ColorId,
			PartId = p1.PartId,
			SpecialId = p1.SpecialId,
			Grade = p1.Grade,
			Identified = true
		};
	}

	public static TaiWuXiShuaiCricketInfo BuildDisplayCricketInfo(ConfigDataTaiWuXiShuaiMasterNodeInfo p1)
	{
		return BuildDisplayCricketInfo(BuildDisplayBattleCricketSnapshot(p1));
	}

	public static TaiWuXiShuaiCricketInfo BuildHandbookDisplayCricketInfo(TaiWuXiShuaiHandbookDisplayItem p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new TaiWuXiShuaiCricketInfo
		{
			CricketType = p1.Key.CricketType,
			ColorId = p1.Key.ColorId,
			PartId = p1.Key.PartId,
			SpecialId = p1.Key.SpecialId,
			Grade = p1.GetGrade(),
			Identified = true
		};
	}

	public static List<TaiWuXiShuaiCricketInfo> BuildBattleCricketDisplayInfos(ConfigDataTaiWuXiShuaiMasterNodeInfo p1)
	{
		List<TaiWuXiShuaiCricketInfo> list = new List<TaiWuXiShuaiCricketInfo>();
		foreach (TaiWuXiShuaiBattleCricketSnapshot item in BuildBattleCricketSnapshots(p1))
		{
			TaiWuXiShuaiCricketInfo taiWuXiShuaiCricketInfo = BuildDisplayCricketInfo(item);
			if (taiWuXiShuaiCricketInfo != null)
			{
				list.Add(taiWuXiShuaiCricketInfo);
			}
		}
		return list;
	}

	public static TaiWuXiShuaiBattleCricketSnapshot BuildDisplayBattleCricketSnapshot(ConfigDataTaiWuXiShuaiMasterNodeInfo p1)
	{
		if (p1 == null || p1.BattleCrickets == null)
		{
			return null;
		}
		int displayCricketIndex = p1.DisplayCricketIndex;
		if (displayCricketIndex < 0 || displayCricketIndex >= p1.BattleCrickets.Count)
		{
			return null;
		}
		return BuildBattleCricketSnapshot(p1.BattleCrickets.get_Item(displayCricketIndex));
	}

	public static List<TaiWuXiShuaiHandbookDisplayItem> BuildHandbookDisplayItems(int p1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = GameStaticVar.gamePlayer._0024Ige(p1);
		if (taiWuXiShuaiEntryInfo?.HandbookInfos == null)
		{
			return new List<TaiWuXiShuaiHandbookDisplayItem>();
		}
		return (from taiWuXiShuaiHandbookInfo in taiWuXiShuaiEntryInfo.HandbookInfos
			select new TaiWuXiShuaiHandbookDisplayItem(TaiWuXiShuaiHandbookKey.FromHandbookInfo(taiWuXiShuaiHandbookInfo), taiWuXiShuaiHandbookInfo) into taiWuXiShuaiHandbookDisplayItem
			orderby taiWuXiShuaiHandbookDisplayItem.GetGrade() descending, taiWuXiShuaiHandbookDisplayItem.GetSortId()
			select taiWuXiShuaiHandbookDisplayItem).ToList();
	}

	public static List<TaiWuXiShuaiHandbookDisplayItem> BuildAllHandbookDisplayItems(int p1)
	{
		HashSet<TaiWuXiShuaiHandbookKey> hashSet = new HashSet<TaiWuXiShuaiHandbookKey>();
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(p1);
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
		Dictionary<TaiWuXiShuaiHandbookKey, TaiWuXiShuaiHandbookInfo> runtimeInfos = BuildRuntimeHandbookInfoMap(p1);
		return (from taiWuXiShuaiHandbookKey in hashSet
			select (!runtimeInfos.TryGetValue(taiWuXiShuaiHandbookKey, out var value)) ? new TaiWuXiShuaiHandbookDisplayItem(taiWuXiShuaiHandbookKey, default, p3: false) : new TaiWuXiShuaiHandbookDisplayItem(taiWuXiShuaiHandbookKey, value) into taiWuXiShuaiHandbookDisplayItem
			orderby taiWuXiShuaiHandbookDisplayItem.GetGrade() descending, taiWuXiShuaiHandbookDisplayItem.GetSortId()
			select taiWuXiShuaiHandbookDisplayItem).ToList();
	}

	public static int GetCollectedHandbookCount(int p1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = GameStaticVar.gamePlayer._0024Ige(p1);
		if (taiWuXiShuaiEntryInfo?.HandbookInfos == null)
		{
			return 0;
		}
		return taiWuXiShuaiEntryInfo.HandbookInfos.Count;
	}

	public static TaiWuXiShuaiHandbookRewardState GetHandbookRewardState(int p1, TaiWuXSHandBookInfo p2)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = GameStaticVar.gamePlayer._0024Ige(p1);
		if (taiWuXiShuaiEntryInfo != null && taiWuXiShuaiEntryInfo.HandbookRewardOfNum >= p2.XiShuaiNum)
		{
			return TaiWuXiShuaiHandbookRewardState.Received;
		}
		if (GetCollectedHandbookCount(p1) < p2.XiShuaiNum)
		{
			return TaiWuXiShuaiHandbookRewardState.Normal;
		}
		return TaiWuXiShuaiHandbookRewardState.CanReceive;
	}

	public static bool HasHandbookRewardCanReceive(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(p1)?.HandbookRewards.Any((TaiWuXSHandBookInfo p2) => GetHandbookRewardState(p1, p2) == TaiWuXiShuaiHandbookRewardState.CanReceive) ?? false;
	}

	private static Dictionary<TaiWuXiShuaiHandbookKey, TaiWuXiShuaiHandbookInfo> BuildRuntimeHandbookInfoMap(int p1)
	{
		Dictionary<TaiWuXiShuaiHandbookKey, TaiWuXiShuaiHandbookInfo> dictionary = new Dictionary<TaiWuXiShuaiHandbookKey, TaiWuXiShuaiHandbookInfo>();
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = GameStaticVar.gamePlayer._0024Ige(p1);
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

	private static void AddCatchNodeHandbookKeys(HashSet<TaiWuXiShuaiHandbookKey> p1, int p2)
	{
		ConfigDataTaiWuXiShuaiCatchNodeInfo configDataTaiWuXiShuaiCatchNodeInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCatchNodeInfo(p2);
		if (configDataTaiWuXiShuaiCatchNodeInfo == null)
		{
			return;
		}
		foreach (int catchPointId in configDataTaiWuXiShuaiCatchNodeInfo.CatchPointIds)
		{
			ConfigDataTaiWuXiShuaiCatchPointInfo configDataTaiWuXiShuaiCatchPointInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCatchPointInfo(catchPointId);
			if (configDataTaiWuXiShuaiCatchPointInfo != null)
			{
				AddNormalHandbookKeys(p1, configDataTaiWuXiShuaiCatchPointInfo.NormalColorGroupId, configDataTaiWuXiShuaiCatchPointInfo.NormalPartGroupId);
				AddTrueColorHandbookKeys(p1, configDataTaiWuXiShuaiCatchPointInfo.TrueColorGroupId);
				AddRareHandbookKeys(p1, configDataTaiWuXiShuaiCatchPointInfo.RareCricketGroupId);
			}
		}
	}

	private static void AddNormalHandbookKeys(HashSet<TaiWuXiShuaiHandbookKey> p1, int p2, int p3)
	{
		if (p2 <= 0 || p3 <= 0)
		{
			return;
		}
		List<ConfigDataTaiWuXiShuaiCricketNormalColorInfo> list = ConfigDataLoader.Instance.GetAllConfigDataTaiWuXiShuaiCricketNormalColorInfo().Values.Where((ConfigDataTaiWuXiShuaiCricketNormalColorInfo configDataTaiWuXiShuaiCricketNormalColorInfo) => configDataTaiWuXiShuaiCricketNormalColorInfo.GroupID == p2 && configDataTaiWuXiShuaiCricketNormalColorInfo.ColorType != TaiWuXiShuaiCricketColorType.TaiWuXiShuaiCricketColorType_All).ToList();
		List<ConfigDataTaiWuXiShuaiCricketPartInfo> list2 = ConfigDataLoader.Instance.GetAllConfigDataTaiWuXiShuaiCricketPartInfo().Values.Where((ConfigDataTaiWuXiShuaiCricketPartInfo configDataTaiWuXiShuaiCricketPartInfo) => configDataTaiWuXiShuaiCricketPartInfo.GroupID == p3).ToList();
		foreach (ConfigDataTaiWuXiShuaiCricketNormalColorInfo item in list)
		{
			foreach (ConfigDataTaiWuXiShuaiCricketPartInfo item2 in list2)
			{
				p1.Add(new TaiWuXiShuaiHandbookKey(TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Normal, item.ID, item2.ID, 0));
			}
		}
	}

	private static void AddTrueColorHandbookKeys(HashSet<TaiWuXiShuaiHandbookKey> p1, int p2)
	{
		if (p2 <= 0)
		{
			return;
		}
		foreach (ConfigDataTaiWuXiShuaiTrueColorCricketInfo item in ConfigDataLoader.Instance.GetAllConfigDataTaiWuXiShuaiTrueColorCricketInfo().Values.Where((ConfigDataTaiWuXiShuaiTrueColorCricketInfo configDataTaiWuXiShuaiTrueColorCricketInfo) => configDataTaiWuXiShuaiTrueColorCricketInfo.GroupID == p2))
		{
			p1.Add(new TaiWuXiShuaiHandbookKey(TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_TrueColor, 0, 0, item.ID));
		}
	}

	private static void AddRareHandbookKeys(HashSet<TaiWuXiShuaiHandbookKey> p1, int p2)
	{
		if (p2 <= 0)
		{
			return;
		}
		foreach (ConfigDataTaiWuXiShuaiRareCricketInfo item in ConfigDataLoader.Instance.GetAllConfigDataTaiWuXiShuaiRareCricketInfo().Values.Where((ConfigDataTaiWuXiShuaiRareCricketInfo configDataTaiWuXiShuaiRareCricketInfo) => configDataTaiWuXiShuaiRareCricketInfo.GroupID == p2))
		{
			p1.Add(new TaiWuXiShuaiHandbookKey(TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Rare, 0, 0, item.ID));
		}
	}
}
