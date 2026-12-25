using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class StoreUITask(string p1) : UITask(p1)
{
	public static int s_MonthCardRedDays = 3;

	public StoreId m_curStoreId;

	public int m_curGoodsId;

	private int m_initStoreParam1;

	private int m_initStoreParam2;

	private int m_initStoreParam3;

	public static string s_InitStoreType = "StorType";

	public static string s_InitStoreGoods = "StorGoods";

	public static string s_InitStoreParam1 = "StoreParam1";

	public static string s_InitStoreParam2 = "StoreParam2";

	public static string s_InitStoreParam3 = "StoreParam3";

	public StoreUICtrl m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "StoreUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/StorePrefab_ABS/StoreUIPrefabNew.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "StoreUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.StoreUICtrl"),
			m_ctrlName = "StoreUICtrl"
		}
	};

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		GameDoPay.PDSDKRequestGoods();
		StoreUtil.QueryVoucherNum();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.PlayBackGroundMusic(ConfigDataUtils._0024uhb(ConfigableConstId.ConfigableConstId_StoreBGM));
		InitParam(p1);
		RegisterEvent();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		GameDoPay.PDSDKRequestGoods();
		StoreUtil.QueryVoucherNum();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.PlayBackGroundMusic(ConfigDataUtils._0024uhb(ConfigableConstId.ConfigableConstId_StoreBGM));
		InitParam(p1);
		RegisterEvent();
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		if (m_currIntent != p1)
		{
			UIIntentReturnable uIIntentReturnable = m_currIntent as UIIntentReturnable;
			if (p1 is UIIntentReturnable uIIntentReturnable2 && uIIntentReturnable != null && uIIntentReturnable2.PrevTaskIntent == null)
			{
				uIIntentReturnable2.PrevTaskIntent = uIIntentReturnable.PrevTaskIntent;
			}
		}
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.PlayBackGroundMusic(ConfigDataUtils._0024uhb(ConfigableConstId.ConfigableConstId_StoreBGM));
		InitParam(p1);
		return base.OnNewIntent(p1, p2);
	}

	private void InitParam(UIIntent p1)
	{
		UIIntentCustom uIIntentCustom = p1 as UIIntentCustom;
		if (uIIntentCustom.TryGetParam(s_InitStoreType, out var p2))
		{
			m_curStoreId = (StoreId)p2;
			uIIntentCustom.RemoveParam(s_InitStoreType);
		}
		if (m_curStoreId == StoreId.StoreId_None)
		{
			m_curStoreId = StoreId.StoreId_Crystal;
		}
		m_curGoodsId = 0;
		if ((p1 as UIIntentCustom).TryGetParam(s_InitStoreGoods, out p2))
		{
			m_curGoodsId = (int)p2;
			uIIntentCustom.RemoveParam(s_InitStoreGoods);
		}
		m_initStoreParam1 = -1;
		if ((p1 as UIIntentCustom).TryGetParam(s_InitStoreParam1, out p2))
		{
			m_initStoreParam1 = (int)p2;
			uIIntentCustom.RemoveParam(s_InitStoreParam1);
		}
		m_initStoreParam2 = -1;
		if ((p1 as UIIntentCustom).TryGetParam(s_InitStoreParam2, out p2))
		{
			m_initStoreParam2 = (int)p2;
			uIIntentCustom.RemoveParam(s_InitStoreParam2);
		}
		m_initStoreParam3 = 0;
		if ((p1 as UIIntentCustom).TryGetParam(s_InitStoreParam3, out p2))
		{
			m_initStoreParam3 = (int)p2;
			uIIntentCustom.RemoveParam(s_InitStoreParam3);
		}
		Debug.Log($"StoreUI InitParam: {m_curStoreId.ToString()}, {m_curGoodsId}");
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		List<string> list = new List<string>();
		for (StoreId storeId = StoreId.StoreId_None; storeId <= StoreId.StoreId_PrestigeShop; storeId++)
		{
			ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo((int)storeId);
			if (configDataStoreInfo == null || configDataStoreInfo.Type == StoreType.StoreType_Random)
			{
				continue;
			}
			FixedStore fixedStore = PlayerContext.GamePlayer._0024fvD((int)storeId);
			if (fixedStore == null)
			{
				continue;
			}
			foreach (FixedStoreItem item in fixedStore._0024qIb())
			{
				if (item != null && item._0024Sib() != null)
				{
					ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item._0024Sib().ItemId);
					if (configDataItemInfo != null)
					{
						list.Add(configDataItemInfo.ItemIcon);
					}
				}
			}
		}
		foreach (KeyValuePair<int, ConfigDataGiftStoreItemInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataGiftStoreItemInfo())
		{
			list.Add(item2.Value.BigAdvertisingImage);
		}
		foreach (KeyValuePair<int, ConfigDataRechargeStoreItemInfo> item3 in ConfigDataLoader.Instance.GetAllConfigDataRechargeStoreItemInfo())
		{
			list.Add(item3.Value.Icon);
		}
		list.Add(ConstDefine.m_characterSkinItemResPath);
		return list;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnCloseButtonClick);
			m_mainCtrl.SetButtonClickListener("m_mainButton", (UIControllerBase p1) =>
			{
				QuickEnterUITask.SetBelongUITask(this);
			});
		}
		PDSDK.Instance.m_eventOnPayCancel += OnPDSDKPayCancel;
		PDSDK.Instance.m_eventOnPayCallback += OnPDSDKPayRes;
		PlayerContext.EventOnPlayerInfoInitEnd += PlayerContext_OnPlayerInfoInitEnd;
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		PDSDK.Instance.m_eventOnPayCancel -= OnPDSDKPayCancel;
		PDSDK.Instance.m_eventOnPayCallback -= OnPDSDKPayRes;
	}

	public void RegisterEvent()
	{
		PlayerContext.EventOnRechargeStoreBoughtItemNtf -= PlayerContext_OnGetRechargeRes;
		PlayerContext.EventOnRechargeStoreBoughtItemNtf += PlayerContext_OnGetRechargeRes;
		PlayerContext.EventOnGiftStoreBuyItemNtf -= PlayerContex_OnGiftStoreBuyNtf;
		PlayerContext.EventOnGiftStoreBuyItemNtf += PlayerContex_OnGiftStoreBuyNtf;
		PlayerContext.EventOnPlayerInfoInitEnd -= PlayerContext_OnPlayerInfoInitEnd;
		PlayerContext.EventOnPlayerInfoInitEnd += PlayerContext_OnPlayerInfoInitEnd;
	}

	public void UnRegisterEvent()
	{
		PlayerContext.EventOnRechargeStoreBoughtItemNtf -= PlayerContext_OnGetRechargeRes;
		PlayerContext.EventOnGiftStoreBuyItemNtf -= PlayerContex_OnGiftStoreBuyNtf;
		PlayerContext.EventOnPlayerInfoInitEnd -= PlayerContext_OnPlayerInfoInitEnd;
	}

	protected override void OnPause()
	{
		AudioPlayUtility.StopAudio(AudioType.NpcSpeech);
		base.OnPause();
		UnRegisterEvent();
	}

	protected override void OnStop()
	{
		AudioPlayUtility.StopAudio(AudioType.NpcSpeech);
		base.OnStop();
		UnRegisterEvent();
	}

	private void AutomationInitUIControllers()
	{
		if (m_uiCtrlArray.Length != 0 && m_mainCtrl == null)
		{
			m_mainCtrl = m_uiCtrlArray[0] as StoreUICtrl;
			m_mainCtrl.m_taskBelong = this;
		}
	}

	public static void StopMiscUITask(string p1)
	{
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(p1, p2: false);
		if (uITaskBase != null && uITaskBase.State == TaskState.Running)
		{
			uITaskBase.Stop();
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			m_mainCtrl.InitPanel();
		}
		StopMiscUITask(typeof(CharacterSkinUITask).Name);
		StopMiscUITask(typeof(StoreItemBuyUITask).Name);
		StopMiscUITask(typeof(BagGiftUITask).Name);
		m_mainCtrl.ShowStore(m_curStoreId, m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine, m_initStoreParam3);
		PlayUIProcessSafe(m_mainCtrl.CreateShowUIProcess(), p2: true, (UIProcess p1, bool p2) =>
		{
			m_mainCtrl.OnShowEnd(m_curGoodsId, m_curStoreId);
		});
	}

	public void PlayUIProcessSafe(UIProcess p1, bool p2 = true, Action<UIProcess, bool> p3 = null)
	{
		if (p1 != null)
		{
			PlayUIProcess(p1, p2, p3);
		}
	}

	private void PlayerContext_OnPlayerInfoInitEnd()
	{
		if (State == TaskState.Running)
		{
			UpdateView();
		}
	}

	private void OnPathCb(ItemType p1, int p2)
	{
		ItemGetApproachUITask.StartFromCurrency(p1, p2, m_currIntent);
	}

	private void OnCloseButtonClick(UIControllerBase p1)
	{
		Pause();
		ReturnPrevUITask();
	}

	public static void StartUITask(StoreId p1, Action p2 = null, UIIntent p3 = null)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_Shop))
		{
			p2?.Invoke();
		}
		else if (ConfigDataLoader.Instance.GetConfigDataStoreInfo((int)p1).Disable)
		{
			p2?.Invoke();
			TipWindowUITask.ShowTipWindow(5014, TipWindowUITask.TipType.Normal);
		}
		else
		{
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p3, typeof(StoreUITask).Name);
			uIIntentReturnable.SetParam(s_InitStoreType, p1);
			UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p2);
		}
	}

	public static void StartUITask(StoreId p1, int p2, Action p3 = null, UIIntent p4 = null, int p5 = -1, int p6 = -1, int p7 = -1)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_Shop))
		{
			p3?.Invoke();
			return;
		}
		if (ConfigDataLoader.Instance.GetConfigDataStoreInfo((int)p1).Disable)
		{
			p3?.Invoke();
			TipWindowUITask.ShowTipWindow(5014, TipWindowUITask.TipType.Normal);
			return;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p4, typeof(StoreUITask).Name);
		uIIntentReturnable.SetParam(s_InitStoreType, p1);
		uIIntentReturnable.SetParam(s_InitStoreGoods, p2);
		uIIntentReturnable.SetParam(s_InitStoreParam1, p5);
		uIIntentReturnable.SetParam(s_InitStoreParam2, p6);
		uIIntentReturnable.SetParam(s_InitStoreParam3, p7);
		UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p3);
	}

	public static void UpdatePrivilegeRedPoint()
	{
		if (HasNewGood(StoreId.StoreId_Privilege))
		{
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_STORE_GIFT_PRI, 1);
		}
		else
		{
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_STORE_GIFT_PRI, 0);
		}
	}

	public static void UpdateLevelGiftRedPoint()
	{
		if (HasNewGood(StoreId.StoreId_LevelGift))
		{
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_STORE_GIFT_LEVEL, 1);
		}
		else
		{
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_STORE_GIFT_LEVEL, 0);
		}
	}

	public static void UpdateNewPlayerLimitGiftRedPoint()
	{
		int num = (HasNewGood(StoreId.StoreId_NewPlayerLimitGift) ? 1 : 0);
		int num2 = (HasNewGood(StoreId.StoreId_NewPlayerLimitGiftFree) ? 1 : 0);
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_STORE_GIFT_NEWPLAYERLIMITGIFT, Math.Min(1, num + num2));
	}

	public static void UpdateRedPoint()
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		int p = 0;
		if (playerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_FixedStore, out p))
		{
			if (HasNewGood(StoreId.StoreId_Crystal))
			{
				Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_STORE_GOLDSTORE_CRYSTAL, 1);
			}
			else
			{
				Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_STORE_GOLDSTORE_CRYSTAL, 0);
			}
			if (HasNewGood(StoreId.StoreId_PrestigeShop))
			{
				Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_STORE_GOLDSTORE_PRESTIGE, 1);
			}
			else
			{
				Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_STORE_GOLDSTORE_PRESTIGE, 0);
			}
			if (HasNewGood(StoreId.StoreId_Memory))
			{
				Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_STORE_GOLDSTORE_MEMORY, 1);
			}
			else
			{
				Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_STORE_GOLDSTORE_MEMORY, 0);
			}
			if (HasNewGood(StoreId.StoreId_Equipment))
			{
				Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_STORE_GOLDSTORE_EQUIP, 1);
			}
			else
			{
				Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_STORE_GOLDSTORE_EQUIP, 0);
			}
			if (HasNewGood(StoreId.StoreId_Gift))
			{
				Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_STORE_GIFT_NORMAL, 1);
			}
			else
			{
				Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_STORE_GIFT_NORMAL, 0);
			}
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_STORE_GIFT_EVERYDAY, HasNewGood(StoreId.StoreId_EveryStore) ? 1 : 0);
			if (HasNewGood(StoreId.StoreId_SpGift))
			{
				Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_STORE_GIFT_SP, 1);
			}
			else
			{
				Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_STORE_GIFT_SP, 0);
			}
			if (HasNewGood(StoreId.StoreId_BackGift))
			{
				Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_STORE_GIFT_BACK, 1);
			}
			else
			{
				Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_STORE_GIFT_BACK, 0);
			}
			if (HasNewGood(StoreId.StoreId_GateShop))
			{
				Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_STORE_GOLDSTORE_GATE, 1);
			}
			else
			{
				Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_STORE_GOLDSTORE_GATE, 0);
			}
			if (HasNewGood(StoreId.StoreId_OldWorldClassic))
			{
				Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_STORE_GOLDSTORE_OldWORLDCLASSIC, 1);
			}
			else
			{
				Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_STORE_GOLDSTORE_OldWORLDCLASSIC, 0);
			}
			UpdatePrivilegeRedPoint();
			UpdateLevelGiftRedPoint();
			UpdateNewPlayerLimitGiftRedPoint();
			StoreSkinPanel.UpdateRedPoint();
		}
	}

	public static bool GoodShowInStore(StoreId p1, int p2)
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		DateTime currServerTime = playerContext.GetCurrServerTime();
		switch (p1)
		{
		case StoreId.StoreId_Gift:
		case StoreId.StoreId_SpGift:
		case StoreId.StoreId_LevelGift:
		case StoreId.StoreId_NewPlayerLimitGift:
		case StoreId.StoreId_EveryStore:
		{
			ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(p2);
			if (configDataGiftStoreItemInfo == null)
			{
				return false;
			}
			if (configDataGiftStoreItemInfo.StoreId == p1 && (configDataGiftStoreItemInfo.GiftType == GiftType.GiftType_Item || configDataGiftStoreItemInfo.GiftType == GiftType.GiftType_BackFlow || configDataGiftStoreItemInfo.GiftType == GiftType.GiftType_Collection) && GameDoPay.CheckGoods(configDataGiftStoreItemInfo.CommodityID))
			{
				GiftStoreItem p3 = playerContext.GamePlayer._0024nae(configDataGiftStoreItemInfo.ID);
				return StoreGiftPanel.IsValidGiftGood(configDataGiftStoreItemInfo, p3, currServerTime);
			}
			return false;
		}
		case StoreId.StoreId_Recharge:
			return false;
		case StoreId.StoreId_SkinHero:
			return false;
		default:
		{
			FixedStore fixedStore = playerContext.GamePlayer._0024fvD((int)p1);
			if (fixedStore == null)
			{
				return false;
			}
			FixedStoreItem fixedStoreItem = fixedStore._0024rIb(p2);
			if (fixedStoreItem == null)
			{
				return false;
			}
			return StoreGoldPanel.IsShouldShow(fixedStoreItem);
		}
		}
	}

	private static bool HasEveryDayFreeGift()
	{
		ProjectUPlayerContext playerContext = GameStaticVar.playerContext;
		FixedStore fixedStore = playerContext.GamePlayer._0024fvD(28);
		if (fixedStore == null || !IsStoreUnlock(StoreId.StoreId_EveryStore))
		{
			return false;
		}
		DateTime currServerTime = playerContext.GetCurrServerTime();
		foreach (FixedStoreItem item in fixedStore._0024qIb())
		{
			if (StoreGoldPanel.IsShouldShow(item) && item._0024Tib(currServerTime) <= 0 && playerContext.GamePlayer._0024aXd(fixedStore, item, 1, out var _))
			{
				return true;
			}
		}
		return false;
	}

	public static bool HasNewGood(StoreId p1)
	{
		if (p1 == StoreId.StoreId_EveryStore)
		{
			return HasEveryDayFreeGift();
		}
		if (!IsStoreUnlock(p1))
		{
			return false;
		}
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		DateTime currServerTime = playerContext.GetCurrServerTime();
		int num = playerContext.GamePlayer._0024wjD();
		switch (p1)
		{
		case StoreId.StoreId_Gift:
		case StoreId.StoreId_SpGift:
		case StoreId.StoreId_BackGift:
		case StoreId.StoreId_LevelGift:
		case StoreId.StoreId_NewPlayerLimitGift:
		{
			foreach (KeyValuePair<int, ConfigDataGiftStoreItemInfo> item in ConfigDataLoader.Instance.GetAllConfigDataGiftStoreItemInfo())
			{
				if (item.Value.StoreId != p1 || (item.Value.GiftType != GiftType.GiftType_Item && item.Value.GiftType != GiftType.GiftType_BackFlow && item.Value.GiftType != GiftType.GiftType_Collection) || !GameStaticVar.gamePlayer._0024nyd(item.Value) || !GameDoPay.CheckGoods(item.Value.CommodityID))
				{
					continue;
				}
				GiftStoreItem giftStoreItem = playerContext.GamePlayer._0024nae(item.Value.ID);
				if (!StoreGiftPanel.IsValidGiftGood(item.Value, giftStoreItem, currServerTime) || item.Value.ShowStartDateTime > currServerTime || item.Value.ShowEndDateTime <= currServerTime)
				{
					continue;
				}
				ConfigDataGiftStoreItemInfo p2 = null;
				GiftStoreItem p3 = null;
				if (!StoreGiftWareItem.IsGiftItemSellOut(giftStoreItem, item.Value, ref p2, ref p3))
				{
					bool p4 = item.Value.GiftType != GiftType.GiftType_BackFlow;
					if (StoreGiftWareItem.IsNew(item.Key, StoreGiftWareItem.StoreItemRefreshTurnID(giftStoreItem, item.Value), p4))
					{
						return true;
					}
				}
			}
			StoreId fixedStoreIdByGift = StoreGiftUtility.GetFixedStoreIdByGift(p1);
			if (fixedStoreIdByGift != StoreId.StoreId_None)
			{
				FixedStore fixedStore2 = playerContext.GamePlayer._0024fvD((int)fixedStoreIdByGift);
				if (fixedStore2 == null)
				{
					return false;
				}
				foreach (FixedStoreItem item2 in fixedStore2._0024qIb())
				{
					if (StoreGoldPanel.IsShouldShow(item2) && !item2._0024cIb())
					{
						if (item2.LockType == StoreItemUnlockType.StoreItemUnlockType_None && StoreGiftWareItem.IsNew(item2._0024sib(), StoreGoldWareItem.StoreItemRefreshTurnID(item2), p3: false, GameFunctionType.GameFunctionType_FixedStore))
						{
							return true;
						}
						if (fixedStoreIdByGift == StoreId.StoreId_LevelGiftFree && num >= item2.Cfg.PlayerBuyMinLevel && item2._0024Tib(currServerTime) <= 0)
						{
							return true;
						}
					}
				}
			}
			return false;
		}
		case StoreId.StoreId_Privilege:
		{
			List<int> p5 = new List<int>();
			GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_MonthCard, 0, out p5);
			bool flag = playerContext.GamePlayer._0024xaD(GameFunctionType.GameFunctionType_MonthCard, currServerTime.DayOfYear);
			foreach (KeyValuePair<int, ConfigDataGiftStoreItemInfo> item3 in ConfigDataLoader.Instance.GetAllConfigDataGiftStoreItemInfo())
			{
				if (item3.Value.StoreId != StoreId.StoreId_Privilege)
				{
					continue;
				}
				MonthCard monthCard = playerContext.GamePlayer._0024cAe(item3.Value.GiftParams1);
				if (monthCard != null)
				{
					TimeSpan timeSpan = monthCard.ExpiredTime - currServerTime;
					if (timeSpan.TotalDays < (double)s_MonthCardRedDays && timeSpan.TotalDays > 0.0 && !flag)
					{
						return true;
					}
				}
				else if (p5 == null || !p5.Contains(item3.Value.GiftParams1))
				{
					return true;
				}
			}
			return false;
		}
		default:
		{
			FixedStore fixedStore = playerContext.GamePlayer._0024fvD((int)p1);
			if (fixedStore == null)
			{
				return false;
			}
			foreach (FixedStoreItem item4 in fixedStore._0024qIb())
			{
				if (!StoreGoldPanel.IsShouldShow(item4) || item4.LockType != StoreItemUnlockType.StoreItemUnlockType_None || (p1 == StoreId.StoreId_SkinHero && !StoreSkinPanel.IsValidSkinGood(item4)))
				{
					continue;
				}
				if (p1 == StoreId.StoreId_OldWorldClassic)
				{
					if (StoreGiftWareItem.IsNew(item4._0024sib(), StoreGoldWareItem.StoreItemRefreshTurnID(item4), p3: false, GameFunctionType.GameFunctionType_OldWorldClassicShop))
					{
						return true;
					}
				}
				else if (StoreGoldWareItem.IsNew(item4._0024sib()))
				{
					return true;
				}
			}
			return false;
		}
		}
	}

	[Obsolete("0 reference now")]
	public static int GetNewStoreGoodId(StoreId p1)
	{
		if (p1 == StoreId.StoreId_EveryStore)
		{
			return 0;
		}
		if (!IsStoreUnlock(p1))
		{
			return 0;
		}
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		DateTime currServerTime = playerContext.GetCurrServerTime();
		switch (p1)
		{
		case StoreId.StoreId_Gift:
		case StoreId.StoreId_SpGift:
		case StoreId.StoreId_BackGift:
			foreach (KeyValuePair<int, ConfigDataGiftStoreItemInfo> item in ConfigDataLoader.Instance.GetAllConfigDataGiftStoreItemInfo())
			{
				if (item.Value.StoreId != p1 || (item.Value.GiftType != GiftType.GiftType_Item && item.Value.GiftType != GiftType.GiftType_BackFlow && item.Value.GiftType != GiftType.GiftType_Collection) || !GameDoPay.CheckGoods(item.Value.CommodityID))
				{
					continue;
				}
				GiftStoreItem giftStoreItem = playerContext.GamePlayer._0024nae(item.Value.ID);
				if (!StoreGiftPanel.IsValidGiftGood(item.Value, giftStoreItem, currServerTime) || item.Value.ShowStartDateTime > currServerTime || item.Value.ShowEndDateTime <= currServerTime)
				{
					continue;
				}
				ConfigDataGiftStoreItemInfo p2 = null;
				GiftStoreItem p3 = null;
				if (!StoreGiftWareItem.IsGiftItemSellOut(giftStoreItem, item.Value, ref p2, ref p3))
				{
					bool p4 = item.Value.GiftType != GiftType.GiftType_BackFlow;
					if (StoreGiftWareItem.IsNew(item.Key, StoreGiftWareItem.StoreItemRefreshTurnID(giftStoreItem, item.Value), p4))
					{
						return item.Key;
					}
				}
			}
			if (p1 == StoreId.StoreId_SpGift)
			{
				FixedStore fixedStore2 = playerContext.GamePlayer._0024fvD(28);
				if (fixedStore2 == null)
				{
					return 0;
				}
				foreach (FixedStoreItem item2 in fixedStore2._0024qIb())
				{
					if (StoreGoldPanel.IsShouldShow(item2) && !item2._0024cIb() && item2.LockType == StoreItemUnlockType.StoreItemUnlockType_None && StoreGiftWareItem.IsNew(item2._0024sib(), StoreGoldWareItem.StoreItemRefreshTurnID(item2), p3: false, GameFunctionType.GameFunctionType_FixedStore))
					{
						return item2._0024sib();
					}
				}
			}
			return 0;
		case StoreId.StoreId_Privilege:
			if (playerContext.GamePlayer._0024xaD(GameFunctionType.GameFunctionType_MonthCard, currServerTime.DayOfYear))
			{
				return 0;
			}
			foreach (KeyValuePair<int, ConfigDataGiftStoreItemInfo> item3 in ConfigDataLoader.Instance.GetAllConfigDataGiftStoreItemInfo())
			{
				if (item3.Value.StoreId != StoreId.StoreId_Privilege)
				{
					continue;
				}
				MonthCard monthCard = playerContext.GamePlayer._0024cAe(item3.Value.GiftParams1);
				if (monthCard != null)
				{
					TimeSpan timeSpan = monthCard.ExpiredTime - currServerTime;
					if (timeSpan.TotalDays < (double)s_MonthCardRedDays && timeSpan.TotalDays > 0.0)
					{
						return item3.Key;
					}
				}
			}
			return 0;
		default:
		{
			FixedStore fixedStore = playerContext.GamePlayer._0024fvD((int)p1);
			if (fixedStore == null)
			{
				return 0;
			}
			foreach (FixedStoreItem item4 in fixedStore._0024qIb())
			{
				if (StoreGoldPanel.IsShouldShow(item4) && item4.LockType == StoreItemUnlockType.StoreItemUnlockType_None && (p1 != StoreId.StoreId_SkinHero || StoreSkinPanel.IsValidSkinGood(item4)) && StoreGoldWareItem.IsNew(item4._0024sib()))
				{
					return item4._0024sib();
				}
			}
			return 0;
		}
		}
	}

	public static bool IsStoreUnlock(StoreId p1, bool p2 = false)
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		bool flag = true;
		int p3 = 0;
		GameFunctionType gameFunctionType = GameFunctionType.GameFunctionType_None;
		switch (p1)
		{
		case StoreId.StoreId_Friendship:
			gameFunctionType = GameFunctionType.GameFunctionType_FriendshipShop;
			break;
		case StoreId.StoreId_Honor:
			gameFunctionType = GameFunctionType.GameFunctionType_HonorShop;
			break;
		case StoreId.StoreId_PrestigeShop:
			gameFunctionType = GameFunctionType.GameFunctionType_PrestigeShop;
			break;
		case StoreId.StoreId_Union:
			gameFunctionType = GameFunctionType.GameFunctionType_GuildShop;
			break;
		case StoreId.StoreId_Equipment:
			gameFunctionType = GameFunctionType.GameFunctionType_DewShop;
			break;
		case StoreId.StoreId_LevelGift:
		case StoreId.StoreId_LevelGiftFree:
			gameFunctionType = GameFunctionType.GameFunctionType_LevelGift;
			break;
		case StoreId.StoreId_GateShop:
			gameFunctionType = GameFunctionType.GameFunctionType_GateShop;
			break;
		case StoreId.StoreId_NewPlayerLimitGiftFree:
		case StoreId.StoreId_NewPlayerLimitGift:
			gameFunctionType = GameFunctionType.GameFunctionType_NewPlayerLimitGift;
			break;
		case StoreId.StoreId_OldRegionDiTing:
			gameFunctionType = GameFunctionType.GameFunctionType_OldRegionBattle;
			break;
		case StoreId.StoreId_OldWorldClassic:
			gameFunctionType = GameFunctionType.GameFunctionType_OldWorldClassicShop;
			break;
		}
		if (gameFunctionType != GameFunctionType.GameFunctionType_None)
		{
			flag = playerContext.GamePlayer._0024dVD(gameFunctionType, out p3);
			if (p2 && !flag)
			{
				CommonUtility.ShoGameFunctionOpenMessage(gameFunctionType);
			}
		}
		switch (p1)
		{
		case StoreId.StoreId_Union:
		{
			bool flag2 = playerContext.GamePlayer._0024oyd() != null;
			if ((p2 & flag) && !flag2)
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_NeedJoinGuild));
			}
			flag &= flag2;
			break;
		}
		case StoreId.StoreId_Memory:
			flag = false;
			foreach (IStaticActor item in playerContext.GamePlayer._0024SnD())
			{
				if (item._0024Hmd())
				{
					flag = true;
					break;
				}
			}
			if (p2 && !flag)
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_CharacterFullLevelTip1));
			}
			break;
		case StoreId.StoreId_RechargeActivity:
		{
			ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo((int)p1);
			if (configDataStoreInfo != null && configDataStoreInfo.ActivityID > 0)
			{
				flag = (OperateActivityUIUtil.IsActivityOpen(OperateActivityUIUtil.GetActivityInfo(configDataStoreInfo.ActivityID)) ? true : false);
			}
			break;
		}
		}
		return flag;
	}

	public static void HandleNetError(FixedStoreItem p1, int p2)
	{
		if (p2 == 5009 && p1 != null)
		{
			TipWindowUITask.ShowTipWindow(p2, TipWindowUITask.TipType.Normal, p1._0024Xib());
		}
		else
		{
			TipWindowUITask.ShowTipWindow(p2, TipWindowUITask.TipType.Normal);
		}
	}

	public static void HandleNetError(int p1, int p2, int p3)
	{
		if (p3 == 5009)
		{
			FixedStore fixedStore = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024fvD(p1);
			if (fixedStore != null)
			{
				FixedStoreItem fixedStoreItem = fixedStore._0024rIb(p2);
				if (fixedStoreItem != null)
				{
					TipWindowUITask.ShowTipWindow(p3, TipWindowUITask.TipType.Normal, fixedStoreItem._0024Xib());
					return;
				}
			}
		}
		TipWindowUITask.ShowTipWindow(p3, TipWindowUITask.TipType.Normal);
	}

	public bool TryConsumeInitStoreNeedInfo(int p1, out int p2, out int p3)
	{
		TryGetInitStoreNeedInfo(out p2, out p3);
		if (p1 != m_curGoodsId)
		{
			return false;
		}
		ClearInitStoreNeedInfo();
		if (p2 > 0)
		{
			return p3 > 0;
		}
		return false;
	}

	public bool TryGetInitStoreNeedInfo(out int p1, out int p2)
	{
		p1 = m_initStoreParam1;
		p2 = m_initStoreParam2;
		if (p1 > 0)
		{
			return p2 > 0;
		}
		return false;
	}

	public void ClearInitStoreNeedInfo()
	{
		m_initStoreParam1 = -1;
		m_initStoreParam2 = -1;
	}

	public void OnPDSDKPayCancel()
	{
		TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_RechargePayCancel);
		GameDoPay.SendStoreItemCancelBuyReq();
	}

	public void OnPDSDKPayRes(bool p1)
	{
		if (p1)
		{
			OnPDSDKPaySuccess();
		}
		else
		{
			OnPDSDKPayFailed();
		}
	}

	public void OnPDSDKPayFailed()
	{
		TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_RechargePayFailed);
		GameDoPay.SendStoreItemCancelBuyReq();
	}

	public void OnPDSDKPaySuccess()
	{
		TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_RechargePaySuccess);
	}

	private void PlayerContex_OnGiftStoreBuyNtf(string p1)
	{
		GameDoPay.CheckOrderReward(() =>
		{
			if (State == TaskState.Running)
			{
				m_mainCtrl.Refresh();
				m_mainCtrl.CheckBagSoulFull();
			}
		});
		if (State == TaskState.Running)
		{
			m_mainCtrl.Refresh();
		}
	}

	private void PlayerContext_OnGetRechargeRes(string p1)
	{
		GameDoPay.CheckOrderReward(() =>
		{
			if (State == TaskState.Running)
			{
				m_mainCtrl.Refresh();
				m_mainCtrl.CheckBagSoulFull();
			}
		});
		if (State == TaskState.Running)
		{
			m_mainCtrl.Refresh();
		}
	}
}
