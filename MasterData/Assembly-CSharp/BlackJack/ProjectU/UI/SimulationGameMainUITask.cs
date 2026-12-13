using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class SimulationGameMainUITask(string _1) : UITask(typeof(SimulationGameMainUITask).Name)
{
	private SimulationGameMainUIController m_mainCtrl;

	private SimulationGameInfo m_gameInfo;

	private int m_entryId;

	private SimulationGameOperateInfo m_lastOperateInfo;

	private int m_oldFameIdBeforeOperate;

	private int m_expectIncome;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SimulationGameMainUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SanGuoOB68Prefab_ABS/SanGuoGameOB68UIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SimulationGameMainUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SimulationGameMainUIController"),
			m_ctrlName = "SimulationGameMainUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SimulationGameMainUITask StartUITask(UIIntent _1, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, "SimulationGameMainUITask");
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1) is SimulationGameMainUITask result))
		{
			Debug.LogError("start SimulationGameMainUITask error! ");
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
		SimulationGameUtility.SavePlayedTunesToLocal();
		base.OnStop();
	}

	protected override void OnPause()
	{
		SimulationGameUtility.SavePlayedTunesToLocal();
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		return base.OnResume(_1, _1);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_entryId = SimulationGameUtility.GetSimulationGameEntryId(_1: true);
		m_gameInfo = GameStaticVar.gamePlayer._0024GYD(m_entryId);
		new SimulationGameGetExpectedIncomeNetTask(m_entryId).Send((SimulationGameGetExpectedIncomeNetTask simulationGameGetExpectedIncomeNetTask) =>
		{
			if (simulationGameGetExpectedIncomeNetTask.Result == 0)
			{
				m_expectIncome = simulationGameGetExpectedIncomeNetTask.ExpectedIncome;
			}
			else
			{
				m_expectIncome = SimulationGameUtility.GetCurFrameInfo()?.InComeBase ?? 0;
			}
			if (null != m_mainCtrl)
			{
				m_mainCtrl.UpdateIncomeInfo(m_expectIncome);
			}
		});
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
		m_mainCtrl = m_uiCtrlArray[0] as SimulationGameMainUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnBackCb);
			m_mainCtrl.SetButtonClickListener("m_explainButton", OnExplainCb);
			m_mainCtrl.SetButtonClickListener("m_performanceTuneButton", OnPerformanceTuneCb);
			m_mainCtrl.SetButtonClickListener("m_buildingButton", OnBuildingCb);
			m_mainCtrl.SetButtonClickListener("m_actorButton", OnActorCb);
			m_mainCtrl.SetButtonClickListener("m_commentButton", OnCommentCb);
			m_mainCtrl.SetButtonClickListener("m_taskButton", OnTaskCb);
			m_mainCtrl.SetButtonClickListener("m_incomeDetailButton", OnIncomeDetailCb);
			m_mainCtrl.SetButtonClickListener("m_openMarketButton", OnOpenMarketCb);
			m_mainCtrl.EventOnPerformanceEnd += OnPerformanceEnd;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnPerformanceEnd -= OnPerformanceEnd;
		}
		base.ClearAllContextAndRes();
	}

	protected override void UpdateView()
	{
		bool flag = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		if (flag)
		{
			SimulationGameUtility.LoadPlayedTunes();
			PlayUIProcess(m_mainCtrl.CreateShowPanelState(_1: true));
			PlayUIProcess(m_mainCtrl.CreatePerformanceState(_1: false));
		}
		SimulationGameUtility.RefreshAllRedPoint();
		m_gameInfo = GameStaticVar.gamePlayer._0024GYD(m_entryId);
		m_mainCtrl.UpdateView(m_gameInfo, flag, m_expectIncome);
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

	private void OnExplainCb(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_SimulationGame);
	}

	private void OnPerformanceTuneCb(UIControllerBase _1)
	{
		if (SimulationGameUtility.CanEnterSimulationGame(_1: true))
		{
			SimulationGamePerformanceTuneUITask.StartUITask(m_currIntent);
		}
	}

	private void OnBuildingCb(UIControllerBase _1)
	{
		if (SimulationGameUtility.CanEnterSimulationGame(_1: true))
		{
			SimulationGameBuildingUpgradeUITask.StartUITask(m_currIntent);
		}
	}

	private void OnActorCb(UIControllerBase _1)
	{
		if (SimulationGameUtility.CanEnterSimulationGame(_1: true))
		{
			SimulationGameActorListUITask.StartUITask(m_currIntent);
		}
	}

	private void OnCommentCb(UIControllerBase _1)
	{
		if (SimulationGameUtility.CanEnterSimulationGame(_1: true))
		{
			SimulationGameCommentUITask.StartUITask(m_currIntent);
		}
	}

	private void OnTaskCb(UIControllerBase _1)
	{
		if (SimulationGameUtility.CanEnterSimulationGame(_1: true))
		{
			SimulationGameInfo simulationGameInfo = SimulationGameUtility.GetSimulationGameInfo();
			CommonActivityAchievementUITask.StartUITask(m_currIntent, simulationGameInfo.Conf.TaskIds, null, () =>
			{
				SimulationGameUtility.RefreshAllRedPoint();
			}, StringTableId.StringTableId_ActivityMissionTabStr.GetString());
		}
	}

	private void OnIncomeDetailCb(UIControllerBase _1)
	{
	}

	private void OnOpenMarketCb(UIControllerBase _1)
	{
		if (SimulationGameUtility.CanEnterSimulationGame(_1: true) && SimulationGameUtility.CanOperateSimulationGame(_1: true, m_entryId) && m_gameInfo != null && !m_gameInfo._0024Vlb())
		{
			if (ConfigDataLoader.Instance.GetConfigDataSimulationGameFameInfo(m_gameInfo.CurFameInfo) == null)
			{
				Debug.LogError("[SimulationGameMainUITask] OnOpenMarketCb: fameConfig is null");
			}
			else
			{
				SendOperateRequest();
			}
		}
	}

	private void OnPerformanceEnd()
	{
		if (m_lastOperateInfo != null)
		{
			SimulationGameReportUITask.StartUITask(m_currIntent, m_entryId, m_oldFameIdBeforeOperate, m_lastOperateInfo, delegate
			{
				Pause();
			});
			m_lastOperateInfo = null;
		}
	}

	private void SendOperateRequest()
	{
		if (m_gameInfo != null)
		{
			m_oldFameIdBeforeOperate = m_gameInfo.CurFameInfo;
		}
		new SimulationGameOperateNetTask(m_entryId).Send(OnOperateNetTaskEnd);
	}

	private void OnOperateNetTaskEnd(NetWorkTaskBase _1)
	{
		if (_1.Result != 0)
		{
			Debug.LogError($"[SimulationGameMainUITask] OnOperateNetTaskEnd: result = {_1.Result}");
			CommonUtility.ShowErrorCodeStringInfo(_1.Result);
			StartUpdatePipeLine();
			return;
		}
		if (_1 is SimulationGameOperateNetTask simulationGameOperateNetTask)
		{
			m_lastOperateInfo = simulationGameOperateNetTask.OperateInfo;
		}
		if (ConfigDataLoader.Instance.GetConfigDataSimulationGameFameInfo(m_gameInfo.CurFameInfo) != null)
		{
			AudioPlayUtility.PlayBackGroundMusic("BGM_XiYouPYX_BGM_Slow");
			PlayUIProcess(m_mainCtrl.CreatePerformanceState(_1: true), _1: true, delegate
			{
				m_mainCtrl.StartPerformance(m_lastOperateInfo, m_expectIncome);
			});
		}
	}
}
