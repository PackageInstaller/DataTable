using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.Battle;

public class BattleResultPVPLobby : BattleResultBase
{
	protected bool m_isReceivePeakArena;

	protected bool m_isStartResult;

	private List<PVPLobbyPlayerSimpleInfo> m_playerInfoList = new List<PVPLobbyPlayerSimpleInfo>();

	protected bool canStartHandleResult
	{
		get
		{
			if (m_isReceivePeakArena && m_isStartResult)
			{
				return !m_hasHandledResult;
			}
			return false;
		}
	}

	protected override bool canRetry => false;

	protected override bool IsLevelCompleted()
	{
		return true;
	}

	public void ReceivePVPLobby(BattleResultDataCollection _1, PVPLobbyPlayerSimpleInfo _1, PVPLobbyPlayerSimpleInfo _1, string _1)
	{
		m_isReceivePeakArena = true;
		m_collection = _1;
		m_playerInfoList.Add(_1);
		m_playerInfoList.Add(_1);
		TryStartHandleResult();
	}

	protected override void OnStartResult()
	{
		m_isStartResult = true;
		GameStaticVar.playerContext.m_replay = null;
		GameStaticVar.playerContext.SetGameSessionOperateProxy(null);
		TryStartHandleResult();
	}

	protected virtual void TryStartHandleResult()
	{
		if (canStartHandleResult)
		{
			CollectPlayerInfo();
			GameStaticVar.gamePlayer._0024Npd();
			GameStaticVar.gamePlayer._0024Nfd();
			GameStaticVar.gamePlayer._0024jUD(0uL);
			CommonUtility.SetReconnectBattleId(0);
			if (m_record.m_isGiveUp)
			{
				TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_PeakArenaCommonTips_3), GetLoserUserName(m_record)));
				HandleResult();
			}
			else
			{
				HandleResult();
			}
		}
		else
		{
			LogOutWaiting();
		}
	}

	protected virtual void LogOutWaiting()
	{
		Debug.LogError("[Result]m_isStartResult:" + m_isStartResult);
		Debug.LogError("[Result]m_isReceivePeakArena:" + m_isReceivePeakArena);
	}

	private void CollectPlayerInfo()
	{
		if (!Singleton<BattleManager>.HasInstance || Singleton<BattleManager>.Instance.mainBattle == null)
		{
			return;
		}
		BattleRecord battleRecord = Singleton<BattleManager>.Instance.mainBattle._0024mwA();
		if (battleRecord == null)
		{
			return;
		}
		foreach (PlayerTeamBattleFormationInfo formationInfo in battleRecord.m_playerFormationList)
		{
			BattleResultPlayerInfo battleResultPlayerInfo = new BattleResultPlayerInfo();
			m_playerInfoList.Find((PVPLobbyPlayerSimpleInfo pVPLobbyPlayerSimpleInfo) => pVPLobbyPlayerSimpleInfo.UserId == formationInfo.m_playerCtxKey);
			battleResultPlayerInfo.Set(formationInfo, battleRecord, 0);
			m_collection.playerInfoList.Add(battleResultPlayerInfo);
		}
	}

	private string GetLoserUserName(BattleRecord _1)
	{
		if (_1.m_winTeam.HasValue)
		{
			BattleCamp battleCamp = BattleCampHelper._0024zDb(_1.m_winTeam.Value);
			if (battleCamp != BattleCamp.Neutral)
			{
				ControllerId controllerId = BattleTeamControllerHelper._0024aeb(battleCamp, 0);
				PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _1.m_playerFormationList.Find((PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo2) => playerTeamBattleFormationInfo2.m_controllerId != controllerId);
				if (playerTeamBattleFormationInfo != null && playerTeamBattleFormationInfo.m_playerInfo != null)
				{
					return playerTeamBattleFormationInfo.m_playerInfo.Name;
				}
			}
		}
		return null;
	}
}
