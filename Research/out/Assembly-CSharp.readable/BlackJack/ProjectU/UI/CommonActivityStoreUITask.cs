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

public class CommonActivityStoreUITask(string p1) : UITask(TaskName)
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

	public static void StartUITask(UIIntent p1, StoreId p2, Action<bool> p3 = null)
	{
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo((int)p2);
		if (configDataStoreInfo != null && configDataStoreInfo.Type != StoreType.StoreType_Random)
		{
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, TaskName);
			uIIntentReturnable.SetParam(ParamKey_StoreId, p2);
			if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, null, p3) is CommonActivityStoreUITask))
			{
				Debug.LogError("CommonActivityStoreUITask.StartUITask start fail");
			}
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.PlayBackGroundMusic(ConfigDataUtils._0024uhb(ConfigableConstId.ConfigableConstId_StoreBGM));
		return base.OnStart(p1, p2);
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

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.PlayBackGroundMusic(ConfigDataUtils._0024uhb(ConfigableConstId.ConfigableConstId_StoreBGM));
		return base.OnResume(p1, p2);
	}

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
		m_playerContext.GamePlayer._0024lpd(PlayerContext_OnCurrencyChange);
		m_playerContext.GamePlayer._0024mPd(PlayerContext_OnGetBagItem, ItemType.ItemType_Item, 0);
	}

	protected override void UnregisterPlayerContextEvents()
	{
		m_playerContext.GamePlayer._0024MPd(PlayerContext_OnGetBagItem, ItemType.ItemType_Item, 0);
		m_playerContext.GamePlayer._0024Lpd(PlayerContext_OnCurrencyChange);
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
		DateTime datetime = PlayerContext.GamePlayer._0024PUd();
		FixedStore fixedStore = PlayerContext.GamePlayer._0024fvD((int)m_curStoreId);
		if (fixedStore == null)
		{
			return;
		}
		int idx = 0;
		m_itemList = (from p1 in fixedStore._0024qIb()
			where StoreGoldPanel.IsShouldShow(p1)
			select new GoldWareItemData
			{
				currencyType = p1._0024tib(),
				info = p1._0024Sib(),
				price = p1._0024Tib(datetime),
				storeitemId = p1._0024sib(),
				storeitemIdx = idx++,
				showrefresh = p1._0024DIb(),
				refreshTime = p1._0024eIb(),
				limittimes = p1._0024Zib(),
				maxtimes = p1._0024aIb(),
				refreshType = p1.RefreshType,
				resetParam = p1.ResetParam,
				lockedType = p1.LockType,
				lockParam1 = p1._0024jIb(),
				lockLevel = p1._0024JIb(),
				normalprice = p1._0024zib(),
				hasdiscount = p1._0024Vib(datetime),
				itemrandom = null,
				itemfix = p1
			}).ToList();
		m_itemList.Sort(ItemCompare);
		m_useCurrencyList.Clear();
		if (m_curStoreId == StoreId.StoreId_DustOfTime)
		{
			IEnumerable<int> source = ConfigDataLoader.Instance.GetConfigDataStoreInfo((int)m_curStoreId).ItemCurrencyShow.Select((ExchangeItemInfo p1) => p1.ItemId);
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
		m_useCurrencyList.Sort((int p1, int p2) => p1 - p2);
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel(m_curStoreId, m_itemList, m_useCurrencyList);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.ResetItemListPos();
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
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

	private void OnStoreItemClick(StoreGoldWareItem p1)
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
			FixedStore fixedStore = PlayerContext.GamePlayer._0024fvD((int)m_curStoreId);
			if (fixedStore == null)
			{
				Debug.Log("Miss FixedStore:" + m_curStoreId);
				return;
			}
			FixedStoreItem fixedStoreItem = fixedStore._0024rIb(p1.m_data.storeitemId);
			if (fixedStoreItem == null)
			{
				Debug.Log("Miss StoreItem:" + p1.m_data.storeitemId);
				return;
			}
			if (fixedStoreItem._0024cIb())
			{
				if (p1.m_iClickCount >= 5)
				{
					m_mainCtrl.PlaySpVoice();
					p1.m_iClickCount = 0;
				}
				Debug.Log("SelOut StoreItem:" + p1.m_data.storeitemId);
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
			ItemInfo itemInfo = fixedStoreItem._0024Sib();
			if (UIUtility.GetItemFunType(itemInfo.ItemId, itemInfo.ItemType) == ItemFunType.ItemFunType_SelfSelectedBox)
			{
				BagItem p2 = new BagItem(itemInfo.ItemType, itemInfo.ItemId, 1);
				BuyFuncParam.Clear();
				BuyFuncParam.Add(m_curStoreId);
				BuyFuncParam.Add(p1.m_data);
				m_bagGiftUITask = BagGiftUITask.StartUITask(p2, OnSelectTreasureItem, BagGiftUITask.ItemUseType.Store);
			}
			else if (m_curStoreId == StoreId.StoreId_DustOfTime)
			{
				int p3 = ConfigDataBagInfo.CharFragmentID2CharID.get_Item(p1.m_data.itemfix.Cfg.ItemId);
				IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(p3);
				if (staticActor != null && staticActor._0024Hmd())
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_DustOfTimeShopFullStarTip);
					return;
				}
				if (GameStaticVar.gamePlayer._0024Sud(p1.m_data.itemfix.Cfg.ItemId, ItemType.ItemType_CharacterFragment) >= staticActor?._0024Jmd().Count)
				{
					TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_DustOfTimeShopFullStarOverflowTip2.GetString(), staticActor._0024Qmd().Name));
					return;
				}
				int maxExchangeCount = GetMaxExchangeCount(fixedStoreItem);
				ExchangeItemBuyUITask.StartTask(fixedStoreItem, maxExchangeCount, (int p4) => OnBuyDustOfTimeItemRet((int)m_curStoreId, p1.m_data.itemfix.Cfg.ItemId, p1.m_data.storeitemId, p1.m_data.storeitemIdx, -1, p4));
			}
			else
			{
				GoldItemBuyReq((int)m_curStoreId, p1.m_data);
			}
		}
	}

	private int GetMaxExchangeCount(FixedStoreItem p1)
	{
		int num = p1._0024AIb();
		int val = ((p1._0024aIb() > 0) ? (p1._0024aIb() - p1._0024Zib()) : int.MaxValue);
		foreach (ItemInfo item in p1._0024yib())
		{
			num = (int)Math.Min(BagUtilty.GetItemNum(item.ItemId, item.ItemType) / item.Count, num);
		}
		return Math.Min(val, Math.Max(1, num));
	}

	private void OnExchangeFragmentButtonClick()
	{
		HeroPieceExchangeUITask heroPieceExchangeUITask = HeroPieceExchangeUITask.StartUITask(p1: true);
		heroPieceExchangeUITask.EventOnStop -= OnPieceTaskFinish;
		heroPieceExchangeUITask.EventOnStop += OnPieceTaskFinish;
	}

	private void OnPieceTaskFinish(Task p1)
	{
		p1.EventOnStop -= OnPieceTaskFinish;
		StartUpdatePipeLine();
	}

	public void GoldItemBuyReq(int p1, GoldWareItemData p2)
	{
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo(p1);
		if (configDataStoreInfo == null || configDataStoreInfo.Type != StoreType.StoreType_Fixed)
		{
			return;
		}
		FixedStore fixedStore = PlayerContext.GamePlayer._0024fvD(p1);
		if (fixedStore != null)
		{
			FixedStoreItem fixedStoreItem = fixedStore._0024rIb(p2.storeitemId);
			if (fixedStoreItem != null && !fixedStoreItem._0024cIb())
			{
				BuyFuncParam.Clear();
				BuyFuncParam.Add(p1);
				BuyFuncParam.Add(p2);
				StoreItemBuyUITask.StartTask(p2, null, OnBuyCtrlRet);
			}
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
			StoreItemBuyUITask.StartTask(BuyFuncParam.get_Item(1), p2, OnBuyCtrlRet);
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
		}
		if (flag && m_bagGiftUITask != null)
		{
			m_bagGiftUITask.Pause();
			m_bagGiftUITask = null;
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
				ItemGetApproachUITask.NotEnoughToPay(ItemType.ItemType_Currency, fixedStoreItem._0024tib(), m_currIntent, CloseWndBuy);
			}
		}
		return false;
	}

	private void OnFixedStoreBuytemAck(int p1, int p2, int p3, List<BagItem> p4)
	{
		if (p1 != 0)
		{
			StoreUITask.HandleNetError(p2, p3, p1);
			return;
		}
		Debug.Log("OnBuyItemAck:" + p1);
		if (p4 != null && p4.Count > 0)
		{
			ShowRewardUITask.StartUITask(p4);
		}
		else
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SkinGetSucceed);
		}
		StartUpdatePipeLine();
	}

	private bool OnBuyDustOfTimeItemRet(int p1, int p2, int p3, int p4, int p5 = -1, int p6 = 1)
	{
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo(p1);
		if (configDataStoreInfo == null)
		{
			return false;
		}
		if (configDataStoreInfo.StoreID == StoreId.StoreId_DustOfTime)
		{
			int num = p6 * ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DustOfTimeCurrencyExchangeBatchCount);
			if (ConfigDataLoader.Instance.GetConfigDataItemInfo(p2).ItemType == ItemType.ItemType_CharacterFragment)
			{
				int num2 = GameStaticVar.gamePlayer._0024liD<BagItem>(ItemType.ItemType_CharacterFragment, p2)?.m_count ?? 0;
				int p7 = ConfigDataBagInfo.CharFragmentID2CharID.get_Item(p2);
				IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(p7);
				if (staticActor != null)
				{
					if (staticActor._0024Hmd())
					{
						TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_DustOfTimeShopFullStarTip);
						return false;
					}
					if (num2 >= staticActor._0024Jmd().Count)
					{
						TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_DustOfTimeShopFullStarOverflowTip2.GetString(), staticActor._0024Qmd().Name));
						return false;
					}
					if (num2 + num > staticActor._0024Jmd().Count)
					{
						MessageBox.Show(string.Format(StringTableId.StringTableId_DustOfTimeShopFullStarOverflowTip.GetString(), staticActor._0024Qmd().Name, num2 + num - staticActor._0024Jmd().Count), () =>
						{
							OnGoldBuyConfirm(p1, p3, p4, p5, p6);
						}, null);
						return false;
					}
				}
			}
		}
		return OnGoldBuyConfirm(p1, p3, p4, p5, p6);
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

	private void CloseWndBuy()
	{
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(StoreItemBuyUITask).Name, p2: false);
		if (uITaskBase != null && uITaskBase.State == TaskState.Running)
		{
			uITaskBase.Pause();
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Pause();
		ReturnPrevUITask();
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_curStoreId = uIIntentCustom.GetStructParam<StoreId>(ParamKey_StoreId);
		}
	}

	private int ItemCompare(GoldWareItemData p1, GoldWareItemData p2)
	{
		if (m_curStoreId == StoreId.StoreId_PrestigeShop)
		{
			int num = (p1.sellout ? 1 : 0) - (p2.sellout ? 1 : 0);
			if (num != 0)
			{
				return num;
			}
		}
		if (m_curStoreId == StoreId.StoreId_DustOfTime)
		{
			int p3 = ConfigDataBagInfo.CharFragmentID2CharID.get_Item(p1.itemfix.Cfg.ItemId);
			IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(p3);
			int p4 = ConfigDataBagInfo.CharFragmentID2CharID.get_Item(p2.itemfix.Cfg.ItemId);
			IStaticActor staticActor2 = GameStaticVar.gamePlayer._0024snD(p4);
			int num2 = GameStaticVar.gamePlayer._0024Sud(p1.itemfix.Cfg.ItemId, ItemType.ItemType_CharacterFragment);
			int num3 = GameStaticVar.gamePlayer._0024Sud(p2.itemfix.Cfg.ItemId, ItemType.ItemType_CharacterFragment);
			if ((num2 >= staticActor?._0024Jmd().Count || num3 >= staticActor2?._0024Jmd().Count) && num2 != num3)
			{
				if (num2 >= num3)
				{
					return 1;
				}
				return -1;
			}
			if ((staticActor != null || staticActor2 != null) && staticActor?._0024Hmd() != staticActor2?._0024Hmd())
			{
				if (staticActor2 == null || !staticActor2._0024Hmd())
				{
					return 1;
				}
				return -1;
			}
		}
		int num4 = p1.lockedType - p2.lockedType;
		if (num4 != 0)
		{
			return num4;
		}
		if (p1.lockedType == StoreItemUnlockType.StoreItemUnlockType_None)
		{
			return p1.storeitemIdx - p2.storeitemIdx;
		}
		int num5 = p1.lockParam1 - p2.lockParam1;
		if (num5 != 0)
		{
			return num5;
		}
		num5 = p1.lockLevel - p2.lockLevel;
		if (num5 != 0)
		{
			return num5;
		}
		return p1.storeitemIdx - p2.storeitemIdx;
	}

	private void PlayerContext_OnCurrencyChange(CurrencyType p1, long p2)
	{
		m_mainCtrl.UpdateCurrencyPanel(m_useCurrencyList);
	}

	private void PlayerContext_OnGetBagItem(BagItem p1)
	{
		m_mainCtrl.UpdateCurrencyPanel(m_useCurrencyList);
	}
}
