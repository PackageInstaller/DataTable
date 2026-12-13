using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class WaitPVPReplyUITask(string _1) : UITask(typeof(WaitPVPReplyUITask).Name)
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

	public static void StartTaskWithNet(UserSummary _1, ArenaBattleMode _1, BattleType _1 = BattleType.BattleType_ArenaBattle, int _1 = 0)
	{
		if (_1 == null)
		{
			return;
		}
		BattlePracticeSelectMapUITask.StartTask(_1, (int num) =>
		{
			BattlePracticeInviteNetTask battlePracticeInviteNetTask = new BattlePracticeInviteNetTask(_1.UserId, (int)_1, (int)_1, _1, num);
			battlePracticeInviteNetTask.EventOnStop += (Task task) =>
			{
				BattlePracticeInviteNetTask battlePracticeInviteNetTask2 = task as BattlePracticeInviteNetTask;
				if (battlePracticeInviteNetTask2.Result == 0)
				{
					UIIntentCustom uIIntentCustom = new UIIntentCustom("WaitPVPReplyUITask");
					uIIntentCustom.SetParam("UserSummary", _1);
					uIIntentCustom.SetParam("OverdueTime", battlePracticeInviteNetTask2.OverdueTime);
					uIIntentCustom.SetParam("BattleType", _1);
					uIIntentCustom.SetParam("BattleMode", _1);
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

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		m_isInTaskPool = false;
		InitDataFromUIIntent(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1 = null)
	{
		InitDataFromUIIntent(_1);
		return base.OnResume(_1, _1);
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
		TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_PvpTip1));
		ClosePanel();
	}

	private void OnArenaBattleTimeoutNtf()
	{
		Debug.Log("[WaitPVPReplyUITask]收到通知，邀请已超时");
		TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_PvpTip1));
		ClosePanel();
	}

	private void OnGameSessionEnterNtf(ulong _1, int _1)
	{
		Debug.Log("[WaitPVPReplyUITask]收到通知，对方接受邀请");
		ClosePanel();
	}

	private void OnArenaBattleCancelNtf(int _1, string _1)
	{
		Debug.Log("[WaitPVPReplyUITask]收到通知，邀请已取消");
		if (State == TaskState.Running && _1 != 0 && (string.IsNullOrEmpty(_1) || _1 == GameStaticVar.gamePlayer._0024ojD()))
		{
			TipWindowUITask.ShowTipWindow(_1, TipWindowUITask.TipType.Normal);
			ClosePanel();
		}
	}

	private void WaitPVPReplayUIController_OnCancel()
	{
		BattlePracticeCancelNetTask battlePracticeCancelNetTask = new BattlePracticeCancelNetTask();
		battlePracticeCancelNetTask.EventOnStop += (Task task) =>
		{
			BattlePracticeCancelNetTask battlePracticeCancelNetTask2 = task as BattlePracticeCancelNetTask;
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

	private void InitDataFromUIIntent(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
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
