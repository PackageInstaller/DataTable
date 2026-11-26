using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.SortFilter.Providers;

public class AccessorySortValueProvider : ISortValueProvider
{
	private AccessoryManager m_AccessoryMgr => AzurWorld.AccessoryMgr;

	public SortValue GetSortValue(int sortParaType, int subParam, int itemId, long guid)
	{
		AccessoryManager.AccessoryItem accessoryItem = ((guid != 0L) ? m_AccessoryMgr.getAccessory((int)guid) : null);
		TDAccessory data = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(itemId);
		switch (sortParaType)
		{
		case 2:
			return SortValue.FromInt(accessoryItem?.level ?? 0);
		case 3:
			return SortValue.FromInt(data.rarity);
		case 6:
			return SortValue.FromInt(data.setId);
		case 4:
			return SortValue.FromInt(itemId);
		case 5:
			return SortValue.FromLong(guid);
		case 1:
			return SortValue.FromFloat((guid != 0L) ? m_AccessoryMgr.LuaTryGetServerDataMergeAttrDicValue((int)guid, subParam) : 0f);
		case 14:
			return SortValue.FromInt((accessoryItem == null || accessoryItem.wearHero == 0) ? 1 : 0);
		case 21:
		{
			int curSelectHeroUid = m_AccessoryMgr.getCurSelectHeroUid();
			return SortValue.FromInt((accessoryItem != null && (int)accessoryItem.wearHero == curSelectHeroUid) ? 1 : 0);
		}
		default:
			MJLog.LogError("排序参数类型{0}在装备代码未补充，优先找策划确认是否配置正确并找程序接入了", sortParaType, ELogModule.SortFilter);
			return SortValue.FromInt(0);
		}
	}
}
