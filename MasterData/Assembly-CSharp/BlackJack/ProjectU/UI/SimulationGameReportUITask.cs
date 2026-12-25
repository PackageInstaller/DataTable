using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class SimulationGameReportUITask(string p1) : UITask("SimulationGameReportUITask")
{
	private SimulationGameReportUIController m_mainCtrl;

	private int m_entryId;

	private SimulationGameInfo m_gameInfo;

	private SimulationGameOperateInfo m_operateInfo;

	private int m_oldFameId;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SanGuoGameResaultOB68UILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SanGuoOB68Prefab_ABS/SanGuoGameResaultOB68UIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SanGuoGameResaultOB68UILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SimulationGameReportUIController"),
			m_ctrlName = "SimulationGameReportUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SimulationGameReportUITask StartUITask(UIIntent p1, int p2, int p3, SimulationGameOperateInfo p4, Action<bool> p5 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, "SimulationGameReportUITask");
		uIIntentReturnable.SetParam("EntryId", p2);
		uIIntentReturnable.SetParam("OldFameId", p3);
		uIIntentReturnable.SetParam("OperateInfo", p4);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, null, p5) is SimulationGameReportUITask result))
		{
			Debug.LogError("start SimulationGameReportUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		ParseIntent(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		ParseIntent(p1);
		return base.OnResume(p1, p2);
	}

	protected override void OnPause()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_RenShengRuXi");
		base.OnPause();
	}

	protected override void OnStop()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_RenShengRuXi");
		base.OnStop();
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
		m_gameInfo = GameStaticVar.gamePlayer._0024nfe(m_entryId);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as SimulationGameReportUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnCloseClicked);
		}
	}

	protected override void UpdateView()
	{
		if (m_operateInfo == null || m_mainCtrl == null)
		{
			return;
		}
		m_mainCtrl.UpdateReportDisplay(m_operateInfo, m_gameInfo, m_oldFameId);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateShowPanelState(p1: true), p2: true, (UIProcess p1, bool p2) =>
			{
				m_mainCtrl.ShowRelatedFx(p1: true);
			});
		}
		else
		{
			m_mainCtrl.ShowRelatedFx();
		}
	}

	protected override void OnReconnectInitEnd()
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	private void OnCloseClicked(UIControllerBase p1)
	{
		if (!(m_mainCtrl == null) && !m_mainCtrl.ShowLevelUp())
		{
			CloseCurrentPage();
		}
	}

	private void CloseCurrentPage()
	{
		ReturnPrevUITask();
		if (m_mainCtrl != null)
		{
			PlayUIProcess(m_mainCtrl.CreateShowPanelState(p1: false), p2: true, (UIProcess p1, bool p2) =>
			{
				Pause();
			});
		}
	}

	private void ParseIntent(UIIntent p1)
	{
		if (p1 != null && p1 is UIIntentReturnable uIIntentReturnable)
		{
			m_entryId = uIIntentReturnable.GetStructParam<int>("EntryId");
			m_oldFameId = uIIntentReturnable.GetStructParam<int>("OldFameId");
			m_gameInfo = GameStaticVar.gamePlayer._0024nfe(m_entryId);
			m_operateInfo = uIIntentReturnable.GetClassParam<SimulationGameOperateInfo>("OperateInfo");
		}
	}
}
