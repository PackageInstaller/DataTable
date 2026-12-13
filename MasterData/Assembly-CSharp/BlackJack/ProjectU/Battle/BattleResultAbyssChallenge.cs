using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultAbyssChallenge : BattleResultLocal
{
	protected int m_levelId;

	protected static UIIntent m_returnUIIntent;

	protected override int sectionId => m_levelId;

	protected override bool IsLevelCompleted()
	{
		return base.IsLevelCompleted();
	}

	protected override void OnInit()
	{
		m_levelId = GameStaticVar.gamePlayer._0024Gfd(0);
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		return new AbyssChallengeFinishNetTask(m_levelId, m_record);
	}

	protected override void OnBattleFinishNetTaskStop(Task _1)
	{
		base.OnBattleFinishNetTaskStop(_1);
		if (_1 is AbyssChallengeFinishNetTask abyssChallengeFinishNetTask)
		{
			m_battleEndStepParamMap.Add("rewards", abyssChallengeFinishNetTask.CompletedRewards);
		}
	}

	protected override void CollectBattleEndStepParam()
	{
		m_battleEndStepParamMap.Add("levelId", m_levelId);
		m_battleEndStepParamMap.Add("returnUIIntent", m_returnUIIntent);
	}

	protected override bool SendStartBattleNetTask()
	{
		SoulAbyssBattleStartNetTask soulAbyssBattleStartNetTask = new SoulAbyssBattleStartNetTask(m_levelId);
		soulAbyssBattleStartNetTask.EventOnStop += OnNetTaskEnd;
		soulAbyssBattleStartNetTask.Start();
		return true;
	}

	protected virtual void OnNetTaskEnd(Task _1)
	{
		SoulAbyssBattleStartNetTask soulAbyssBattleStartNetTask = _1 as SoulAbyssBattleStartNetTask;
		HandleRestartBattleNetTask(soulAbyssBattleStartNetTask.IsNetworkError, soulAbyssBattleStartNetTask.Result);
	}

	public static void RegisterReturnUIOnBattleFinish(UIIntent _1)
	{
		m_returnUIIntent = _1;
	}
}
