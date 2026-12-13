using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public static class DelegateSoulScrollQuickUseUtility
{
	private static List<int> _cachedQuickUseItemIds = new List<int> { 402060008, 402060009, 402060010 };

	public static List<int> GetQuickUseItemIds()
	{
		return _cachedQuickUseItemIds;
	}

	public static bool HasQuickUseItemInBag()
	{
		foreach (int quickUseItemId in GetQuickUseItemIds())
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(quickUseItemId);
			if (configDataItemInfo != null && GameStaticVar.gamePlayer._0024MOd(quickUseItemId, configDataItemInfo.ItemType) > 0)
			{
				return true;
			}
		}
		return false;
	}

	public static bool TryGetMissionIdByItemId(int _1, out int _1)
	{
		_1 = 0;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (configDataItemInfo == null || configDataItemInfo.FunParams == null || configDataItemInfo.FunParams.Count != 1)
		{
			return false;
		}
		_1 = configDataItemInfo.FunParams.get_Item(0);
		return ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1) != null;
	}

	public static bool IsMissionOpened(int _1)
	{
		if (!GameStaticVar.gamePlayer._0024KKD(_1) && GameStaticVar.gamePlayer._0024GKD(_1) == null && GameStaticVar.gamePlayer._0024hKD(_1) == null)
		{
			return GameStaticVar.gamePlayer._0024qKD(_1) != null;
		}
		return true;
	}

	public static bool CanQuickOpen(int _1, out int _1, out int _1)
	{
		if (!TryGetMissionIdByItemId(_1, out _1))
		{
			_1 = 3101;
			return false;
		}
		return GameStaticVar.gamePlayer._0024EAD(_1, 1, out _1);
	}

	public static string GetItemName(int _1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (configDataItemInfo == null)
		{
			return string.Empty;
		}
		return configDataItemInfo.ItemName;
	}
}
