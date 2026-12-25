using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class ActivityStoreUICtrl : UIControllerBase
{
	public struct StoreRechageItemUIData
	{
		public ConfigDataRechargeStoreItemInfo rechargeitem;

		public int goodsdkidx;
	}

	private BagGiftUITask bagGiftTask;

	private StoreItemBuyUITask itemBuyTask;

	private List<object> BuyFuncParam = new List<object>(2);

	public List<CurrencyType> m_useCurrency = new List<CurrencyType>();

	public StoreGoldPanel m_goldStoreCtrl;

	public StoreCurrencyBar m_storeCurrencyCtrl;

	public ActivityStoreUITask m_taskBelong;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_commonUIState;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goCurrency;

	[AutoBind("./Panel/Shop", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goGold;

	public ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_storeCurrencyCtrl = GameObjectUtility.AddControllerToGameObject<StoreCurrencyBar>(m_goCurrency);
		m_goldStoreCtrl = GameObjectUtility.AddControllerToGameObject<StoreGoldPanel>(m_goGold);
		m_goldStoreCtrl.OnContentChange = OnGoldStoreContentChange;
		m_goldStoreCtrl.Init(3);
		m_goldStoreCtrl.BuyOperation = OnBuyGoldGoods;
	}

	public override void Clear()
	{
		base.Clear();
		StopAllCoroutines();
	}

	public UIProcess CreateShowUIProcess()
	{
		if (m_commonUIState != null)
		{
			UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_commonUIState, "Show", p3: false, p4: true);
			return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
		}
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> p1) =>
		{
			gameObject.SetActive(value: true);
			p1(obj: true);
		});
	}

	public UIProcess CreateHideUIProcess()
	{
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> p1) =>
		{
			gameObject.SetActive(value: false);
			p1(obj: true);
		});
	}

	public void ShowStore(StoreId p1)
	{
		ShowGoldShop(p1);
	}

	private void ShowGoldShop(StoreId p1)
	{
		m_goldStoreCtrl.UpdateContent(p1);
		m_storeCurrencyCtrl.Show(m_goldStoreCtrl.useCurrency);
	}

	private void OnGoldStoreContentChange()
	{
		m_storeCurrencyCtrl.Show(m_goldStoreCtrl.useCurrency);
	}

	public void Refresh()
	{
		m_goldStoreCtrl.Refresh();
		m_storeCurrencyCtrl.Refresh();
	}

	private void OnRandStoreItemBuyAck(int p1, List<BagItem> p2)
	{
		if (p1 != 0)
		{
			TipWindowUITask.ShowTipWindow(p1, TipWindowUITask.TipType.Normal);
			return;
		}
		Refresh();
		if (p2 != null && p2.Count > 0)
		{
			ShowRewardUITask.StartUITask(p2);
		}
	}

	private void OnFixedStoreBuytemAck(int p1, int p2, int p3, List<BagItem> p4)
	{
		if (p1 != 0)
		{
			StoreUITask.HandleNetError(p2, p3, p1);
			return;
		}
		Debug.Log("OnBuyItemAck:" + p1);
		Refresh();
		if (p4 != null && p4.Count > 0)
		{
			ShowRewardUITask.StartUITask(p4);
		}
		else
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SkinGetSucceed);
		}
	}

	private void OnBuyGoldGoods(int p1, GoldWareItemData p2)
	{
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo(p1);
		if (configDataStoreInfo == null)
		{
			Debug.Log("Miss Store:" + p1);
			return;
		}
		if (configDataStoreInfo.Type == StoreType.StoreType_Fixed)
		{
			FixedStore fixedStore = PlayerContext.GamePlayer._0024fvD(p1);
			if (fixedStore == null)
			{
				Debug.Log("Miss FixedStore:" + p1);
				return;
			}
			FixedStoreItem fixedStoreItem = fixedStore._0024rIb(p2.storeitemId);
			if (fixedStoreItem == null)
			{
				Debug.Log("Miss StoreItem:" + p2.storeitemId);
				return;
			}
			if (fixedStoreItem._0024cIb())
			{
				Debug.Log("SelOut StoreItem:" + p2.storeitemId);
				return;
			}
			if (fixedStoreItem.LockType == StoreItemUnlockType.StoreItemUnlockType_PrestigeLevel)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PrestigeLevelNoReach);
				return;
			}
			if (fixedStoreItem.LockType == StoreItemUnlockType.StoreItemUnlockType_WayPointEvent)
			{
				int storeItemUnlockParam = fixedStoreItem.Cfg.StoreItemUnlockParam1;
				ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(storeItemUnlockParam);
				if (configDataWayPointEventInfo != null)
				{
					TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_WayPointLock), ConfigDataUtils._0024Shb(configDataWayPointEventInfo.NameStrKey)));
				}
				else
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_WayPointLock);
				}
				return;
			}
			ItemInfo itemInfo = fixedStoreItem._0024Sib();
			if (UIUtility.GetItemFunType(itemInfo.ItemId, itemInfo.ItemType) == ItemFunType.ItemFunType_SelfSelectedBox)
			{
				BagItem p3 = new BagItem(itemInfo.ItemType, itemInfo.ItemId, 1);
				BuyFuncParam.Clear();
				BuyFuncParam.Add(p1);
				BuyFuncParam.Add(p2);
				bagGiftTask = BagGiftUITask.StartUITask(p3, OnSelectTreasureItem, BagGiftUITask.ItemUseType.Store);
			}
			else
			{
				GoldItemBuyReq(p1, p2);
			}
			return;
		}
		PlayerContext.GamePlayer._0024maD(p1, out var p4, out var _);
		if (p4 == null)
		{
			Debug.Log("Miss RStore" + p1);
			return;
		}
		RandomStoreItem randomStoreItem = p4._0024ZKb(p2.storeitemIdx);
		if (randomStoreItem == null)
		{
			Debug.Log("Miss RStoreItem" + p2.storeitemIdx);
			return;
		}
		if (randomStoreItem.Bought)
		{
			Debug.Log("Bought RStoreItem" + p2.storeitemIdx);
			return;
		}
		ItemInfo itemInfo2 = randomStoreItem._0024elb();
		if (UIUtility.GetItemFunType(itemInfo2.ItemId, itemInfo2.ItemType) == ItemFunType.ItemFunType_SelfSelectedBox)
		{
			BuyFuncParam.Clear();
			BuyFuncParam.Add(p1);
			BuyFuncParam.Add(p2);
			BagItem p6 = new BagItem(itemInfo2.ItemType, itemInfo2.ItemId, 1);
			bagGiftTask = BagGiftUITask.StartUITask(p6, OnSelectTreasureItem, BagGiftUITask.ItemUseType.Store);
		}
		else
		{
			GoldItemBuyReq(p1, p2);
		}
	}

	private void OnSelectTreasureItem(BagItem p1, BagItem p2, int p3)
	{
		if (BuyFuncParam.Count > 1)
		{
			if (BuyFuncParam.Count > 2)
			{
				BuyFuncParam.set_Item(2, (object)p3);
			}
			else
			{
				BuyFuncParam.Add(p3);
			}
			itemBuyTask = StoreItemBuyUITask.StartTask(BuyFuncParam.get_Item(1), p2, OnBuyCtrlRet);
		}
	}

	public void GoldItemBuyReq(int p1, GoldWareItemData p2)
	{
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo(p1);
		if (configDataStoreInfo == null)
		{
			return;
		}
		if (configDataStoreInfo.Type == StoreType.StoreType_Fixed)
		{
			FixedStore fixedStore = PlayerContext.GamePlayer._0024fvD(p1);
			if (fixedStore == null)
			{
				return;
			}
			FixedStoreItem fixedStoreItem = fixedStore._0024rIb(p2.storeitemId);
			if (fixedStoreItem != null && !fixedStoreItem._0024cIb())
			{
				if (fixedStoreItem.LockType == StoreItemUnlockType.StoreItemUnlockType_PrestigeLevel)
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PrestigeLevelNoReach);
					return;
				}
				if (fixedStoreItem.LockType == StoreItemUnlockType.StoreItemUnlockType_WayPointEvent)
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_WayPointLock);
					return;
				}
				BuyFuncParam.Clear();
				BuyFuncParam.Add(p1);
				BuyFuncParam.Add(p2);
				itemBuyTask = StoreItemBuyUITask.StartTask(p2, null, OnBuyCtrlRet);
			}
			return;
		}
		PlayerContext.GamePlayer._0024maD(p1, out var p3, out var _);
		if (p3 != null)
		{
			RandomStoreItem randomStoreItem = p3._0024ZKb(p2.storeitemIdx);
			if (randomStoreItem != null && !randomStoreItem.Bought)
			{
				BuyFuncParam.Clear();
				BuyFuncParam.Add(p1);
				BuyFuncParam.Add(p2);
				itemBuyTask = StoreItemBuyUITask.StartTask(p2, null, OnBuyCtrlRet);
			}
		}
	}

	private void OnStoreError(int p1, FixedStoreItem p2)
	{
		switch (p1)
		{
		case 2006:
		case 3001:
			CommonUtility.ShowErrorCodeStringInfo(p1);
			break;
		case 5002:
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo((int)p2._0024tib());
			if (configDataItemInfo != null)
			{
				TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_NotEnough), ConfigDataUtils._0024Shb(configDataItemInfo.ItemNameStrKey)));
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(p1);
			}
			break;
		}
		default:
			StoreUITask.HandleNetError(p2, p1);
			break;
		}
	}

	public bool OnBuyCtrlRet(int p1)
	{
		bool flag = true;
		if (BuyFuncParam.Count > 1)
		{
			int p2 = (int)BuyFuncParam.get_Item(0);
			object obj = BuyFuncParam.get_Item(1);
			int p3 = -1;
			if (BuyFuncParam.Count > 2)
			{
				p3 = (int)BuyFuncParam.get_Item(2);
			}
			if (obj is GoldWareItemData goldWareItemData)
			{
				flag = OnGoldBuyConfirm(p2, goldWareItemData.storeitemId, goldWareItemData.storeitemIdx, p3, p1);
			}
			else if (obj is GiftWareItemData)
			{
				GameDoPay.GiftStoreBuyReq(((GiftWareItemData)obj).ItemCfg, p1);
			}
			else if (obj is PrivilegeWareItemData)
			{
				GameDoPay.GiftStoreBuyReq(((PrivilegeWareItemData)obj).ItemCfg, 1);
			}
		}
		if (flag && bagGiftTask != null)
		{
			bagGiftTask.Pause();
			bagGiftTask = null;
		}
		return flag;
	}

	private bool OnGoldBuyConfirm(int p1, int p2, int p3, int p4 = -1, int p5 = 1)
	{
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo(p1);
		if (configDataStoreInfo == null)
		{
			return false;
		}
		if (configDataStoreInfo.Type == StoreType.StoreType_Fixed)
		{
			FixedStore fixedStore = PlayerContext.GamePlayer._0024fvD(p1);
			if (fixedStore == null)
			{
				return false;
			}
			FixedStoreItem fixedStoreItem = fixedStore._0024rIb(p2);
			if (fixedStoreItem == null)
			{
				return false;
			}
			int p6 = int.MinValue;
			if (PlayerContext.GamePlayer._0024aXd(fixedStore, fixedStoreItem, p5, out p6))
			{
				StoreBuyFixItemNetTask storeBuyFixItemNetTask = new StoreBuyFixItemNetTask(p1, p2, p4, p5);
				storeBuyFixItemNetTask.OnAck = OnFixedStoreBuytemAck;
				storeBuyFixItemNetTask.Start();
				return true;
			}
			OnStoreError(p6, fixedStoreItem);
		}
		return false;
	}
}
