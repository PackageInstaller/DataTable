using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public sealed class ActivityStoreUITask(string p1) : UITask(p1)
{
	public StoreId m_curStoreId;

	public static string s_InitStoreType = "StorType";

	public ActivityStoreUICtrl m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "ActivityStoreUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/StorePrefab_ABS/DreamStoreUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ActivityStoreUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ActivityStoreUICtrl"),
			m_ctrlName = "ActivityStoreUICtrl"
		}
	};

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		(p1 as UIIntentCustom).TryGetParam(s_InitStoreType, out var p3);
		m_curStoreId = (StoreId)p3;
		AudioPlayUtility.PlayBackGroundMusic(ConfigDataUtils._0024uhb(ConfigableConstId.ConfigableConstId_StoreBGM));
		RegisterEvent();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AudioPlayUtility.PlayBackGroundMusic(ConfigDataUtils._0024uhb(ConfigableConstId.ConfigableConstId_StoreBGM));
		RegisterEvent();
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		AudioPlayUtility.PlayBackGroundMusic(ConfigDataUtils._0024uhb(ConfigableConstId.ConfigableConstId_StoreBGM));
		return base.OnNewIntent(p1, p2);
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
		list.Add(ConstDefine.m_characterSkinItemResPath);
		return list;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		UIUtility.SetLayerProperty(MainLayer, 100);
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
		base.OnPause();
		UnRegisterEvent();
	}

	protected override void OnStop()
	{
		base.OnStop();
		UnRegisterEvent();
	}

	private void AutomationInitUIControllers()
	{
		if (m_uiCtrlArray.Length != 0 && m_mainCtrl == null)
		{
			m_mainCtrl = m_uiCtrlArray[0] as ActivityStoreUICtrl;
			m_mainCtrl.m_taskBelong = this;
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl.ShowStore(m_curStoreId);
		PlayUIProcessSafe(m_mainCtrl.CreateShowUIProcess());
	}

	public void PlayUIProcessSafe(UIProcess p1, Action<UIProcess, bool> p2 = null)
	{
		if (p1 != null)
		{
			PlayUIProcess(p1, p2: true, p2);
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
		ItemGetApproachUITask.StartUITask(p1, p2, m_currIntent);
	}

	private void OnCloseButtonClick(UIControllerBase p1)
	{
		Pause();
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().PlayBgMusic();
		}
		ReturnPrevUITask();
	}

	public static void StartUITask(StoreId p1, Action p2 = null, UIIntent p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p3, typeof(ActivityStoreUITask).Name);
		uIIntentReturnable.SetParam(s_InitStoreType, p1);
		UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p2);
	}
}
