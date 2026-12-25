using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleReportWallBattleReportInfo
{
	public PeakArenaBattleReport PeakArenaReport = new PeakArenaBattleReport();

	public HashSet<int> Tags = new HashSet<int>();

	public ulong Id => PeakArenaReport.ReportInfo.InstanceId;

	public BattleReportWallDataCacheInfo _0024OFb()
	{
		BattleReportWallDataCacheInfo battleReportWallDataCacheInfo = new BattleReportWallDataCacheInfo();
		battleReportWallDataCacheInfo.InstanceId = Id;
		foreach (PlayerTeamBattleFormationInfo playerFormation in PeakArenaReport.BattleRecord.m_playerFormationList)
		{
			if (playerFormation.m_playerCtxKey == PeakArenaReport.ReportInfo.WinUserId)
			{
				foreach (PlayerTeamBattleFormationInfo.Item member in playerFormation.m_members)
				{
					battleReportWallDataCacheInfo.WinCharIds.Add(member.m_charIntanceInfo.m_charId);
				}
				continue;
			}
			foreach (PlayerTeamBattleFormationInfo.Item member2 in playerFormation.m_members)
			{
				battleReportWallDataCacheInfo.LoseCharIds.Add(member2.m_charIntanceInfo.m_charId);
			}
		}
		battleReportWallDataCacheInfo.Tags.AddRange(Tags);
		battleReportWallDataCacheInfo.CreatedTime = PeakArenaReport.ReportInfo.CreateTime;
		return battleReportWallDataCacheInfo;
	}
}
