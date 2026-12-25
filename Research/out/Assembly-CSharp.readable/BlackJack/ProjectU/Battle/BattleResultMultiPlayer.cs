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

	public void SetResult(object p1, BattleResultDataCollection p2)
	{
		m_collection = p2;
		OnSetResult(p1);
		m_isReceiveResult = true;
		if (p1 is GameSessionEndRewardInfo gameSessionEndRewardInfo)
		{
			m_battleStatisticsInfo = gameSessionEndRewardInfo.StatisticsInfo;
		}
		TryStartHandleResult();
	}

	protected virtual void OnSetResult(object p1)
	{
		if (p1 is GameSessionEndRewardInfo p2)
		{
			m_collection.CollectFromGameSessionAfterReceive(p2);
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
			GameStaticVar.gamePlayer._0024uUd(m_record, m_battleStatisticsInfo);
			CommonUtility.SetReconnectBattleId(0);
			BattleResultStatInfo p = BattleStaticVar.mainBattle._0024iDd();
			GameStaticVar.gamePlayer._0024RUd(p);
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
