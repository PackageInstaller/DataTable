using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Flows;
using Lens.Gameplay.Modules.Azur;
using Protocal.ProtoID;

namespace Azur.Gameplay.World.Proxy;

public class NestCoopProxy : SceneProxy, IProxyPrepare, IDungeonProxy
{
	protected override void OnStart()
	{
		NetManager.SendMessage(CSProtoIDType.CSProtoMultiCampaignPlayerLoaded);
		AzurWorld.NestCoopMgr.EndScene();
	}

	protected override void OnDispose(VarList varList)
	{
		AzurWorld.NestCoopMgr.LeaveScene();
	}

	protected override void AddComponents()
	{
		AddComponent<NestCoopPreloadSPC>();
	}

	public void PrepareProxy()
	{
		GetComponent<NestCoopPreloadSPC>()?.StartPreload();
	}

	public bool ProxyPrepared()
	{
		return GetComponent<NestCoopPreloadSPC>()?.IsLoadDone() ?? true;
	}

	public float GetPrepareProgress()
	{
		return GetComponent<NestCoopPreloadSPC>()?.GetProgress() ?? 1f;
	}

	public int GetDungeonId()
	{
		return AzurWorld.NestCoopKiboDuelMgr.GetCurrentLevel();
	}

	public void UpdateBlackboardValue(VarList data)
	{
	}
}
