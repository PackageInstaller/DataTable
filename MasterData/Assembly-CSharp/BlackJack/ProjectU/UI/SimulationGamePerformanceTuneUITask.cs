using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class SimulationGamePerformanceTuneUITask(string _1) : UITask(typeof(SimulationGamePerformanceTuneUITask).Name)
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

	public static SimulationGamePerformanceTuneUITask StartUITask(UIIntent _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, "SimulationGamePerformanceTuneUITask");
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, true) is SimulationGamePerformanceTuneUITask result))
		{
			Debug.LogError("start SimulationGamePerformanceTuneUITask error! ");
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
			PlayUIProcess(m_mainCtrl.CreateShowPanelState(_1: true));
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

	private void OnBackCb(UIControllerBase _1)
	{
		ReturnPrevUITask();
		PlayUIProcess(m_mainCtrl.CreateShowPanelState(_1: false), _1: true, delegate
		{
			Pause();
		});
	}

	private void OnTuneItemClick(SimulationGameTuneTitleInfo _1)
	{
		SimulationGameAssignActorUITask.StartUITask(m_currIntent, _1);
		PlayUIProcess(m_mainCtrl.CreateShowPanelState(_1: false), _1: true, delegate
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
			m_tuneList.Sort((SimulationGameTuneTitleInfo simulationGameTuneTitleInfo, SimulationGameTuneTitleInfo simulationGameTuneTitleInfo2) =>
			{
				int num = ((simulationGameTuneTitleInfo.Conf != null) ? simulationGameTuneTitleInfo.Conf.Sort : 0);
				int num2 = ((simulationGameTuneTitleInfo2.Conf != null) ? simulationGameTuneTitleInfo2.Conf.Sort : 0);
				int num3 = ((simulationGameTuneTitleInfo.Conf != null) ? simulationGameTuneTitleInfo.Conf.ID : 0);
				int num4 = ((simulationGameTuneTitleInfo2.Conf != null) ? simulationGameTuneTitleInfo2.Conf.ID : 0);
				return (num != num2) ? (num - num2) : (num3 - num4);
			});
		}
	}
}
