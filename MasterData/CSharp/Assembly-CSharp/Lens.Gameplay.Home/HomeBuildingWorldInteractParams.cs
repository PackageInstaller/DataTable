using System.Collections.Generic;
using Lens.Gameplay.UI.Home;

namespace Lens.Gameplay.Home;

public struct HomeBuildingWorldInteractParams
{
	public int BuildingGuid;

	public HomeBuildData HomeBuildData;

	public BaseHomeBuild baseHomeBuild;

	public List<HomeModule_Interact.BaseInteractInfo> interactInfoList;
}
