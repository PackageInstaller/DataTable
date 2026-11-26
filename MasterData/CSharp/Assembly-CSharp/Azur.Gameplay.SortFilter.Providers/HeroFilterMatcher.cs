using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;

namespace Azur.Gameplay.SortFilter.Providers;

public class HeroFilterMatcher : IFilterMatcher
{
	public bool Match(int filterType, List<int> selectedIds, int itemId, long guid)
	{
		TDHero data = TDBaseTable<TDHeroTable, TDHero, int>.GetData(itemId);
		switch (filterType)
		{
		case 2:
			return selectedIds.Contains(data.element);
		case 4:
			return selectedIds.Contains(data.position);
		default:
			MJLog.LogError("筛选主题{0}在角色代码未补充，优先找策划确认是否配置正确并找程序接入了", filterType, ELogModule.SortFilter);
			return false;
		}
	}
}
