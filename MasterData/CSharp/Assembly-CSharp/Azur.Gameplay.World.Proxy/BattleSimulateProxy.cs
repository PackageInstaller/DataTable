using Azur.Gameplay.Core;
using Azur.Gameplay.Flows;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;

namespace Azur.Gameplay.World.Proxy;

public class BattleSimulateProxy : SceneProxy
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
		AzurWorld.proxyCenter.UpdateOnlineMode(SceneMode.SceneModeSingleWorld);
		Macro.IsBattleSimulator = true;
		AzurWorld.playerMgr.CreatePlayerAdapter(ESimulateType.BattleSimulate);
	}
}
