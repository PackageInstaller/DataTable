using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public interface ICliqueChallenge
{
	int GetCurWeekLeftEventEditTimes();

	int GetEventEditTimesWeeklyLimitCount();

	bool CanNormalSweepTriggerRarityDrop(Random p1, int p2);

	int GetNormalSweepRarityDropId(int p1);

	ConfigDataCliqueChallengeLevelInfo GetCurLevelInfo(CliqueChallengeCliqueType p1, CliqueChallengeMode p2);

	ConfigDataCliqueChallengeLevelInfo GetNextLevelInfo(CliqueChallengeCliqueType p1, CliqueChallengeMode p2);

	bool IsEventComplete(int p1);

	HashSet<int> GetOccupiedCharIds(CliqueChallengeCliqueType p1, HashSet<int> p2);

	bool IsNormalSweepMaterialContainerIdxValid(int p1, int p2);

	int GetNormalSweepDropIdByCliqueType(int p1, int p2);

	int GetSweepNormalLevelNeedEnergy(int p1);

	bool CheckCharIdsValid(CliqueChallengeCliqueType p1, List<int> p2);

	List<int> GetCliqueChallengeBannedCharIds(CliqueChallengeCliqueType p1);

	int GetCliqueChallengeHighestScoreByCliqueType(CliqueChallengeCliqueType p1, bool p2);

	CliqueChallengeEventInfo GetCliqueChallengeEventInfo(int p1);

	Dictionary<CliqueChallengeCliqueType, int> GetPassDictByMode(CliqueChallengeMode p1);

	int GetPassOrSweepLevelNeedEnergyValByLevelConfId(int p1);

	bool IsLevelValid(int p1, out bool p2);

	bool IsUnlockChallengeMode(CliqueChallengeCliqueType p1);

	bool IsLevelAlreayFirstPass(int p1);
}
