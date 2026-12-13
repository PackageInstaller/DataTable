using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class CommonActivityStoreUITask(string _1) : UITask(TaskName)
{
	private StoreId m_curStoreId;

	private DateTime m_lastRefreshItemTime;

	private int m_refreshTime = 1;

	private BagGiftUITask m_bagGiftUITask;

	private List<GoldWareItemData> m_itemList = new List<GoldWareItemData>();

	private List<int> m_useCurrencyList = new List<int>();

	private List<object> BuyFuncParam = new List<object>(3);

	public static string ParamKey_StoreId = "StoreId";

	private CommonActivityStoreUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CommonActivityStoreUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/StorePrefab_ABS/CommonStoreUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CommonActivityStoreUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CommonActivityStoreUIController"),
			m_ctrlName = "CommonActivityStoreUIController"
		}
	};

	public static string TaskName = "CommonActivityStoreUITask";

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent _1, StoreId _1, Action<bool> _1 = null)
	{
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo((int)_1);
		if (configDataStoreInfo != null && configDataStoreInfo.Type != StoreType.StoreType_Random)
		{
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, TaskName);
			uIIntentReturnable.SetParam(ParamKey_StoreId, _1);
			if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1) is CommonActivityStoreUITask))
			{
				Debug.LogError("CommonActivityStoreUITask.StartUITask start fail");
			}
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.PlayBackGroundMusic(ConfigDataUtils._0024LGb(ConfigableConstId.ConfigableConstId_StoreBGM));
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.EventOnStoreItemClick -= OnStoreItemClick;
		}
		AudioPlayUtility.StopAudio(AudioType.NpcSpeech);
		base.OnStop();
	}

	protected override void OnPause()
	{
		AudioPlayUtility.StopAudio(AudioType.NpcSpeech);
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.PlayBackGroundMusic(ConfigDataUtils._0024LGb(ConfigableConstId.ConfigableConstId_StoreBGM));
		return base.OnResume(_1, _1);
	}

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
		m_playerContext.GamePlayer._0024gJd(PlayerContext_OnCurrencyChange);
		m_playerContext.GamePlayer._0024hkd(PlayerContext_OnGetBagItem, ItemType.ItemType_Item, 0);
	}

	protected override void UnregisterPlayerContextEvents()
	{
		m_playerContext.GamePlayer._0024Hkd(PlayerContext_OnGetBagItem, ItemType.ItemType_Item, 0);
		m_playerContext.GamePlayer._0024GJd(PlayerContext_OnCurrencyChange);
		base.UnregisterPlayerContextEvents();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as CommonActivityStoreUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.Init(m_curStoreId == StoreId.StoreId_DustOfTime);
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.EventOnStoreItemClick += OnStoreItemClick;
			m_mainCtrl.ActionOnExchangeFragmentBtnClick = OnExchangeFragmentButtonClick;
		}
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return m_currPipeLineCtx.m_isTaskResume;
		}
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		List<string> list = new List<string>();
		foreach (GoldWareItemData item in m_itemList)
		{
			list.Add(UIUtility.GetItemIcon(item.info.ItemId, item.info.ItemType));
		}
		return list;
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		DateTime datetime = PlayerContext.GamePlayer._0024Jpd();
		FixedStore fixedStore = PlayerContext.GamePlayer._0024nOD((int)m_curStoreId);
		if (fixedStore == null)
		{
			return;
		}
		int idx = 0;
		m_itemList = (from fixedStoreItem in fixedStore._0024Hib()
			where StoreGoldPanel.IsShouldShow(fixedStoreItem)
			select new GoldWareItemData
			{
				currencyType = fixedStoreItem._0024KHb(),
				info = fixedStoreItem._0024kHb(),
				price = fixedStoreItem._0024lHb(datetime),
				storeitemId = fixedStoreItem._0024JHb(),
				storeitemIdx = idx++,
				showrefresh = fixedStoreItem._0024vHb(),
				refreshTime = fixedStoreItem._0024VHb(),
				limittimes = fixedStoreItem._0024rHb(),
				maxtimes = fixedStoreItem._0024RHb(),
				refreshType = fixedStoreItem.RefreshType,
				resetParam = fixedStoreItem.ResetParam,
				lockedType = fixedStoreItem.LockType,
				lockParam1 = fixedStoreItem._0024Aib(),
				lockLevel = fixedStoreItem._0024bib(),
				normalprice = fixedStoreItem._0024QHb(),
				hasdiscount = fixedStoreItem._0024nHb(datetime),
				itemrandom = null,
				itemfix = fixedStoreItem
			}).ToList();
		m_itemList.Sort(ItemCompare);
		m_useCurrencyList.Clear();
		if (m_curStoreId == StoreId.StoreId_DustOfTime)
		{
			IEnumerable<int> source = ConfigDataLoader.Instance.GetConfigDataStoreInfo((int)m_curStoreId).ItemCurrencyShow.Select((ExchangeItemInfo exchangeItemInfo) => exchangeItemInfo.ItemId);
			m_useCurrencyList.AddRange(source.Reverse());
		}
		else
		{
			for (int num = 0; num < m_itemList.Count; num++)
			{
				int currencyType = (int)m_itemList.get_Item(num).currencyType;
				if (!m_useCurrencyList.Contains(currencyType) && currencyType != 6)
				{
					m_useCurrencyList.Add((int)m_itemList.get_Item(num).currencyType);
				}
			}
		}
		m_useCurrencyList.Sort((int num2, int num3) => num2 - num3);
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel(m_curStoreId, m_itemList, m_useCurrencyList);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.ResetItemListPos();
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	protected override void OnTick()
	{
		if (!m_currPipeLineCtx.m_isRuning)
		{
			m_mainCtrl.UpdateWheel();
			m_mainCtrl.UpdateNPC();
			UpdateItemListRefreshTime();
		}
		base.OnTick();
	}

	private void UpdateItemListRefreshTime()
	{
		if ((PlayerContext.GetCurrServerTime() - m_lastRefreshItemTime).TotalSeconds >= (double)m_refreshTime && m_mainCtrl.IsItemListNeedRefresh())
		{
			StartUpdatePipeLine();
		}
	}

	private void OnStoreItemClick(StoreGoldWareItem _1)
	{
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo((int)m_curStoreId);
		if (configDataStoreInfo == null)
		{
			Debug.Log("Miss Store:" + m_curStoreId);
		}
		else
		{
			if (configDataStoreInfo.Type != StoreType.StoreType_Fixed)
			{
				return;
			}
			FixedStore fixedStore = PlayerContext.GamePlayer._0024nOD((int)m_curStoreId);
			if (fixedStore == null)
			{
				Debug.Log("Miss FixedStore:" + m_curStoreId);
				return;
			}
			FixedStoreItem fixedStoreItem = fixedStore._0024Iib(_1.m_data.storeitemId);
			if (fixedStoreItem == null)
			{
				Debug.Log("Miss StoreItem:" + _1.m_data.storeitemId);
				return;
			}
			if (fixedStoreItem._0024THb())
			{
				if (_1.m_iClickCount >= 5)
				{
					m_mainCtrl.PlaySpVoice();
					_1.m_iClickCount = 0;
				}
				Debug.Log("SelOut StoreItem:" + _1.m_data.storeitemId);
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
			ItemInfo itemInfo = fixedStoreItem._0024kHb();
			if (UIUtility.GetItemFunType(itemInfo.ItemId, itemInfo.ItemType) == ItemFunType.ItemFunType_SelfSelectedBox)
			{
				BagItem bagItem = new BagItem(itemInfo.ItemType, itemInfo.ItemId, 1);
				BuyFuncParam.Clear();
				BuyFuncParam.Add(m_curStoreId);
				BuyFuncParam.Add(_1.m_data);
				m_bagGiftUITask = BagGiftUITask.StartUITask(bagItem, OnSelectTreasureItem, BagGiftUITask.ItemUseType.Store);
			}
			else if (m_curStoreId == StoreId.StoreId_DustOfTime)
			{
				int num = ConfigDataBagInfo.CharFragmentID2CharID.get_Item(_1.m_data.itemfix.Cfg.ItemId);
				IStaticActor staticActor = GameStaticVar.gamePlayer._0024ahD(num);
				if (staticActor != null && staticActor._0024dGd())
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_DustOfTimeShopFullStarTip);
					return;
				}
				if (GameStaticVar.gamePlayer._0024MOd(_1.m_data.itemfix.Cfg.ItemId, ItemType.ItemType_CharacterFragment) >= staticActor?._0024fGd().Count)
				{
					TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_DustOfTimeShopFullStarOverflowTip2.GetString(), staticActor._0024mGd().Name));
					return;
				}
				int maxExchangeCount = GetMaxExchangeCount(fixedStoreItem);
				ExchangeItemBuyUITask.StartTask(fixedStoreItem, maxExchangeCount, (int num2) => OnBuyDustOfTimeItemRet((int)m_curStoreId, _1.m_data.itemfix.Cfg.ItemId, _1.m_data.storeitemId, _1.m_data.storeitemIdx, -1, num2));
			}
			else
			{
				GoldItemBuyReq((int)m_curStoreId, _1.m_data);
			}
		}
	}

	private int GetMaxExchangeCount(FixedStoreItem _1)
	{
		int num = _1._0024sHb();
		int val = ((_1._0024RHb() > 0) ? (_1._0024RHb() - _1._0024rHb()) : int.MaxValue);
		foreach (ItemInfo item in _1._0024PHb())
		{
			num = (int)Math.Min(BagUtilty.GetItemNum(item.ItemId, item.ItemType) / item.Count, num);
		}
		return Math.Min(val, Math.Max(1, num));
	}

	private void OnExchangeFragmentButtonClick()
	{
		HeroPieceExchangeUITask heroPieceExchangeUITask = HeroPieceExchangeUITask.StartUITask(true);
		heroPieceExchangeUITask.EventOnStop -= OnPieceTaskFinish;
		heroPieceExchangeUITask.EventOnStop += OnPieceTaskFinish;
	}

	private void OnPieceTaskFinish(Task _1)
	{
		_1.EventOnStop -= OnPieceTaskFinish;
		StartUpdatePipeLine();
	}

	public void GoldItemBuyReq(int _1, GoldWareItemData _1)
	{
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo(_1);
		if (configDataStoreInfo == null || configDataStoreInfo.Type != StoreType.StoreType_Fixed)
		{
			return;
		}
		FixedStore fixedStore = PlayerContext.GamePlayer._0024nOD(_1);
		if (fixedStore != null)
		{
			FixedStoreItem fixedStoreItem = fixedStore._0024Iib(_1.storeitemId);
			if (fixedStoreItem != null && !fixedStoreItem._0024THb())
			{
				BuyFuncParam.Clear();
				BuyFuncParam.Add(_1);
				BuyFuncParam.Add(_1);
				StoreItemBuyUITask.StartTask(_1, null, OnBuyCtrlRet);
			}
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
			StoreItemBuyUITask.StartTask(BuyFuncParam.get_Item(1), _1, OnBuyCtrlRet);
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
					(GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024uTD(giftWareItemData.ItemCfg.ID, out var _2);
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
		}
		if (flag && m_bagGiftUITask != null)
		{
			m_bagGiftUITask.Pause();
			m_bagGiftUITask = null;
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
			if (_2 == 5002)
			{
				ItemGetApproachUITask.NotEnoughToPay(ItemType.ItemType_Currency, fixedStoreItem._0024KHb(), m_currIntent, CloseWndBuy);
			}
		}
		return false;
	}

	private void OnFixedStoreBuytemAck(int _1, int _1, int _1, List<BagItem> _1)
	{
		if (_1 != 0)
		{
			StoreUITask.HandleNetError(_1, _1, _1);
			return;
		}
		Debug.Log("OnBuyItemAck:" + _1);
		if (_1 != null && _1.Count > 0)
		{
			ShowRewardUITask.StartUITask(_1);
		}
		else
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SkinGetSucceed);
		}
		StartUpdatePipeLine();
	}

	private bool OnBuyDustOfTimeItemRet(int _1, int _1, int _1, int _1, int _1 = -1, int _1 = 1)
	{
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo(_1);
		if (configDataStoreInfo == null)
		{
			return false;
		}
		if (configDataStoreInfo.StoreID == StoreId.StoreId_DustOfTime)
		{
			int num = _1 * ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DustOfTimeCurrencyExchangeBatchCount);
			if (ConfigDataLoader.Instance.GetConfigDataItemInfo(_1).ItemType == ItemType.ItemType_CharacterFragment)
			{
				int num2 = GameStaticVar.gamePlayer._0024KcD<BagItem>(ItemType.ItemType_CharacterFragment, _1)?.m_count ?? 0;
				int num3 = ConfigDataBagInfo.CharFragmentID2CharID.get_Item(_1);
				IStaticActor staticActor = GameStaticVar.gamePlayer._0024ahD(num3);
				if (staticActor != null)
				{
					if (staticActor._0024dGd())
					{
						TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_DustOfTimeShopFullStarTip);
						return false;
					}
					if (num2 >= staticActor._0024fGd().Count)
					{
						TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_DustOfTimeShopFullStarOverflowTip2.GetString(), staticActor._0024mGd().Name));
						return false;
					}
					if (num2 + num > staticActor._0024fGd().Count)
					{
						MessageBox.Show(string.Format(StringTableId.StringTableId_DustOfTimeShopFullStarOverflowTip.GetString(), staticActor._0024mGd().Name, num2 + num - staticActor._0024fGd().Count), () =>
						{
							OnGoldBuyConfirm(_1, _1, _1, _1, _1);
						}, null);
						return false;
					}
				}
			}
		}
		return OnGoldBuyConfirm(_1, _1, _1, _1, _1);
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

	private void CloseWndBuy()
	{
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(StoreItemBuyUITask).Name, _1: false);
		if (uITaskBase != null && uITaskBase.State == TaskState.Running)
		{
			uITaskBase.Pause();
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Pause();
		ReturnPrevUITask();
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_curStoreId = uIIntentCustom.GetStructParam<StoreId>(ParamKey_StoreId);
		}
	}

	private int ItemCompare(GoldWareItemData _1, GoldWareItemData _1)
	{
		if (m_curStoreId == StoreId.StoreId_PrestigeShop)
		{
			int num = (_1.sellout ? 1 : 0) - (_1.sellout ? 1 : 0);
			if (num != 0)
			{
				return num;
			}
		}
		if (m_curStoreId == StoreId.StoreId_DustOfTime)
		{
			int num2 = ConfigDataBagInfo.CharFragmentID2CharID.get_Item(_1.itemfix.Cfg.ItemId);
			IStaticActor staticActor = GameStaticVar.gamePlayer._0024ahD(num2);
			int num3 = ConfigDataBagInfo.CharFragmentID2CharID.get_Item(_1.itemfix.Cfg.ItemId);
			IStaticActor staticActor2 = GameStaticVar.gamePlayer._0024ahD(num3);
			int num4 = GameStaticVar.gamePlayer._0024MOd(_1.itemfix.Cfg.ItemId, ItemType.ItemType_CharacterFragment);
			int num5 = GameStaticVar.gamePlayer._0024MOd(_1.itemfix.Cfg.ItemId, ItemType.ItemType_CharacterFragment);
			if ((num4 >= staticActor?._0024fGd().Count || num5 >= staticActor2?._0024fGd().Count) && num4 != num5)
			{
				if (num4 >= num5)
				{
					return 1;
				}
				return -1;
			}
			if ((staticActor != null || staticActor2 != null) && staticActor?._0024dGd() != staticActor2?._0024dGd())
			{
				if (staticActor2 == null || !staticActor2._0024dGd())
				{
					return 1;
				}
				return -1;
			}
		}
		int num6 = _1.lockedType - _1.lockedType;
		if (num6 != 0)
		{
			return num6;
		}
		if (_1.lockedType == StoreItemUnlockType.StoreItemUnlockType_None)
		{
			return _1.storeitemIdx - _1.storeitemIdx;
		}
		int num7 = _1.lockParam1 - _1.lockParam1;
		if (num7 != 0)
		{
			return num7;
		}
		num7 = _1.lockLevel - _1.lockLevel;
		if (num7 != 0)
		{
			return num7;
		}
		return _1.storeitemIdx - _1.storeitemIdx;
	}

	private void PlayerContext_OnCurrencyChange(CurrencyType _1, long _1)
	{
		m_mainCtrl.UpdateCurrencyPanel(m_useCurrencyList);
	}

	private void PlayerContext_OnGetBagItem(BagItem _1)
	{
		m_mainCtrl.UpdateCurrencyPanel(m_useCurrencyList);
	}
}
