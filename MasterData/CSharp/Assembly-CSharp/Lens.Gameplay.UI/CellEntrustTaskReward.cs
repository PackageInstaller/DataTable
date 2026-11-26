using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.UI.Util;
using XLua;

namespace Lens.Gameplay.UI;

public class CellEntrustTaskReward : UILuaModule
{
	public void SetRewardData(string rewardStr, int index)
	{
		List<RangeRewardData> list = DataUtil.ParseRangeRewardConfig(rewardStr);
		if (index >= 0 && index < list.Count)
		{
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			luaTable.Set("itemType", list.get_Item(index).itemType);
			luaTable.Set("itemId", list.get_Item(index).itemId);
			luaTable.Set("itemNumTxt", list.get_Item(index).itemNumTxt);
			scriptObject.DoAction("setTaskRewardData", luaTable);
		}
	}

	public void SetRewardData(int itemType, int itemId, int itemNum, string itemNumTxt = "")
	{
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("itemType", itemType);
		luaTable.Set("itemId", itemId);
		luaTable.Set("itemNum", itemNum);
		if (itemNumTxt != "")
		{
			luaTable.Set("itemNumTxt", itemNumTxt);
		}
		scriptObject.DoAction("setTaskRewardData", luaTable);
	}

	public override void SetUiName()
	{
		uiName = "cellEntrustTaskReward";
	}
}
