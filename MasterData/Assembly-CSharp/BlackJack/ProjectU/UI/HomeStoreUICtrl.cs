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

	public void OnShowEnd(int _1)
	{
		if (_1 > 0 && m_goldStoreCtrl.isActiveAndEnabled)
		{
			m_goldStoreCtrl.SelectGoods(_1);
		}
	}

	public void ShowStore(StoreId _1, bool _1 = true)
	{
		m_curToggle = null;
		ShowShop(_1, _1);
	}

	public UIProcess CreatePanelUIProcess(string _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelUIState, _1, false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	private void ShowHomeShop(UIControllerBase _1)
	{
		if (!(_1 != null) || !(m_curToggle == m_toggleHome))
		{
			m_curToggle = m_toggleHome;
			ShowShop(StoreId.StoreId_HomeStore);
		}
	}

	private void ShowTravelShop(UIControllerBase _1)
	{
		if (!(_1 != null) || !(m_curToggle == m_toggleTravel))
		{
			m_curToggle = m_toggleTravel;
			ShowShop(StoreId.StoreId_HomeJournalStore);
		}
	}

	private void ShowExchangeShop(UIControllerBase _1)
	{
		if (!(_1 != null) || !(m_curToggle == m_toggleExchange))
		{
			m_curToggle = m_toggleExchange;
			ShowShop(StoreId.StoreId_HomeExchangeStore);
		}
	}

	private void ShowShop(StoreId _1, bool _1 = true)
	{
		foreach (KeyValuePair<StoreId, CommonUIStateController> toggleStateCtrl in m_toggleStateCtrls)
		{
			toggleStateCtrl.Value.SetToUIStateExtra((toggleStateCtrl.Key != _1) ? "Unselect" : "Select");
		}
		switch (_1)
		{
		case StoreId.StoreId_HomeStore:
		case StoreId.StoreId_HomeJournalStore:
			m_goExchange.SetActiveSafely(_1: false);
			m_goGold.SetActiveSafely(_1: true);
			if (_1)
			{
				m_goldStoreCtrl.UpdateContent(_1);
				m_taskBelong.PlayUIProcessSafe(CreatePanelUIProcess("Shop"), false);
			}
			else
			{
				m_goldStoreCtrl.Refresh();
			}
			m_topBarState.SetToUIStateExtra("Normal");
			m_storeCurrencyCtrl.Show(m_goldStoreCtrl.useCurrency);
			break;
		case StoreId.StoreId_HomeExchangeStore:
			m_goGold.SetActiveSafely(_1: false);
			m_goExchange.SetActiveSafely(_1: true);
			if (_1)
			{
				m_exchangeStoreCtrl.UpdateContent(_1);
				m_taskBelong.PlayUIProcessSafe(CreatePanelUIProcess("ExChange"), false);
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
			FixedStore fixedStore = PlayerContext.GamePlayer._0024duD(_1);
			if (fixedStore == null)
			{
				Debug.Log("Miss FixedStore:" + _1);
				return;
			}
			FixedStoreItem fixedStoreItem = fixedStore._0024lib(_1.storeitemId);
			if (fixedStoreItem == null)
			{
				Debug.Log("Miss StoreItem:" + _1.storeitemId);
				return;
			}
			if (fixedStoreItem._0024wHb())
			{
				Debug.Log("SelOut StoreItem:" + _1.storeitemId);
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
			ItemInfo itemInfo = fixedStoreItem._0024MHb();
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
		PlayerContext.GamePlayer._0024kzd(_1, out var _2, out var _);
		if (_2 == null)
		{
			Debug.Log("Miss RStore" + _1);
			return;
		}
		RandomStoreItem randomStoreItem = _2._0024Tkb(_1.storeitemIdx);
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
		ItemInfo itemInfo2 = randomStoreItem._0024ykb();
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

	private void OnBuyExchangeGoods(StoreExchangeItemData _1)
	{
		FixedStore fixedStore = PlayerContext.GamePlayer._0024duD(56);
		if (!PlayerContext.GamePlayer._0024ywd(fixedStore, _1.itemfix, 1, out var _2))
		{
			TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			return;
		}
		BuyFuncParam.Clear();
		BuyFuncParam.Add(StoreId.StoreId_HomeExchangeStore);
		BuyFuncParam.Add(_1);
		int maxExchangeCount = GetMaxExchangeCount(_1.itemfix);
		ExchangeItemBuyUITask.StartTask(_1.itemfix, maxExchangeCount, OnBuyCtrlRet);
	}

	private int GetMaxExchangeCount(FixedStoreItem _1)
	{
		long num = ((_1._0024uHb() == 0) ? int.MaxValue : _1._0024uHb());
		foreach (ItemInfo item in _1._0024sHb())
		{
			num = Math.Min(BagUtilty.GetItemNum(item.ItemId, item.ItemType) / item.Count, num);
		}
		return (int)num;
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
			FixedStore fixedStore = PlayerContext.GamePlayer._0024duD(_1);
			if (fixedStore != null)
			{
				FixedStoreItem fixedStoreItem = fixedStore._0024lib(_1.storeitemId);
				if (fixedStoreItem != null && !fixedStoreItem._0024wHb())
				{
					BuyFuncParam.Clear();
					BuyFuncParam.Add(_1);
					BuyFuncParam.Add(_1);
					itemBuyTask = StoreItemBuyUITask.StartTask(_1, null, OnBuyCtrlRet);
				}
			}
			return;
		}
		PlayerContext.GamePlayer._0024kzd(_1, out var _2, out var _);
		if (_2 != null)
		{
			RandomStoreItem randomStoreItem = _2._0024Tkb(_1.storeitemIdx);
			if (randomStoreItem != null && !randomStoreItem.Bought)
			{
				BuyFuncParam.Clear();
				BuyFuncParam.Add(_1);
				BuyFuncParam.Add(_1);
				itemBuyTask = StoreItemBuyUITask.StartTask(_1, null, OnBuyCtrlRet);
			}
		}
	}

	public static void OnStoreError(int _1, FixedStoreItem _1)
	{
		switch (_1)
		{
		case 2006:
		case 3001:
			CommonUtility.ShowErrorCodeStringInfo(_1);
			break;
		case 5002:
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo((int)_1._0024nHb());
			if (configDataItemInfo != null)
			{
				TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_NotEnough), ConfigDataUtils._0024MGb(configDataItemInfo.ItemNameStrKey)));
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

	public static void OnStoreError(int _1, RandomStoreItem _1)
	{
		switch (_1)
		{
		case 2006:
		case 3001:
			CommonUtility.ShowErrorCodeStringInfo(_1);
			break;
		case 5002:
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo((int)_1._0024xkb());
			if (configDataItemInfo != null)
			{
				TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_NotEnough), ConfigDataUtils._0024MGb(configDataItemInfo.ItemNameStrKey)));
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(_1);
			}
			break;
		}
		default:
			CommonUtility.ShowErrorCodeStringInfo(_1);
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
			else if (obj is GiftWareItemData giftWareItemData)
			{
				if (_1 > 1)
				{
					(GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024LzD(giftWareItemData.ItemCfg.ID, out var _2);
					if (_2 != 0)
					{
						CommonUtility.ShowErrorCodeStringInfo(_2);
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
					flag = GameDoPay.GiftStoreBuyReq(giftWareItemData.ItemCfg, _1);
				}
			}
			else if (obj is PrivilegeWareItemData)
			{
				GameDoPay.GiftStoreBuyReq(((PrivilegeWareItemData)obj).ItemCfg, 1);
			}
			else if (obj is StoreExchangeItemData storeExchangeItemData)
			{
				flag = OnGoldBuyConfirm(num, storeExchangeItemData.itemfix._0024mHb(), 0, num2, _1);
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
			FixedStore fixedStore = PlayerContext.GamePlayer._0024duD(_1);
			if (fixedStore == null)
			{
				return false;
			}
			FixedStoreItem fixedStoreItem = fixedStore._0024lib(_1);
			if (fixedStoreItem == null)
			{
				return false;
			}
			int _2 = int.MinValue;
			if (PlayerContext.GamePlayer._0024ywd(fixedStore, fixedStoreItem, _1, out _2))
			{
				StoreBuyFixItemNetTask storeBuyFixItemNetTask = new StoreBuyFixItemNetTask(_1, _1, _1, _1);
				storeBuyFixItemNetTask.OnAck = OnFixedStoreBuytemAck;
				storeBuyFixItemNetTask.Start();
				return true;
			}
			OnStoreError(_2, fixedStoreItem);
			if (_2 == 5002)
			{
				ItemGetApproachUITask.NotEnoughToPay(ItemType.ItemType_Currency, fixedStoreItem._0024nHb(), m_taskBelong.CurrentIntent, CloseWndBuy);
			}
		}
		return false;
	}

	private void CloseWndBuy()
	{
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(StoreItemBuyUITask).Name, _1: false);
		if (uITaskBase != null && uITaskBase.State == Task.TaskState.Running)
		{
			uITaskBase.Pause();
		}
		uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(BagGiftUITask).Name, _1: false);
		if (uITaskBase != null && uITaskBase.State == Task.TaskState.Running)
		{
			uITaskBase.Pause();
		}
	}

	public void OnShowStoreEnd(IStore _1)
	{
		m_taskBelong.SetStoreId(_1.GetStoreID());
	}

	public void OnNPCClick()
	{
	}

	private void LateUpdate()
	{
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(CharacterSkinUITask).Name, _1: false);
		if (uITaskBase == null || uITaskBase.State != Task.TaskState.Running)
		{
			Singleton<GuideManager>.Instance.CheckConditionTriggerableByUiTaskStart(m_taskBelong);
		}
	}
}
