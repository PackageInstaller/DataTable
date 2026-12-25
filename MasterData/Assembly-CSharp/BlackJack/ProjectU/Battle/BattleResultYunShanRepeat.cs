using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultYunShanRepeat : BattleResultLocal
{
	protected int m_levelId;

	protected override int sectionId => m_levelId;

	protected override void OnInit()
	{
		m_levelId = GameStaticVar.gamePlayer._0024KKd(0);
	}

	protected override bool IsLevelCompleted()
	{
		return true;
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		return new YunShanRepeatChallengeBattleFinishNetTask(m_levelId, m_record);
	}

	protected override bool SendStartBattleNetTask()
	{
		YunShanRepeatChallengeStartBattleNetTask yunShanRepeatChallengeStartBattleNetTask = new YunShanRepeatChallengeStartBattleNetTask(m_levelId);
		yunShanRepeatChallengeStartBattleNetTask.EventOnStop += OnNetTaskEnd;
		yunShanRepeatChallengeStartBattleNetTask.Start();
		return true;
	}

	protected void OnNetTaskEnd(Task p1)
	{
		YunShanRepeatChallengeStartBattleNetTask yunShanRepeatChallengeStartBattleNetTask = p1 as YunShanRepeatChallengeStartBattleNetTask;
		HandleRestartBattleNetTask(yunShanRepeatChallengeStartBattleNetTask.IsNetworkError, yunShanRepeatChallengeStartBattleNetTask.Result);
	}

	protected override void CollectBattleEndStepParam()
	{
		m_battleEndStepParamMap.Add("LevelId", m_levelId);
	}
}
