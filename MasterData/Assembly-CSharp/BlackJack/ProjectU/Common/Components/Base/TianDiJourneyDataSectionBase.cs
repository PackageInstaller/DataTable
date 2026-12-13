using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class TianDiJourneyDataSectionBase : DataSection
{
	public List<TianDiJourneyMilestoneItem> m_milestonePersistentInfos = new List<TianDiJourneyMilestoneItem>();

	public HashSet<int> m_activityParticipateSet = new HashSet<int>();

	public List<TianDiJourneyOperationalActivityHistory> m_operationalActivityHistoryList = new List<TianDiJourneyOperationalActivityHistory>();

	public Dictionary<int, Dictionary<int, int>> m_activityHistoryRankCache = new Dictionary<int, Dictionary<int, int>>();

	public Dictionary<int, TianDiJourneyClimbTowerRecord> m_climbTowerHistroyList = new Dictionary<int, TianDiJourneyClimbTowerRecord>();

	public List<TianDiJourneyAbyssChallengeHardItem> m_abyssChallengeHardRecordList = new List<TianDiJourneyAbyssChallengeHardItem>();

	public Dictionary<int, TianDiJourneySBSectSeasonRecord> m_sBSectSeasonRecordDict = new Dictionary<int, TianDiJourneySBSectSeasonRecord>();

	public Dictionary<int, TianDiJourneyGDTribulationBossRecord> m_gdTribulationBossRecord = new Dictionary<int, TianDiJourneyGDTribulationBossRecord>();

	public override void ClearInitedData()
	{
		m_milestonePersistentInfos.Clear();
		m_activityParticipateSet.Clear();
		m_operationalActivityHistoryList.Clear();
		m_activityHistoryRankCache.Clear();
		m_climbTowerHistroyList.Clear();
		m_abyssChallengeHardRecordList.Clear();
		m_sBSectSeasonRecordDict.Clear();
		m_gdTribulationBossRecord.Clear();
	}

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_TianDiJourney;
	}
}
