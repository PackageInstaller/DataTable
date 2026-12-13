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
			UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_commonUIState, "Show", false, true);
			return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
		}
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> action) =>
		{
			gameObject.SetActive(value: true);
			action(obj: true);
		});
	}

	public UIProcess CreateHideUIProcess()
	{
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> action) =>
		{
			gameObject.SetActive(value: false);
			action(obj: true);
		});
	}

	public void ShowStore(StoreId _1)
	{
		ShowGoldShop(_1);
	}

	private void ShowGoldShop(StoreId _1)
	{
		m_goldStoreCtrl.UpdateContent(_1);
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

	private void OnRandStoreItemBuyAck(int _1, List<BagItem> _1)
	{
		if (_1 != 0)
		{
			TipWindowUITask.ShowTipWindow(_1, TipWindowUITask.TipType.Normal);
			return;
		}
		Refresh();
		if (_1 != null && _1.Count > 0)
		{
			ShowRewardUITask.StartUITask(_1);
		}
	}

	private void OnFixedStoreBuytemAck(int _1, int _1, int _1, List<BagItem> _1)
	{
		if (_1 != 0)
		{
			StoreUITask.HandleNetError(_1, _1, _1);
			return;
		}
		Debug.Log("OnBuyItemAck:" + _1);
		Refresh();
		if (_1 != null && _1.Count > 0)
		{
			ShowRewardUITask.StartUITask(_1);
		}
		else
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SkinGetSucceed);
		}
	}

	private void OnBuyGoldGoods(int _1, GoldWareItemData _1)
	{
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo(_1);
		if (configDataStoreInfo == null)
		{
			Debug.Log("Miss Store:" + _1);
			return;
		}
		if (configDataStoreInfo.Type == StoreType.StoreType_Fixed)
		{
			FixedStore fixedStore = PlayerContext.GamePlayer._0024nOD(_1);
			if (fixedStore == null)
			{
				Debug.Log("Miss FixedStore:" + _1);
				return;
			}
			FixedStoreItem fixedStoreItem = fixedStore._0024Iib(_1.storeitemId);
			if (fixedStoreItem == null)
			{
				Debug.Log("Miss StoreItem:" + _1.storeitemId);
				return;
			}
			if (fixedStoreItem._0024THb())
			{
				Debug.Log("SelOut StoreItem:" + _1.storeitemId);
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
					TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_WayPointLock), ConfigDataUtils._0024kGb(configDataWayPointEventInfo.NameStrKey)));
				}
				else
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_WayPointLock);
				}
				return;
			}
			ItemInfo itemInfo = fixedStoreItem._0024kHb();
			if (UIUtility.GetItemFunType(itemInfo.ItemId, itemInfo.ItemType) == ItemFunType.ItemFunType_SelfSelectedBox)
			{
				BagItem bagItem = new BagItem(itemInfo.ItemType, itemInfo.ItemId, 1);
				BuyFuncParam.Clear();
				BuyFuncParam.Add(_1);
				BuyFuncParam.Add(_1);
				bagGiftTask = BagGiftUITask.StartUITask(bagItem, OnSelectTreasureItem, BagGiftUITask.ItemUseType.Store);
			}
			else
			{
				GoldItemBuyReq(_1, _1);
			}
			return;
		}
		PlayerContext.GamePlayer._0024aUd(_1, out var _2, out var _);
		if (_2 == null)
		{
			Debug.Log("Miss RStore" + _1);
			return;
		}
		RandomStoreItem randomStoreItem = _2._0024qkb(_1.storeitemIdx);
		if (randomStoreItem == null)
		{
			Debug.Log("Miss RStoreItem" + _1.storeitemIdx);
			return;
		}
		if (randomStoreItem.Bought)
		{
			Debug.Log("Bought RStoreItem" + _1.storeitemIdx);
			return;
		}
		ItemInfo itemInfo2 = randomStoreItem._0024Ukb();
		if (UIUtility.GetItemFunType(itemInfo2.ItemId, itemInfo2.ItemType) == ItemFunType.ItemFunType_SelfSelectedBox)
		{
			BuyFuncParam.Clear();
			BuyFuncParam.Add(_1);
			BuyFuncParam.Add(_1);
			BagItem bagItem2 = new BagItem(itemInfo2.ItemType, itemInfo2.ItemId, 1);
			bagGiftTask = BagGiftUITask.StartUITask(bagItem2, OnSelectTreasureItem, BagGiftUITask.ItemUseType.Store);
		}
		else
		{
			GoldItemBuyReq(_1, _1);
		}
	}

	private void OnSelectTreasureItem(BagItem _1, BagItem _1, int _1)
	{
		if (BuyFuncParam.Count > 1)
		{
			if (BuyFuncParam.Count > 2)
			{
				BuyFuncParam.set_Item(2, (object)_1);
			}
			else
			{
				BuyFuncParam.Add(_1);
			}
			itemBuyTask = StoreItemBuyUITask.StartTask(BuyFuncParam.get_Item(1), _1, OnBuyCtrlRet);
		}
	}

	public void GoldItemBuyReq(int _1, GoldWareItemData _1)
	{
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo(_1);
		if (configDataStoreInfo == null)
		{
			return;
		}
		if (configDataStoreInfo.Type == StoreType.StoreType_Fixed)
		{
			FixedStore fixedStore = PlayerContext.GamePlayer._0024nOD(_1);
			if (fixedStore == null)
			{
				return;
			}
			FixedStoreItem fixedStoreItem = fixedStore._0024Iib(_1.storeitemId);
			if (fixedStoreItem != null && !fixedStoreItem._0024THb())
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
				BuyFuncParam.Add(_1);
				BuyFuncParam.Add(_1);
				itemBuyTask = StoreItemBuyUITask.StartTask(_1, null, OnBuyCtrlRet);
			}
			return;
		}
		PlayerContext.GamePlayer._0024aUd(_1, out var _2, out var _);
		if (_2 != null)
		{
			RandomStoreItem randomStoreItem = _2._0024qkb(_1.storeitemIdx);
			if (randomStoreItem != null && !randomStoreItem.Bought)
			{
				BuyFuncParam.Clear();
				BuyFuncParam.Add(_1);
				BuyFuncParam.Add(_1);
				itemBuyTask = StoreItemBuyUITask.StartTask(_1, null, OnBuyCtrlRet);
			}
		}
	}

	private void OnStoreError(int _1, FixedStoreItem _1)
	{
		switch (_1)
		{
		case 2006:
		case 3001:
			CommonUtility.ShowErrorCodeStringInfo(_1);
			break;
		case 5002:
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo((int)_1._0024KHb());
			if (configDataItemInfo != null)
			{
				TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_NotEnough), ConfigDataUtils._0024kGb(configDataItemInfo.ItemNameStrKey)));
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(_1);
			}
			break;
		}
		default:
			StoreUITask.HandleNetError(_1, _1);
			break;
		}
	}

	public bool OnBuyCtrlRet(int _1)
	{
		bool flag = true;
		if (BuyFuncParam.Count > 1)
		{
			int num = (int)BuyFuncParam.get_Item(0);
			object obj = BuyFuncParam.get_Item(1);
			int num2 = -1;
			if (BuyFuncParam.Count > 2)
			{
				num2 = (int)BuyFuncParam.get_Item(2);
			}
			if (obj is GoldWareItemData goldWareItemData)
			{
				flag = OnGoldBuyConfirm(num, goldWareItemData.storeitemId, goldWareItemData.storeitemIdx, num2, _1);
			}
			else if (obj is GiftWareItemData)
			{
				GameDoPay.GiftStoreBuyReq(((GiftWareItemData)obj).ItemCfg, _1);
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

	private bool OnGoldBuyConfirm(int _1, int _1, int _1, int _1 = -1, int _1 = 1)
	{
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo(_1);
		if (configDataStoreInfo == null)
		{
			return false;
		}
		if (configDataStoreInfo.Type == StoreType.StoreType_Fixed)
		{
			FixedStore fixedStore = PlayerContext.GamePlayer._0024nOD(_1);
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
			if (PlayerContext.GamePlayer._0024uRd(fixedStore, fixedStoreItem, _1, out _2))
			{
				StoreBuyFixItemNetTask storeBuyFixItemNetTask = new StoreBuyFixItemNetTask(_1, _1, _1, _1);
				storeBuyFixItemNetTask.OnAck = OnFixedStoreBuytemAck;
				storeBuyFixItemNetTask.Start();
				return true;
			}
			OnStoreError(_2, fixedStoreItem);
		}
		return false;
	}
}
