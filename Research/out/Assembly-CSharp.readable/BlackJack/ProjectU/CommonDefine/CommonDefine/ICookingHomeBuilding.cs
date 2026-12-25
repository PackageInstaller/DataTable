using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public interface ICookingHomeBuilding : IHomeBuilding
{
	bool IsFoodUnlock(int p1);

	bool IsDeliciousFoodUnlock(int p1);

	bool CanAutoCookFood(int p1);

	bool CanAutoCookDeliciousFood(int p1);

	int GetFoodKnackCount(int p1);

	IEnumerable<int> GetAllUnlockFoodIds();

	int GetEnergyByChangeKnackVal(int p1, int p2);

	void AddUnlockSeasoning(HomeCookingSeasoningType p1);

	IEnumerable<HomeCookingSeasoningType> GetAllUnlockSeasoning();

	bool IsSeasoningsUnlocked(List<HomeCookingSeasoningType> p1);

	void AddUnlockFood(int p1);

	int GetResultFoodIdByMaterialFoodIdAndSeasonings(int p1, List<HomeCookingSeasoningType> p2 = null);

	bool IsPreciousUnlockedDelicious(int p1);

	void SetUnlockedDeliciousStatus(int p1, bool p2);

	int GetDailyCookingDeliciousCount();

	bool CanCookDeliciousFood(int p1 = 1);

	IEnumerable<HomeCookingSeasoningType> GetCorrectSelectSeasonings(int p1);

	bool IsFoodSeasoningsAllCorrectSelect(int p1);
}
