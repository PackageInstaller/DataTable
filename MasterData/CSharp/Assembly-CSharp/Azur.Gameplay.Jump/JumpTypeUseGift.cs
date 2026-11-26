using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using XLua;

namespace Azur.Gameplay.Jump;

public class JumpTypeUseGift : JumpTypeBase
{
	public override DataConst.CommonJumpType jumpType => DataConst.CommonJumpType.UseGift;

	public override bool Jump(TDCommonJump jumpCfg, JumpParamBase extraParam, bool ignoreProxyType)
	{
		int num = 0;
		int value = 0;
		if (extraParam is JumpParamLuaShit jumpParamLuaShit)
		{
			num = jumpParamLuaShit.luaTable.SafeGet<int>("itemId");
			value = jumpParamLuaShit.luaTable.SafeGet<int>("itemNum");
		}
		int result = 0;
		List<string> param = jumpCfg.param;
		if (param != null && param.Count > 0)
		{
			int.TryParse(jumpCfg.param.get_Item(0), out result);
		}
		int num2 = 0;
		num2 = ((result != 0) ? GetGifts(result, num) : OnGetFirstGiftItem(num));
		if (num2 == 0)
		{
			AzurWorld.FlymsgManager.ShowNormalMsgByKey("notice_open_box_not_exist");
			return false;
		}
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("itemId", num2);
		luaTable.Set("targetItemId", num);
		luaTable.Set("itemNum", value);
		UIManager.Open("pageBagUseGift", ClassManager.Get<LuaUIOptions>().SetTable(luaTable));
		return true;
	}

	private int OnGetFirstGiftItem(int optionItemId)
	{
		foreach (TDCommonItem item in TDCommonItemTable.OnGetAllFixAndSelectGiftList())
		{
			if (AzurWorld.ItemMgr.GetItemNum(DataConst.ResType.commonItem, item.id) <= 0)
			{
				continue;
			}
			List<RewardData> list = item.OnGetGiftBagRewardList();
			if (list == null)
			{
				continue;
			}
			foreach (RewardData item2 in list)
			{
				if (item2.itemId == optionItemId)
				{
					return item.id;
				}
			}
		}
		return 0;
	}

	private int GetGifts(int giftType, int optionItemId)
	{
		List<TDCommonItem> allDataByType = TDCommonItemTable.GetAllDataByType(giftType);
		allDataByType.Sort(OnGiftSort);
		foreach (TDCommonItem item in allDataByType)
		{
			if (AzurWorld.ItemMgr.GetItemNum(DataConst.ResType.commonItem, item.id) <= 0)
			{
				continue;
			}
			foreach (RewardData item2 in item.OnGetGiftBagRewardList())
			{
				if (item2.itemId == optionItemId)
				{
					return item.id;
				}
			}
		}
		return 0;
	}

	private int OnGiftSort(TDCommonItem item1, TDCommonItem item2)
	{
		_ = item1.rarity;
		_ = item2.rarity;
		return item1.id.CompareTo(item2.id);
	}
}
