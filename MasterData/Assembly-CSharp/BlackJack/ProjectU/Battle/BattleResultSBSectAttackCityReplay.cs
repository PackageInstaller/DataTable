namespace BlackJack.ProjectU.Battle;

public class BattleResultSBSectAttackCityReplay : BattleResultBase
{
	private BattleReplayContext m_replayContext;

	public BattleResultSBSectAttackCityReplay(BattleReplayContext p1)
	{
		m_replayContext = p1;
	}

	protected override void OnStartResult()
	{
		m_collection.returnTarget = EReturnTarget.Camp;
		m_collection.result = 0;
		m_collection.needSkipExceptWinLose = true;
		m_collection.commonReport = m_replayContext.commonReport;
		base.OnStartResult();
		HandleResult();
	}

	protected override void CollectBattleEndStepParam()
	{
		m_battleEndStepParamMap.Add("isReportReplay", true);
		m_battleEndStepParamMap.Add("reportSource", m_replayContext.reportSource);
	}
}
