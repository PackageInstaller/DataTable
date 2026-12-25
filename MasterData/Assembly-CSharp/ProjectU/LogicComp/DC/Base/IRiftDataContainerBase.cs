using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicComp.DataStruct;

namespace ProjectU.LogicComp.DC.Base;

public interface IRiftDataContainerBase
{
	bool IsSectionCompleted(int p1);

	void AddCompletedSection(int p1);

	List<int> GetCompleteSectionIds();

	RiftChapterInfo GetChapterInfo(int p1);

	void AddChapterInfo(RiftChapterInfo p1);

	List<RiftChapterInfo> GetChapterInfos();

	void UpdateChapterInfo(RiftChapterInfo p1);

	void AddGainedRewardIndex(int p1, int p2);

	RiftBattleLevelInfo GetLevelInfoBySectionId(int p1);

	void AddLevelInfo(RiftBattleLevelInfo p1);

	void UpdateLevelInfo(RiftBattleLevelInfo p1);

	void CostBattleLevelChallengeNums(int p1, int p2);

	void UpdateBattleLevelGrade(int p1, RiftSectionGradeType p2);

	void ResetBattleLeveChallengeNums();

	void RemoveCompletedSection(int p1);

	void ClearCompleteSections();

	void RemoveCompleteChapter(int p1);

	void ClearChapters();

	int GetTotalStarCount();

	int GetLastTotalStarCountRank();

	void SetLastTotalStarCountRank(int p1);

	int GetTotalAchievementCount();

	int GetLastTotalAchievementCountRank();

	void SetLastTotalAchievementCountRank(int p1);

	void AddTotalAchievementCount(int p1);

	void SetTotalAchievementCount(int p1);
}
