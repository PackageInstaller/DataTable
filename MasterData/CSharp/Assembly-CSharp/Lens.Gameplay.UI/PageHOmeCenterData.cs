using System.Collections.Generic;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public struct PageHOmeCenterData
{
	public int CurPetStationedNum;

	public int MaxPetStationedNum;

	public int UnlockedPetStationedNum;

	public List<CellPetStationedInModuleHomeCenterData> PetStationedDataList;

	public Dictionary<int, int> FreeWorkPosId2UnlockCondition;

	public uint RanchBlockId;

	public double OpenTime;

	public int FarmlandUncultivatedNum;

	public int FarmlandTotalNum;

	public int RanchPetNum;

	public int RanchCapacityNum;

	public int PetStationedNum;

	public int PetManageCapacityNum;
}
