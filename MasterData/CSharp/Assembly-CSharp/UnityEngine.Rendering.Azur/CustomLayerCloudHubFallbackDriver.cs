using Gameplay.World.MonoUpdateHostManager;

namespace UnityEngine.Rendering.Azur;

[ExecuteInEditMode]
[DisallowMultipleComponent]
public class CustomLayerCloudHubFallbackDriver : ManualUpdateNativeFallbackDriver<CustomLayerCloudHub>
{
	private void Update()
	{
		Owner?.MonoUpdate();
	}
}
