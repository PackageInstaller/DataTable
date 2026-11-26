using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;

namespace Azur.Gameplay.SortFilter.Providers;

public class SoulEssenceFilterMatcher : IFilterMatcher
{
	public bool Match(int filterType, List<int> selectedIds, int itemId, long guid)
	{
		if (filterType == 23)
		{
			return selectedIds.Contains(TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(itemId).rarity);
		}
		MJLog.LogError("筛选主题{0}在灵子代码未补充，优先找策划确认是否配置正确并找程序接入了", filterType, ELogModule.SortFilter);
		return false;
	}
}
