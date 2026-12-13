using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class FlowerPoolUITask(string _1) : UITask(typeof(FlowerPoolUITask).Name)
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

	public static FlowerPoolUITask StartUITask(UIIntent _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(FlowerPoolUITask).Name);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is FlowerPoolUITask result))
		{
			Debug.LogError("start FlowerPoolUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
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
		Singleton<EventManager>.Instance._0024nNb<int>(EventID.HomeFlower_NodeStateChg, OnNodeChg);
		m_playerContext.EventOnUnlockFlowerPoolNodeCompleteNtf += PlayerContextOnEventOnUnlockFlowerPoolNodeCompleteNtf;
	}

	protected override void ClearAllContextAndRes()
	{
		Singleton<EventManager>.Instance._0024PNb<int>(EventID.HomeFlower_NodeStateChg, OnNodeChg);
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

	private void OnNodeChg(int _1)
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

	private void OnBack(UIControllerBase _1)
	{
		m_mainCtrl.CleanCache();
		Pause();
		ReturnPrevUITask();
	}

	private void OnExplainCb(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_HomeFlowerPool);
	}
}
