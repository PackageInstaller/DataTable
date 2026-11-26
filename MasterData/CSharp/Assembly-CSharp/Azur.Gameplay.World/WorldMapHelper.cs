using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.World;

public static class WorldMapHelper
{
	public static bool GetWorldMapStateComplete(int worldMapId)
	{
		return AzurWorld.WorldMapMgr.GetWorldMapUnit(worldMapId)?.GetComponent<WorldUnitStateComponent>().StateComplete ?? false;
	}

	public static int GetWorldMapStep(int worldMapId)
	{
		return AzurWorld.WorldMapMgr.GetWorldMapUnit(worldMapId)?.GetComponent<WorldUnitStateComponent>().StateStep ?? 0;
	}
}
