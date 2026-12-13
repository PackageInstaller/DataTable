using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public interface IPlantHomeBuilding : IHomeBuilding
{
	void InitPlantsData(List<PlantInfo> _1);

	List<int> GetUnlockSeedIds();

	bool IsLandUnlock(int _1);

	LandStateType GetLandState(int _1, DateTime _1);

	IEnumerable<PlantInfo> GetPlants();

	PlantInfo GetPlant(int _1);

	void AddPlantInfo(PlantInfo _1);

	void RemovePlant(int _1);

	List<PlantSeedEventInfo> GetSeedEventInfos();

	PlantSeedEventInfo GetCurrTimeSeedEvent(int _1, DateTime _1);

	void AddSeedEvent(IEnumerable<PlantSeedEventInfo> _1);

	PlantSeedEventInfo GetSeedEvent(int _1, int _1);

	void SetSeedEventComplete(int _1, int _1);

	void RemoveSeedEvent(int _1);

	int GetUnlockLandCount();
}
