namespace BlackJack.ProjectU.Battle;

public class BattleResultPVPLobbyReplay : BattleResultLocal
{
	private BattleReplayContext m_replayContext;

	protected override int sectionId => 0;

	public BattleResultPVPLobbyReplay(BattleReplayContext p1)
	{
		m_replayContext = p1;
	}

	protected override void CollectBattleEndStepParam()
	{
		base.CollectBattleEndStepParam();
		m_battleEndStepParamMap.Add("isReportReplay", true);
		m_battleEndStepParamMap.Add("reportinsid", m_collection.pvpLobbyReport.InstanceId);
	}

	protected override void OnStartResult()
	{
		m_collection.returnTarget = EReturnTarget.WorldMap;
		m_collection.pvpLobbyReport = m_replayContext.pvpLobbyReport.ReportInfo;
		m_collection.result = 0;
		base.OnStartResult();
		HandleResult();
	}
}
