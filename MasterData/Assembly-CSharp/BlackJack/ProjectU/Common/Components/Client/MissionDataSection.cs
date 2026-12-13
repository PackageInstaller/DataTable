using System;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class MissionDataSection : MissionDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		MissionDataSectionNtf missionDataSectionNtf = _1 as MissionDataSectionNtf;
		_0024Kcb((ushort)missionDataSectionNtf.Version, (ushort)missionDataSectionNtf.Version);
		ClearInitedData();
		foreach (int completedMission in missionDataSectionNtf.CompletedMissions)
		{
			m_completedMissions.Add(completedMission);
		}
		foreach (ProProcessingMissionInfo processingMission in missionDataSectionNtf.ProcessingMissions)
		{
			m_processingMissions.Add(PBTransformer._0024sBB(processingMission));
		}
		m_instanceIdSeed = missionDataSectionNtf.InstanceSeed;
		foreach (ProNoviceMissionInfo noviceMissionInfo in missionDataSectionNtf.NoviceMissionInfos)
		{
			m_noviceInfo.Add(PBTransformer._0024tBB(noviceMissionInfo));
		}
		m_achievementCompletedCount = missionDataSectionNtf.AchievementCompleteCount;
		m_playerLevelForLvReward = missionDataSectionNtf.PlayerLevelForLvReward;
		m_battlePassWeeklyMissionNextRefreshTime = new DateTime(missionDataSectionNtf.BattlePassWeeklyMissionNextRefreshTime);
		m_weeklyMissionNextRefreshTime = new DateTime(missionDataSectionNtf.WeeklyMissionNextRefreshTime);
		m_sbSectWeeklyMissionNextRefreshTime = new DateTime(missionDataSectionNtf.SBSectWeeklyMissionNextRefreshTime);
		if (missionDataSectionNtf.NoviceLevelMission != null)
		{
			m_noviceLevelMission = PBTransformer._0024uBB(missionDataSectionNtf.NoviceLevelMission);
		}
		m_dailyMissionScore = missionDataSectionNtf.DailyMissionScore;
		foreach (int dailyMissionScoreReward in missionDataSectionNtf.DailyMissionScoreRewards)
		{
			m_dailyMissionScoreRewards.Add(dailyMissionScoreReward);
		}
	}
}
