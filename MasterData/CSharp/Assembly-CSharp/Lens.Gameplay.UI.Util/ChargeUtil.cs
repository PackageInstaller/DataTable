using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using XLua;

namespace Lens.Gameplay.UI.Util;

public class ChargeUtil
{
	public delegate void OnDiamondExchangeSuccCallback(bool freeDiamondOnly);

	public static void CommonDiamondExchangeCheck(int needNum, OnDiamondExchangeSuccCallback sucCallback, string desc = null)
	{
		int itemType = 10;
		int num = 1;
		int num2 = 901;
		ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(itemType, num);
		ItemManager.ItemConfigData payDiamondConfig = AzurWorld.ItemMgr.getItemConfig(itemType, num2);
		long currencyNum = AzurWorld.playerMgr.myPlayerData.GetCurrencyNum(num);
		if (currencyNum >= needNum)
		{
			sucCallback?.Invoke(freeDiamondOnly: true);
			return;
		}
		long needExchangeNum = needNum - currencyNum;
		long curPayDiamondNum = AzurWorld.playerMgr.myPlayerData.GetCurrencyNum(num2);
		PageCommonTipCostParams pageCommonTipCostParams = ClassManager.Get<PageCommonTipCostParams>();
		pageCommonTipCostParams.itemList = new List<CellIconBag.CellIconBagParams>();
		pageCommonTipCostParams.itemList.Add(new CellIconBag.CellIconBagParams
		{
			itemType = itemType,
			itemId = num,
			itemNum = (int)currencyNum,
			itemNumTxt = ((currencyNum == 0L) ? " 0 " : currencyNum.ToString()),
			notShowAccess = true
		});
		pageCommonTipCostParams.itemList.Add(new CellIconBag.CellIconBagParams
		{
			itemType = itemType,
			itemId = num2,
			itemNum = (int)needExchangeNum,
			notShowAccess = true
		});
		pageCommonTipCostParams.txtContent = TDWordsTable.Get("notice_currency_crystal_exchange", needNum, itemConfig.name, currencyNum, itemConfig.name, needExchangeNum, payDiamondConfig.name);
		pageCommonTipCostParams.confirmCallback = () =>
		{
			if (CheckPaidDiamondNoDebt())
			{
				if (needExchangeNum <= curPayDiamondNum)
				{
					sucCallback?.Invoke(freeDiamondOnly: false);
				}
				else
				{
					PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
					pageCommonTipParams.txtContent = TDWordsTable.Get("notice_goto_recharge", payDiamondConfig.name);
					pageCommonTipParams.confirmCallback = () =>
					{
						AzurWorld.JumpMgr.JumpToCs(10066);
					};
					GameUtil.ShowCommonTip(pageCommonTipParams);
				}
			}
		};
		GameUtil.ShowCommonTipCost(pageCommonTipCostParams);
	}

	public static bool CheckPaidDiamondNoDebt()
	{
		if (AzurWorld.BagMgr == null)
		{
			return true;
		}
		int itemId = 901;
		int itemId2 = 902;
		if (AzurWorld.BagMgr.GetDebtNum(itemId) > 0 || AzurWorld.BagMgr.GetDebtNum(itemId2) > 0)
		{
			LuaTable luaTable = LuaShitManager.SystemConst.Get<LuaTable>("enum");
			LuaShitManager.SystemBreakManager.DoAction("jumpTo", luaTable.Get<int>("payToFreeExchangeSystem"));
			return false;
		}
		int itemId3 = 1;
		if (AzurWorld.BagMgr.GetDebtNum(itemId3) > 0)
		{
			LuaTable luaTable2 = LuaShitManager.SystemConst.Get<LuaTable>("enum");
			LuaShitManager.SystemBreakManager.DoAction("jumpTo", luaTable2.Get<int>("payToFreeExchangeSystem"));
			return false;
		}
		return true;
	}
}
