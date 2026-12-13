using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public class WorldMapNewStrangeMazeUITask(string _1) : UITask(typeof(WorldMapNewStrangeMazeUITask).Name)
{
	protected ConfigDataWorldMapInfo m_worldMap;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "NewStrangeMapUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/WorldPrefab_ABS/NewYearStrangeTalkUIPrefab2.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "NewStrangeMapUI",
			m_attachPath = "/",
			m_ctrlName = "WorldMapNewStrangeMazeUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.WorldMapNewStrangeMazeUIController")
		}
	};

	private WorldMapNewStrangeMazeUIController m_mainCtrl;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static WorldMapNewStrangeMazeUITask StartUITask(UIIntent _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(WorldMapNewStrangeMazeUITask).Name);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, true) is WorldMapNewStrangeMazeUITask result))
		{
			Debug.LogError("start WorldMapNewStrangeMazeUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitIntent(_1 as UIIntentCustom);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitIntent(_1 as UIIntentCustom);
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		return m_assets;
	}

	protected override void OnReconnectInitEnd()
	{
		UIUtility.StopUITask(typeof(WorldMapEventListUITask).Name);
		UIUtility.StopUITask(typeof(ActivityStoreExchangeUITask).Name);
		UIUtility.StopUITask(typeof(StoreItemBuyUITask).Name);
		UIUtility.StopUITask(typeof(SweepResultUITask).Name);
		UIUtility.StopUITask(typeof(XianJianChallengeUITask).Name);
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as WorldMapNewStrangeMazeUIController;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.SetButtonClickListener("m_backButton", OnBackCb);
				m_mainCtrl.SetButtonClickListener("m_shopButton", OnShopCb);
				m_mainCtrl.SetButtonClickListener("m_bossButton", OnBossCb);
			}
		}
	}

	private void OnBackCb(UIControllerBase _1)
	{
		CommonUITask.Instance.EnterCamp(() =>
		{
			OperateActivityUIUtil.JumpToActivityIntegrationEntry(GameStaticVar.gamePlayer._0024cTD(OperationalActivityType.OperationalActivityType_ActivityIntegrationEntry).LastOrDefault(), CampMapTask.Instance.m_mapUITask.CurrentIntent, CampMapTask.Instance.m_mapUITask.Pause);
			return true;
		});
	}

	private void OnShopCb(UIControllerBase _1)
	{
		int? recycleStoreInstanceId = ConfigDataExchangeStoreHelper.GetRecycleStoreInstanceId(NewStrangeMazeUtils.GetStrangeMazeConf().ActivityId);
		if (!recycleStoreInstanceId.HasValue)
		{
			Debug.LogError("StrangeMazeUIController_OnShop storeId is null !");
			return;
		}
		ExchangeStore exchangeStore = GameStaticVar.gamePlayer._0024Urd(recycleStoreInstanceId.Value);
		if (exchangeStore == null)
		{
			Debug.LogError("ActivityStoreExchangeUITask storeInfo is null !!!");
			return;
		}
		ActivityStoreExchangeUITask.StartTask(exchangeStore, m_currIntent);
		Pause();
	}

	protected void OnBossCb(UIControllerBase _1)
	{
		if (!XianJianChallengeUtils.CheckXianJianChallenge(_1: true))
		{
			AudioPlayUtility.PlayUISound("UI_General_ButtonClick_6");
			return;
		}
		Pause();
		AudioPlayUtility.PlayUISound("UI_XuanYuanJian_ShouLingZhan");
		XianJianChallengeUITask.StartUITask(m_currIntent);
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		_ = m_mainCtrl != null;
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess());
		}
		m_mainCtrl.UpdateView(m_worldMap);
		NewStrangeMazeUtils.ReocordStrangeMazeTime();
	}

	public void ShowUIState(WorldUIShowState _1, Action<UIProcess, bool> _1 = null)
	{
		if (MainLayer.State != SceneLayerBase.LayerState.InStack || State != TaskState.Running)
		{
			return;
		}
		PlayUIProcess(m_mainCtrl.CreateUIProcess(), _1: true, (UIProcess arg, bool arg2) =>
		{
			if (_1 != null)
			{
				_1(arg, arg2);
			}
		});
	}

	protected override void PostUpdateView()
	{
	}

	public virtual void UpdateEvents()
	{
		m_mainCtrl.UpdateMonsterAndBoxNum();
		m_mainCtrl.UpdateEvent();
		NewStrangeMazeUtils.UpdateStrangeMazeMission();
	}

	private void InitIntent(UIIntentCustom _1)
	{
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.ExitCurrentUIAndUnmuteEnvSound();
	}
}
