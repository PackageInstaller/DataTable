using System.Collections.Generic;
using Lens.Gameplay.UI.Home;

namespace Lens.Gameplay.UI;

public struct ModuleHomeCenterCollectionData
{
	public Dictionary<ulong, HomeHubWorkingBuildingInfo> BuildingMap;

	public List<ModuleHomeCenterCollectionSortData> SortedList;

	public List<uint> SortedBuildPos;

	public ulong CollectionGuid;
}
