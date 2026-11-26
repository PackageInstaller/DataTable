using Azur.Gameplay.Core;
using Azur.Gameplay.Flows;
using Azur.Gameplay.Rogue;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.World.Proxy;

public class RogueProxy : SceneProxy, IProxyPrepare, IEnemyGroupBattleWaveProxy, IDungeonProxy
{
	private DungeonAOIRangeGetter m_DugeonAOIRangeGetter = new DungeonAOIRangeGetter();

	protected override void OnCreate()
	{
	}

	protected override void OnDispose(VarList varList)
	{
		AzurWorld.AOI.RangeGetter = null;
	}

	protected override void OnStart()
	{
	}

	protected override void OnScenePrepared(VarList args)
	{
		base.OnScenePrepared(args);
	}

	protected override void AddComponents()
	{
		if (Macro.DUNGEON_WAVE_PRELOAD)
		{
			AddComponent<EnemyWavePreloadSPC>();
		}
		else
		{
			AddComponent<RoguePreloadSPC>();
		}
	}

	public void PrepareProxy()
	{
		if (Macro.DUNGEON_WAVE_PRELOAD)
		{
			GetComponent<EnemyWavePreloadSPC>().StartPreload();
		}
		else
		{
			GetComponent<RoguePreloadSPC>().StartPreload();
		}
		if (ProxyHelper.ShouldUseDungeonParam(GetDungeonId()))
		{
			m_DugeonAOIRangeGetter.InitDungeonParam();
			AzurWorld.AOI.RangeGetter = m_DugeonAOIRangeGetter;
		}
	}

	public bool ProxyPrepared()
	{
		if (Macro.DUNGEON_WAVE_PRELOAD)
		{
			return true;
		}
		return GetComponent<RoguePreloadSPC>()?.IsLoadDone() ?? true;
	}

	public float GetPrepareProgress()
	{
		if (Macro.DUNGEON_WAVE_PRELOAD)
		{
			return 1f;
		}
		return GetComponent<RoguePreloadSPC>()?.GetProgress() ?? 1f;
	}

	public void EnsureEnemyGroupBattleWaveComponent(bool waveMode)
	{
		if (AzurWorld.rogueMgr.isInRogue)
		{
			AzurWorld.rogueMgr.EnsureEnemyGroupBattleWaveComponent(waveMode);
		}
	}

	public int GetDungeonId()
	{
		return (int)((AzurWorld.rogueMgr.rogueRuntimeData?.GetCurRogueRoom())?.levelId ?? 0);
	}

	public void UpdateBlackboardValue(VarList data)
	{
		AzurWorld.rogueMgr.DispatchEvent(ERogueEvent.RogueRefreshBlackboard, data);
	}
}
