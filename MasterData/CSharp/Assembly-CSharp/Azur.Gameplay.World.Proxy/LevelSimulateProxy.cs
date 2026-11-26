using Azur.Gameplay.Core;
using Azur.Gameplay.Flows;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;

namespace Azur.Gameplay.World.Proxy;

public class LevelSimulateProxy : SceneProxy
{
	protected override void OnCreate()
	{
		base.OnCreate();
		AddComponent<SimulateUpdateAOISPC>();
		Macro.OPEN_DETAIL_PROFILER = true;
		Macro.OPEN_ENTITY_PROFILER_MARKER = true;
		Macro.IsBattleSimulator = true;
		Macro.IsLevelSimulator = true;
		WorldNpcMgr.SetUseSimplifiedKiBoNpc(use: true);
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
		Macro.IsLevelSimulator = true;
		AzurWorld.playerMgr.CreatePlayerAdapter(ESimulateType.LevelSimulate);
	}
}
