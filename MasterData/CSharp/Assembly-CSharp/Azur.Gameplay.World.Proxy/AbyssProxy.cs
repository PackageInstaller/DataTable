using Azur.Gameplay.Abyss;
using Azur.Gameplay.Core;
using Azur.Gameplay.Flows;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.WorldInteract;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Protocal.Cs;

namespace Azur.Gameplay.World.Proxy;

public class AbyssProxy : SceneProxy, IProxyPrepare, IEnemyGroupBattleWaveProxy, IDungeonProxy
{
	private DungeonAOIRangeGetter m_DungeonAOIRangeGetter = new DungeonAOIRangeGetter();

	private WorldInteractManager m_WorldInteractMgr;

	private bool m_ClientStartReady;

	public int GetDungeonId()
	{
		return AzurWorld.abyssMgr.dungeonId;
	}

	public void UpdateBlackboardValue(VarList data)
	{
		AzurWorld.abyssMgr.DispatchEvent(EAbyssEvent.AbyssRefreshBlackboard, data);
	}

	protected override void OnCreate()
	{
		m_ClientStartReady = false;
		m_WorldInteractMgr = AzurWorld.InteractMgr;
		m_WorldInteractMgr.PresentationAdded += OnWorldInteractAdded;
	}

	protected override void OnDispose(VarList varList)
	{
		m_ClientStartReady = false;
		m_WorldInteractMgr.PresentationAdded -= OnWorldInteractAdded;
		m_WorldInteractMgr = null;
		AzurWorld.abyssMgr.ExitAbyss(varList.GetInt(0));
		AzurWorld.AOI.RangeGetter = null;
		AzurWorld.playerMgr.myPlayerData.heroData.DisposeHeroDataByType(FightObjType.FOAbyssHero);
		BattleManager.relationGraph.ClearRelationGraph();
		BattleManager.relationGraph.MarkDirtyIsInBattleRelation();
	}

	internal void OnDungeonClientReadySent()
	{
		m_ClientStartReady = true;
		m_WorldInteractMgr.PresentationAdded -= OnWorldInteractAdded;
	}

	private void OnWorldInteractAdded(WorldInteractPresentationSnapshot snapshot)
	{
		WorldInteractObject worldInteract = m_WorldInteractMgr.GetWorldInteract(snapshot.InteractSid);
		WorldEntity worldEntity = worldInteract?.Host?.GetWorldEntity();
		if (worldEntity?.worldData != null && worldEntity.worldData.worldMapId > 0)
		{
			worldInteract.SetCheckHostValidFunc(IsWorldInteractReady);
		}
	}

	private bool IsWorldInteractReady()
	{
		return m_ClientStartReady;
	}

	protected override void OnStart()
	{
		AzurWorld.abyssMgr.EnterAbyss();
		OnOpenAbbysBuffInfo();
	}

	private void OnOpenAbbysBuffInfo()
	{
		AbbysStore store = StoreManager.GetStore<AbbysStore>();
		int buffId = 0;
		switch ((AbyssModeType)store.curFightLevelCfg.mode)
		{
		case AbyssModeType.AbyssModeNewer:
		case AbyssModeType.AbyssModePersistant:
			buffId = store.curFightLevelCfg.buffId;
			break;
		case AbyssModeType.AbyssModeRotation:
			buffId = store.GetRotateModeTimeCfg().buff;
			break;
		}
		UIManager.Open("pageAbbysBuffInfo", new pageAbbysBuffInfoOption
		{
			buffId = buffId,
			modeType = store.curFightLevelCfg.mode
		});
	}

	protected override void AddComponents()
	{
		if (Macro.DUNGEON_WAVE_PRELOAD)
		{
			AddComponent<EnemyWavePreloadSPC>();
		}
		else
		{
			AddComponent<DungeonPreloadSPC>();
		}
	}

	public void PrepareProxy()
	{
		if (Macro.DUNGEON_WAVE_PRELOAD)
		{
			GetComponent<EnemyWavePreloadSPC>()?.StartPreload();
		}
		else
		{
			GetComponent<DungeonPreloadSPC>()?.StartPreload();
		}
		if (ProxyHelper.ShouldUseDungeonParam(GetDungeonId()))
		{
			m_DungeonAOIRangeGetter.InitDungeonParam();
			AzurWorld.AOI.RangeGetter = m_DungeonAOIRangeGetter;
		}
	}

	public bool ProxyPrepared()
	{
		if (Macro.DUNGEON_WAVE_PRELOAD)
		{
			return true;
		}
		bool result = false;
		DungeonPreloadSPC component = GetComponent<DungeonPreloadSPC>();
		if (component != null)
		{
			result = component.IsLoadDone();
		}
		return result;
	}

	public float GetPrepareProgress()
	{
		if (Macro.DUNGEON_WAVE_PRELOAD)
		{
			return 1f;
		}
		float result = 0f;
		DungeonPreloadSPC component = GetComponent<DungeonPreloadSPC>();
		if (component != null)
		{
			result = component.GetProgress();
		}
		return result;
	}

	public void EnsureEnemyGroupBattleWaveComponent(bool waveMode)
	{
		if (AzurWorld.abyssMgr.isInAbyss)
		{
			AzurWorld.abyssMgr.EnsureEnemyGroupBattleWaveComponent(waveMode);
		}
	}
}
