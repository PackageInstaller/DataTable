using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.Battle;

public class BattleResultMultiPlayer : BattleResultBase
{
	protected bool m_isReceiveResult;

	protected bool m_isStartResult;

	protected BattleStatisticsInfo m_battleStatisticsInfo;

	protected virtual bool canStartHandleResult
	{
		get
		{
			if (m_isReceiveResult && m_isStartResult)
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

	public void SetResult(object _1, BattleResultDataCollection _1)
	{
		m_collection = _1;
		OnSetResult(_1);
		m_isReceiveResult = true;
		if (_1 is GameSessionEndRewardInfo gameSessionEndRewardInfo)
		{
			m_battleStatisticsInfo = gameSessionEndRewardInfo.StatisticsInfo;
		}
		TryStartHandleResult();
	}

	protected virtual void OnSetResult(object _1)
	{
		if (_1 is GameSessionEndRewardInfo gameSessionEndRewardInfo)
		{
			m_collection.CollectFromGameSessionAfterReceive(gameSessionEndRewardInfo);
		}
	}

	protected override void OnStartResult()
	{
		m_isStartResult = true;
		TryStartHandleResult();
	}

	protected virtual void TryStartHandleResult()
	{
		if (canStartHandleResult)
		{
			GameStaticVar.playerContext.m_replay = null;
			GameStaticVar.playerContext.SetGameSessionOperateProxy(null);
			GameStaticVar.gamePlayer._0024sTd(m_record, m_battleStatisticsInfo);
			CommonUtility.SetReconnectBattleId(0);
			BattleResultStatInfo battleResultStatInfo = BattleStaticVar.mainBattle._0024gCd();
			GameStaticVar.gamePlayer._0024PTd(battleResultStatInfo);
			OnStartHandleResult();
		}
		else
		{
			LogOutWaiting();
		}
	}

	protected virtual void OnStartHandleResult()
	{
		HandleResult();
		new GetEnergyNetTask().Start(null);
	}

	protected virtual void LogOutWaiting()
	{
		Debug.LogError("[Result]m_isReceiveResult:" + m_isReceiveResult);
		Debug.LogError("[Result]m_isStartResult:" + m_isStartResult);
	}
}
