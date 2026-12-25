using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class SouShenPVPBattleReportUITask(string p1) : UITask(typeof(SouShenPVPBattleReportUITask).Name)
{
	private SouShenPVPBattleReportUIController m_mainCtrl;

	private List<SouShenPVPBattleReportInfo> m_reportList = new List<SouShenPVPBattleReportInfo>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SouShenPVPBattleReportUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TopArenaPrefab_ABS/TopArenaReportUIPrefabNew.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SouShenPVPBattleReportUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SouShenPVPBattleReportUIController"),
			m_ctrlName = "SouShenPVPBattleReportUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SouShenPVPBattleReportUITask StartUITask(UIIntent p1)
	{
		UIIntentReturnable p2 = new UIIntentReturnable(p1, typeof(SouShenPVPBattleReportUITask).Name);
		return UIManager.Instance.StartUITask(p2, p2: true) as SouShenPVPBattleReportUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnStop()
	{
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void OnPause()
	{
		UnRegisterNetEvent();
		base.OnPause();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as SouShenPVPBattleReportUIController;
			m_mainCtrl.SetButtonClickListener("m_backBtn", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_blackBGBtn", OnBackButtonClick);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_reportList.Clear();
		List<SouShenPVPBattleReportInfo> list = GameStaticVar.gamePlayer._0024GCD().ToList();
		if (list == null)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			SouShenPVPBattleReportInfo souShenPVPBattleReportInfo = list.get_Item(i);
			if (souShenPVPBattleReportInfo.BattleType != BattleType.BattleType_None)
			{
				m_reportList.Add(souShenPVPBattleReportInfo);
			}
		}
		m_reportList.Sort(ReportSortor);
	}

	private int ReportSortor(SouShenPVPBattleReportInfo p1, SouShenPVPBattleReportInfo p2)
	{
		if (p1.CreateTime > p2.CreateTime)
		{
			return -1;
		}
		if (p1.CreateTime < p2.CreateTime)
		{
			return 1;
		}
		return 0;
	}

	protected override void UpdateView()
	{
		bool flag = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		m_mainCtrl.UpdateListView(GameStaticVar.gamePlayer._0024GCD().ToList(), flag);
		if (flag)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true, m_reportList.Count == 0));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.LogError("SouShenPVPBattleReportUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
	}

	private void RegisterNetEvent()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPlayerInfoInitEnd += OnPlayerInfoInitEnd;
		}
	}

	private void UnRegisterNetEvent()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPlayerInfoInitEnd -= OnPlayerInfoInitEnd;
		}
	}

	private void OnPlayerInfoInitEnd()
	{
		StartUpdatePipeLine();
	}
}
