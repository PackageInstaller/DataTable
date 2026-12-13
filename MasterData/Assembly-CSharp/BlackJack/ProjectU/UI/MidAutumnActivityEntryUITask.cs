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

public class MidAutumnActivityEntryUITask(string _1) : ActivityEntryUITaskBase(typeof(MidAutumnActivityEntryUITask).Name)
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

	public static MidAutumnActivityEntryUITask StartUITask(int _1, Action _1)
	{
		WorldMapTask.StopTask();
		CampMapTask.StopTask();
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(MidAutumnActivityEntryUITask).Name);
		uIIntentCustom.SetParam("EntryId", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, _1: true, _1: false, _1) is MidAutumnActivityEntryUITask result))
		{
			Debug.LogError("start MidAutumnActivityEntryUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		m_instance = this;
		AudioPlayUtility.ExitCurrentUIAndUnmuteEnvSound();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		ShowScene(_1: true);
		AudioPlayUtility.ExitCurrentUIAndUnmuteEnvSound();
		return base.OnResume(_1, _1);
	}

	protected override void OnPause()
	{
		ShowScene(_1: false);
		base.OnPause();
	}

	protected override void OnStop()
	{
		base.OnStop();
		m_instance = null;
	}

	public override void ShowScene(bool _1)
	{
		base.ShowScene(_1);
	}

	protected override void OnTick()
	{
		base.OnTick();
		UpdateTitlePos(Time.deltaTime);
	}

	protected void UpdateTitlePos(float _1)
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
				ctrl.UpdateItemPos(_1, m_sceneCtrl.CampCamera, activityEntryFunDesc.gameObject, 0f);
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

	private void MainCtrl_OnEventFunType(GameFunctionType _1)
	{
		if (!MidAutumnActivityUtils.CanActivityGameFunOpen(_1, _1: true))
		{
			return;
		}
		switch (_1)
		{
		case GameFunctionType.GameFunctionType_ExchangeStore:
			StartStore();
			return;
		case GameFunctionType.GameFunctionType_WebActivityJump:
			MidAutumnActivityUtils.OpenWebActivity(MidAutumnActivityVersion.OB19);
			return;
		}
		WindowJumpIntent windowJumpIntent = new WindowJumpIntent
		{
			m_prevIntent = CurrentIntent
		};
		if (WindowJump.JumpTo(_1, windowJumpIntent, true) && _1 != GameFunctionType.GameFunctionType_WebActivityJump)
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
			UIProcess uIProcess = m_mainCtrl.CreateUIProcess();
			PlayUIProcess(uIProcess);
			Singleton<HappeningManager>.Instance.NextHappeningStep();
		}
		m_mainCtrl.ShowView();
		MidAutumnActivityUtils.UpdateRedPoint(MidAutumnActivityVersion.OB19);
	}

	private void EventOnClose(UIControllerBase _1)
	{
		Stop();
		CommonUITask.Instance.EnterCamp();
	}

	private void OnShowMission(UIControllerBase _1)
	{
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_UnrealSea);
		if (activityInfo != null)
		{
			int num = activityInfo._0024dCe();
			UnRealSeaManualUITask_V4.StartUITask(CurrentIntent, num);
			Pause();
		}
	}

	public UnRealSeaManualUITask_V4 OpenUnRealSea(int _1, int _1 = 0)
	{
		Pause();
		return UnRealSeaManualUITask_V4.StartUITask(CurrentIntent, _1, _1);
	}

	public void EventOnLoadingEnd()
	{
	}
}
