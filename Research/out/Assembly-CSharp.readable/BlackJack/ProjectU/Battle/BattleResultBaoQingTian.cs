using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultBaoQingTian : BattleResultLocal
{
	protected int m_caseId;

	protected int m_levelId;

	protected override int sectionId => m_caseId;

	protected override void OnInit()
	{
		m_caseId = GameStaticVar.gamePlayer._0024KKd(0);
		m_levelId = GameStaticVar.gamePlayer._0024KKd(1);
	}

	protected override bool IsLevelCompleted()
	{
		return GameStaticVar.gamePlayer._0024sjD(m_caseId);
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		return new BaoQingTianCourtBattleFinishNetTask(m_caseId, m_record);
	}

	protected override void OnStartResult()
	{
		base.OnStartResult();
	}

	protected override bool SendStartBattleNetTask()
	{
		BaoQingTianCourtBattleStartNetTask baoQingTianCourtBattleStartNetTask = new BaoQingTianCourtBattleStartNetTask(m_caseId);
		baoQingTianCourtBattleStartNetTask.EventOnStop += OnNetTaskEnd;
		baoQingTianCourtBattleStartNetTask.Start();
		return true;
	}

	protected void OnNetTaskEnd(Task p1)
	{
		BaoQingTianCourtBattleStartNetTask baoQingTianCourtBattleStartNetTask = p1 as BaoQingTianCourtBattleStartNetTask;
		HandleRestartBattleNetTask(baoQingTianCourtBattleStartNetTask.IsNetworkError, baoQingTianCourtBattleStartNetTask.Result);
	}

	protected override void CollectBattleEndStepParam()
	{
		m_battleEndStepParamMap.Add("caseId", m_caseId);
	}
}
