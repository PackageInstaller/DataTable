using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.UI;
using XLua;

namespace Azur.Gameplay.Jump;

public class JumpTypePageBigMapHomeTrace : JumpTypeBase
{
	private const string PAGE_BIG_MAP_NAME = "pageBigMap";

	public override DataConst.CommonJumpType jumpType => DataConst.CommonJumpType.PageBigMap_HomeTrace;

	public override bool Jump(TDCommonJump jumpCfg, JumpParamBase extraParam, bool ignoreProxyType)
	{
		_ = jumpCfg.id;
		int num = 0;
		if (extraParam is JumpParamLuaShit jumpParamLuaShit)
		{
			LuaTable luaTable = jumpParamLuaShit.luaTable.SafeGet<LuaTable>("jumpParams");
			if (luaTable != null)
			{
				int num2 = luaTable.SafeGet<int>("1");
				if (num2 != 0)
				{
					num = num2;
				}
			}
		}
		int intVal = TDGameTable.GetData("HOME_ID").intVal;
		TDWorldBorthposTable.QueryCityBirthPos(intVal, out var pointId);
		TDWorldBorthpos data = TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetData(pointId);
		TDWorldFilterMark data2 = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(num);
		MapStore store = StoreManager.GetStore<MapStore>();
		string iconPath = string.Empty;
		string iconBg = string.Empty;
		if (data2.id > 0)
		{
			iconPath = data2.icon[0];
			iconBg = data2.iconBg[0];
		}
		store.SetNodeTargetTracingRaw((uint)intVal, 98, num, data.GetPosition(), iconPath, iconBg, jumpCfg.text.get_Item(0).value, jumpCfg.text.get_Item(1).value);
		int curSceneAreaListFirstId = TDWorldAreaTable.GetCurSceneAreaListFirstId(intVal);
		PageBigMapOptions pageBigMapOptions = ClassManager.Get<PageBigMapOptions>();
		pageBigMapOptions.areaId = curSceneAreaListFirstId;
		pageBigMapOptions.hasHomeTrace = true;
		UIManager.Open("pageBigMap", pageBigMapOptions);
		return true;
	}
}
