using Azur.Gameplay.Core;
using Azur.Gameplay.Flows;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.World.Proxy;

public class KiboDuelArenaProxy : SceneProxy, IProxyPrepare, IDungeonProxy
{
	protected override void OnCreate()
	{
		AzurWorld.KiboDuelArenaMgr.Initialize();
	}

	protected override void OnStart()
	{
		AzurWorld.KiboDuelArenaMgr.EnterKiboDuelArena();
	}

	protected override void OnDispose(VarList varList)
	{
		AzurWorld.KiboDuelArenaMgr.ExitKiboDuelArena();
		AzurWorld.KiboDuelSystemMgr.ExitDuel();
	}

	protected override void AddComponents()
	{
		AddComponent<KiboDuelArenaPreloadSPC>();
	}

	public float GetPrepareProgress()
	{
		return GetComponent<KiboDuelArenaPreloadSPC>()?.GetPreloadProgress() ?? 0f;
	}

	public void PrepareProxy()
	{
		GetComponent<KiboDuelArenaPreloadSPC>()?.StartPreload();
	}

	public bool ProxyPrepared()
	{
		return GetComponent<KiboDuelArenaPreloadSPC>()?.IsLoadDone() ?? true;
	}

	public int GetDungeonId()
	{
		return AzurWorld.KiboDuelArenaMgr.dungeonId;
	}

	public void UpdateBlackboardValue(VarList data)
	{
	}
}
