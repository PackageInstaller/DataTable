using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class WaitPVPReplyUITask(string p1) : UITask(typeof(WaitPVPReplyUITask).Name)
{
	private WaitPVPReplyUIController m_mainCtrl;

	private UserSummary m_userSummary;

	private long m_overdueTime;

	private DateTime m_waitTimeout = DateTime.MinValue;

	private BattleType m_battleType = BattleType.BattleType_ArenaBattle;

	private int m_battleMode;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "WaitPVPReplyUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/WaitPVPInviteUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "WaitPVPReplyUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.WaitPVPReplyUIController"),
			m_ctrlName = "WaitPVPReplyUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartTaskWithNet(UserSummary p1, ArenaBattleMode p2, BattleType p3 = BattleType.BattleType_ArenaBattle, int p4 = 0)
	{
		if (p1 == null)
		{
			return;
		}
		BattlePracticeSelectMapUITask.StartTask(p3, (int num) =>
		{
			BattlePracticeInviteNetTask battlePracticeInviteNetTask = new BattlePracticeInviteNetTask(p1.UserId, (int)p2, (int)p3, p4, num);
			battlePracticeInviteNetTask.EventOnStop += (Task task) =>
			{
				BattlePracticeInviteNetTask battlePracticeInviteNetTask2 = task as BattlePracticeInviteNetTask;
				if (battlePracticeInviteNetTask2.Result == 0)
				{
					UIIntentCustom uIIntentCustom = new UIIntentCustom("WaitPVPReplyUITask");
					uIIntentCustom.SetParam("UserSummary", p1);
					uIIntentCustom.SetParam("OverdueTime", battlePracticeInviteNetTask2.OverdueTime);
					uIIntentCustom.SetParam("BattleType", p3);
					uIIntentCustom.SetParam("BattleMode", p4);
					uIIntentCustom.SetParam("BattleSceneId", num);
					if (!(UIManager.Instance.StartUITask(uIIntentCustom) is WaitPVPReplyUITask))
					{
						Debug.LogError("start WaitPVPReplyUITask error! ");
					}
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(battlePracticeInviteNetTask2.Result);
				}
			};
			battlePracticeInviteNetTask.Start();
		}, null);
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		m_isInTaskPool = false;
		InitDataFromUIIntent(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2 = null)
	{
		InitDataFromUIIntent(p1);
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (State == TaskState.Running && m_waitTimeout != DateTime.MinValue && DateTime.Now > m_waitTimeout)
		{
			m_waitTimeout = DateTime.MinValue;
			WaitPVPReplayUIController_OnCancel();
			CommonUtility.ShowErrorCodeStringInfo(4548);
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess());
		}
		m_mainCtrl.UpdateView(m_userSummary, m_battleType);
	}

	private void AutomationInitUIControllers()
	{
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as WaitPVPReplyUIController;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.EventOnCancel += WaitPVPReplayUIController_OnCancel;
			}
			m_playerContext.EventOnArenaBattleDeclineNtf += OnBattlePracticeDeclinedNtf;
			m_playerContext.EventOnArenaBattleTimeoutNtf += OnArenaBattleTimeoutNtf;
			m_playerContext.EventOnGameSessionEnterNtf += OnGameSessionEnterNtf;
			m_playerContext.EventOnArenaBattleCancelNtf += OnArenaBattleCancelNtf;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnCancel -= WaitPVPReplayUIController_OnCancel;
		}
		m_playerContext.EventOnArenaBattleDeclineNtf -= OnBattlePracticeDeclinedNtf;
		m_playerContext.EventOnArenaBattleTimeoutNtf -= OnArenaBattleTimeoutNtf;
		m_playerContext.EventOnGameSessionEnterNtf -= OnGameSessionEnterNtf;
		m_playerContext.EventOnArenaBattleCancelNtf -= OnArenaBattleCancelNtf;
		base.ClearAllContextAndRes();
	}

	private void OnBattlePracticeDeclinedNtf()
	{
		Debug.Log("[WaitPVPReplyUITask]收到通知，对方拒绝了邀请");
		TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_PvpTip1));
		ClosePanel();
	}

	private void OnArenaBattleTimeoutNtf()
	{
		Debug.Log("[WaitPVPReplyUITask]收到通知，邀请已超时");
		TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_PvpTip1));
		ClosePanel();
	}

	private void OnGameSessionEnterNtf(ulong p1, int p2)
	{
		Debug.Log("[WaitPVPReplyUITask]收到通知，对方接受邀请");
		ClosePanel();
	}

	private void OnArenaBattleCancelNtf(int p1, string p2)
	{
		Debug.Log("[WaitPVPReplyUITask]收到通知，邀请已取消");
		if (State == TaskState.Running && p1 != 0 && (string.IsNullOrEmpty(p2) || p2 == GameStaticVar.gamePlayer._0024qkD()))
		{
			TipWindowUITask.ShowTipWindow(p1, TipWindowUITask.TipType.Normal);
			ClosePanel();
		}
	}

	private void WaitPVPReplayUIController_OnCancel()
	{
		BattlePracticeCancelNetTask battlePracticeCancelNetTask = new BattlePracticeCancelNetTask();
		battlePracticeCancelNetTask.EventOnStop += (Task p1) =>
		{
			BattlePracticeCancelNetTask battlePracticeCancelNetTask2 = p1 as BattlePracticeCancelNetTask;
			if (battlePracticeCancelNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(battlePracticeCancelNetTask2.Result);
			}
			ClosePanel();
		};
		battlePracticeCancelNetTask.Start();
	}

	private void ClosePanel()
	{
		Pause();
	}

	private void InitDataFromUIIntent(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_userSummary = uIIntentCustom.GetClassParam<UserSummary>("UserSummary");
			m_overdueTime = uIIntentCustom.GetStructParam<int>("OverdueTime");
			double value = m_overdueTime;
			m_waitTimeout = DateTime.Now.AddSeconds(value);
			m_battleType = uIIntentCustom.GetStructParam<BattleType>("BattleType");
			m_battleMode = uIIntentCustom.GetStructParam<int>("BattleMode");
		}
	}
}
