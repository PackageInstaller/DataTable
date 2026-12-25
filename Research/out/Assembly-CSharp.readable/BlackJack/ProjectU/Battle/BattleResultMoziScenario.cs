using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultMoziScenario : BattleResultLocal
{
	protected int m_sectionId;

	protected override int sectionId => m_sectionId;

	protected override void OnInit()
	{
		m_sectionId = GameStaticVar.gamePlayer._0024KKd(0);
	}

	protected override bool IsLevelCompleted()
	{
		return GameStaticVar.gamePlayer._0024IAe(m_sectionId);
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		return new MoziRoadStoryBattleFinishNetTask(m_sectionId, m_record);
	}

	protected override bool SendStartBattleNetTask()
	{
		new MoziRoadStoryBattleStartNetTask(m_sectionId).Send(OnNetTaskEnd);
		return true;
	}

	protected void OnNetTaskEnd(MoziRoadStoryBattleStartNetTask p1)
	{
		HandleRestartBattleNetTask(p1.IsNetworkError, p1.Result);
	}

	protected override void CollectBattleEndStepParam()
	{
		m_battleEndStepParamMap.Add("sectionId", m_sectionId);
	}
}
