using System.Collections.Generic;
using Lens.Gameplay.Home;

namespace Azur.Gameplay.UI;

public struct CellFreeWorkProductionData
{
	public uint BuildingId;

	public int BuildType;

	public uint ViewIndex;

	public uint BuildingGuid;

	public HomeConst.HomeCenterProductionBuildingStatus Status;

	public string BuildingStateDesc;

	public List<ulong> StationedPetGuidList;

	public bool CanReceiveReward;

	public bool CanReceiveAllProductionQueueReward;

	public string DefaultProductionIconPath;
}
