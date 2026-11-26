using Azur.Gameplay.Core;
using Azur.Gameplay.Flows;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.World.Proxy;

public class PopperPartyProxy : SceneProxy, IProxyPrepare
{
	private AllMapVisibleAOIRangeGetter m_AllMapRangeGetter = new AllMapVisibleAOIRangeGetter();

	protected override void OnCreate()
	{
		base.OnCreate();
	}

	protected override void OnDispose(VarList varList)
	{
		base.OnDispose(varList);
		AzurWorld.popperPartyMgr?.OnQuit();
		AzurWorld.AOI.RangeGetter = null;
		WorldItemEffectComponent.AllEffectNotCulled = false;
		StoreManager.GetStore<PopperPartyStore>().Clear();
		AzurWorld.playerMgr?.myPlayerData?.heroData?.RemoveMyPlayerCopyHero();
	}

	protected override void OnStart()
	{
		base.OnStart();
		StoreManager.GetStore<PopperPartyStore>().SendCSProtoMultiCampaignPlayerLoadFinish();
	}

	protected override void OnScenePrepared(VarList args)
	{
		base.OnScenePrepared(args);
	}

	public void PrepareProxy()
	{
		m_AllMapRangeGetter.InitAllMapVisibleParam();
		AzurWorld.AOI.RangeGetter = m_AllMapRangeGetter;
		WorldItemEffectComponent.AllEffectNotCulled = true;
	}

	public bool ProxyPrepared()
	{
		return true;
	}

	public float GetPrepareProgress()
	{
		return 1f;
	}
}
