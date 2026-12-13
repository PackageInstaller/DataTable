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

public sealed class ActivityStoreUITask(string _1) : UITask(_1)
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

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		(_1 as UIIntentCustom).TryGetParam(s_InitStoreType, out var _2);
		m_curStoreId = (StoreId)_2;
		AudioPlayUtility.PlayBackGroundMusic(ConfigDataUtils._0024LGb(ConfigableConstId.ConfigableConstId_StoreBGM));
		RegisterEvent();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AudioPlayUtility.PlayBackGroundMusic(ConfigDataUtils._0024LGb(ConfigableConstId.ConfigableConstId_StoreBGM));
		RegisterEvent();
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		AudioPlayUtility.PlayBackGroundMusic(ConfigDataUtils._0024LGb(ConfigableConstId.ConfigableConstId_StoreBGM));
		return base.OnNewIntent(_1, _1);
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

	public void PlayUIProcessSafe(UIProcess _1, Action<UIProcess, bool> _1 = null)
	{
		if (_1 != null)
		{
			PlayUIProcess(_1, _1: true, _1);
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
		ItemGetApproachUITask.StartUITask(_1, _1, m_currIntent);
	}

	private void OnCloseButtonClick(UIControllerBase _1)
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

	public static void StartUITask(StoreId _1, Action _1 = null, UIIntent _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(ActivityStoreUITask).Name);
		uIIntentReturnable.SetParam(s_InitStoreType, _1);
		UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1);
	}
}
