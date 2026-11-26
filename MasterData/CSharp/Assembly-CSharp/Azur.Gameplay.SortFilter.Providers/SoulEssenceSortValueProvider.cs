using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.SortFilter.Providers;

public class SoulEssenceSortValueProvider : ISortValueProvider
{
	private SoulEssenceManager m_SoulEssenceMgr => AzurWorld.SoulEssenceMgr;

	public SortValue GetSortValue(int sortParaType, int subParam, int itemId, long guid)
	{
		SoulEssenceManager.SoulessenceItem soulessenceItem = ((guid != 0L) ? m_SoulEssenceMgr.getsoulessenceItem((int)guid) : null);
		switch (sortParaType)
		{
		case 2:
			return SortValue.FromInt(soulessenceItem?.level ?? 0);
		case 3:
			return SortValue.FromInt(TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(itemId).rarity);
		case 4:
			return SortValue.FromInt(itemId);
		case 5:
			return SortValue.FromLong(guid);
		case 8:
			return SortValue.FromInt(soulessenceItem?.star ?? 0);
		case 16:
			return SortValue.FromInt((guid == 0L || !m_SoulEssenceMgr.getIsInBreakState((int)guid)) ? 1 : 0);
		case 14:
			return SortValue.FromInt((soulessenceItem != null && soulessenceItem.wearHero != 0) ? 1 : 0);
		case 17:
			return SortValue.FromInt(0);
		default:
			MJLog.LogError("排序参数类型{0}在灵子代码未补充，优先找策划确认是否配置正确并找程序接入了", sortParaType, ELogModule.SortFilter);
			return SortValue.FromInt(0);
		}
	}
}
