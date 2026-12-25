using System;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BattleVoteRetreatUITask(string p1) : UITask(p1)
{
	private int m_voteTimeout;

	private float m_currentVoteTime;

	private float m_oneSecond;

	private int m_playerCount;

	private TeamQuitVoteInfo m_teamVoteInfo;

	private BattleVoteRetreatUIController m_mainCtrl;

	private float m_extraTimeDuration = 3f;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "VoteRetreatUI",
			m_layerResPath = ConstDefine.m_battleVoteRetreatUIResPath,
			m_isUILayer = true,
			m_index = 0
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "VoteRetreatUI",
			m_ctrlName = "BattleVoteRetreatUIController",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BattleVoteRetreatUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(Action<bool> p1 = null)
	{
		UIIntentCustom p2 = new UIIntentCustom(typeof(BattleVoteRetreatUITask).Name);
		UIManager.Instance.StartUITask(p2, p2: false, p3: false, null, p1);
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 100);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as BattleVoteRetreatUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_refuseButton", OnRefuseButtonClick);
			m_mainCtrl.SetButtonClickListener("m_acceptButton", OnAcceptButtonClick);
			m_mainCtrl.SetButtonClickListener("m_blackBGButton", OnCloseButtonClick);
		}
	}

	protected override void UpdateView()
	{
		BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
		if (mainBattle != null)
		{
			m_voteTimeout = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_TeamVoteTimeOut);
			m_currentVoteTime = 0f;
			m_oneSecond = 0f;
			m_mainCtrl.UpdateCountDownText(m_voteTimeout);
			m_playerCount = mainBattle._0024BYC(BattleStaticVar.hostTeamCamp).Count();
			m_teamVoteInfo = mainBattle._0024rfd();
			UpdateVoteInfo();
			if (m_teamVoteInfo != null && m_teamVoteInfo.m_isConfirmQuit)
			{
				m_mainCtrl.UpdateVoteResult(p1: true);
				PostDelayTimeExecuteAction(TryProcessVoteResultGiveUp, m_extraTimeDuration);
			}
		}
	}

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
		Singleton<EventManager>.Instance._0024xob<ControllerId, TeamVoteStatus>(EventID.BattleMessage_OnJoinTeamQuitVote, EventOnJoinTeamQuitVote);
		Singleton<EventManager>.Instance._0024xob<bool, TeamQuitVoteInfo>(EventID.BattleMessage_OnNotifyTeamQuitVoteResult, EventOnNotifyTeamQuitVoteResult);
	}

	protected override void UnregisterPlayerContextEvents()
	{
		base.UnregisterPlayerContextEvents();
		Singleton<EventManager>.Instance._0024Zob<ControllerId, TeamVoteStatus>(EventID.BattleMessage_OnJoinTeamQuitVote, EventOnJoinTeamQuitVote);
		Singleton<EventManager>.Instance._0024Zob<bool, TeamQuitVoteInfo>(EventID.BattleMessage_OnNotifyTeamQuitVoteResult, EventOnNotifyTeamQuitVoteResult);
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (!(m_mainCtrl != null) || m_teamVoteInfo == null)
		{
			return;
		}
		m_oneSecond += Time.unscaledDeltaTime;
		if (m_oneSecond > 1f)
		{
			m_oneSecond--;
			m_currentVoteTime++;
			if (!m_teamVoteInfo._0024xcb(BattleStaticVar.hostTeamControllerId))
			{
				m_mainCtrl.UpdateCountDownText(m_voteTimeout - Mathf.FloorToInt(m_currentVoteTime));
			}
		}
	}

	private void UpdateVoteInfo()
	{
		if (!(m_mainCtrl == null))
		{
			m_mainCtrl.UpdateInfo(m_teamVoteInfo, m_playerCount);
		}
	}

	private void TryProcessVoteResultGiveUp()
	{
		m_playerContext.GiveUp(BattleStaticVar.hostTeamControllerId, out var _);
		Stop();
	}

	private void OnRefuseButtonClick(UIControllerBase p1)
	{
		if (!m_playerContext.JoinTeamQuitVote(BattleStaticVar.hostTeamControllerId, TeamVoteStatus.Against, out var p2))
		{
			TipWindowUITask.ShowTipWindow(p2, TipWindowUITask.TipType.Normal);
		}
	}

	private void OnAcceptButtonClick(UIControllerBase p1)
	{
		if (!m_playerContext.JoinTeamQuitVote(BattleStaticVar.hostTeamControllerId, TeamVoteStatus.Favour, out var p2))
		{
			TipWindowUITask.ShowTipWindow(p2, TipWindowUITask.TipType.Normal);
		}
	}

	private void OnCloseButtonClick(UIControllerBase p1)
	{
		BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
		if (mainBattle != null && !mainBattle._0024Qfd() && m_currentVoteTime >= (float)m_voteTimeout + m_extraTimeDuration)
		{
			Debug.LogError("Error 手动关闭投票框 m_currentVoteTime：" + m_currentVoteTime);
			Stop();
		}
	}

	public void EventOnJoinTeamQuitVote(ControllerId p1, TeamVoteStatus p2)
	{
		BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
		if (mainBattle != null)
		{
			m_teamVoteInfo = mainBattle._0024rfd();
			UpdateVoteInfo();
		}
	}

	public void EventOnNotifyTeamQuitVoteResult(bool p1, TeamQuitVoteInfo p2)
	{
		m_teamVoteInfo = p2;
		UpdateVoteInfo();
		m_mainCtrl.UpdateVoteResult(p1);
		if (p1)
		{
			PostDelayTimeExecuteAction(TryProcessVoteResultGiveUp, m_extraTimeDuration);
		}
		else
		{
			PostDelayTimeExecuteAction(Stop, m_extraTimeDuration);
		}
	}
}
