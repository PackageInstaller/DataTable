using System.Collections.Generic;
using Lens.Gameplay.UI.Home;

namespace Lens.Gameplay.UI;

public struct PageShowPetManageData
{
	public int CurBoxIndex;

	public string CurBoxName;

	public int FilterType;

	public List<ulong> PetGuidListSorted;

	public List<uint> FilterIdList;

	public ulong StartPetGuid;

	public ulong CurPetGuid;

	public HomeBuildData CurBuildData;

	public double OpenTime;
}
