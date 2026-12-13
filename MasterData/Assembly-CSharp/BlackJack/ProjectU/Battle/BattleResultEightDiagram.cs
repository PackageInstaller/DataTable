using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultEightDiagram : BattleResultLocal
{
	protected int m_levelId;

	protected int m_isHard;

	protected override int sectionId => m_levelId;

	protected override bool IsLevelCompleted()
	{
		return true;
	}

	protected override void OnInit()
	{
		m_levelId = GameStaticVar.gamePlayer._0024Gfd(0);
		m_isHard = GameStaticVar.gamePlayer._0024Gfd(2);
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		return new EightDiagramFinishBattleNetTask(m_levelId, m_isHard == 1, m_record);
	}

	protected override bool SendStartBattleNetTask()
	{
		EightDiagramStartBattleNetTask eightDiagramStartBattleNetTask = new EightDiagramStartBattleNetTask(m_levelId, m_isHard == 1);
		eightDiagramStartBattleNetTask.EventOnStop += OnNetTaskEnd;
		eightDiagramStartBattleNetTask.Start();
		return true;
	}

	protected override void CollectBattleEndStepParam()
	{
		m_battleEndStepParamMap.Add("LevelId", m_levelId);
		m_battleEndStepParamMap.Add("IsHard", m_isHard);
	}

	protected virtual void OnNetTaskEnd(Task _1)
	{
		EightDiagramStartBattleNetTask eightDiagramStartBattleNetTask = _1 as EightDiagramStartBattleNetTask;
		HandleRestartBattleNetTask(eightDiagramStartBattleNetTask.IsNetworkError, eightDiagramStartBattleNetTask.Result);
	}
}
