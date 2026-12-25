using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SimpleResultUIController : BattleResultProcessUIController
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/RightPlayer", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_rightPlayerRoot;

	[AutoBind("./Detail/LeftPlayer", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_leftPlayerRoot;

	[AutoBind("./Detail/ButtonGroup/WatchButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_againBtn;

	[AutoBind("./Detail/ButtonGroup/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_returnBtn;

	public Action actionOnAgainBtnClicked;

	private SimpleResultPlayerUIController m_leftPlayerCtrl;

	private SimpleResultPlayerUIController m_rightPlayerCtrl;

	private bool m_canClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_againBtn.onClick.AddListener(OnAgainBtnClicked);
		m_returnBtn.onClick.AddListener(OnReturnBtnClicked);
		m_leftPlayerCtrl = GameObjectUtility.AddControllerToGameObject<SimpleResultPlayerUIController>(m_leftPlayerRoot);
		m_rightPlayerCtrl = GameObjectUtility.AddControllerToGameObject<SimpleResultPlayerUIController>(m_rightPlayerRoot);
	}

	protected override void OnStartProcess()
	{
		m_mainStateCtrl.SetToUIStateExtra("Show", p2: false, p3: true, (bool p1) =>
		{
			m_canClick = true;
		});
	}

	private void OnAgainBtnClicked()
	{
		if (actionOnAgainBtnClicked != null)
		{
			actionOnAgainBtnClicked();
		}
	}

	private void OnReturnBtnClicked()
	{
		if (m_canClick)
		{
			m_canClick = false;
			m_mainStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
			{
				End();
			});
		}
	}

	public void UpdateView(BattleResultDataCollection p1)
	{
		if (p1.arenaReport != null)
		{
			UpdateViewByArenaBattleReport(p1.arenaReport);
		}
		else if (p1.peakArenaReport != null)
		{
			UpdateViewByPeakArenaBattleReport(p1.peakArenaReport);
		}
		else if (p1.commonReport != null)
		{
			UpdateViewByCommonReport(p1.commonReport);
		}
		else if (p1.pvpLobbyReport != null)
		{
			UpdateViewByPVPLobbyReport(p1.pvpLobbyReport);
		}
		else
		{
			UpdateViewByCollection(p1);
		}
	}

	private void UpdateViewByCollection(BattleResultDataCollection p1)
	{
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = null;
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo2 = null;
		foreach (PlayerTeamBattleFormationInfo playerFormation in p1.record.m_playerFormationList)
		{
			if (playerFormation.m_playerCtxKey == GameStaticVar.gamePlayer._0024qkD())
			{
				playerTeamBattleFormationInfo = playerFormation;
			}
			else
			{
				playerTeamBattleFormationInfo2 = playerFormation;
			}
		}
		if (playerTeamBattleFormationInfo != null && playerTeamBattleFormationInfo2 != null)
		{
			m_leftPlayerCtrl.SetPlayer(playerTeamBattleFormationInfo.m_playerInfo, p1.record._0024hfb(playerTeamBattleFormationInfo.m_playerInfo.UserId));
			m_rightPlayerCtrl.SetPlayer(playerTeamBattleFormationInfo2.m_playerInfo, p1.record._0024hfb(playerTeamBattleFormationInfo2.m_playerInfo.UserId));
		}
		m_againBtn.SetActiveSafely(p2: false);
	}

	private void UpdateViewByArenaBattleReport(ArenaBattleReport p1)
	{
		if (p1.ReportInfo.IsFought)
		{
			m_leftPlayerCtrl.SetPlayer(p1.ReportInfo.AttackerInfo, p1._0024hfb(p1.ReportInfo.AttackerInfo.UserId));
			m_rightPlayerCtrl.SetPlayer(p1.ReportInfo.DefenderInfo, p1._0024hfb(p1.ReportInfo.DefenderInfo.UserId));
		}
		else
		{
			m_leftPlayerCtrl.SetPlayer(p1.ReportInfo.AttackerInfo, p2: false);
			m_rightPlayerCtrl.SetPlayer(p1.ReportInfo.DefenderInfo, p2: true);
		}
		m_againBtn.SetActiveSafely(p2: true);
	}

	private void UpdateViewByPeakArenaBattleReport(PeakArenaBattleReport p1)
	{
		m_leftPlayerCtrl.SetPlayer(p1.ReportInfo.AttackerInfo, p1.BattleRecord._0024hfb(p1.ReportInfo.AttackerInfo.UserId));
		m_rightPlayerCtrl.SetPlayer(p1.ReportInfo.DefenderInfo, p1.BattleRecord._0024hfb(p1.ReportInfo.DefenderInfo.UserId));
		m_againBtn.SetActiveSafely(p2: true);
	}

	private void UpdateViewByCommonReport(BattleReportSharedCommonInfo p1)
	{
		m_leftPlayerCtrl.SetPlayer(p1.AttackerInfo, p1._0024Pfb(p1.AttackerInfo.UserId));
		m_rightPlayerCtrl.SetPlayer(p1.DefenderInfo, p1._0024Pfb(p1.DefenderInfo.UserId));
		m_againBtn.SetActiveSafely(p2: true);
	}

	private void UpdateViewByPVPLobbyReport(PVPLobbyBattleReportInfo p1)
	{
		m_leftPlayerCtrl.SetPlayer(p1.AttackerInfo, p1.WinUserId == p1.AttackerInfo.UserId);
		m_rightPlayerCtrl.SetPlayer(p1.DefenderInfo, p1.WinUserId == p1.DefenderInfo.UserId);
		m_againBtn.SetActiveSafely(p2: true);
	}
}
