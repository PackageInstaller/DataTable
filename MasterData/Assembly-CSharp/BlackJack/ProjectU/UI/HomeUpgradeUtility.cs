using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public static class HomeUpgradeUtility
{
	public static bool IsMaterialOverLimitAfterCancelUpgrade(List<ItemInfo> _1)
	{
		foreach (ItemInfo item in _1)
		{
			if (GameStaticVar.gamePlayer._0024FHD(item.ItemType, item.ItemId, item.Count))
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsNeedMaterialSufficient(List<ItemInfo> _1, out ItemInfo _1)
	{
		_1 = null;
		foreach (ItemInfo item in _1)
		{
			if (GameStaticVar.gamePlayer._0024rtd(item.ItemType, item.ItemId) < item.Count)
			{
				_1 = item;
				return false;
			}
		}
		return true;
	}

	public static ConfigDataHomeBuildingInfo FindBuildingCfgByType(HomeBuildingType _1)
	{
		Dictionary<int, ConfigDataHomeBuildingInfo> allConfigDataHomeBuildingInfo = ConfigDataLoader.Instance.GetAllConfigDataHomeBuildingInfo();
		foreach (KeyValuePair<int, ConfigDataHomeBuildingInfo> item in allConfigDataHomeBuildingInfo)
		{
			if (item.Value.BuildingType == _1)
			{
				return item.Value;
			}
		}
		return allConfigDataHomeBuildingInfo.FirstOrDefault().Value;
	}
}
