using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using XLua;

namespace Gameplay.UI.Page.Map.BigMap.Module;

public static class ExploreLuaHelper
{
	public static void OpenLegacyPageExplore(MapExploreDetailType detailType, ExploreBossSightCellData data)
	{
		if (data != null)
		{
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			luaTable.Set("type", (int)detailType);
			luaTable.Set("data", CreateLegacySourceData(data));
			UIManager.Open("pageExplore", ClassManager.Get<LuaUIOptions>().SetTable(luaTable));
		}
	}

	private static LuaTable CreateLegacySourceData(ExploreBossSightCellData data)
	{
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("toggle_finish", data.toggle_finish);
		luaTable.Set("id", data.id);
		luaTable.Set("data", CreateLegacyExploreTable(data.data));
		return luaTable;
	}

	private static LuaTable CreateLegacyExploreTable(TDExplore explore)
	{
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		LuaTable luaTable2 = LuaManager.GetLuaEnv().NewTable();
		for (int i = 0; i < explore.fillerspawner.Count; i++)
		{
			luaTable2.Set(i + 1, explore.fillerspawner.get_Item(i));
		}
		luaTable.Set("id", explore.id);
		luaTable.Set("regionid", explore.regionid);
		luaTable.Set("category", explore.category);
		luaTable.Set("filler", explore.filler);
		luaTable.Set("fillerspawner", luaTable2);
		luaTable.Set("fillercount", explore.fillercount);
		luaTable.Set("ExploreIcon", GetFirstResource(explore.exploreIcon));
		luaTable.Set("ExploreTexture", GetFirstResource(explore.exploreTexture));
		luaTable.Set("exploreName", explore.exploreName?.value ?? string.Empty);
		luaTable.Set("introducetext", explore.introducetext?.value ?? string.Empty);
		return luaTable;
	}

	public static string GetFirstResource(IReadOnlyList<string> values)
	{
		if (values == null || values.Count <= 0 || string.IsNullOrEmpty(values.get_Item(0)))
		{
			return string.Empty;
		}
		return values.get_Item(0);
	}
}
