using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class HomeStoreUICtrl : UIControllerBase
{
	private BagGiftUITask bagGiftTask;

	private StoreItemBuyUITask itemBuyTask;

	private List<object> BuyFuncParam = new List<object>(3);

	private Dictionary<StoreId, CommonUIStateController> m_toggleStateCtrls;

	public List<CurrencyType> m_useCurrency = new List<CurrencyType>();

	public StoreGoldPanel m_goldStoreCtrl;

	private StoreExchangePanel m_exchangeStoreCtrl;

	public StoreCurrencyBar m_storeCurrencyCtrl;

	public StoreHomeMaterialBar m_storeHomeMaterialBar;

	public HomeStoreUITask m_taskBelong;

	public ButtonEx m_curToggle;

	public CommonUIStateController m_commonUIState;

	[AutoBind("./Panel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelUIState;

	[AutoBind("./CommonUpgradeDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_CommonUpgradeDummy;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./PlayerCurrencyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_topBarState;

	[AutoBind("./PlayerCurrencyGroup/PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goCurrency;

	[AutoBind("./PlayerCurrencyGroup/PlayerCurrencyHome", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goHomeMaterial;

	[AutoBind("./Panel/Shop", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goGold;

	[AutoBind("./Panel/ExChange", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goExchange;

	[AutoBind("./Margin/TabGroup/RechargeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_toggleHome;

	[AutoBind("./Margin/TabGroup/SkinButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_toggleTravel;

	[AutoBind("./Margin/TabGroup/ExchangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_toggleExchange;

	[AutoBind("./BuyPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buyPanel;

	[AutoBind("./Margin/HomeCommonUpgradeButtonDumy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_upBtn;

	public ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_toggleTravel", ShowTravelShop);
		SetButtonClickListener("m_toggleExchange", ShowExchangeShop);
		m_toggleStateCtrls = new Dictionary<StoreId, CommonUIStateController>
		{
			{
				StoreId.StoreId_HomeJournalStore,
				m_toggleTravel.GetComponent<CommonUIStateController>()
			},
			{
				StoreId.StoreId_HomeExchangeStore,
				m_toggleExchange.GetComponent<CommonUIStateController>()
			}
		};
		m_storeCurrencyCtrl = GameObjectUtility.AddControllerToGameObject<StoreCurrencyBar>(m_goCurrency);
		m_storeHomeMaterialBar = GameObjectUtility.AddControllerToGameObject<StoreHomeMaterialBar>(m_goHomeMaterial);
		m_goldStoreCtrl = GameObjectUtility.AddControllerToGameObject<StoreGoldPanel>(m_goGold);
		m_goldStoreCtrl.OnContentChange = OnGoldStoreContentChange;
		m_goldStoreCtrl.OnStoreChange = OnShowStoreEnd;
		m_goldStoreCtrl.Init(4);
		m_exchangeStoreCtrl = GameObjectUtility.AddControllerToGameObject<StoreExchangePanel>(m_goExchange);
		m_goldStoreCtrl.BuyOperation = OnBuyGoldGoods;
		m_exchangeStoreCtrl.BuyOperation = OnBuyExchangeGoods;
		CreateUpgradeBtn();
	}

	public void CreateUpgradeBtn()
	{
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

	public void OnShowEnd(int p1)
	{
		if (p1 > 0 && m_goldStoreCtrl.isActiveAndEnabled)
		{
			m_goldStoreCtrl.SelectGoods(p1);
		}
	}

	public void ShowStore(StoreId p1, bool p2 = true)
	{
		m_curToggle = null;
		ShowShop(p1, p2);
	}

	public UIProcess CreatePanelUIProcess(string p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelUIState, p1, p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	private void ShowHomeShop(UIControllerBase p1)
	{
		if (!(p1 != null) || !(m_curToggle == m_toggleHome))
		{
			m_curToggle = m_toggleHome;
			ShowShop(StoreId.StoreId_HomeStore);
		}
	}

	private void ShowTravelShop(UIControllerBase p1)
	{
		if (!(p1 != null) || !(m_curToggle == m_toggleTravel))
		{
			m_curToggle = m_toggleTravel;
			ShowShop(StoreId.StoreId_HomeJournalStore);
		}
	}

	private void ShowExchangeShop(UIControllerBase p1)
	{
		if (!(p1 != null) || !(m_curToggle == m_toggleExchange))
		{
			m_curToggle = m_toggleExchange;
			ShowShop(StoreId.StoreId_HomeExchangeStore);
		}
	}

	private void ShowShop(StoreId p1, bool p2 = true)
	{
		foreach (KeyValuePair<StoreId, CommonUIStateController> toggleStateCtrl in m_toggleStateCtrls)
		{
			toggleStateCtrl.Value.SetToUIStateExtra((toggleStateCtrl.Key != p1) ? "Unselect" : "Select");
		}
		switch (p1)
		{
		case StoreId.StoreId_HomeStore:
		case StoreId.StoreId_HomeJournalStore:
			m_goExchange.SetActiveSafely(p2: false);
			m_goGold.SetActiveSafely(p2: true);
			if (p2)
			{
				m_goldStoreCtrl.UpdateContent(p1);
				m_taskBelong.PlayUIProcessSafe(CreatePanelUIProcess("Shop"), p2: false);
			}
			else
			{
				m_goldStoreCtrl.Refresh();
			}
			m_topBarState.SetToUIStateExtra("Normal");
			m_storeCurrencyCtrl.Show(m_goldStoreCtrl.useCurrency);
			break;
		case StoreId.StoreId_HomeExchangeStore:
			m_goGold.SetActiveSafely(p2: false);
			m_goExchange.SetActiveSafely(p2: true);
			if (p2)
			{
				m_exchangeStoreCtrl.UpdateContent(p1);
				m_taskBelong.PlayUIProcessSafe(CreatePanelUIProcess("ExChange"), p2: false);
			}
			else
			{
				m_exchangeStoreCtrl.Refresh();
			}
			m_topBarState.SetToUIStateExtra("Home");
			m_storeHomeMaterialBar.ShowHomeMaterial();
			break;
		}
	}

	private void OnGoldStoreContentChange()
	{
		m_storeCurrencyCtrl.Show(m_goldStoreCtrl.useCurrency);
	}

	public void Refresh()
	{
		m_goldStoreCtrl.Refresh();
		m_exchangeStoreCtrl.Refresh();
		m_storeCurrencyCtrl.Refresh();
		m_storeHomeMaterialBar.ShowHomeMaterial();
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
			}
			else if (fixedStoreItem.LockType == StoreItemUnlockType.StoreItemUnlockType_WayPointEvent)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_WayPointLock);
			}
			else if (fixedStoreItem.LockType == StoreItemUnlockType.StoreItemUnlockType_BuildingLevel)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HomeStoreLevelWarning1);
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

	private void OnBuyExchangeGoods(StoreExchangeItemData p1)
	{
		FixedStore p2 = PlayerContext.GamePlayer._0024fvD(56);
		if (!PlayerContext.GamePlayer._0024aXd(p2, p1.itemfix, 1, out var p3))
		{
			TipWindowUITask.ShowTipWindow(p3, TipWindowUITask.TipType.Normal);
			return;
		}
		BuyFuncParam.Clear();
		BuyFuncParam.Add(StoreId.StoreId_HomeExchangeStore);
		BuyFuncParam.Add(p1);
		int maxExchangeCount = GetMaxExchangeCount(p1.itemfix);
		ExchangeItemBuyUITask.StartTask(p1.itemfix, maxExchangeCount, OnBuyCtrlRet);
	}

	private int GetMaxExchangeCount(FixedStoreItem p1)
	{
		long num = ((p1._0024aIb() == 0) ? int.MaxValue : p1._0024aIb());
		foreach (ItemInfo item in p1._0024yib())
		{
			num = Math.Min(BagUtilty.GetItemNum(item.ItemId, item.ItemType) / item.Count, num);
		}
		return (int)num;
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
			if (fixedStore != null)
			{
				FixedStoreItem fixedStoreItem = fixedStore._0024rIb(p2.storeitemId);
				if (fixedStoreItem != null && !fixedStoreItem._0024cIb())
				{
					BuyFuncParam.Clear();
					BuyFuncParam.Add(p1);
					BuyFuncParam.Add(p2);
					itemBuyTask = StoreItemBuyUITask.StartTask(p2, null, OnBuyCtrlRet);
				}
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

	public static void OnStoreError(int p1, FixedStoreItem p2)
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

	public static void OnStoreError(int p1, RandomStoreItem p2)
	{
		switch (p1)
		{
		case 2006:
		case 3001:
			CommonUtility.ShowErrorCodeStringInfo(p1);
			break;
		case 5002:
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo((int)p2._0024dlb());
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
			CommonUtility.ShowErrorCodeStringInfo(p1);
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
			else if (obj is GiftWareItemData giftWareItemData)
			{
				if (p1 > 1)
				{
					(GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024Nae(giftWareItemData.ItemCfg.ID, out var p4);
					if (p4 != 0)
					{
						CommonUtility.ShowErrorCodeStringInfo(p4);
						flag = false;
					}
					else
					{
						ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(giftWareItemData.ItemCfg.Group);
						if (configDataGiftStoreItemInfo == null)
						{
							flag = false;
							Debug.LogError("InValid Gift Group:" + giftWareItemData.ItemCfg.Group);
						}
						else
						{
							flag = GameDoPay.GiftStoreBuyReq(giftWareItemData.ItemCfg.ID, configDataGiftStoreItemInfo, 1);
						}
					}
				}
				else
				{
					flag = GameDoPay.GiftStoreBuyReq(giftWareItemData.ItemCfg, p1);
				}
			}
			else if (obj is PrivilegeWareItemData)
			{
				GameDoPay.GiftStoreBuyReq(((PrivilegeWareItemData)obj).ItemCfg, 1);
			}
			else if (obj is StoreExchangeItemData storeExchangeItemData)
			{
				flag = OnGoldBuyConfirm(p2, storeExchangeItemData.itemfix._0024sib(), 0, p3, p1);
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
			if (p6 == 5002)
			{
				ItemGetApproachUITask.NotEnoughToPay(ItemType.ItemType_Currency, fixedStoreItem._0024tib(), m_taskBelong.CurrentIntent, CloseWndBuy);
			}
		}
		return false;
	}

	private void CloseWndBuy()
	{
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(StoreItemBuyUITask).Name, p2: false);
		if (uITaskBase != null && uITaskBase.State == Task.TaskState.Running)
		{
			uITaskBase.Pause();
		}
		uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(BagGiftUITask).Name, p2: false);
		if (uITaskBase != null && uITaskBase.State == Task.TaskState.Running)
		{
			uITaskBase.Pause();
		}
	}

	public void OnShowStoreEnd(IStore p1)
	{
		m_taskBelong.SetStoreId(p1.GetStoreID());
	}

	public void OnNPCClick()
	{
	}

	private void LateUpdate()
	{
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(CharacterSkinUITask).Name, p2: false);
		if (uITaskBase == null || uITaskBase.State != Task.TaskState.Running)
		{
			Singleton<GuideManager>.Instance.CheckConditionTriggerableByUiTaskStart(m_taskBelong);
		}
	}
}
