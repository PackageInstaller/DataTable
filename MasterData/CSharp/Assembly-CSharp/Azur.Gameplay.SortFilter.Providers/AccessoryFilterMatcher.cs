using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.SortFilter.Providers;

public class AccessoryFilterMatcher : IFilterMatcher
{
	private AccessoryManager m_AccessoryMgr => AzurWorld.AccessoryMgr;

	public bool Match(int filterType, List<int> selectedIds, int itemId, long guid)
	{
		switch (filterType)
		{
		case 8:
			return selectedIds.Contains(TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(itemId).setId);
		case 10:
		{
			AccessoryManager.AccessoryItem accessoryItem2 = ((guid != 0L) ? m_AccessoryMgr.getAccessory((int)guid) : null);
			int item3 = ((accessoryItem2 == null || accessoryItem2.wearHero == 0L) ? 4 : 3);
			return selectedIds.Contains(item3);
		}
		case 17:
			return selectedIds.Contains(TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(itemId).rarity);
		case 9:
		{
			int item2 = ((guid != 0L && m_AccessoryMgr.getIsMaxLevel((int)guid)) ? 1 : 2);
			return selectedIds.Contains(item2);
		}
		case 16:
		{
			AccessoryManager.AccessoryItem accessoryItem = ((guid != 0L) ? m_AccessoryMgr.getAccessory((int)guid) : null);
			int item = ((accessoryItem != null && accessoryItem.bLock) ? 13 : 14);
			return selectedIds.Contains(item);
		}
		case 20:
		{
			int collectProcess = LibraryBookStore.GetStore().GetCollectProcess((int)guid);
			return selectedIds.Contains(collectProcess);
		}
		case 21:
		{
			TDLibrarySeries data = TDBaseTable<TDLibrarySeriesTable, TDLibrarySeries, int>.GetData((int)guid);
			if (data != null && data.id != 0)
			{
				bool result = false;
				foreach (int item4 in data.category)
				{
					if (selectedIds.Contains(item4))
					{
						result = true;
						break;
					}
				}
				return result;
			}
			return false;
		}
		case 22:
		{
			ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(15, itemId);
			if (itemConfig != null)
			{
				return selectedIds.Contains(itemConfig.quality);
			}
			return false;
		}
		default:
			MJLog.LogError("筛选主题{0}在装备代码未补充，优先找策划确认是否配置正确并找程序接入了", filterType, ELogModule.SortFilter);
			return false;
		}
	}
}
