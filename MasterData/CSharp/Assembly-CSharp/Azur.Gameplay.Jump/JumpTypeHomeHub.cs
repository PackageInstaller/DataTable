using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using XLua;

namespace Azur.Gameplay.Jump;

public class JumpTypeHomeHub : JumpTypeBase
{
	public override DataConst.CommonJumpType jumpType => DataConst.CommonJumpType.HomeHub;

	public override bool Jump(TDCommonJump jumpCfg, JumpParamBase extraParam, bool ignoreProxyType)
	{
		int.TryParse(jumpCfg.condition.Split('|')[0].Split('#')[1], out var result);
		int type = TDBaseTable<TDHomeBuildingGroupTable, TDHomeBuildingGroup, int>.GetData(result).type;
		HomeStore store = StoreManager.GetStore<HomeStore>();
		List<int> allBuildGuidByGroupId = store.GetAllBuildGuidByGroupId(result);
		string page = jumpCfg.page;
		Page page2 = UIManager.GetPage(page);
		int num = 0;
		for (int i = 0; i < allBuildGuidByGroupId.Count; i++)
		{
			int num2 = allBuildGuidByGroupId.get_Item(i);
			if (store.ProductModule.CheckProduceQueueAvaliable((uint)num2))
			{
				num = num2;
				break;
			}
		}
		if (num == 0 && allBuildGuidByGroupId.Count > 0)
		{
			num = allBuildGuidByGroupId.get_Item(0);
		}
		HomeBuildData buildData = store.GetBuildData((uint)num);
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		List<string> param = jumpCfg.param;
		int result2 = 0;
		if (param != null && param.Count > 0)
		{
			int.TryParse(param.get_Item(0), out result2);
		}
		if (extraParam is JumpParamLuaShit { luaTable: var luaTable2 })
		{
			luaTable.Set("parentId", luaTable2.SafeGet<int>("parentId"));
			luaTable.Set("fromBuildId", luaTable2.SafeGet<int>("fromBuildId"));
			luaTable.Set("parentPageGuid", luaTable2.SafeGet<int>("parentPageGuid"));
			int num3 = luaTable2.SafeGet<int>("itemId");
			if (num3 != 0)
			{
				result2 = num3;
			}
		}
		luaTable.Set("itemId", result2);
		int groupId = TDBaseTable<TDHomeBuildingProductionTable, TDHomeBuildingProduction, int>.GetData((int)buildData.buildId).groupId;
		int num4 = 0;
		int value = 0;
		if (groupId == 21)
		{
			num4 = TDAccessoryProductTable.TryGetProductIdByAccessoryId(result2);
		}
		else
		{
			num4 = TDBaseTable<TDProductsTable, TDProducts, int>.GetInstance().GetIdByGroupAndReward(groupId, result2);
			value = TDBaseTable<TDProductsTable, TDProducts, int>.GetData(num4).tabId;
		}
		LuaTable luaTable3 = LuaManager.GetLuaEnv().NewTable();
		luaTable3.Set("buildingGuid", buildData.guid);
		luaTable3.Set("buildType", type);
		luaTable3.Set("buildingId", buildData.buildId);
		luaTable3.Set("isFromHomeCenter", value: true);
		luaTable3.Set("jumpTab", luaTable);
		luaTable3.Set("selectTabId", value);
		luaTable3.Set("selProductId", num4);
		SetJumpParam(luaTable3, jumpCfg.param);
		if (page2 != null && page != "pageProductAccessoryNew")
		{
			UIManager.Close(page);
		}
		UIManager.Open(page, ClassManager.Get<LuaUIOptions>().SetTable(luaTable3));
		return true;
	}
}
