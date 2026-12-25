using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public interface IPlantHomeBuilding : IHomeBuilding
{
	void InitPlantsData(List<PlantInfo> p1);

	List<int> GetUnlockSeedIds();

	bool IsLandUnlock(int p1);

	LandStateType GetLandState(int p1, DateTime p2);

	IEnumerable<PlantInfo> GetPlants();

	PlantInfo GetPlant(int p1);

	void AddPlantInfo(PlantInfo p1);

	void RemovePlant(int p1);

	List<PlantSeedEventInfo> GetSeedEventInfos();

	PlantSeedEventInfo GetCurrTimeSeedEvent(int p1, DateTime p2);

	void AddSeedEvent(IEnumerable<PlantSeedEventInfo> p1);

	PlantSeedEventInfo GetSeedEvent(int p1, int p2);

	void SetSeedEventComplete(int p1, int p2);

	void RemoveSeedEvent(int p1);

	int GetUnlockLandCount();
}
