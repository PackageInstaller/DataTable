using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Protocol;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.Battle;

public class BattleResultPeakArenaWatch : BattleResultBase
{
	protected bool m_isReceivePeakArena;

	protected bool m_isStartResult;

	private List<ProPeakArenaReportPlayerSimpleInfo> m_playerInfoList = new List<ProPeakArenaReportPlayerSimpleInfo>();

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

	public void ReceivePeakArena(BattleResultDataCollection _1, ProPeakArenaReportPlayerSimpleInfo _1, ProPeakArenaReportPlayerSimpleInfo _1, string _1)
	{
		m_isReceivePeakArena = true;
		m_collection = _1;
		m_collection.peakArenaResultFeatureData.isPeakArenaBo3 = true;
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
			GameStaticVar.gamePlayer._0024RTd();
			GameStaticVar.gamePlayer._0024PJd();
			GameStaticVar.gamePlayer._0024Aae(0uL);
			CommonUtility.SetReconnectBattleId(0);
			if (m_record.m_isGiveUp)
			{
				TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_PeakArenaCommonTips_3), GetLoserUserName(m_record)));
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

	protected override void CollectBattleEndStepParam()
	{
		base.CollectBattleEndStepParam();
		m_battleEndStepParamMap.Add("isWatchBattle", true);
		m_battleEndStepParamMap.Add("ArenaKnockoutsGroupType", GetKnockoutGroup(m_record));
	}

	private void CollectPlayerInfo()
	{
		if (!Singleton<BattleManager>.HasInstance || Singleton<BattleManager>.Instance.mainBattle == null)
		{
			return;
		}
		BattleRecord battleRecord = Singleton<BattleManager>.Instance.mainBattle._0024NwA();
		if (battleRecord == null)
		{
			return;
		}
		foreach (PlayerTeamBattleFormationInfo formationInfo in battleRecord.m_playerFormationList)
		{
			BattleResultPlayerInfo battleResultPlayerInfo = new BattleResultPlayerInfo();
			ProPeakArenaReportPlayerSimpleInfo proPeakArenaReportPlayerSimpleInfo = m_playerInfoList.Find((ProPeakArenaReportPlayerSimpleInfo proPeakArenaReportPlayerSimpleInfo2) => proPeakArenaReportPlayerSimpleInfo2.SimpleInfo.UserId == formationInfo.m_playerCtxKey);
			int num = 0;
			if (proPeakArenaReportPlayerSimpleInfo != null)
			{
				num = proPeakArenaReportPlayerSimpleInfo.MatchWinCount;
			}
			battleResultPlayerInfo.Set(formationInfo, battleRecord, num);
			m_collection.playerInfoList.Add(battleResultPlayerInfo);
		}
	}

	private string GetLoserUserName(BattleRecord _1)
	{
		if (_1.m_winTeam.HasValue)
		{
			BattleCamp battleCamp = BattleCampHelper._0024Aeb(_1.m_winTeam.Value);
			if (battleCamp != BattleCamp.Neutral)
			{
				ControllerId controllerId = BattleTeamControllerHelper._0024Beb(battleCamp, 0);
				PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _1.m_playerFormationList.Find((PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo2) => playerTeamBattleFormationInfo2.m_controllerId != controllerId);
				if (playerTeamBattleFormationInfo != null && playerTeamBattleFormationInfo.m_playerInfo != null)
				{
					return playerTeamBattleFormationInfo.m_playerInfo.Name;
				}
			}
		}
		return null;
	}

	private ArenaKnockoutsGroupType GetKnockoutGroup(BattleRecord _1)
	{
		if (_1 == null || _1.m_playerFormationList.Count < 1)
		{
			return ArenaKnockoutsGroupType.GroupNone;
		}
		string userId = _1.m_playerFormationList.get_Item(0).m_playerInfo.UserId;
		return GameStaticVar.gamePlayer._0024OYd(userId, _1: true);
	}
}
