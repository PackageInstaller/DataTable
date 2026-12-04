using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class ClientShowBuffInfoControllerSystem : ExecuteSystemBase<Game>
{
	private BuffShowControllerSingletonComponent cacheComp;

	public ClientShowBuffInfoControllerSystem()
		: base((IMatcher)null)
	{
	}

	public override void Execute()
	{
		World world = GetWorld();
		cacheComp = world.GetSingletonComponent<BuffShowControllerSingletonComponent>();
		if (cacheComp.BuffID != 0)
		{
			MonoSingleton<UIViewManager>.Instance.SafeOpenScreen("ShowBuffInfoPanelController");
		}
	}
}
