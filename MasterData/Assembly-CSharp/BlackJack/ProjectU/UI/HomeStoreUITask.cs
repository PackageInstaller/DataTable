using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class HomeStoreUITask(string _1) : UITask(_1)
{
	public StoreId m_curStoreId;

	public int m_curGoodsId;

	public static string s_InitStoreType = "StorType";

	public static string s_InitStoreGoods = "StorGoods";

	public HomeStoreUICtrl m_mainCtrl;

	private HomeUpgradeBtnUIController m_upgradebtnCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "HomeStoreUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/StorePrefab_ABS/StoreHomeUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "HomeStoreUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HomeStoreUICtrl"),
			m_ctrlName = "StoreUICtrl"
		}
	};

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		GameDoPay.PDSDKRequestGoodsEX();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.PlayBackGroundMusic(ConfigDataUtils._0024oGb(ConfigableConstId.ConfigableConstId_StoreBGM));
		InitParam(_1);
		RegisterEvent();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		GameDoPay.PDSDKRequestGoodsEX();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.PlayBackGroundMusic(ConfigDataUtils._0024oGb(ConfigableConstId.ConfigableConstId_StoreBGM));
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
		AudioPlayUtility.PlayBackGroundMusic(ConfigDataUtils._0024oGb(ConfigableConstId.ConfigableConstId_StoreBGM));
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
			FixedStore fixedStore = PlayerContext.GamePlayer._0024duD((int)storeId);
			if (fixedStore == null)
			{
				continue;
			}
			foreach (FixedStoreItem item in fixedStore._0024kib())
			{
				if (item != null && item._0024MHb() != null)
				{
					ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item._0024MHb().ItemId);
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
		}
		PlayerContext.EventOnPlayerInfoInitEnd += PlayerContext_OnPlayerInfoInitEnd;
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
	}

	public void RegisterEvent()
	{
		PlayerContext.EventOnPlayerInfoInitEnd -= PlayerContext_OnPlayerInfoInitEnd;
		PlayerContext.EventOnPlayerInfoInitEnd += PlayerContext_OnPlayerInfoInitEnd;
	}

	public void UnRegisterEvent()
	{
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
			m_mainCtrl = m_uiCtrlArray[0] as HomeStoreUICtrl;
			m_mainCtrl.m_taskBelong = this;
		}
		m_upgradebtnCtrl = HomeUpgradeBtnUIController.CreateItemIcon(m_mainCtrl.m_CommonUpgradeDummy.transform, m_currIntent, HomeBuildingType.HomeBuildingType_Store, null);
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
		StopMiscUITask(typeof(CharacterSkinUITask).Name);
		StopMiscUITask(typeof(StoreItemBuyUITask).Name);
		StopMiscUITask(typeof(BagGiftUITask).Name);
		m_mainCtrl.ShowStore(m_curStoreId, m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine);
		PlayUIProcessSafe(m_mainCtrl.CreateShowUIProcess(), _1: true, delegate
		{
			m_mainCtrl.OnShowEnd(m_curGoodsId);
		});
		m_upgradebtnCtrl.SetInfo(m_currIntent, HomeBuildingType.HomeBuildingType_Store);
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
			return;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(HomeStoreUITask).Name);
		uIIntentReturnable.SetParam(s_InitStoreType, _1);
		UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1);
	}

	public static void StartUITask(StoreId _1, int _1, Action _1 = null, UIIntent _1 = null)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_Shop))
		{
			_1?.Invoke();
			return;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(HomeStoreUITask).Name);
		uIIntentReturnable.SetParam(s_InitStoreType, _1);
		uIIntentReturnable.SetParam(s_InitStoreGoods, _1);
		UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1);
	}

	public void SetStoreId(StoreId _1)
	{
		m_curStoreId = _1;
		(m_currIntent as UIIntentCustom).SetParam(s_InitStoreType, m_curStoreId);
	}
}
