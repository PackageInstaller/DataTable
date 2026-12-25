using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class MissionDataSectionBase : DataSection
{
	public List<ProcessingMissionInfo> m_processingMissions = new List<ProcessingMissionInfo>();

	public HashSet<int> m_completedMissions = new HashSet<int>();

	public int m_instanceIdSeed;

	public List<NoviceMissionInfo> m_noviceInfo = new List<NoviceMissionInfo>();

	public int m_achievementCompletedCount;

	public int m_playerLevelForLvReward;

	public DateTime m_battlePassWeeklyMissionNextRefreshTime;

	public DateTime m_weeklyMissionNextRefreshTime;

	public DateTime m_sbSectWeeklyMissionNextRefreshTime;

	public NoviceLevelMissionInfo m_noviceLevelMission = new NoviceLevelMissionInfo();

	public int m_dailyMissionScore;

	public HashSet<int> m_dailyMissionScoreRewards = new HashSet<int>();

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_Mission;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_processingMissions.Clear();
		m_completedMissions.Clear();
		m_noviceInfo.Clear();
		m_dailyMissionScoreRewards.Clear();
	}
}
