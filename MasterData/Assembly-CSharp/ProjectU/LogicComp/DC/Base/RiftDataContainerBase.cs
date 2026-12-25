using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using ProjectU.LogicComp.DataStruct;

namespace ProjectU.LogicComp.DC.Base;

public class RiftDataContainerBase : IRiftDataContainerBase
{
	protected RiftDataSectionBase m_dsBase;

	public void Init(RiftDataSectionBase p1)
	{
		m_dsBase = p1;
	}

	public bool IsSectionCompleted(int p1)
	{
		return m_dsBase.m_completedSections.Contains(p1);
	}

	public void AddCompletedSection(int p1)
	{
		if (!m_dsBase.m_completedSections.Contains(p1))
		{
			m_dsBase.m_completedSections.Add(p1);
			m_dsBase._0024wHd();
		}
	}

	public List<int> GetCompleteSectionIds()
	{
		return m_dsBase.m_completedSections;
	}

	public RiftChapterInfo GetChapterInfo(int p1)
	{
		return m_dsBase.m_chapterInfos.Find((RiftChapterInfo riftChapterInfo) => riftChapterInfo.m_id == p1);
	}

	public void AddChapterInfo(RiftChapterInfo p1)
	{
		m_dsBase.m_chapterInfos.Add(p1);
		m_dsBase._0024wHd();
	}

	public List<RiftChapterInfo> GetChapterInfos()
	{
		return m_dsBase.m_chapterInfos;
	}

	public void UpdateChapterInfo(RiftChapterInfo p1)
	{
		if (p1 != null)
		{
			int num = m_dsBase.m_chapterInfos.FindIndex((RiftChapterInfo riftChapterInfo) => riftChapterInfo.m_id == p1.m_id);
			if (num > -1)
			{
				m_dsBase.m_chapterInfos.set_Item(num, p1);
			}
			m_dsBase._0024wHd();
		}
	}

	public void AddGainedRewardIndex(int p1, int p2)
	{
		int num = m_dsBase.m_chapterInfos.FindIndex((RiftChapterInfo riftChapterInfo) => riftChapterInfo.m_id == p1);
		if (num > -1)
		{
			m_dsBase.m_chapterInfos.get_Item(num).m_gainedRewardIndexes.Add(p2);
		}
		m_dsBase._0024wHd();
	}

	public RiftBattleLevelInfo GetLevelInfoBySectionId(int p1)
	{
		if (m_dsBase.m_battleLevelId2Index.ContainsKey(p1))
		{
			int p2 = m_dsBase.m_battleLevelId2Index.get_Item(p1);
			return m_dsBase.m_battleLevelCache._0024kNb(p2).Data;
		}
		return null;
	}

	public void AddLevelInfo(RiftBattleLevelInfo p1)
	{
		int value = m_dsBase.m_battleLevelCache._0024HNb(p1);
		m_dsBase.m_battleLevelId2Index.Add(p1.m_sectionId, value);
		m_dsBase._0024wHd();
	}

	public void UpdateLevelInfo(RiftBattleLevelInfo p1)
	{
		if (p1 != null && m_dsBase.m_battleLevelId2Index.ContainsKey(p1.m_sectionId))
		{
			int p2 = m_dsBase.m_battleLevelId2Index.get_Item(p1.m_sectionId);
			m_dsBase.m_battleLevelCache._0024jNb(p2, p1);
			m_dsBase._0024wHd();
		}
	}

	public void CostBattleLevelChallengeNums(int p1, int p2)
	{
		if (m_dsBase.m_battleLevelId2Index.ContainsKey(p1))
		{
			int p3 = m_dsBase.m_battleLevelId2Index.get_Item(p1);
			UpdateCache<RiftBattleLevelInfo> updateCache = m_dsBase.m_battleLevelCache._0024kNb(p3);
			updateCache.Data.m_challengeNums += p2;
			updateCache.Dirty = true;
			m_dsBase._0024wHd();
		}
	}

	public void UpdateBattleLevelGrade(int p1, RiftSectionGradeType p2)
	{
		if (m_dsBase.m_battleLevelId2Index.ContainsKey(p1))
		{
			int p3 = m_dsBase.m_battleLevelId2Index.get_Item(p1);
			UpdateCache<RiftBattleLevelInfo> updateCache = m_dsBase.m_battleLevelCache._0024kNb(p3);
			int starCount = updateCache.Data.m_grade.GetStarCount();
			updateCache.Data.m_grade = p2;
			updateCache.Dirty = true;
			int starCount2 = p2.GetStarCount();
			m_dsBase.m_totalStarCount += starCount2 - starCount;
			m_dsBase._0024wHd();
		}
	}

	public void ResetBattleLeveChallengeNums()
	{
		m_dsBase._0024oWc();
		m_dsBase._0024wHd();
	}

	public void RemoveCompletedSection(int p1)
	{
		if (!m_dsBase.m_completedSections.Contains(p1))
		{
			return;
		}
		m_dsBase.m_completedSections.Remove(p1);
		if (m_dsBase.m_battleLevelId2Index.TryGetValue(p1, out var value))
		{
			UpdateCache<RiftBattleLevelInfo> updateCache = m_dsBase.m_battleLevelCache._0024kNb(value);
			if (updateCache._0024FNb())
			{
				updateCache.Data.Reset();
				updateCache.Dirty = true;
			}
		}
		m_dsBase._0024wHd();
	}

	public void ClearCompleteSections()
	{
		m_dsBase.m_completedSections.Clear();
		foreach (UpdateCache<RiftBattleLevelInfo> item in m_dsBase.m_battleLevelCache._0024mNb())
		{
			item.Data.Reset();
			item.Dirty = true;
		}
		m_dsBase._0024wHd();
	}

	public void RemoveCompleteChapter(int p1)
	{
		foreach (RiftChapterInfo chapterInfo in m_dsBase.m_chapterInfos)
		{
			if (chapterInfo.m_id == p1)
			{
				chapterInfo.m_gainedRewardIndexes.Clear();
				m_dsBase._0024wHd();
			}
		}
	}

	public void ClearChapters()
	{
		if (m_dsBase.m_chapterInfos.Count > 0)
		{
			m_dsBase.m_chapterInfos.Clear();
			m_dsBase._0024wHd();
		}
	}

	public int GetTotalStarCount()
	{
		return m_dsBase.m_totalStarCount;
	}

	public int GetLastTotalStarCountRank()
	{
		return m_dsBase.m_lastTotalStarCountRank;
	}

	public void SetLastTotalStarCountRank(int p1)
	{
		m_dsBase.m_lastTotalStarCountRank = p1;
		m_dsBase._0024wHd();
	}

	public int GetTotalAchievementCount()
	{
		return m_dsBase.m_totalAchievementCount;
	}

	public int GetLastTotalAchievementCountRank()
	{
		return m_dsBase.m_lastTotalAchievementCountRank;
	}

	public void SetLastTotalAchievementCountRank(int p1)
	{
		m_dsBase.m_lastTotalAchievementCountRank = p1;
		m_dsBase._0024wHd();
	}

	public void AddTotalAchievementCount(int p1)
	{
		m_dsBase.m_totalAchievementCount += p1;
		m_dsBase._0024wHd();
	}

	public void SetTotalAchievementCount(int p1)
	{
		m_dsBase.m_totalAchievementCount = p1;
		m_dsBase._0024wHd();
	}
}
