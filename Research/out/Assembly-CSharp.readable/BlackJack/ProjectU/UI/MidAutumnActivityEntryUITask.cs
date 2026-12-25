using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class MidAutumnActivityEntryUITask(string p1) : ActivityEntryUITaskBase(typeof(MidAutumnActivityEntryUITask).Name)
{
	private static MidAutumnActivityEntryUITask m_instance;

	public MidAutumnActivityEntryUIController m_mainCtrl;

	private PlayerCurrencyUIController m_currencyUICtrl;

	private LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "MidAutumnActivityEntryUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/MidAutumn_ABS/MidAutumnMainUIPrefab.prefab"
		},
		new LayerDesc
		{
			m_isUILayer = false,
			m_layerName = "MidAutumnActivityEntrySceneLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/Scenes/ZhongQiu01Series/Maps/Camp_ZhongQiu01_ABS/Camp_ZhongQiu01.unity"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "MidAutumnActivityEntryUI",
			m_attachPath = "./",
			m_ctrlName = "MidAutumnActivityEntryUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.MidAutumnActivityEntryUIController")
		}
	};

	public static MidAutumnActivityEntryUITask Instance => m_instance;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static MidAutumnActivityEntryUITask StartUITask(int p1, Action p2)
	{
		WorldMapTask.StopTask();
		CampMapTask.StopTask();
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(MidAutumnActivityEntryUITask).Name);
		uIIntentCustom.SetParam("EntryId", p1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true, p3: false, p2) is MidAutumnActivityEntryUITask result))
		{
			Debug.LogError("start MidAutumnActivityEntryUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		m_instance = this;
		AudioPlayUtility.ExitCurrentUIAndUnmuteEnvSound();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		ShowScene(p1: true);
		AudioPlayUtility.ExitCurrentUIAndUnmuteEnvSound();
		return base.OnResume(p1, p2);
	}

	protected override void OnPause()
	{
		ShowScene(p1: false);
		base.OnPause();
	}

	protected override void OnStop()
	{
		base.OnStop();
		m_instance = null;
	}

	public override void ShowScene(bool p1)
	{
		base.ShowScene(p1);
	}

	protected override void OnTick()
	{
		base.OnTick();
		UpdateTitlePos(Time.deltaTime);
	}

	protected void UpdateTitlePos(float p1)
	{
		if (m_sceneCtrl == null)
		{
			return;
		}
		List<ActivityEntryFunDesc> funDesc = m_sceneCtrl.GetFunDesc();
		if (funDesc.Count == 0 || m_sceneCtrl.CampCamera == null)
		{
			return;
		}
		foreach (MidAutumnActivityFuncItemController ctrl in m_mainCtrl.m_funItemList)
		{
			m_sceneCtrl.GetFunDesc();
			ActivityEntryFunDesc activityEntryFunDesc = funDesc.Find((ActivityEntryFunDesc activityEntryFunDesc2) => activityEntryFunDesc2.m_functionType == (int)ctrl.m_funType);
			if (activityEntryFunDesc != null)
			{
				ctrl.UpdateItemPos(p1, m_sceneCtrl.CampCamera, activityEntryFunDesc.gameObject, 0f);
			}
		}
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
			m_mainCtrl = m_uiCtrlArray[0] as MidAutumnActivityEntryUIController;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.SetButtonClickListener("m_backButton", EventOnClose);
				m_mainCtrl.SetButtonClickListener("m_goWorldMapButton", OnShowMission);
				m_mainCtrl.EventFunType += MainCtrl_OnEventFunType;
			}
			m_currencyUICtrl = GameObjectUtility.AddControllerToGameObject<PlayerCurrencyUIController>(m_mainCtrl.m_playerCurrencyPanel);
			m_currencyUICtrl.InitDefaultCurrencyInfo();
			m_currencyUICtrl.m_belongTask = this;
			if (m_layerArray.Length > 1)
			{
				m_unitySceneLayer = m_layerArray[1] as UnitySceneLayer;
				m_sceneCtrl = GameObjectUtility.AddControllerToGameObject<ActivityEntrySceneControllerBase>(m_unitySceneLayer.gameObject);
				m_sceneCtrl.Init(m_unitySceneLayer, m_entryCharInfo.PosInfos);
			}
			UpdateTitlePos(0f);
		}
	}

	private void MainCtrl_OnEventFunType(GameFunctionType p1)
	{
		if (!MidAutumnActivityUtils.CanActivityGameFunOpen(p1, p2: true))
		{
			return;
		}
		switch (p1)
		{
		case GameFunctionType.GameFunctionType_ExchangeStore:
			StartStore();
			return;
		case GameFunctionType.GameFunctionType_WebActivityJump:
			MidAutumnActivityUtils.OpenWebActivity(MidAutumnActivityVersion.OB19);
			return;
		}
		WindowJumpIntent p2 = new WindowJumpIntent
		{
			m_prevIntent = CurrentIntent
		};
		if (WindowJump.JumpTo(p1, p2, p3: true) && p1 != GameFunctionType.GameFunctionType_WebActivityJump)
		{
			Pause();
		}
	}

	private void StartStore()
	{
		int activityId = MidAutumnActivityUtils.GetActivityId();
		int? recycleStoreInstanceId = ConfigDataExchangeStoreHelper.GetRecycleStoreInstanceId(activityId);
		if (!recycleStoreInstanceId.HasValue)
		{
			Debug.LogError("MidAutumnActivityEntryUITask storeId is null ! ActivityId=" + activityId);
		}
		else
		{
			ActivityStoreExchangeUITask.StartTask(recycleStoreInstanceId.Value, m_currIntent);
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			UIProcess p = m_mainCtrl.CreateUIProcess();
			PlayUIProcess(p);
			Singleton<HappeningManager>.Instance.NextHappeningStep();
		}
		m_mainCtrl.ShowView();
		MidAutumnActivityUtils.UpdateRedPoint(MidAutumnActivityVersion.OB19);
	}

	private void EventOnClose(UIControllerBase p1)
	{
		Stop();
		CommonUITask.Instance.EnterCamp();
	}

	private void OnShowMission(UIControllerBase p1)
	{
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_UnrealSea);
		if (activityInfo != null)
		{
			int p2 = activityInfo._0024eke();
			UnRealSeaManualUITask_V4.StartUITask(CurrentIntent, p2);
			Pause();
		}
	}

	public UnRealSeaManualUITask_V4 OpenUnRealSea(int p1, int p2 = 0)
	{
		Pause();
		return UnRealSeaManualUITask_V4.StartUITask(CurrentIntent, p1, p2);
	}

	public void EventOnLoadingEnd()
	{
	}
}
