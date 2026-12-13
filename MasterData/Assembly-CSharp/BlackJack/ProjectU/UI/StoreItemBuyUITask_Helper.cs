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

	public static void BuySoulStoneItem(int _1, UIIntent _1 = null, Action<bool> _1 = null)
	{
		FixedStore fixedStore = GameStaticVar.gamePlayer._0024nOD(36);
		if (fixedStore == null)
		{
			return;
		}
		m_callBack = _1;
		m_callIntent = _1;
		BagItem bagItem = null;
		int num = 0;
		int num2 = 0;
		foreach (FixedStoreItem item in fixedStore._0024Hib())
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
				if (itemInfo.ItemId == _1)
				{
					num2 = i;
					bagItem = new BagItem(itemInfo.ItemType, itemInfo.ItemId, itemInfo.Count);
					break;
				}
			}
			if (bagItem != null)
			{
				num = item._0024JHb();
				break;
			}
		}
		if (bagItem == null)
		{
			OnResult(_1: false);
		}
		else
		{
			BuyFixStoreItem(StoreId.StoreId_SoulStone, num, bagItem, num2);
		}
	}

	public static void BuyFixStoreItem(StoreId _1, int _1, BagItem _1, int _1)
	{
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo((int)_1);
		FixedStore fixedStore = GameStaticVar.gamePlayer._0024nOD((int)_1);
		if (configDataStoreInfo == null || fixedStore == null)
		{
			OnResult(_1: false);
			return;
		}
		GoldWareItemData goldWareItemData = default;
		bool flag = false;
		int num = 0;
		DateTime dateTime = GameStaticVar.gamePlayer._0024Jpd();
		foreach (FixedStoreItem item in fixedStore._0024Hib())
		{
			if (StoreGoldPanel.IsShouldShow(item) && item.Cfg.ID == _1)
			{
				goldWareItemData.currencyType = item._0024KHb();
				goldWareItemData.info = item._0024kHb();
				goldWareItemData.price = item._0024lHb(dateTime);
				goldWareItemData.storeitemId = item._0024JHb();
				goldWareItemData.storeitemIdx = num++;
				goldWareItemData.showrefresh = item._0024vHb();
				goldWareItemData.refreshTime = item._0024VHb();
				goldWareItemData.limittimes = item._0024rHb();
				goldWareItemData.maxtimes = item._0024RHb();
				goldWareItemData.refreshType = item.RefreshType;
				goldWareItemData.resetParam = item.ResetParam;
				goldWareItemData.lockedType = item.LockType;
				goldWareItemData.lockParam1 = item._0024Aib();
				goldWareItemData.lockLevel = item._0024bib();
				goldWareItemData.normalprice = item._0024QHb();
				goldWareItemData.hasdiscount = item._0024nHb(dateTime);
				goldWareItemData.itemrandom = null;
				goldWareItemData.itemfix = item;
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			OnResult(_1: false);
			return;
		}
		StoreItemBuyUITask.StartTask(goldWareItemData, _1, (int num2) =>
		{
			bool flag2 = OnBuyFixStoreItemRet(_1, _1, _1, num2);
			if (!flag2)
			{
				OnResult(_1: false);
			}
			return flag2;
		}, goldWareItemData.info.Count);
	}

	private static bool OnBuyFixStoreItemRet(StoreId _1, int _1, int _1, int _1)
	{
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo((int)_1);
		if (configDataStoreInfo == null)
		{
			return false;
		}
		if (configDataStoreInfo.Type == StoreType.StoreType_Fixed)
		{
			FixedStore fixedStore = GameStaticVar.gamePlayer._0024nOD((int)_1);
			if (fixedStore == null)
			{
				return false;
			}
			FixedStoreItem fixedStoreItem = fixedStore._0024Iib(_1);
			if (fixedStoreItem == null)
			{
				return false;
			}
			int _2 = int.MinValue;
			if (GameStaticVar.gamePlayer._0024uRd(fixedStore, fixedStoreItem, _1, out _2))
			{
				StoreBuyFixItemNetTask storeBuyFixItemNetTask = new StoreBuyFixItemNetTask((int)_1, _1, _1, _1);
				storeBuyFixItemNetTask.OnAck = OnFixedStoreBuytemAck;
				storeBuyFixItemNetTask.Start();
				return true;
			}
			StoreUICtrl.OnStoreError(_2, fixedStoreItem);
			if (_2 == 5002)
			{
				ItemGetApproachUITask.NotEnoughToPay(ItemType.ItemType_Currency, fixedStoreItem._0024KHb(), m_callIntent, StoreUICtrl.CloseWndBuy);
			}
		}
		return false;
	}

	private static void OnFixedStoreBuytemAck(int _1, int _1, int _1, List<BagItem> _1)
	{
		if (_1 != 0)
		{
			StoreUITask.HandleNetError(_1, _1, _1);
			OnResult(_1: false);
			return;
		}
		if (_1 != null && _1.Count > 0)
		{
			if (_1 == 36)
			{
				ShowRewardUITask.StartUITask(_1, _1: false, () =>
				{
					BagUtilty.TryShowBagSoulFullWarning(null);
				});
			}
			else
			{
				ShowRewardUITask.StartUITask(_1);
			}
		}
		else
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SkinGetSucceed);
		}
		OnResult(_1: true);
	}

	private static void OnResult(bool _1)
	{
		m_callIntent = null;
		if (m_callBack != null)
		{
			Action<bool> callBack = m_callBack;
			m_callBack = null;
			callBack(_1);
		}
	}
}
