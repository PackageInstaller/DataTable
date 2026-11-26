using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Managers.WorldScene.Plant;

public static class PlantPerfMonitor
{
	public static PlantPerfSnapshot GetSnapshot()
	{
		if (!(AzurPlantManager.Instance?.AzurPlantManagerProxy is PlantManager plantManager))
		{
			return default;
		}
		return plantManager.GetPerfSnapshot();
	}
}
