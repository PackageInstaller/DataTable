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

public sealed class HomeStoreUITask(string p1) : UITask(p1)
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

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		GameDoPay.PDSDKRequestGoodsEX();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.PlayBackGroundMusic(ConfigDataUtils._0024uhb(ConfigableConstId.ConfigableConstId_StoreBGM));
		InitParam(p1);
		RegisterEvent();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		GameDoPay.PDSDKRequestGoodsEX();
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
		StopMiscUITask(typeof(CharacterSkinUITask).Name);
		StopMiscUITask(typeof(StoreItemBuyUITask).Name);
		StopMiscUITask(typeof(BagGiftUITask).Name);
		m_mainCtrl.ShowStore(m_curStoreId, m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine);
		PlayUIProcessSafe(m_mainCtrl.CreateShowUIProcess(), p2: true, (UIProcess p1, bool p2) =>
		{
			m_mainCtrl.OnShowEnd(m_curGoodsId);
		});
		m_upgradebtnCtrl.SetInfo(m_currIntent, HomeBuildingType.HomeBuildingType_Store);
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
			return;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p3, typeof(HomeStoreUITask).Name);
		uIIntentReturnable.SetParam(s_InitStoreType, p1);
		UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p2);
	}

	public static void StartUITask(StoreId p1, int p2, Action p3 = null, UIIntent p4 = null)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_Shop))
		{
			p3?.Invoke();
			return;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p4, typeof(HomeStoreUITask).Name);
		uIIntentReturnable.SetParam(s_InitStoreType, p1);
		uIIntentReturnable.SetParam(s_InitStoreGoods, p2);
		UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p3);
	}

	public void SetStoreId(StoreId p1)
	{
		m_curStoreId = p1;
		(m_currIntent as UIIntentCustom).SetParam(s_InitStoreType, m_curStoreId);
	}
}
