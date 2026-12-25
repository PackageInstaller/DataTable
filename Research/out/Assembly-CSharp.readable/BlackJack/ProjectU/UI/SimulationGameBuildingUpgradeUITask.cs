using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class SimulationGameBuildingUpgradeUITask(string p1) : UITask("SimulationGameBuildingUpgradeUITask")
{
	private SimulationGameBuildingUpgradeUIController m_mainCtrl;

	private SimulationGameInfo m_gameInfo;

	private int m_entryId;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SimulationGameBuildingUpgradeUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SanGuoOB68Prefab_ABS/SanGuoGameUpGradeOB68UIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SimulationGameBuildingUpgradeUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SimulationGameBuildingUpgradeUIController"),
			m_ctrlName = "SimulationGameBuildingUpgradeUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SimulationGameBuildingUpgradeUITask StartUITask(UIIntent p1)
	{
		UIIntentReturnable p2 = new UIIntentReturnable(p1, "SimulationGameBuildingUpgradeUITask");
		if (!(UIManager.Instance.StartUITask(p2) is SimulationGameBuildingUpgradeUITask result))
		{
			Debug.LogError("start SimulationGameBuildingUpgradeUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool IsNeedUpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return m_currPipeLineCtx.m_isTaskResume;
		}
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_entryId = SimulationGameUtility.GetSimulationGameEntryId(p1: true);
		m_gameInfo = GameStaticVar.gamePlayer._0024nfe(m_entryId);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as SimulationGameBuildingUpgradeUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnBackCb);
			m_mainCtrl.SetButtonClickListener("m_blackBGButton", OnBackCb);
			SimulationGameBuildingUpgradeUIController mainCtrl = m_mainCtrl;
			mainCtrl.EventOnUpgradeClick = (Action<int>)Delegate.Combine(mainCtrl.EventOnUpgradeClick, new Action<int>(OnUpgradeClick));
		}
	}

	protected override void ClearAllContextAndRes()
	{
		if (m_mainCtrl != null)
		{
			SimulationGameBuildingUpgradeUIController mainCtrl = m_mainCtrl;
			mainCtrl.EventOnUpgradeClick = (Action<int>)Delegate.Remove(mainCtrl.EventOnUpgradeClick, new Action<int>(OnUpgradeClick));
		}
		base.ClearAllContextAndRes();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateShowPanelState(p1: true));
		}
		m_gameInfo = GameStaticVar.gamePlayer._0024nfe(m_entryId);
		m_mainCtrl.UpdateView(m_gameInfo, m_entryId);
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

	private void OnUpgradeClick(int p1)
	{
		if (m_gameInfo == null)
		{
			return;
		}
		if (!GameStaticVar.gamePlayer._0024mfe(m_entryId, p1, out var p2))
		{
			CommonUtility.ShowErrorCodeStringInfo(p2);
			return;
		}
		new SimulationGameUpgradeTechNetTask(m_entryId, p1).Send((SimulationGameUpgradeTechNetTask simulationGameUpgradeTechNetTask) =>
		{
			if (simulationGameUpgradeTechNetTask != null)
			{
				if (simulationGameUpgradeTechNetTask.Result == 0)
				{
					m_mainCtrl.CurUpgradeHallId = p1;
					StartUpdatePipeLine();
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(simulationGameUpgradeTechNetTask.Result);
				}
			}
		});
	}
}
