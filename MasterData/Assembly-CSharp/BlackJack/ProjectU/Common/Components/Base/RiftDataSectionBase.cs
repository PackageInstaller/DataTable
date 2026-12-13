using System.Collections.Generic;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common.Components.Base;

public class RiftDataSectionBase : DataSection
{
	public List<int> m_completedSections = new List<int>();

	public Dictionary<int, int> m_battleLevelId2Index = new Dictionary<int, int>();

	public UpdateCacheList<RiftBattleLevelInfo> m_battleLevelCache = new UpdateCacheList<RiftBattleLevelInfo>();

	public List<RiftChapterInfo> m_chapterInfos = new List<RiftChapterInfo>();

	public int m_totalStarCount;

	public int m_lastTotalStarCountRank;

	public int m_totalAchievementCount;

	public int m_lastTotalAchievementCountRank;

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_Rift;
	}

	public void _0024tVc()
	{
		foreach (UpdateCache<RiftBattleLevelInfo> cache in m_battleLevelCache.Caches)
		{
			if (cache.Data.m_challengeNums != 0)
			{
				cache.Data.m_challengeNums = 0;
				cache.Dirty = true;
			}
		}
		_0024uGd();
	}
}
