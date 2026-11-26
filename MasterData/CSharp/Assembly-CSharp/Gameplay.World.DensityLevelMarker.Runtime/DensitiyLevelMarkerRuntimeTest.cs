using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Gameplay.World.DensityLevelMarker.Runtime;

public class DensitiyLevelMarkerRuntimeTest : MonoBehaviour
{
	public void SetGlobalDensityLevel(DensityLevelMarkerData.EDensitySettingLevel level)
	{
		AzurWorld.worldNpcMgr?.SetGlobalNpcDensityLevel(level);
	}

	public void VATTest(int spawnerId)
	{
		AzurWorld.WorldInstanceMgr.TryGetPrefabPathBySpawnerId(spawnerId, out var _);
	}
}
