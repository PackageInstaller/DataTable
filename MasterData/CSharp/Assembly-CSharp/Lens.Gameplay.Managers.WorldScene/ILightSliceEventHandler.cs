using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public interface ILightSliceEventHandler
{
	void OnSlicesLoaded(LightSliceData data);

	void OnSlicesUnloaded(int lightId);

	int GetSliceCount(LightType lightType);

	string GetAssetName(int lightId, int sliceIndex);
}
