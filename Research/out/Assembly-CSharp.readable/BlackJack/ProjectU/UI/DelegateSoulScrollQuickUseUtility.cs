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
			if (configDataItemInfo != null && GameStaticVar.gamePlayer._0024Sud(quickUseItemId, configDataItemInfo.ItemType) > 0)
			{
				return true;
			}
		}
		return false;
	}

	public static bool TryGetMissionIdByItemId(int p1, out int p2)
	{
		p2 = 0;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1);
		if (configDataItemInfo == null || configDataItemInfo.FunParams == null || configDataItemInfo.FunParams.Count != 1)
		{
			return false;
		}
		p2 = configDataItemInfo.FunParams.get_Item(0);
		return ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(p2) != null;
	}

	public static bool IsMissionOpened(int p1)
	{
		if (!GameStaticVar.gamePlayer._0024CrD(p1) && GameStaticVar.gamePlayer._0024YQD(p1) == null && GameStaticVar.gamePlayer._0024zQD(p1) == null)
		{
			return GameStaticVar.gamePlayer._0024irD(p1) != null;
		}
		return true;
	}

	public static bool CanQuickOpen(int p1, out int p2, out int p3)
	{
		if (!TryGetMissionIdByItemId(p1, out p2))
		{
			p3 = 3101;
			return false;
		}
		return GameStaticVar.gamePlayer._0024fGD(p1, 1, out p3);
	}

	public static string GetItemName(int p1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1);
		if (configDataItemInfo == null)
		{
			return string.Empty;
		}
		return configDataItemInfo.ItemName;
	}
}
