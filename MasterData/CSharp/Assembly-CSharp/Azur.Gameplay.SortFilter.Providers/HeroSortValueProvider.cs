using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using XLua;

namespace Azur.Gameplay.SortFilter.Providers;

public class HeroSortValueProvider : ISortValueProvider
{
	public SortValue GetSortValue(int sortParaType, int subParam, int itemId, long guid)
	{
		HeroStore heroData = AzurWorld.playerMgr.myPlayerData.heroData;
		HeroData heroData2 = ((guid != 0L) ? heroData.GetHero((ulong)guid) : null);
		switch (sortParaType)
		{
		case 2:
			return SortValue.FromInt(heroData2?.lv ?? 0);
		case 16:
			return SortValue.FromInt(heroData2?.heroRank ?? 0);
		case 3:
			return SortValue.FromInt(TDBaseTable<TDHeroTable, TDHero, int>.GetData(itemId).rarity);
		case 4:
			return SortValue.FromInt(itemId);
		case 5:
			return SortValue.FromLong(guid);
		case 15:
		{
			Page page = UIManager.GetPage("pageDisplayHero");
			if (page != null)
			{
				return SortValue.FromLong((page as LuaPage).scriptObject.Get<LuaFunction>("CSharpGetSortValue").Func<long, long>(guid));
			}
			return SortValue.FromInt(0);
		}
		case 19:
		{
			int num = LuaShitManager.FormationManager.DoFunc<int>("getFocusIndex");
			int formationType = LuaShitManager.FormationManager.DoFunc<int>("getRuntimeFormationType");
			int formationIndex = LuaShitManager.FormationManager.DoFunc<int>("getRuntimeFormationIndex");
			int heroPlaceInTeamLua = AzurWorld.formationMgr.GetHeroPlaceInTeamLua((uint)formationType, (uint)formationIndex, (ulong)guid);
			return SortValue.FromInt((num == heroPlaceInTeamLua) ? 1 : 0);
		}
		default:
			MJLog.LogError("排序参数类型{0}在英雄代码未补充，优先找策划确认是否配置正确并找程序接入了", sortParaType, ELogModule.SortFilter);
			return SortValue.FromInt(0);
		}
	}
}
