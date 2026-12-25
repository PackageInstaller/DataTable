using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultAbyssChallengeNewHard : BattleResultLocal
{
	protected int m_levelId;

	protected int m_roundId;

	protected bool m_isFirstHalf;

	protected static UIIntent m_returnUIIntent;

	protected override int sectionId => m_levelId;

	protected override void OnInit()
	{
		m_levelId = GameStaticVar.gamePlayer._0024PTd();
		m_roundId = GameStaticVar.gamePlayer._0024qTd();
		m_isFirstHalf = GameStaticVar.gamePlayer._0024QTd();
	}

	protected override void OnStartResult()
	{
		m_collection.SetIntParam("isFirstHalf", (!m_isFirstHalf) ? 1 : 0);
		base.OnStartResult();
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		return new SoulAbyssNewHardBattleFinishNetTask(m_roundId, m_isFirstHalf, m_record);
	}

	protected override void OnBattleFinishNetTaskStop(Task p1)
	{
		base.OnBattleFinishNetTaskStop(p1);
		if (p1 is SoulAbyssNewHardBattleFinishNetTask soulAbyssNewHardBattleFinishNetTask)
		{
			m_battleEndStepParamMap.Add("rewards", soulAbyssNewHardBattleFinishNetTask.CompletedRewards);
		}
	}

	protected override void CollectBattleEndStepParam()
	{
		m_battleEndStepParamMap.Add("roundId", m_roundId);
		m_battleEndStepParamMap.Add("isFirstHalf", m_isFirstHalf);
		m_battleEndStepParamMap.Add("returnUIIntent", m_returnUIIntent);
	}

	protected override bool SendStartBattleNetTask()
	{
		SoulAbyssNewHardBattleStartNetTask soulAbyssNewHardBattleStartNetTask = new SoulAbyssNewHardBattleStartNetTask(m_roundId, m_isFirstHalf);
		soulAbyssNewHardBattleStartNetTask.EventOnStop += OnNetTaskEnd;
		soulAbyssNewHardBattleStartNetTask.Start();
		return true;
	}

	protected virtual void OnNetTaskEnd(Task p1)
	{
		SoulAbyssNewHardBattleStartNetTask soulAbyssNewHardBattleStartNetTask = p1 as SoulAbyssNewHardBattleStartNetTask;
		HandleRestartBattleNetTask(soulAbyssNewHardBattleStartNetTask.IsNetworkError, soulAbyssNewHardBattleStartNetTask.Result);
	}

	public static void RegisterReturnUIOnBattleFinish(UIIntent p1)
	{
		m_returnUIIntent = p1;
	}
}
