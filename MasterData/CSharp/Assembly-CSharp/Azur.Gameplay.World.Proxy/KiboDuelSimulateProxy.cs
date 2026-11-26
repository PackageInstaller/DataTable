using Azur.Gameplay.Core;
using Azur.Gameplay.Flows;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.KiboDuelSimulator;
using Protocal.Cs;

namespace Azur.Gameplay.World.Proxy;

public class KiboDuelSimulateProxy : SceneProxy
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
		Macro.IsKiboDuelSimulator = true;
		Macro.IsBattleSimulator = true;
		AzurWorld.playerMgr.CreatePlayerAdapter(ESimulateType.KiboDuelSimulate);
		AzurWorld.proxyCenter.UpdateOnlineMode(SceneMode.SceneModeSingleWorld);
		if (KiboDuelSimulatorManager.instance.isRing)
		{
			Macro.IsKiboRingSimulator = true;
		}
		EntityManager.MainPlayer?.GetEntity<PlayerEntity>()?.AddKiboArenaSystemUpdate();
		KiboDuelAPI.StartBattle();
	}
}
