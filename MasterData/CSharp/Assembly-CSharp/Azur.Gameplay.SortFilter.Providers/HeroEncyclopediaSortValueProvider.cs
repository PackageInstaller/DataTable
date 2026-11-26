using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.SortFilter.Providers;

public class HeroEncyclopediaSortValueProvider : ISortValueProvider
{
	public SortValue GetSortValue(int sortParaType, int subParam, int itemId, long guid)
	{
		HeroStore heroData = AzurWorld.playerMgr.myPlayerData.heroData;
		switch (sortParaType)
		{
		case 4:
			return SortValue.FromInt(itemId);
		case 17:
			return SortValue.FromInt((heroData.GetHero(itemId) != null) ? 1 : 0);
		case 3:
			return SortValue.FromInt(TDBaseTable<TDHeroTable, TDHero, int>.GetData(itemId).rarity);
		case 22:
			return SortValue.FromInt(TDBaseTable<TDHeroTable, TDHero, int>.GetData(itemId).element);
		default:
			MJLog.LogError("排序参数类型{0}在英雄图鉴代码未补充，优先找策划确认是否配置正确并找程序接入了", sortParaType, ELogModule.SortFilter);
			return SortValue.FromInt(0);
		}
	}
}
