using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class SimulationGameAssignActorUITask(string p1) : UITask(typeof(SimulationGameAssignActorUITask).Name)
{
	private SimulationGameAssignActorUIController m_mainCtrl;

	private SimulationGameTuneTitleInfo m_currentTuneInfo;

	private List<SimulationGameTuneTitleInfo> m_tuneList = new List<SimulationGameTuneTitleInfo>();

	private List<int> m_recuritActors = new List<int>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SimulationGameAssignActorUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SanGuoOB68Prefab_ABS/SanGuoGameArrangeOB68UIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SimulationGameAssignActorUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SimulationGameAssignActorUIController"),
			m_ctrlName = "SimulationGameAssignActorUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SimulationGameAssignActorUITask StartUITask(UIIntent p1, SimulationGameTuneTitleInfo p2)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, "SimulationGameAssignActorUITask");
		uIIntentReturnable.SetParam("info", p2);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) is SimulationGameAssignActorUITask result))
		{
			Debug.LogError("start SimulationGameAssignActorUITask error! ");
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
		UnregisterEvents();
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
		RegisterEvents();
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as SimulationGameAssignActorUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnBackCb);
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
		m_mainCtrl.UpdateTuneList(m_tuneList, m_currentTuneInfo, m_recuritActors, flag);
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

	private void OnTuneChanged(SimulationGameTuneTitleInfo p1)
	{
		m_currentTuneInfo = p1;
	}

	private void OnActorSlotClick(SimulationGameTuneTitleInfo p1, int p2)
	{
		if (SimulationGameUtility.CanEnterSimulationGame(p1: true))
		{
			if (p1 != m_currentTuneInfo)
			{
				Debug.LogError("[SimulationGameAssignActorUITask] OnActorSlotClick: different tuneInfo");
			}
			if (p2 > 0 && m_currentTuneInfo != null)
			{
				SendRemoveActorReq(m_currentTuneInfo.TuneTitleId, p2);
			}
		}
	}

	private void OnTuneItemClick(SimulationGameTuneTitleInfo p1)
	{
		Debug.Log($"Tune item clicked: {p1?.TuneTitleId}");
	}

	private void OnActorClickFromList(int p1)
	{
		if (SimulationGameUtility.CanEnterSimulationGame(p1: true) && p1 > 0 && m_currentTuneInfo != null)
		{
			SimulationGameTuneTitleInfo simulationGameTuneTitleInfo = SimulationGameUtility.FindActorTune(p1);
			if (simulationGameTuneTitleInfo != null && simulationGameTuneTitleInfo.TuneTitleId != m_currentTuneInfo.TuneTitleId)
			{
				ShowConfirmDialog(p1, simulationGameTuneTitleInfo);
			}
			else if (simulationGameTuneTitleInfo != null && simulationGameTuneTitleInfo.TuneTitleId == m_currentTuneInfo.TuneTitleId)
			{
				SendRemoveActorReq(m_currentTuneInfo.TuneTitleId, p1);
			}
			else
			{
				SendAssignActorReq(p1, m_currentTuneInfo.TuneTitleId);
			}
		}
	}

	private void RegisterEvents()
	{
		if (m_mainCtrl != null)
		{
			SimulationGameAssignActorUIController mainCtrl = m_mainCtrl;
			mainCtrl.EventOnTuneChanged = (Action<SimulationGameTuneTitleInfo>)Delegate.Combine(mainCtrl.EventOnTuneChanged, new Action<SimulationGameTuneTitleInfo>(OnTuneChanged));
			SimulationGameAssignActorUIController mainCtrl2 = m_mainCtrl;
			mainCtrl2.EventOnActorSlotClick = (Action<SimulationGameTuneTitleInfo, int>)Delegate.Combine(mainCtrl2.EventOnActorSlotClick, new Action<SimulationGameTuneTitleInfo, int>(OnActorSlotClick));
			SimulationGameAssignActorUIController mainCtrl3 = m_mainCtrl;
			mainCtrl3.EventOnTuneClick = (Action<SimulationGameTuneTitleInfo>)Delegate.Combine(mainCtrl3.EventOnTuneClick, new Action<SimulationGameTuneTitleInfo>(OnTuneItemClick));
			SimulationGameAssignActorUIController mainCtrl4 = m_mainCtrl;
			mainCtrl4.EventOnActorClickFromList = (Action<int>)Delegate.Combine(mainCtrl4.EventOnActorClickFromList, new Action<int>(OnActorClickFromList));
		}
	}

	private void UnregisterEvents()
	{
		if (m_mainCtrl != null)
		{
			SimulationGameAssignActorUIController mainCtrl = m_mainCtrl;
			mainCtrl.EventOnTuneChanged = (Action<SimulationGameTuneTitleInfo>)Delegate.Remove(mainCtrl.EventOnTuneChanged, new Action<SimulationGameTuneTitleInfo>(OnTuneChanged));
			SimulationGameAssignActorUIController mainCtrl2 = m_mainCtrl;
			mainCtrl2.EventOnActorSlotClick = (Action<SimulationGameTuneTitleInfo, int>)Delegate.Remove(mainCtrl2.EventOnActorSlotClick, new Action<SimulationGameTuneTitleInfo, int>(OnActorSlotClick));
			SimulationGameAssignActorUIController mainCtrl3 = m_mainCtrl;
			mainCtrl3.EventOnTuneClick = (Action<SimulationGameTuneTitleInfo>)Delegate.Remove(mainCtrl3.EventOnTuneClick, new Action<SimulationGameTuneTitleInfo>(OnTuneItemClick));
			SimulationGameAssignActorUIController mainCtrl4 = m_mainCtrl;
			mainCtrl4.EventOnActorClickFromList = (Action<int>)Delegate.Remove(mainCtrl4.EventOnActorClickFromList, new Action<int>(OnActorClickFromList));
		}
	}

	private void LoadTuneList()
	{
		SimulationGameInfo simulationGameInfo = SimulationGameUtility.GetSimulationGameInfo();
		if (simulationGameInfo != null)
		{
			UIIntentReturnable uIIntentReturnable = m_currIntent as UIIntentReturnable;
			m_currentTuneInfo = uIIntentReturnable.GetClassParam<SimulationGameTuneTitleInfo>("info");
			m_tuneList.Clear();
			m_recuritActors.Clear();
			m_tuneList.AddRange(simulationGameInfo.UnlockedTuneTitles.Values);
			m_recuritActors.AddRange(simulationGameInfo.RecuritActorIds);
		}
	}

	private void ShowConfirmDialog(int p1, SimulationGameTuneTitleInfo p2)
	{
		if (ConfigDataLoader.Instance.GetConfigDataSimulationGameActorInfo(p1) != null)
		{
			MessageBox.Show(string.Format(StringTableId.StringTableId_SimulationGameOccupy.GetString(), p2.Conf.Name), () =>
			{
				SendAssignActorReq(p1, m_currentTuneInfo.TuneTitleId);
			}, null);
		}
	}

	private void SendAssignActorReq(int p1, int p2)
	{
		int simulationGameEntryId = SimulationGameUtility.GetSimulationGameEntryId();
		int p3 = 0;
		List<int> p4 = new List<int> { p1 };
		if (!GameStaticVar.gamePlayer._0024lfe(simulationGameEntryId, p2, p4, p4: true, out p3))
		{
			CommonUtility.ShowErrorCodeStringInfo(p3);
			return;
		}
		new SimulationGameAssignActorNetTask(simulationGameEntryId, p2, p4, p4: true).Send((SimulationGameAssignActorNetTask simulationGameAssignActorNetTask) =>
		{
			if (simulationGameAssignActorNetTask.Result == 0)
			{
				m_mainCtrl.TryShowTuneMatchEfx();
			}
			StartUpdatePipeLine();
		});
	}

	private void SendRemoveActorReq(int p1, int p2)
	{
		int simulationGameEntryId = SimulationGameUtility.GetSimulationGameEntryId();
		int p3 = 0;
		List<int> p4 = new List<int> { p2 };
		if (!GameStaticVar.gamePlayer._0024lfe(simulationGameEntryId, p1, p4, p4: false, out p3))
		{
			CommonUtility.ShowErrorCodeStringInfo(p3);
			return;
		}
		new SimulationGameAssignActorNetTask(simulationGameEntryId, p1, p4, p4: false).Send((SimulationGameAssignActorNetTask simulationGameAssignActorNetTask) =>
		{
			StartUpdatePipeLine();
		});
	}
}
