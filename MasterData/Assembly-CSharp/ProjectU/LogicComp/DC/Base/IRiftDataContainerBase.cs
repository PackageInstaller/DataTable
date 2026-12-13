using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicComp.DataStruct;

namespace ProjectU.LogicComp.DC.Base;

public interface IRiftDataContainerBase
{
	bool IsSectionCompleted(int _1);

	void AddCompletedSection(int _1);

	List<int> GetCompleteSectionIds();

	RiftChapterInfo GetChapterInfo(int _1);

	void AddChapterInfo(RiftChapterInfo _1);

	List<RiftChapterInfo> GetChapterInfos();

	void UpdateChapterInfo(RiftChapterInfo _1);

	void AddGainedRewardIndex(int _1, int _1);

	RiftBattleLevelInfo GetLevelInfoBySectionId(int _1);

	void AddLevelInfo(RiftBattleLevelInfo _1);

	void UpdateLevelInfo(RiftBattleLevelInfo _1);

	void CostBattleLevelChallengeNums(int _1, int _1);

	void UpdateBattleLevelGrade(int _1, RiftSectionGradeType _1);

	void ResetBattleLeveChallengeNums();

	void RemoveCompletedSection(int _1);

	void ClearCompleteSections();

	void RemoveCompleteChapter(int _1);

	void ClearChapters();

	int GetTotalStarCount();

	int GetLastTotalStarCountRank();

	void SetLastTotalStarCountRank(int _1);

	int GetTotalAchievementCount();

	int GetLastTotalAchievementCountRank();

	void SetLastTotalAchievementCountRank(int _1);

	void AddTotalAchievementCount(int _1);

	void SetTotalAchievementCount(int _1);
}
