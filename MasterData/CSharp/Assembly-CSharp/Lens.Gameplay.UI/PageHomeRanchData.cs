using System.Collections.Generic;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public struct PageHomeRanchData
{
	public int CurPetStationedNum;

	public uint BlockId;

	public int MaxPetStationedNum;

	public int UnlockedPetStationedNum;

	public List<CellPetStationedInModuleHomeCenterData> PetStationedDataList;

	public Dictionary<int, int> FreeWorkPosId2UnlockCondition;
}
