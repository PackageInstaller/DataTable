using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public static class HomeUpgradeUtility
{
	public static bool IsMaterialOverLimitAfterCancelUpgrade(List<ItemInfo> p1)
	{
		foreach (ItemInfo item in p1)
		{
			if (GameStaticVar.gamePlayer._0024HID(item.ItemType, item.ItemId, item.Count))
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsNeedMaterialSufficient(List<ItemInfo> p1, out ItemInfo p2)
	{
		p2 = null;
		foreach (ItemInfo item in p1)
		{
			if (GameStaticVar.gamePlayer._0024tud(item.ItemType, item.ItemId) < item.Count)
			{
				p2 = item;
				return false;
			}
		}
		return true;
	}

	public static ConfigDataHomeBuildingInfo FindBuildingCfgByType(HomeBuildingType p1)
	{
		Dictionary<int, ConfigDataHomeBuildingInfo> allConfigDataHomeBuildingInfo = ConfigDataLoader.Instance.GetAllConfigDataHomeBuildingInfo();
		foreach (KeyValuePair<int, ConfigDataHomeBuildingInfo> item in allConfigDataHomeBuildingInfo)
		{
			if (item.Value.BuildingType == p1)
			{
				return item.Value;
			}
		}
		return allConfigDataHomeBuildingInfo.FirstOrDefault().Value;
	}
}
