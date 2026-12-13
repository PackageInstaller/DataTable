using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultBossChallengeEx : BattleResultLocal
{
	protected int m_levelId;

	protected bool m_refreshMembers;

	protected override int sectionId => m_levelId;

	protected override void OnInit()
	{
		m_levelId = GameStaticVar.gamePlayer._0024IJd(0);
	}

	protected override bool IsLevelCompleted()
	{
		return true;
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		return new NewBossChallengeBattleFinishReq(m_levelId, m_refreshMembers, m_record);
	}

	protected override void OnStartResult()
	{
		BossChallengeExLevelInfo bossChallengeLevelInfo = NewBossChallengeUtils.GetBossChallengeLevelInfo(m_levelId);
		if (bossChallengeLevelInfo == null || bossChallengeLevelInfo.State != BossChallengeExLevelSate.Cleared)
		{
			m_refreshMembers = true;
			m_collection.needSkipWinProcess = false;
		}
		else
		{
			m_collection.needSkipWinProcess = isWin;
		}
		if (m_collection.needSkipWinProcess)
		{
			BattleWinUITask.StartTask(OnPreWinUIEnd);
		}
		else
		{
			base.OnStartResult();
		}
	}

	private void OnPreWinUIEnd()
	{
		BattleResultChallengeRefreshUITask.StartTask(m_collection, m_levelId, (bool refreshMembers) =>
		{
			m_refreshMembers = refreshMembers;
			base.OnStartResult();
		});
	}

	protected override bool SendStartBattleNetTask()
	{
		NewBossChallengeStartNetTask newBossChallengeStartNetTask = new NewBossChallengeStartNetTask(m_levelId);
		newBossChallengeStartNetTask.EventOnStop += OnNetTaskEnd;
		newBossChallengeStartNetTask.Start();
		return true;
	}

	protected void OnNetTaskEnd(Task _1)
	{
		NewBossChallengeStartNetTask newBossChallengeStartNetTask = _1 as NewBossChallengeStartNetTask;
		HandleRestartBattleNetTask(newBossChallengeStartNetTask.IsNetworkError, newBossChallengeStartNetTask.Result);
	}

	protected override void CollectBattleEndStepParam()
	{
		m_battleEndStepParamMap.Add("levelId", m_levelId);
	}
}
