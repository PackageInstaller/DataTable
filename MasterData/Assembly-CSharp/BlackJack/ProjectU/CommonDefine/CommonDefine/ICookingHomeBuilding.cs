using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public interface ICookingHomeBuilding : IHomeBuilding
{
	bool IsFoodUnlock(int _1);

	bool IsDeliciousFoodUnlock(int _1);

	bool CanAutoCookFood(int _1);

	bool CanAutoCookDeliciousFood(int _1);

	int GetFoodKnackCount(int _1);

	IEnumerable<int> GetAllUnlockFoodIds();

	int GetEnergyByChangeKnackVal(int _1, int _1);

	void AddUnlockSeasoning(HomeCookingSeasoningType _1);

	IEnumerable<HomeCookingSeasoningType> GetAllUnlockSeasoning();

	bool IsSeasoningsUnlocked(List<HomeCookingSeasoningType> _1);

	void AddUnlockFood(int _1);

	int GetResultFoodIdByMaterialFoodIdAndSeasonings(int _1, List<HomeCookingSeasoningType> _1 = null);

	bool IsPreciousUnlockedDelicious(int _1);

	void SetUnlockedDeliciousStatus(int _1, bool _1);

	int GetDailyCookingDeliciousCount();

	bool CanCookDeliciousFood(int _1 = 1);

	IEnumerable<HomeCookingSeasoningType> GetCorrectSelectSeasonings(int _1);

	bool IsFoodSeasoningsAllCorrectSelect(int _1);
}
