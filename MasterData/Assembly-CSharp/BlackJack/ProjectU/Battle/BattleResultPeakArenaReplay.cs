using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultPeakArenaReplay : BattleResultBase
{
	private BattleReplayContext m_replayContext;

	public BattleResultPeakArenaReplay(BattleReplayContext _1)
	{
		m_replayContext = _1;
	}

	protected override void OnStartResult()
	{
		if (m_replayContext.reportSource == 1 || m_replayContext.reportSource == 2 || m_replayContext.reportSource == 4)
		{
			m_collection.returnTarget = EReturnTarget.WorldMap;
		}
		else
		{
			m_collection.returnTarget = EReturnTarget.Camp;
		}
		m_collection.peakArenaReport = m_replayContext.peakArenaReport;
		m_collection.result = 0;
		base.OnStartResult();
		HandleResult();
		if (m_replayContext.reportSource == 8)
		{
			string text = BattleOperateLog.OutputReplayOperateLog(m_collection.peakArenaReport.ReportInfo, m_record, GameStaticVar.playerContext.GetCurrServerTime(), 1, 1, BattleStaticVar.mainBattle._0024eyC()._0024lEb().BattleTurnCount);
			Singleton<SDKProxy>.Instance.UploadBattleLog(text, _1: false);
		}
	}

	protected override void CollectBattleEndStepParam()
	{
		m_battleEndStepParamMap.Add("isReportReplay", true);
		m_battleEndStepParamMap.Add("reportSource", m_replayContext.reportSource);
		m_battleEndStepParamMap.Add("customParam", m_replayContext.customParam);
		m_battleEndStepParamMap.Add("reportinsid", m_collection.peakArenaReport.ReportInfo.InstanceId);
	}

	protected override void OnFinalized()
	{
		base.OnFinalized();
		if (!m_needShowBattleResult || !m_replayContext.battleRecord.m_isGiveUp)
		{
			return;
		}
		string text = GameStaticVar.gamePlayer._0024PeD();
		if (m_replayContext.peakArenaReport.ReportInfo.AttackerInfo.UserId == text)
		{
			if (m_replayContext.peakArenaReport.ReportInfo.WinUserId == text)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaCommonTips_2);
			}
			else
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaCommonTips_1);
			}
		}
		else if (m_replayContext.peakArenaReport.ReportInfo.DefenderInfo.UserId == text)
		{
			if (m_replayContext.peakArenaReport.ReportInfo.WinUserId == text)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaCommonTips_2);
			}
			else
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaCommonTips_1);
			}
		}
		else if (m_replayContext.peakArenaReport.ReportInfo.WinUserId == m_replayContext.peakArenaReport.ReportInfo.AttackerInfo.UserId)
		{
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_PeakArenaCommonTips_3), m_replayContext.peakArenaReport.ReportInfo.DefenderInfo.Name));
		}
		else
		{
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_PeakArenaCommonTips_3), m_replayContext.peakArenaReport.ReportInfo.AttackerInfo.Name));
		}
	}
}
