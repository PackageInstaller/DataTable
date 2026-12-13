using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using ProjectU.LogicComp.DataStruct;

namespace ProjectU.LogicComp.DC.Base;

public class RiftDataContainerBase : IRiftDataContainerBase
{
	protected RiftDataSectionBase m_dsBase;

	public void Init(RiftDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public bool IsSectionCompleted(int _1)
	{
		return m_dsBase.m_completedSections.Contains(_1);
	}

	public void AddCompletedSection(int _1)
	{
		if (!m_dsBase.m_completedSections.Contains(_1))
		{
			m_dsBase.m_completedSections.Add(_1);
			m_dsBase._0024uGd();
		}
	}

	public List<int> GetCompleteSectionIds()
	{
		return m_dsBase.m_completedSections;
	}

	public RiftChapterInfo GetChapterInfo(int _1)
	{
		return m_dsBase.m_chapterInfos.Find((RiftChapterInfo riftChapterInfo) => riftChapterInfo.m_id == _1);
	}

	public void AddChapterInfo(RiftChapterInfo _1)
	{
		m_dsBase.m_chapterInfos.Add(_1);
		m_dsBase._0024uGd();
	}

	public List<RiftChapterInfo> GetChapterInfos()
	{
		return m_dsBase.m_chapterInfos;
	}

	public void UpdateChapterInfo(RiftChapterInfo _1)
	{
		if (_1 != null)
		{
			int num = m_dsBase.m_chapterInfos.FindIndex((RiftChapterInfo riftChapterInfo) => riftChapterInfo.m_id == _1.m_id);
			if (num > -1)
			{
				m_dsBase.m_chapterInfos.set_Item(num, _1);
			}
			m_dsBase._0024uGd();
		}
	}

	public void AddGainedRewardIndex(int _1, int _1)
	{
		int num = m_dsBase.m_chapterInfos.FindIndex((RiftChapterInfo riftChapterInfo) => riftChapterInfo.m_id == _1);
		if (num > -1)
		{
			m_dsBase.m_chapterInfos.get_Item(num).m_gainedRewardIndexes.Add(_1);
		}
		m_dsBase._0024uGd();
	}

	public RiftBattleLevelInfo GetLevelInfoBySectionId(int _1)
	{
		if (m_dsBase.m_battleLevelId2Index.ContainsKey(_1))
		{
			int num = m_dsBase.m_battleLevelId2Index.get_Item(_1);
			return m_dsBase.m_battleLevelCache._0024enb(num).Data;
		}
		return null;
	}

	public void AddLevelInfo(RiftBattleLevelInfo _1)
	{
		int value = m_dsBase.m_battleLevelCache._0024Bnb(_1);
		m_dsBase.m_battleLevelId2Index.Add(_1.m_sectionId, value);
		m_dsBase._0024uGd();
	}

	public void UpdateLevelInfo(RiftBattleLevelInfo _1)
	{
		if (_1 != null && m_dsBase.m_battleLevelId2Index.ContainsKey(_1.m_sectionId))
		{
			int num = m_dsBase.m_battleLevelId2Index.get_Item(_1.m_sectionId);
			m_dsBase.m_battleLevelCache._0024dnb(num, _1);
			m_dsBase._0024uGd();
		}
	}

	public void CostBattleLevelChallengeNums(int _1, int _1)
	{
		if (m_dsBase.m_battleLevelId2Index.ContainsKey(_1))
		{
			int num = m_dsBase.m_battleLevelId2Index.get_Item(_1);
			UpdateCache<RiftBattleLevelInfo> updateCache = m_dsBase.m_battleLevelCache._0024enb(num);
			updateCache.Data.m_challengeNums += _1;
			updateCache.Dirty = true;
			m_dsBase._0024uGd();
		}
	}

	public void UpdateBattleLevelGrade(int _1, RiftSectionGradeType _1)
	{
		if (m_dsBase.m_battleLevelId2Index.ContainsKey(_1))
		{
			int num = m_dsBase.m_battleLevelId2Index.get_Item(_1);
			UpdateCache<RiftBattleLevelInfo> updateCache = m_dsBase.m_battleLevelCache._0024enb(num);
			int starCount = updateCache.Data.m_grade.GetStarCount();
			updateCache.Data.m_grade = _1;
			updateCache.Dirty = true;
			int starCount2 = _1.GetStarCount();
			m_dsBase.m_totalStarCount += starCount2 - starCount;
			m_dsBase._0024uGd();
		}
	}

	public void ResetBattleLeveChallengeNums()
	{
		m_dsBase._0024tVc();
		m_dsBase._0024uGd();
	}

	public void RemoveCompletedSection(int _1)
	{
		if (!m_dsBase.m_completedSections.Contains(_1))
		{
			return;
		}
		m_dsBase.m_completedSections.Remove(_1);
		if (m_dsBase.m_battleLevelId2Index.TryGetValue(_1, out var value))
		{
			UpdateCache<RiftBattleLevelInfo> updateCache = m_dsBase.m_battleLevelCache._0024enb(value);
			if (updateCache._0024ZMb())
			{
				updateCache.Data.Reset();
				updateCache.Dirty = true;
			}
		}
		m_dsBase._0024uGd();
	}

	public void ClearCompleteSections()
	{
		m_dsBase.m_completedSections.Clear();
		foreach (UpdateCache<RiftBattleLevelInfo> item in m_dsBase.m_battleLevelCache._0024gnb())
		{
			item.Data.Reset();
			item.Dirty = true;
		}
		m_dsBase._0024uGd();
	}

	public void RemoveCompleteChapter(int _1)
	{
		foreach (RiftChapterInfo chapterInfo in m_dsBase.m_chapterInfos)
		{
			if (chapterInfo.m_id == _1)
			{
				chapterInfo.m_gainedRewardIndexes.Clear();
				m_dsBase._0024uGd();
			}
		}
	}

	public void ClearChapters()
	{
		if (m_dsBase.m_chapterInfos.Count > 0)
		{
			m_dsBase.m_chapterInfos.Clear();
			m_dsBase._0024uGd();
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

	public void SetLastTotalStarCountRank(int _1)
	{
		m_dsBase.m_lastTotalStarCountRank = _1;
		m_dsBase._0024uGd();
	}

	public int GetTotalAchievementCount()
	{
		return m_dsBase.m_totalAchievementCount;
	}

	public int GetLastTotalAchievementCountRank()
	{
		return m_dsBase.m_lastTotalAchievementCountRank;
	}

	public void SetLastTotalAchievementCountRank(int _1)
	{
		m_dsBase.m_lastTotalAchievementCountRank = _1;
		m_dsBase._0024uGd();
	}

	public void AddTotalAchievementCount(int _1)
	{
		m_dsBase.m_totalAchievementCount += _1;
		m_dsBase._0024uGd();
	}

	public void SetTotalAchievementCount(int _1)
	{
		m_dsBase.m_totalAchievementCount = _1;
		m_dsBase._0024uGd();
	}
}
