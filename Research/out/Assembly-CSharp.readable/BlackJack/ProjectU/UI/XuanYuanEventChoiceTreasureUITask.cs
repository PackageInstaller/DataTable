using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class XuanYuanEventChoiceTreasureUITask(string p1) : UITask(p1)
{
	private XuanYuanEventChoiceTreasureUIController m_mainCtrl;

	private UIProcess m_tmpProcess;

	private LayerDesc[] m_layers = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "XuanYuanEventChoiceTreasureUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/XuanYuanSword_ABS/ChoiceTreasureUIPrefab.prefab"
		}
	};

	private UIControllerDesc[] m_ctrls = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "XuanYuanEventChoiceTreasureUILayer",
			m_attachPath = "./",
			m_ctrlName = "XuanYuanEventChoiceTreasureUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XuanYuanEventChoiceTreasureUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layers;

	protected override UIControllerDesc[] UICtrlDescArray => m_ctrls;

	public static void StartTask(int p1, int p2, List<int> p3)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(null, "XuanYuanEventChoiceTreasureUITask");
		uIIntentReturnable.SetParam("towerid", p1);
		uIIntentReturnable.SetParam("eventid", p2);
		uIIntentReturnable.SetParam("treasureid", p3);
		UIManager.Instance.StartUITask(uIIntentReturnable, p2: true);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as XuanYuanEventChoiceTreasureUIController;
		m_mainCtrl.SetButtonClickListener("m_closeBtn", OnCloseBtnClick);
		m_mainCtrl.SetButtonClickListener("m_teamDetailBtn", OnTeamDetailBtnClick);
		m_mainCtrl.SetButtonClickListener("m_refreshBtn", OnRefreshBtnClick);
		m_mainCtrl.EventOnSelectTreasure += OnEventSelectTreasure;
	}

	protected override void UpdateView()
	{
		if (m_tmpProcess != null)
		{
			m_tmpProcess.Stop(UIProcess.StopOption.Cancel);
		}
		UIIntentReturnable obj = m_currIntent as UIIntentReturnable;
		m_mainCtrl.m_stateCtrl.SetToUIStateExtra("Show");
		int structParam = obj.GetStructParam<int>("towerid");
		List<int> classParam = obj.GetClassParam<List<int>>("treasureid");
		m_mainCtrl.UpdateTreasure(structParam, classParam);
	}

	private void OnTeamDetailBtnClick(UIControllerBase p1)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			Pause();
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(m_currIntent, typeof(XYSTeamDetailUITask).Name);
			uIIntentReturnable.SetParam("IsInTowerClimb", 1);
			XYSTeamDetailUITask.StartUITask(uIIntentReturnable);
		}, FadeStyle.Black, -1f, 0f);
	}

	private void OnRefreshBtnClick(UIControllerBase p1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			UIIntentReturnable obj = m_currIntent as UIIntentReturnable;
			int structParam = obj.GetStructParam<int>("towerid");
			int structParam2 = obj.GetStructParam<int>("eventid");
			int p2 = 0;
			projectUPlayerContext.GamePlayer._0024npD(structParam, structParam2, out p2);
			if (p2 != 0)
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(p2);
				return;
			}
			ClimbTowerRefreshTreasureCardDropReqNetTask climbTowerRefreshTreasureCardDropReqNetTask = new ClimbTowerRefreshTreasureCardDropReqNetTask(structParam, structParam2);
			climbTowerRefreshTreasureCardDropReqNetTask.EventOnStop += OnTreasureRefreshEventAck;
			climbTowerRefreshTreasureCardDropReqNetTask.Start();
		}
	}

	private void OnTreasureRefreshEventAck(Task p1)
	{
		ClimbTowerRefreshTreasureCardDropReqNetTask climbTowerRefreshTreasureCardDropReqNetTask = p1 as ClimbTowerRefreshTreasureCardDropReqNetTask;
		if (climbTowerRefreshTreasureCardDropReqNetTask.Result != 0)
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(climbTowerRefreshTreasureCardDropReqNetTask.Result);
		}
		else
		{
			UIIntentReturnable uIIntentReturnable = m_currIntent as UIIntentReturnable;
			int structParam = uIIntentReturnable.GetStructParam<int>("towerid");
			ClimbTowerEventInfo climbTowerEventInfo = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024GpD(structParam) : null)?.GetCurrEventInfo();
			if (climbTowerEventInfo == null)
			{
				return;
			}
			uIIntentReturnable.SetParam("eventid", climbTowerEventInfo.EventId);
			uIIntentReturnable.SetParam("treasureid", climbTowerEventInfo.TreasureCardDropCards);
		}
		StartUpdatePipeLine();
	}

	private void OnCloseBtnClick(UIControllerBase p1)
	{
		OnEventSelectTreasure(0);
	}

	private void OnEventSelectTreasure(int p1)
	{
		CloseTask();
		UIIntentReturnable obj = m_currIntent as UIIntentReturnable;
		int structParam = obj.GetStructParam<int>("towerid");
		int structParam2 = obj.GetStructParam<int>("eventid");
		ClimbCompletedWayPointEventReqOnTreasureCardDropEventNetTask climbCompletedWayPointEventReqOnTreasureCardDropEventNetTask = new ClimbCompletedWayPointEventReqOnTreasureCardDropEventNetTask(structParam, structParam2, new ClimbTowerTreasureCardDropEventParam
		{
			TreasureCardId = p1
		});
		climbCompletedWayPointEventReqOnTreasureCardDropEventNetTask.EventOnStop += OnTreasureCardDropEventAck;
		climbCompletedWayPointEventReqOnTreasureCardDropEventNetTask.Start();
	}

	private void OnTreasureCardDropEventAck(Task p1)
	{
		ClimbCompletedWayPointEventReqOnTreasureCardDropEventNetTask climbCompletedWayPointEventReqOnTreasureCardDropEventNetTask = p1 as ClimbCompletedWayPointEventReqOnTreasureCardDropEventNetTask;
		XuanYuanSwordTowerEvents.WayPointEventReqAckImp(climbCompletedWayPointEventReqOnTreasureCardDropEventNetTask.Result, climbCompletedWayPointEventReqOnTreasureCardDropEventNetTask.m_towerId, climbCompletedWayPointEventReqOnTreasureCardDropEventNetTask.m_eventId, climbCompletedWayPointEventReqOnTreasureCardDropEventNetTask.m_eventResult);
	}

	private void CloseTask()
	{
		m_tmpProcess = m_mainCtrl.CreateUIProcess();
		PlayUIProcess(m_tmpProcess, p2: true, (UIProcess p1, bool p2) =>
		{
			m_tmpProcess = null;
			if (p2)
			{
				Pause();
			}
		});
	}
}
