using Azur.Gameplay.Core;
using Azur.Gameplay.Flows;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.World.Proxy;

public class StorySimulateProxy : SceneProxy
{
	protected override void OnCreate()
	{
		base.OnCreate();
	}

	protected override void OnDispose(VarList varList)
	{
		base.OnDispose(varList);
	}

	protected override void OnStart()
	{
		base.OnStart();
	}

	protected override void OnScenePrepared(VarList args)
	{
		base.OnScenePrepared(args);
		AzurWorld.playerMgr.CreatePlayerAdapter(ESimulateType.StorySimulate);
	}
}
