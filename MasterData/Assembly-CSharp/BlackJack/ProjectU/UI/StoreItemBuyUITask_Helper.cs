using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public static class StoreItemBuyUITask_Helper
{
	private static UIIntent m_callIntent;

	private static Action<bool> m_callBack;

	public static void BuySoulStoneItem(int p1, UIIntent p2 = null, Action<bool> p3 = null)
	{
		FixedStore fixedStore = GameStaticVar.gamePlayer._0024fvD(36);
		if (fixedStore == null)
		{
			return;
		}
		m_callBack = p3;
		m_callIntent = p2;
		BagItem bagItem = null;
		int p4 = 0;
		int p5 = 0;
		foreach (FixedStoreItem item in fixedStore._0024qIb())
		{
			if (!StoreGoldPanel.IsShouldShow(item))
			{
				continue;
			}
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.Cfg.ItemId);
			if (configDataItemInfo == null)
			{
				continue;
			}
			ConfigDataSelfSelectedBoxInfo configDataSelfSelectedBoxInfo = ConfigDataLoader.Instance.GetConfigDataSelfSelectedBoxInfo(configDataItemInfo.FunParams.get_Item(0));
			if (configDataSelfSelectedBoxInfo == null)
			{
				continue;
			}
			for (int i = 0; i < configDataSelfSelectedBoxInfo.InnerItems.Count; i++)
			{
				ItemInfo itemInfo = configDataSelfSelectedBoxInfo.InnerItems.get_Item(i);
				if (itemInfo.ItemId == p1)
				{
					p5 = i;
					bagItem = new BagItem(itemInfo.ItemType, itemInfo.ItemId, itemInfo.Count);
					break;
				}
			}
			if (bagItem != null)
			{
				p4 = item._0024sib();
				break;
			}
		}
		if (bagItem == null)
		{
			OnResult(p1: false);
		}
		else
		{
			BuyFixStoreItem(StoreId.StoreId_SoulStone, p4, bagItem, p5);
		}
	}

	public static void BuyFixStoreItem(StoreId p1, int p2, BagItem p3, int p4)
	{
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo((int)p1);
		FixedStore fixedStore = GameStaticVar.gamePlayer._0024fvD((int)p1);
		if (configDataStoreInfo == null || fixedStore == null)
		{
			OnResult(p1: false);
			return;
		}
		GoldWareItemData goldWareItemData = default;
		bool flag = false;
		int num = 0;
		DateTime p5 = GameStaticVar.gamePlayer._0024PUd();
		foreach (FixedStoreItem item in fixedStore._0024qIb())
		{
			if (StoreGoldPanel.IsShouldShow(item) && item.Cfg.ID == p2)
			{
				goldWareItemData.currencyType = item._0024tib();
				goldWareItemData.info = item._0024Sib();
				goldWareItemData.price = item._0024Tib(p5);
				goldWareItemData.storeitemId = item._0024sib();
				goldWareItemData.storeitemIdx = num++;
				goldWareItemData.showrefresh = item._0024DIb();
				goldWareItemData.refreshTime = item._0024eIb();
				goldWareItemData.limittimes = item._0024Zib();
				goldWareItemData.maxtimes = item._0024aIb();
				goldWareItemData.refreshType = item.RefreshType;
				goldWareItemData.resetParam = item.ResetParam;
				goldWareItemData.lockedType = item.LockType;
				goldWareItemData.lockParam1 = item._0024jIb();
				goldWareItemData.lockLevel = item._0024JIb();
				goldWareItemData.normalprice = item._0024zib();
				goldWareItemData.hasdiscount = item._0024Vib(p5);
				goldWareItemData.itemrandom = null;
				goldWareItemData.itemfix = item;
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			OnResult(p1: false);
			return;
		}
		StoreItemBuyUITask.StartTask(goldWareItemData, p3, (int p6) =>
		{
			bool flag2 = OnBuyFixStoreItemRet(p1, p2, p4, p6);
			if (!flag2)
			{
				OnResult(p1: false);
			}
			return flag2;
		}, goldWareItemData.info.Count);
	}

	private static bool OnBuyFixStoreItemRet(StoreId p1, int p2, int p3, int p4)
	{
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo((int)p1);
		if (configDataStoreInfo == null)
		{
			return false;
		}
		if (configDataStoreInfo.Type == StoreType.StoreType_Fixed)
		{
			FixedStore fixedStore = GameStaticVar.gamePlayer._0024fvD((int)p1);
			if (fixedStore == null)
			{
				return false;
			}
			FixedStoreItem fixedStoreItem = fixedStore._0024rIb(p2);
			if (fixedStoreItem == null)
			{
				return false;
			}
			int p5 = int.MinValue;
			if (GameStaticVar.gamePlayer._0024aXd(fixedStore, fixedStoreItem, p4, out p5))
			{
				StoreBuyFixItemNetTask storeBuyFixItemNetTask = new StoreBuyFixItemNetTask((int)p1, p2, p3, p4);
				storeBuyFixItemNetTask.OnAck = OnFixedStoreBuytemAck;
				storeBuyFixItemNetTask.Start();
				return true;
			}
			StoreUICtrl.OnStoreError(p5, fixedStoreItem);
			if (p5 == 5002)
			{
				ItemGetApproachUITask.NotEnoughToPay(ItemType.ItemType_Currency, fixedStoreItem._0024tib(), m_callIntent, StoreUICtrl.CloseWndBuy);
			}
		}
		return false;
	}

	private static void OnFixedStoreBuytemAck(int p1, int p2, int p3, List<BagItem> p4)
	{
		if (p1 != 0)
		{
			StoreUITask.HandleNetError(p2, p3, p1);
			OnResult(p1: false);
			return;
		}
		if (p4 != null && p4.Count > 0)
		{
			if (p2 == 36)
			{
				ShowRewardUITask.StartUITask(p4, p2: false, () =>
				{
					BagUtilty.TryShowBagSoulFullWarning(null);
				});
			}
			else
			{
				ShowRewardUITask.StartUITask(p4);
			}
		}
		else
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SkinGetSucceed);
		}
		OnResult(p1: true);
	}

	private static void OnResult(bool p1)
	{
		m_callIntent = null;
		if (m_callBack != null)
		{
			Action<bool> callBack = m_callBack;
			m_callBack = null;
			callBack(p1);
		}
	}
}
