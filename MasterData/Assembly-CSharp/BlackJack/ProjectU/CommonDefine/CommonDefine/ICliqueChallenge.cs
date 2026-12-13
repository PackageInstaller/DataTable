using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public interface ICliqueChallenge
{
	int GetCurWeekLeftEventEditTimes();

	int GetEventEditTimesWeeklyLimitCount();

	bool CanNormalSweepTriggerRarityDrop(Random _1, int _1);

	int GetNormalSweepRarityDropId(int _1);

	ConfigDataCliqueChallengeLevelInfo GetCurLevelInfo(CliqueChallengeCliqueType _1, CliqueChallengeMode _1);

	ConfigDataCliqueChallengeLevelInfo GetNextLevelInfo(CliqueChallengeCliqueType _1, CliqueChallengeMode _1);

	bool IsEventComplete(int _1);

	HashSet<int> GetOccupiedCharIds(CliqueChallengeCliqueType _1, HashSet<int> _1);

	bool IsNormalSweepMaterialContainerIdxValid(int _1, int _1);

	int GetNormalSweepDropIdByCliqueType(int _1, int _1);

	int GetSweepNormalLevelNeedEnergy(int _1);

	bool CheckCharIdsValid(CliqueChallengeCliqueType _1, List<int> _1);

	List<int> GetCliqueChallengeBannedCharIds(CliqueChallengeCliqueType _1);

	int GetCliqueChallengeHighestScoreByCliqueType(CliqueChallengeCliqueType _1, bool _1);

	CliqueChallengeEventInfo GetCliqueChallengeEventInfo(int _1);

	Dictionary<CliqueChallengeCliqueType, int> GetPassDictByMode(CliqueChallengeMode _1);

	int GetPassOrSweepLevelNeedEnergyValByLevelConfId(int _1);

	bool IsLevelValid(int _1, out bool _1);

	bool IsUnlockChallengeMode(CliqueChallengeCliqueType _1);

	bool IsLevelAlreayFirstPass(int _1);
}
