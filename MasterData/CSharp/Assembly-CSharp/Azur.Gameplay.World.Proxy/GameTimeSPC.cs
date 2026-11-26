using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.World.Proxy;

public class GameTimeSPC : SProxyComponent
{
	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
	}

	public void OnScenePrepared()
	{
		if (targetProxy is IDungeonProxy dungeonProxy)
		{
			GameTime.RefreshSceneTime(dungeonProxy.GetDungeonId());
		}
		else
		{
			GameTime.RefreshSceneTime();
		}
		GameTime.UpdateAudioSystemTime(force: true);
	}
}
