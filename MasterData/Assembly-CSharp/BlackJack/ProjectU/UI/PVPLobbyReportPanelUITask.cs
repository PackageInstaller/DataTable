using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class PVPLobbyReportPanelUITask(string p1) : UITask(typeof(PVPLobbyReportPanelUITask).Name)
{
	private PVPLobbyReportPanelUICtrl m_mainCtrl;

	private List<PVPLobbyBattleReportInfo> m_reportList;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "PVPLobbyReportPanelUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TopArenaPrefab_ABS/PVPLobbyRoomReportUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "PVPLobbyReportPanelUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PVPLobbyReportPanelUICtrl"),
			m_ctrlName = "PVPLobbyReportPanelUICtrl"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static PVPLobbyReportPanelUITask StartUITask()
	{
		UIIntentCustom p = new UIIntentCustom(typeof(PVPLobbyReportPanelUITask).Name);
		if (!(UIManager.Instance.StartUITask(p) is PVPLobbyReportPanelUITask result))
		{
			Debug.LogError("start PVPLobbyReportPanelUITask error! ");
			return null;
		}
		return result;
	}

	public static void StopUITask()
	{
		if (UIManager.Instance.FindUITaskWithName(typeof(PVPLobbyReportPanelUITask).Name, p2: false) is PVPLobbyReportPanelUITask pVPLobbyReportPanelUITask)
		{
			pVPLobbyReportPanelUITask.Stop();
		}
	}

	private void InitDataFromUIIntent(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitDataFromUIIntent(p1 as UIIntentCustom);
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
		InitDataFromUIIntent(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
	}

	protected override void OnTick()
	{
		base.OnTick();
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

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as PVPLobbyReportPanelUICtrl;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backBtn", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_blackBGBtn", OnBackButtonClick);
		}
	}

	protected override void UpdateView()
	{
		if (m_mainCtrl == null)
		{
			Debug.LogError("PVPLobbyReportPanelUITask UpdateView m_mainCtrl = null");
			return;
		}
		m_reportList = GameStaticVar.gamePlayer._0024Cee();
		bool flag = m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine;
		if (flag)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true, m_reportList.Count == 0));
		}
		m_mainCtrl.UpdateView(m_reportList, flag);
	}

	protected override void PostUpdateView()
	{
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}
}
