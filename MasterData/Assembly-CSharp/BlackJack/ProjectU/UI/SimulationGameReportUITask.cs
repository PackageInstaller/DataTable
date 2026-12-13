using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class SimulationGameReportUITask(string _1) : UITask("SimulationGameReportUITask")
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

	public static SimulationGameReportUITask StartUITask(UIIntent _1, int _1, int _1, SimulationGameOperateInfo _1, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, "SimulationGameReportUITask");
		uIIntentReturnable.SetParam("EntryId", _1);
		uIIntentReturnable.SetParam("OldFameId", _1);
		uIIntentReturnable.SetParam("OperateInfo", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1) is SimulationGameReportUITask result))
		{
			Debug.LogError("start SimulationGameReportUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		ParseIntent(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		ParseIntent(_1);
		return base.OnResume(_1, _1);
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
		m_gameInfo = GameStaticVar.gamePlayer._0024GYD(m_entryId);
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
			PlayUIProcess(m_mainCtrl.CreateShowPanelState(_1: true), _1: true, delegate
			{
				m_mainCtrl.ShowRelatedFx(_1: true);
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

	private void OnCloseClicked(UIControllerBase _1)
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
			PlayUIProcess(m_mainCtrl.CreateShowPanelState(_1: false), _1: true, delegate
			{
				Pause();
			});
		}
	}

	private void ParseIntent(UIIntent _1)
	{
		if (_1 != null && _1 is UIIntentReturnable uIIntentReturnable)
		{
			m_entryId = uIIntentReturnable.GetStructParam<int>("EntryId");
			m_oldFameId = uIIntentReturnable.GetStructParam<int>("OldFameId");
			m_gameInfo = GameStaticVar.gamePlayer._0024GYD(m_entryId);
			m_operateInfo = uIIntentReturnable.GetClassParam<SimulationGameOperateInfo>("OperateInfo");
		}
	}
}
