using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class XuanYuanEventChoiceTreasureUITask(string _1) : UITask(_1)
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

	public static void StartTask(int _1, int _1, List<int> _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(null, "XuanYuanEventChoiceTreasureUITask");
		uIIntentReturnable.SetParam("towerid", _1);
		uIIntentReturnable.SetParam("eventid", _1);
		uIIntentReturnable.SetParam("treasureid", _1);
		UIManager.Instance.StartUITask(uIIntentReturnable, true);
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

	private void OnTeamDetailBtnClick(UIControllerBase _1)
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

	private void OnRefreshBtnClick(UIControllerBase _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			UIIntentReturnable obj = m_currIntent as UIIntentReturnable;
			int structParam = obj.GetStructParam<int>("towerid");
			int structParam2 = obj.GetStructParam<int>("eventid");
			int _2 = 0;
			projectUPlayerContext.GamePlayer._0024loD(structParam, structParam2, out _2);
			if (_2 != 0)
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(_2);
				return;
			}
			ClimbTowerRefreshTreasureCardDropReqNetTask climbTowerRefreshTreasureCardDropReqNetTask = new ClimbTowerRefreshTreasureCardDropReqNetTask(structParam, structParam2);
			climbTowerRefreshTreasureCardDropReqNetTask.EventOnStop += OnTreasureRefreshEventAck;
			climbTowerRefreshTreasureCardDropReqNetTask.Start();
		}
	}

	private void OnTreasureRefreshEventAck(Task _1)
	{
		ClimbTowerRefreshTreasureCardDropReqNetTask climbTowerRefreshTreasureCardDropReqNetTask = _1 as ClimbTowerRefreshTreasureCardDropReqNetTask;
		if (climbTowerRefreshTreasureCardDropReqNetTask.Result != 0)
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(climbTowerRefreshTreasureCardDropReqNetTask.Result);
		}
		else
		{
			UIIntentReturnable uIIntentReturnable = m_currIntent as UIIntentReturnable;
			int structParam = uIIntentReturnable.GetStructParam<int>("towerid");
			ClimbTowerEventInfo climbTowerEventInfo = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024EoD(structParam) : null)?.GetCurrEventInfo();
			if (climbTowerEventInfo == null)
			{
				return;
			}
			uIIntentReturnable.SetParam("eventid", climbTowerEventInfo.EventId);
			uIIntentReturnable.SetParam("treasureid", climbTowerEventInfo.TreasureCardDropCards);
		}
		StartUpdatePipeLine();
	}

	private void OnCloseBtnClick(UIControllerBase _1)
	{
		OnEventSelectTreasure(0);
	}

	private void OnEventSelectTreasure(int _1)
	{
		CloseTask();
		UIIntentReturnable obj = m_currIntent as UIIntentReturnable;
		int structParam = obj.GetStructParam<int>("towerid");
		int structParam2 = obj.GetStructParam<int>("eventid");
		ClimbCompletedWayPointEventReqOnTreasureCardDropEventNetTask climbCompletedWayPointEventReqOnTreasureCardDropEventNetTask = new ClimbCompletedWayPointEventReqOnTreasureCardDropEventNetTask(structParam, structParam2, new ClimbTowerTreasureCardDropEventParam
		{
			TreasureCardId = _1
		});
		climbCompletedWayPointEventReqOnTreasureCardDropEventNetTask.EventOnStop += OnTreasureCardDropEventAck;
		climbCompletedWayPointEventReqOnTreasureCardDropEventNetTask.Start();
	}

	private void OnTreasureCardDropEventAck(Task _1)
	{
		ClimbCompletedWayPointEventReqOnTreasureCardDropEventNetTask climbCompletedWayPointEventReqOnTreasureCardDropEventNetTask = _1 as ClimbCompletedWayPointEventReqOnTreasureCardDropEventNetTask;
		XuanYuanSwordTowerEvents.WayPointEventReqAckImp(climbCompletedWayPointEventReqOnTreasureCardDropEventNetTask.Result, climbCompletedWayPointEventReqOnTreasureCardDropEventNetTask.m_towerId, climbCompletedWayPointEventReqOnTreasureCardDropEventNetTask.m_eventId, climbCompletedWayPointEventReqOnTreasureCardDropEventNetTask.m_eventResult);
	}

	private void CloseTask()
	{
		m_tmpProcess = m_mainCtrl.CreateUIProcess();
		PlayUIProcess(m_tmpProcess, _1: true, (UIProcess uIProcess, bool flag) =>
		{
			m_tmpProcess = null;
			if (flag)
			{
				Pause();
			}
		});
	}
}
