using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class TianDiJourneyDataSection : TianDiJourneyDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		TianDiJourneyDataSectionNtf tianDiJourneyDataSectionNtf = _1 as TianDiJourneyDataSectionNtf;
		_0024jcb((ushort)tianDiJourneyDataSectionNtf.Version, (ushort)tianDiJourneyDataSectionNtf.Version);
		if (tianDiJourneyDataSectionNtf.MilestoneInfo == null)
		{
			return;
		}
		if (tianDiJourneyDataSectionNtf.MilestoneInfo.MilestoneItems != null)
		{
			foreach (ProTianDiJourneyMilestoneItemInfo milestoneItem in tianDiJourneyDataSectionNtf.MilestoneInfo.MilestoneItems)
			{
				m_milestonePersistentInfos.Add(PBTransformer._0024sFB(milestoneItem));
			}
		}
		if (tianDiJourneyDataSectionNtf.MilestoneInfo.ParticipatedActivityRecords != null)
		{
			foreach (int participatedActivityRecord in tianDiJourneyDataSectionNtf.MilestoneInfo.ParticipatedActivityRecords)
			{
				if (!m_activityParticipateSet.Contains(participatedActivityRecord))
				{
					m_activityParticipateSet.Add(participatedActivityRecord);
				}
			}
		}
		if (tianDiJourneyDataSectionNtf.MilestoneInfo.ActivityHistory != null)
		{
			foreach (ProTianDiJourneyActivityHistory item in tianDiJourneyDataSectionNtf.MilestoneInfo.ActivityHistory)
			{
				m_operationalActivityHistoryList.Add(PBTransformer._0024uFB(item));
			}
		}
		if (tianDiJourneyDataSectionNtf.MilestoneInfo.ClimbTowerHistroyList != null)
		{
			foreach (ProTianDiJourneyClimbTowerRecord climbTowerHistroy in tianDiJourneyDataSectionNtf.MilestoneInfo.ClimbTowerHistroyList)
			{
				m_climbTowerHistroyList.Add(climbTowerHistroy.TowerId, PBTransformer._0024vFB(climbTowerHistroy));
			}
		}
		if (tianDiJourneyDataSectionNtf.MilestoneInfo.AbyssChallengeHardItems != null)
		{
			foreach (ProTianDiJourneyAbyssChallengeHardItem abyssChallengeHardItem in tianDiJourneyDataSectionNtf.MilestoneInfo.AbyssChallengeHardItems)
			{
				m_abyssChallengeHardRecordList.Add(PBTransformer._0024wFB(abyssChallengeHardItem));
			}
		}
		if (tianDiJourneyDataSectionNtf.MilestoneInfo.SBSectSeasonRecords != null)
		{
			foreach (ProTianDiJourneySBSectSeasonRecord sBSectSeasonRecord in tianDiJourneyDataSectionNtf.MilestoneInfo.SBSectSeasonRecords)
			{
				TianDiJourneySBSectSeasonRecord value = PBTransformer._0024xFB(sBSectSeasonRecord);
				m_sBSectSeasonRecordDict.Add(sBSectSeasonRecord.SeasonId, value);
			}
		}
		if (tianDiJourneyDataSectionNtf.MilestoneInfo.GDTribulationRecords == null)
		{
			return;
		}
		foreach (ProTianDiJourneyGDTribulationBossRecord gDTribulationRecord in tianDiJourneyDataSectionNtf.MilestoneInfo.GDTribulationRecords)
		{
			TianDiJourneyGDTribulationBossRecord tianDiJourneyGDTribulationBossRecord = PBTransformer._0024yFB(gDTribulationRecord);
			if (tianDiJourneyGDTribulationBossRecord != null)
			{
				m_gdTribulationBossRecord.set_Item(tianDiJourneyGDTribulationBossRecord.EntryId, tianDiJourneyGDTribulationBossRecord);
			}
		}
	}
}
