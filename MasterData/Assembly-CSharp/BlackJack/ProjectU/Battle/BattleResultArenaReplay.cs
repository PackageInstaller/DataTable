using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultArenaReplay : BattleResultBase
{
	private ArenaBattleReport m_report;

	private bool m_isArena;

	public BattleResultArenaReplay(ArenaBattleReport _1, bool _1)
	{
		m_report = _1;
		m_isArena = _1;
	}

	protected override void OnStartResult()
	{
		m_collection.returnTarget = ((!m_isArena) ? EReturnTarget.Camp : EReturnTarget.WorldMap);
		m_collection.arenaReport = m_report;
		m_collection.result = 0;
		base.OnStartResult();
		HandleResult();
	}

	protected override void CollectBattleEndStepParam()
	{
		m_battleEndStepParamMap.Add("ArenaPanelType", ArenaPanelType.Report);
		m_battleEndStepParamMap.Add("isGuild", !m_isArena);
	}

	protected override void OnFinalized()
	{
		if (m_report.m_isGiveUp)
		{
			StringTableId stringTableId = StringTableId.StringTableId_ArenaReportTip_AttackerEscape;
			StringTableId stringTableId2 = StringTableId.StringTableId_ArenaReportTip_AttackerEscape;
			TipWindowUITask.ShowTipWindow((m_report.ReportInfo.AttackerInfo.UserId != BattleStaticVar.hostUserId) ? stringTableId : stringTableId2);
		}
		base.OnFinalized();
	}
}
