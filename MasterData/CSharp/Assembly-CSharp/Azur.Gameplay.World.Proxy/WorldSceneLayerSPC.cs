using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.World.Proxy;

public class WorldSceneLayerSPC : SProxyComponent
{
	protected override void OnCreate()
	{
		AzurWorld.SceneLayerMgr?.CollectPreloadEntries(targetProxy.worldId);
	}

	public void ApplyPreloadLayers()
	{
		AzurWorld.SceneLayerMgr?.ApplyPreloadEntries();
	}

	protected override void OnDispose()
	{
	}
}
