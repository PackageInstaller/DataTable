using System.Collections.Generic;

namespace Lens.Gameplay.UI;

public struct PagePetStationedManageData
{
	public int CurBoxIndex;

	public int FilterType;

	public string CurBoxName;

	public List<ulong> StationedPetGuidList;

	public int MaxPetStationedNum;

	public int UnlockedPetStationedNum;

	public int CurPetStationedNum;

	public List<ulong> PetGuidListSorted;

	public Dictionary<int, List<int>> FreeWorkPosId2UnlockCondition;

	public List<ulong> StationedPetGuidListCached;

	public List<ulong> LastSyncedStationedList;

	public List<uint> FilterLaborIdList;
}
