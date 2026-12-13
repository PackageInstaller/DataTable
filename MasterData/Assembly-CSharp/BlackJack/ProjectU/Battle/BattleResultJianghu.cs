using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultJianghu : BattleResultLocal
{
	private int m_cliqueChallengeType;

	private int m_levelId;

	private int m_isFistPass;

	protected override int sectionId => m_levelId;

	protected override void OnInit()
	{
		m_cliqueChallengeType = GameStaticVar.gamePlayer._0024IJd(0);
		m_levelId = GameStaticVar.gamePlayer._0024IJd(1);
		m_isFistPass = GameStaticVar.gamePlayer._0024IJd(2);
	}

	protected override bool IsLevelCompleted()
	{
		return true;
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		return new JianghuBattleFinishNetTask(m_levelId, m_record);
	}

	protected override bool SendStartBattleNetTask()
	{
		JianghuStartBattleNetTask jianghuStartBattleNetTask = new JianghuStartBattleNetTask(m_levelId);
		jianghuStartBattleNetTask.EventOnStop += OnNetTaskEnd;
		jianghuStartBattleNetTask.Start();
		return true;
	}

	protected void OnNetTaskEnd(Task _1)
	{
		JianghuStartBattleNetTask jianghuStartBattleNetTask = _1 as JianghuStartBattleNetTask;
		HandleRestartBattleNetTask(jianghuStartBattleNetTask.IsNetworkError, jianghuStartBattleNetTask.Result);
	}

	protected override void CollectBattleEndStepParam()
	{
		m_battleEndStepParamMap.Add("LevelId", m_levelId);
		m_battleEndStepParamMap.Add("CliqueChallengeType", m_cliqueChallengeType);
	}
}
