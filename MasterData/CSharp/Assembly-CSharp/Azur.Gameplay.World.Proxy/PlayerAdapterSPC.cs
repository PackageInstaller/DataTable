using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.World.Proxy;

public class PlayerAdapterSPC : SProxyComponent
{
	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
		AzurWorld.playerMgr.RemovePlayerAdapter();
	}

	public void OnScenePrepared()
	{
		AzurWorld.playerMgr.CreatePlayerAdapter(targetProxy.proxyType);
	}
}
