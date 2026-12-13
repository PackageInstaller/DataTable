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
		m_mainStateCtrl.SetToUIStateExtra("Show", _1: false, _1: true, delegate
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
			m_mainStateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, delegate
			{
				End();
			});
		}
	}

	public void UpdateView(BattleResultDataCollection _1)
	{
		if (_1.arenaReport != null)
		{
			UpdateViewByArenaBattleReport(_1.arenaReport);
		}
		else if (_1.peakArenaReport != null)
		{
			UpdateViewByPeakArenaBattleReport(_1.peakArenaReport);
		}
		else if (_1.commonReport != null)
		{
			UpdateViewByCommonReport(_1.commonReport);
		}
		else if (_1.pvpLobbyReport != null)
		{
			UpdateViewByPVPLobbyReport(_1.pvpLobbyReport);
		}
		else
		{
			UpdateViewByCollection(_1);
		}
	}

	private void UpdateViewByCollection(BattleResultDataCollection _1)
	{
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = null;
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo2 = null;
		foreach (PlayerTeamBattleFormationInfo playerFormation in _1.record.m_playerFormationList)
		{
			if (playerFormation.m_playerCtxKey == GameStaticVar.gamePlayer._0024ojD())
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
			m_leftPlayerCtrl.SetPlayer(playerTeamBattleFormationInfo.m_playerInfo, _1.record._0024bEb(playerTeamBattleFormationInfo.m_playerInfo.UserId));
			m_rightPlayerCtrl.SetPlayer(playerTeamBattleFormationInfo2.m_playerInfo, _1.record._0024bEb(playerTeamBattleFormationInfo2.m_playerInfo.UserId));
		}
		m_againBtn.SetActiveSafely(_1: false);
	}

	private void UpdateViewByArenaBattleReport(ArenaBattleReport _1)
	{
		if (_1.ReportInfo.IsFought)
		{
			m_leftPlayerCtrl.SetPlayer(_1.ReportInfo.AttackerInfo, _1._0024bEb(_1.ReportInfo.AttackerInfo.UserId));
			m_rightPlayerCtrl.SetPlayer(_1.ReportInfo.DefenderInfo, _1._0024bEb(_1.ReportInfo.DefenderInfo.UserId));
		}
		else
		{
			m_leftPlayerCtrl.SetPlayer(_1.ReportInfo.AttackerInfo, _1: false);
			m_rightPlayerCtrl.SetPlayer(_1.ReportInfo.DefenderInfo, _1: true);
		}
		m_againBtn.SetActiveSafely(_1: true);
	}

	private void UpdateViewByPeakArenaBattleReport(PeakArenaBattleReport _1)
	{
		m_leftPlayerCtrl.SetPlayer(_1.ReportInfo.AttackerInfo, _1.BattleRecord._0024bEb(_1.ReportInfo.AttackerInfo.UserId));
		m_rightPlayerCtrl.SetPlayer(_1.ReportInfo.DefenderInfo, _1.BattleRecord._0024bEb(_1.ReportInfo.DefenderInfo.UserId));
		m_againBtn.SetActiveSafely(_1: true);
	}

	private void UpdateViewByCommonReport(BattleReportSharedCommonInfo _1)
	{
		m_leftPlayerCtrl.SetPlayer(_1.AttackerInfo, _1._0024JEb(_1.AttackerInfo.UserId));
		m_rightPlayerCtrl.SetPlayer(_1.DefenderInfo, _1._0024JEb(_1.DefenderInfo.UserId));
		m_againBtn.SetActiveSafely(_1: true);
	}

	private void UpdateViewByPVPLobbyReport(PVPLobbyBattleReportInfo _1)
	{
		m_leftPlayerCtrl.SetPlayer(_1.AttackerInfo, _1.WinUserId == _1.AttackerInfo.UserId);
		m_rightPlayerCtrl.SetPlayer(_1.DefenderInfo, _1.WinUserId == _1.DefenderInfo.UserId);
		m_againBtn.SetActiveSafely(_1: true);
	}
}
