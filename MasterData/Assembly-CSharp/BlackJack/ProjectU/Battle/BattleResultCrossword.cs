using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultCrossword : BattleResultLocal
{
	private int m_levelId;

	protected override int sectionId => m_levelId;

	protected override void OnInit()
	{
		m_levelId = GameStaticVar.gamePlayer._0024Gfd(0);
	}

	protected override bool IsLevelCompleted()
	{
		return true;
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		return new CrosswordBattleFinishNetTask(m_levelId, m_record);
	}

	protected override bool SendStartBattleNetTask()
	{
		CrosswordBattleNetTask crosswordBattleNetTask = new CrosswordBattleNetTask(m_levelId);
		crosswordBattleNetTask.EventOnStop += OnNetTaskEnd;
		crosswordBattleNetTask.Start();
		return true;
	}

	protected void OnNetTaskEnd(Task _1)
	{
		CrosswordBattleNetTask crosswordBattleNetTask = _1 as CrosswordBattleNetTask;
		HandleRestartBattleNetTask(crosswordBattleNetTask.IsNetworkError, crosswordBattleNetTask.Result);
	}

	protected override void CollectBattleEndStepParam()
	{
		m_battleEndStepParamMap.Add("LevelId", m_levelId);
	}
}
