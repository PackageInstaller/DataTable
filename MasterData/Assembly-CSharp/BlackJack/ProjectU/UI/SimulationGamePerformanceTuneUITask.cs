using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class SimulationGamePerformanceTuneUITask(string p1) : UITask(typeof(SimulationGamePerformanceTuneUITask).Name)
{
	private SimulationGamePerformanceTuneUIController m_mainCtrl;

	private List<SimulationGameTuneTitleInfo> m_tuneList;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SimulationGamePerformanceTuneUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SanGuoOB68Prefab_ABS/SanGuoGamePerformanceOB68UIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SimulationGamePerformanceTuneUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SimulationGamePerformanceTuneUIController"),
			m_ctrlName = "SimulationGamePerformanceTuneUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SimulationGamePerformanceTuneUITask StartUITask(UIIntent p1)
	{
		UIIntentReturnable p2 = new UIIntentReturnable(p1, "SimulationGamePerformanceTuneUITask");
		if (!(UIManager.Instance.StartUITask(p2, p2: true) is SimulationGamePerformanceTuneUITask result))
		{
			Debug.LogError("start SimulationGamePerformanceTuneUITask error! ");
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
		m_mainCtrl = m_uiCtrlArray[0] as SimulationGamePerformanceTuneUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnBackCb);
			SimulationGamePerformanceTuneUIController mainCtrl = m_mainCtrl;
			mainCtrl.EventOnTuneClick = (Action<SimulationGameTuneTitleInfo>)Delegate.Combine(mainCtrl.EventOnTuneClick, new Action<SimulationGameTuneTitleInfo>(OnTuneItemClick));
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
	}

	protected override void UpdateView()
	{
		bool flag = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		if (flag)
		{
			PlayUIProcess(m_mainCtrl.CreateShowPanelState(p1: true));
			LoadTuneList();
		}
		m_mainCtrl.UpdateTuneList(m_tuneList, flag);
		SimulationGameUtility.MarkAllUnlockedTuneTitlesAsRead();
	}

	protected override void PostUpdateView()
	{
	}

	protected override void OnReconnectInitEnd()
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	private void OnBackCb(UIControllerBase p1)
	{
		ReturnPrevUITask();
		PlayUIProcess(m_mainCtrl.CreateShowPanelState(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}

	private void OnTuneItemClick(SimulationGameTuneTitleInfo p1)
	{
		SimulationGameAssignActorUITask.StartUITask(m_currIntent, p1);
		PlayUIProcess(m_mainCtrl.CreateShowPanelState(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}

	private void LoadTuneList()
	{
		SimulationGameInfo simulationGameInfo = SimulationGameUtility.GetSimulationGameInfo();
		if (simulationGameInfo != null)
		{
			m_tuneList = new List<SimulationGameTuneTitleInfo>(simulationGameInfo.UnlockedTuneTitles.Values);
			m_tuneList.Sort((SimulationGameTuneTitleInfo p1, SimulationGameTuneTitleInfo p2) =>
			{
				int num = ((p1.Conf != null) ? p1.Conf.Sort : 0);
				int num2 = ((p2.Conf != null) ? p2.Conf.Sort : 0);
				int num3 = ((p1.Conf != null) ? p1.Conf.ID : 0);
				int num4 = ((p2.Conf != null) ? p2.Conf.ID : 0);
				return (num != num2) ? (num - num2) : (num3 - num4);
			});
		}
	}
}
