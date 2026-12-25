using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class FlowerPoolUITask(string p1) : UITask(typeof(FlowerPoolUITask).Name)
{
	private FlowerPoolUIController m_mainCtrl;

	private HomeUpgradeBtnUIController m_btnCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "FlowerPoolUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/Home_ABS/FlowerPondUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FlowerPoolUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FlowerPoolUIController"),
			m_ctrlName = "FlowerPoolUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static FlowerPoolUITask StartUITask(UIIntent p1, Action p2 = null)
	{
		UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(FlowerPoolUITask).Name);
		if (!(UIManager.Instance.StartUITask(p3, p2: true, p3: false, p2) is FlowerPoolUITask result))
		{
			Debug.LogError("start FlowerPoolUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		return base.OnResume(p1, p2);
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
		return null;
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
		m_mainCtrl = m_uiCtrlArray[0] as FlowerPoolUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBack);
			m_mainCtrl.SetButtonClickListener("m_explainButton", OnExplainCb);
		}
		m_btnCtrl = HomeUpgradeBtnUIController.CreateItemIcon(m_mainCtrl.m_buttonDummy.transform, m_currIntent, HomeBuildingType.HomeBuildingType_FlowerPool, null);
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.HomeFlower_NodeStateChg, OnNodeChg);
		m_playerContext.EventOnUnlockFlowerPoolNodeCompleteNtf += PlayerContextOnEventOnUnlockFlowerPoolNodeCompleteNtf;
	}

	protected override void ClearAllContextAndRes()
	{
		Singleton<EventManager>.Instance._0024zob<int>(EventID.HomeFlower_NodeStateChg, OnNodeChg);
		m_playerContext.EventOnUnlockFlowerPoolNodeCompleteNtf -= PlayerContextOnEventOnUnlockFlowerPoolNodeCompleteNtf;
		base.ClearAllContextAndRes();
	}

	private void PlayerContextOnEventOnUnlockFlowerPoolNodeCompleteNtf()
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	private void OnNodeChg(int p1)
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.Tick();
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess());
		}
		HomeUtility.UpdatePoolRedPoint();
		m_mainCtrl.UpdateView();
		m_btnCtrl.SetInfo(m_currIntent, HomeBuildingType.HomeBuildingType_FlowerPool);
	}

	protected override void PostUpdateView()
	{
	}

	private void OnBack(UIControllerBase p1)
	{
		m_mainCtrl.CleanCache();
		Pause();
		ReturnPrevUITask();
	}

	private void OnExplainCb(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_HomeFlowerPool);
	}
}
