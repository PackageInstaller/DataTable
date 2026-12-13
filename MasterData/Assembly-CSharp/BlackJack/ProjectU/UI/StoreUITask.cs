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

public sealed class StoreUITask(string _1) : UITask(_1)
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

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		GameDoPay.PDSDKRequestGoods();
		StoreUtil.QueryVoucherNum();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.PlayBackGroundMusic(ConfigDataUtils._0024LGb(ConfigableConstId.ConfigableConstId_StoreBGM));
		InitParam(_1);
		RegisterEvent();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		GameDoPay.PDSDKRequestGoods();
		StoreUtil.QueryVoucherNum();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.PlayBackGroundMusic(ConfigDataUtils._0024LGb(ConfigableConstId.ConfigableConstId_StoreBGM));
		InitParam(_1);
		RegisterEvent();
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		if (m_currIntent != _1)
		{
			UIIntentReturnable uIIntentReturnable = m_currIntent as UIIntentReturnable;
			if (_1 is UIIntentReturnable uIIntentReturnable2 && uIIntentReturnable != null && uIIntentReturnable2.PrevTaskIntent == null)
			{
				uIIntentReturnable2.PrevTaskIntent = uIIntentReturnable.PrevTaskIntent;
			}
		}
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.PlayBackGroundMusic(ConfigDataUtils._0024LGb(ConfigableConstId.ConfigableConstId_StoreBGM));
		InitParam(_1);
		return base.OnNewIntent(_1, _1);
	}

	private void InitParam(UIIntent _1)
	{
		UIIntentCustom uIIntentCustom = _1 as UIIntentCustom;
		if (uIIntentCustom.TryGetParam(s_InitStoreType, out var _2))
		{
			m_curStoreId = (StoreId)_2;
			uIIntentCustom.RemoveParam(s_InitStoreType);
		}
		if (m_curStoreId == StoreId.StoreId_None)
		{
			m_curStoreId = StoreId.StoreId_Crystal;
		}
		m_curGoodsId = 0;
		if ((_1 as UIIntentCustom).TryGetParam(s_InitStoreGoods, out _2))
		{
			m_curGoodsId = (int)_2;
			uIIntentCustom.RemoveParam(s_InitStoreGoods);
		}
		m_initStoreParam1 = -1;
		if ((_1 as UIIntentCustom).TryGetParam(s_InitStoreParam1, out _2))
		{
			m_initStoreParam1 = (int)_2;
			uIIntentCustom.RemoveParam(s_InitStoreParam1);
		}
		m_initStoreParam2 = -1;
		if ((_1 as UIIntentCustom).TryGetParam(s_InitStoreParam2, out _2))
		{
			m_initStoreParam2 = (int)_2;
			uIIntentCustom.RemoveParam(s_InitStoreParam2);
		}
		m_initStoreParam3 = 0;
		if ((_1 as UIIntentCustom).TryGetParam(s_InitStoreParam3, out _2))
		{
			m_initStoreParam3 = (int)_2;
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
			FixedStore fixedStore = PlayerContext.GamePlayer._0024nOD((int)storeId);
			if (fixedStore == null)
			{
				continue;
			}
			foreach (FixedStoreItem item in fixedStore._0024Hib())
			{
				if (item != null && item._0024kHb() != null)
				{
					ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item._0024kHb().ItemId);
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
			m_mainCtrl.SetButtonClickListener("m_mainButton", delegate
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

	public static void StopMiscUITask(string _1)
	{
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(_1, _1: false);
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
		PlayUIProcessSafe(m_mainCtrl.CreateShowUIProcess(), _1: true, delegate
		{
			m_mainCtrl.OnShowEnd(m_curGoodsId, m_curStoreId);
		});
	}

	public void PlayUIProcessSafe(UIProcess _1, bool _1 = true, Action<UIProcess, bool> _1 = null)
	{
		if (_1 != null)
		{
			PlayUIProcess(_1, _1, _1);
		}
	}

	private void PlayerContext_OnPlayerInfoInitEnd()
	{
		if (State == TaskState.Running)
		{
			UpdateView();
		}
	}

	private void OnPathCb(ItemType _1, int _1)
	{
		ItemGetApproachUITask.StartFromCurrency(_1, _1, m_currIntent);
	}

	private void OnCloseButtonClick(UIControllerBase _1)
	{
		Pause();
		ReturnPrevUITask();
	}

	public static void StartUITask(StoreId _1, Action _1 = null, UIIntent _1 = null)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_Shop))
		{
			_1?.Invoke();
		}
		else if (ConfigDataLoader.Instance.GetConfigDataStoreInfo((int)_1).Disable)
		{
			_1?.Invoke();
			TipWindowUITask.ShowTipWindow(5014, TipWindowUITask.TipType.Normal);
		}
		else
		{
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(StoreUITask).Name);
			uIIntentReturnable.SetParam(s_InitStoreType, _1);
			UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1);
		}
	}

	public static void StartUITask(StoreId _1, int _1, Action _1 = null, UIIntent _1 = null, int _1 = -1, int _1 = -1, int _1 = -1)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_Shop))
		{
			_1?.Invoke();
			return;
		}
		if (ConfigDataLoader.Instance.GetConfigDataStoreInfo((int)_1).Disable)
		{
			_1?.Invoke();
			TipWindowUITask.ShowTipWindow(5014, TipWindowUITask.TipType.Normal);
			return;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(StoreUITask).Name);
		uIIntentReturnable.SetParam(s_InitStoreType, _1);
		uIIntentReturnable.SetParam(s_InitStoreGoods, _1);
		uIIntentReturnable.SetParam(s_InitStoreParam1, _1);
		uIIntentReturnable.SetParam(s_InitStoreParam2, _1);
		uIIntentReturnable.SetParam(s_InitStoreParam3, _1);
		UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1);
	}

	public static void UpdatePrivilegeRedPoint()
	{
		if (HasNewGood(StoreId.StoreId_Privilege))
		{
			Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_STORE_GIFT_PRI, 1);
		}
		else
		{
			Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_STORE_GIFT_PRI, 0);
		}
	}

	public static void UpdateLevelGiftRedPoint()
	{
		if (HasNewGood(StoreId.StoreId_LevelGift))
		{
			Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_STORE_GIFT_LEVEL, 1);
		}
		else
		{
			Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_STORE_GIFT_LEVEL, 0);
		}
	}

	public static void UpdateNewPlayerLimitGiftRedPoint()
	{
		int num = (HasNewGood(StoreId.StoreId_NewPlayerLimitGift) ? 1 : 0);
		int num2 = (HasNewGood(StoreId.StoreId_NewPlayerLimitGiftFree) ? 1 : 0);
		Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_STORE_GIFT_NEWPLAYERLIMITGIFT, Math.Min(1, num + num2));
	}

	public static void UpdateRedPoint()
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		int  = 0;
		if (playerContext.GamePlayer._0024lpD(GameFunctionType.GameFunctionType_FixedStore, out ))
		{
			if (HasNewGood(StoreId.StoreId_Crystal))
			{
				Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_STORE_GOLDSTORE_CRYSTAL, 1);
			}
			else
			{
				Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_STORE_GOLDSTORE_CRYSTAL, 0);
			}
			if (HasNewGood(StoreId.StoreId_PrestigeShop))
			{
				Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_STORE_GOLDSTORE_PRESTIGE, 1);
			}
			else
			{
				Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_STORE_GOLDSTORE_PRESTIGE, 0);
			}
			if (HasNewGood(StoreId.StoreId_Memory))
			{
				Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_STORE_GOLDSTORE_MEMORY, 1);
			}
			else
			{
				Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_STORE_GOLDSTORE_MEMORY, 0);
			}
			if (HasNewGood(StoreId.StoreId_Equipment))
			{
				Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_STORE_GOLDSTORE_EQUIP, 1);
			}
			else
			{
				Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_STORE_GOLDSTORE_EQUIP, 0);
			}
			if (HasNewGood(StoreId.StoreId_Gift))
			{
				Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_STORE_GIFT_NORMAL, 1);
			}
			else
			{
				Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_STORE_GIFT_NORMAL, 0);
			}
			if (HasNewGood(StoreId.StoreId_SpGift))
			{
				Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_STORE_GIFT_SP, 1);
			}
			else
			{
				Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_STORE_GIFT_SP, 0);
			}
			if (HasNewGood(StoreId.StoreId_BackGift))
			{
				Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_STORE_GIFT_BACK, 1);
			}
			else
			{
				Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_STORE_GIFT_BACK, 0);
			}
			if (HasNewGood(StoreId.StoreId_GateShop))
			{
				Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_STORE_GOLDSTORE_GATE, 1);
			}
			else
			{
				Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_STORE_GOLDSTORE_GATE, 0);
			}
			if (HasNewGood(StoreId.StoreId_OldWorldClassic))
			{
				Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_STORE_GOLDSTORE_OldWORLDCLASSIC, 1);
			}
			else
			{
				Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_STORE_GOLDSTORE_OldWORLDCLASSIC, 0);
			}
			UpdatePrivilegeRedPoint();
			UpdateLevelGiftRedPoint();
			UpdateNewPlayerLimitGiftRedPoint();
			StoreSkinPanel.UpdateRedPoint();
		}
	}

	public static bool GoodShowInStore(StoreId _1, int _1)
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		DateTime currServerTime = playerContext.GetCurrServerTime();
		switch (_1)
		{
		case StoreId.StoreId_Gift:
		case StoreId.StoreId_SpGift:
		case StoreId.StoreId_LevelGift:
		case StoreId.StoreId_NewPlayerLimitGift:
		{
			ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(_1);
			if (configDataGiftStoreItemInfo == null)
			{
				return false;
			}
			if (configDataGiftStoreItemInfo.StoreId == _1 && (configDataGiftStoreItemInfo.GiftType == GiftType.GiftType_Item || configDataGiftStoreItemInfo.GiftType == GiftType.GiftType_BackFlow || configDataGiftStoreItemInfo.GiftType == GiftType.GiftType_Collection) && GameDoPay.CheckGoods(configDataGiftStoreItemInfo.CommodityID))
			{
				GiftStoreItem giftStoreItem = playerContext.GamePlayer._0024TTD(configDataGiftStoreItemInfo.ID);
				return StoreGiftPanel.IsValidGiftGood(configDataGiftStoreItemInfo, giftStoreItem, currServerTime);
			}
			return false;
		}
		case StoreId.StoreId_Recharge:
			return false;
		case StoreId.StoreId_SkinHero:
			return false;
		default:
		{
			FixedStore fixedStore = playerContext.GamePlayer._0024nOD((int)_1);
			if (fixedStore == null)
			{
				return false;
			}
			FixedStoreItem fixedStoreItem = fixedStore._0024Iib(_1);
			if (fixedStoreItem == null)
			{
				return false;
			}
			return StoreGoldPanel.IsShouldShow(fixedStoreItem);
		}
		}
	}

	public static bool HasNewGood(StoreId _1)
	{
		if (!IsStoreUnlock(_1))
		{
			return false;
		}
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		DateTime currServerTime = playerContext.GetCurrServerTime();
		int num = playerContext.GamePlayer._0024VdD();
		switch (_1)
		{
		case StoreId.StoreId_Gift:
		case StoreId.StoreId_SpGift:
		case StoreId.StoreId_BackGift:
		case StoreId.StoreId_LevelGift:
		case StoreId.StoreId_NewPlayerLimitGift:
		{
			foreach (KeyValuePair<int, ConfigDataGiftStoreItemInfo> item in ConfigDataLoader.Instance.GetAllConfigDataGiftStoreItemInfo())
			{
				if (item.Value.StoreId != _1 || (item.Value.GiftType != GiftType.GiftType_Item && item.Value.GiftType != GiftType.GiftType_BackFlow && item.Value.GiftType != GiftType.GiftType_Collection) || !GameStaticVar.gamePlayer._0024GSd(item.Value) || !GameDoPay.CheckGoods(item.Value.CommodityID))
				{
					continue;
				}
				GiftStoreItem giftStoreItem = playerContext.GamePlayer._0024TTD(item.Value.ID);
				if (!StoreGiftPanel.IsValidGiftGood(item.Value, giftStoreItem, currServerTime) || item.Value.ShowStartDateTime > currServerTime || item.Value.ShowEndDateTime <= currServerTime)
				{
					continue;
				}
				ConfigDataGiftStoreItemInfo _2 = null;
				GiftStoreItem _3 = null;
				if (!StoreGiftWareItem.IsGiftItemSellOut(giftStoreItem, item.Value, ref _2, ref _3))
				{
					bool flag = item.Value.GiftType != GiftType.GiftType_BackFlow;
					if (StoreGiftWareItem.IsNew(item.Key, StoreGiftWareItem.StoreItemRefreshTurnID(giftStoreItem, item.Value), flag))
					{
						return true;
					}
				}
			}
			StoreId fixedStoreIdByGift = StoreGiftUtility.GetFixedStoreIdByGift(_1);
			if (fixedStoreIdByGift != StoreId.StoreId_None)
			{
				FixedStore fixedStore2 = playerContext.GamePlayer._0024nOD((int)fixedStoreIdByGift);
				if (fixedStore2 == null)
				{
					return false;
				}
				foreach (FixedStoreItem item2 in fixedStore2._0024Hib())
				{
					if (StoreGoldPanel.IsShouldShow(item2) && !item2._0024THb())
					{
						if (item2.LockType == StoreItemUnlockType.StoreItemUnlockType_None && StoreGiftWareItem.IsNew(item2._0024JHb(), StoreGoldWareItem.StoreItemRefreshTurnID(item2), _1: false, GameFunctionType.GameFunctionType_FixedStore))
						{
							return true;
						}
						if (fixedStoreIdByGift == StoreId.StoreId_LevelGiftFree && num >= item2.Cfg.PlayerBuyMinLevel && item2._0024lHb(currServerTime) <= 0)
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
			List<int> _4 = new List<int>();
			GameStaticVar.gamePlayer._0024RUd(GameFunctionType.GameFunctionType_MonthCard, 0, out _4);
			bool flag2 = playerContext.GamePlayer._0024lUd(GameFunctionType.GameFunctionType_MonthCard, currServerTime.DayOfYear);
			foreach (KeyValuePair<int, ConfigDataGiftStoreItemInfo> item3 in ConfigDataLoader.Instance.GetAllConfigDataGiftStoreItemInfo())
			{
				if (item3.Value.StoreId != StoreId.StoreId_Privilege)
				{
					continue;
				}
				MonthCard monthCard = playerContext.GamePlayer._0024IuD(item3.Value.GiftParams1);
				if (monthCard != null)
				{
					TimeSpan timeSpan = monthCard.ExpiredTime - currServerTime;
					if (timeSpan.TotalDays < (double)s_MonthCardRedDays && timeSpan.TotalDays > 0.0 && !flag2)
					{
						return true;
					}
				}
				else if (_4 == null || !_4.Contains(item3.Value.GiftParams1))
				{
					return true;
				}
			}
			return false;
		}
		default:
		{
			FixedStore fixedStore = playerContext.GamePlayer._0024nOD((int)_1);
			if (fixedStore == null)
			{
				return false;
			}
			foreach (FixedStoreItem item4 in fixedStore._0024Hib())
			{
				if (!StoreGoldPanel.IsShouldShow(item4) || item4.LockType != StoreItemUnlockType.StoreItemUnlockType_None || (_1 == StoreId.StoreId_SkinHero && !StoreSkinPanel.IsValidSkinGood(item4)))
				{
					continue;
				}
				if (_1 == StoreId.StoreId_OldWorldClassic)
				{
					if (StoreGiftWareItem.IsNew(item4._0024JHb(), StoreGoldWareItem.StoreItemRefreshTurnID(item4), _1: false, GameFunctionType.GameFunctionType_OldWorldClassicShop))
					{
						return true;
					}
				}
				else if (StoreGoldWareItem.IsNew(item4._0024JHb()))
				{
					return true;
				}
			}
			return false;
		}
		}
	}

	[Obsolete("0 reference now")]
	public static int GetNewStoreGoodId(StoreId _1)
	{
		if (!IsStoreUnlock(_1))
		{
			return 0;
		}
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		DateTime currServerTime = playerContext.GetCurrServerTime();
		switch (_1)
		{
		case StoreId.StoreId_Gift:
		case StoreId.StoreId_SpGift:
		case StoreId.StoreId_BackGift:
			foreach (KeyValuePair<int, ConfigDataGiftStoreItemInfo> item in ConfigDataLoader.Instance.GetAllConfigDataGiftStoreItemInfo())
			{
				if (item.Value.StoreId != _1 || (item.Value.GiftType != GiftType.GiftType_Item && item.Value.GiftType != GiftType.GiftType_BackFlow && item.Value.GiftType != GiftType.GiftType_Collection) || !GameDoPay.CheckGoods(item.Value.CommodityID))
				{
					continue;
				}
				GiftStoreItem giftStoreItem = playerContext.GamePlayer._0024TTD(item.Value.ID);
				if (!StoreGiftPanel.IsValidGiftGood(item.Value, giftStoreItem, currServerTime) || item.Value.ShowStartDateTime > currServerTime || item.Value.ShowEndDateTime <= currServerTime)
				{
					continue;
				}
				ConfigDataGiftStoreItemInfo _2 = null;
				GiftStoreItem _3 = null;
				if (!StoreGiftWareItem.IsGiftItemSellOut(giftStoreItem, item.Value, ref _2, ref _3))
				{
					bool flag = item.Value.GiftType != GiftType.GiftType_BackFlow;
					if (StoreGiftWareItem.IsNew(item.Key, StoreGiftWareItem.StoreItemRefreshTurnID(giftStoreItem, item.Value), flag))
					{
						return item.Key;
					}
				}
			}
			if (_1 == StoreId.StoreId_SpGift)
			{
				FixedStore fixedStore2 = playerContext.GamePlayer._0024nOD(28);
				if (fixedStore2 == null)
				{
					return 0;
				}
				foreach (FixedStoreItem item2 in fixedStore2._0024Hib())
				{
					if (StoreGoldPanel.IsShouldShow(item2) && !item2._0024THb() && item2.LockType == StoreItemUnlockType.StoreItemUnlockType_None && StoreGiftWareItem.IsNew(item2._0024JHb(), StoreGoldWareItem.StoreItemRefreshTurnID(item2), _1: false, GameFunctionType.GameFunctionType_FixedStore))
					{
						return item2._0024JHb();
					}
				}
			}
			return 0;
		case StoreId.StoreId_Privilege:
			if (playerContext.GamePlayer._0024lUd(GameFunctionType.GameFunctionType_MonthCard, currServerTime.DayOfYear))
			{
				return 0;
			}
			foreach (KeyValuePair<int, ConfigDataGiftStoreItemInfo> item3 in ConfigDataLoader.Instance.GetAllConfigDataGiftStoreItemInfo())
			{
				if (item3.Value.StoreId != StoreId.StoreId_Privilege)
				{
					continue;
				}
				MonthCard monthCard = playerContext.GamePlayer._0024IuD(item3.Value.GiftParams1);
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
			FixedStore fixedStore = playerContext.GamePlayer._0024nOD((int)_1);
			if (fixedStore == null)
			{
				return 0;
			}
			foreach (FixedStoreItem item4 in fixedStore._0024Hib())
			{
				if (StoreGoldPanel.IsShouldShow(item4) && item4.LockType == StoreItemUnlockType.StoreItemUnlockType_None && (_1 != StoreId.StoreId_SkinHero || StoreSkinPanel.IsValidSkinGood(item4)) && StoreGoldWareItem.IsNew(item4._0024JHb()))
				{
					return item4._0024JHb();
				}
			}
			return 0;
		}
		}
	}

	public static bool IsStoreUnlock(StoreId _1, bool _1 = false)
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		bool flag = true;
		int _2 = 0;
		GameFunctionType gameFunctionType = GameFunctionType.GameFunctionType_None;
		switch (_1)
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
			flag = playerContext.GamePlayer._0024lpD(gameFunctionType, out _2);
			if (_1 && !flag)
			{
				CommonUtility.ShoGameFunctionOpenMessage(gameFunctionType);
			}
		}
		switch (_1)
		{
		case StoreId.StoreId_Union:
		{
			bool flag2 = playerContext.GamePlayer._0024HSd() != null;
			if ((_1 & flag) && !flag2)
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_NeedJoinGuild));
			}
			flag &= flag2;
			break;
		}
		case StoreId.StoreId_Memory:
			flag = false;
			foreach (IStaticActor item in playerContext.GamePlayer._0024AhD())
			{
				if (item._0024dGd())
				{
					flag = true;
					break;
				}
			}
			if (_1 && !flag)
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_CharacterFullLevelTip1));
			}
			break;
		case StoreId.StoreId_RechargeActivity:
		{
			ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo((int)_1);
			if (configDataStoreInfo != null && configDataStoreInfo.ActivityID > 0)
			{
				flag = (OperateActivityUIUtil.IsActivityOpen(OperateActivityUIUtil.GetActivityInfo(configDataStoreInfo.ActivityID)) ? true : false);
			}
			break;
		}
		}
		return flag;
	}

	public static void HandleNetError(FixedStoreItem _1, int _1)
	{
		if (_1 == 5009 && _1 != null)
		{
			TipWindowUITask.ShowTipWindow(_1, TipWindowUITask.TipType.Normal, _1._0024pHb());
		}
		else
		{
			TipWindowUITask.ShowTipWindow(_1, TipWindowUITask.TipType.Normal);
		}
	}

	public static void HandleNetError(int _1, int _1, int _1)
	{
		if (_1 == 5009)
		{
			FixedStore fixedStore = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024nOD(_1);
			if (fixedStore != null)
			{
				FixedStoreItem fixedStoreItem = fixedStore._0024Iib(_1);
				if (fixedStoreItem != null)
				{
					TipWindowUITask.ShowTipWindow(_1, TipWindowUITask.TipType.Normal, fixedStoreItem._0024pHb());
					return;
				}
			}
		}
		TipWindowUITask.ShowTipWindow(_1, TipWindowUITask.TipType.Normal);
	}

	public bool TryConsumeInitStoreNeedInfo(int _1, out int _1, out int _1)
	{
		TryGetInitStoreNeedInfo(out _1, out _1);
		if (_1 != m_curGoodsId)
		{
			return false;
		}
		ClearInitStoreNeedInfo();
		if (_1 > 0)
		{
			return _1 > 0;
		}
		return false;
	}

	public bool TryGetInitStoreNeedInfo(out int _1, out int _1)
	{
		_1 = m_initStoreParam1;
		_1 = m_initStoreParam2;
		if (_1 > 0)
		{
			return _1 > 0;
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

	public void OnPDSDKPayRes(bool _1)
	{
		if (_1)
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

	private void PlayerContex_OnGiftStoreBuyNtf(string _1)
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

	private void PlayerContext_OnGetRechargeRes(string _1)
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
