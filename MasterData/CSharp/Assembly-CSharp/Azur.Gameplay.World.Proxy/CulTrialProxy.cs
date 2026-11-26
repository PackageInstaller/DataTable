using Azur.Gameplay.Core;
using Azur.Gameplay.CulTrial;
using Azur.Gameplay.Flows;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.World.Proxy;

public class CulTrialProxy : SceneProxy, IProxyPrepare, IEnemyGroupBattleWaveProxy, IDungeonProxy
{
	private bool m_IsInCulTrial;

	private bool m_IsInfinityTrial;

	private DungeonAOIRangeGetter m_DungeonAOIRangeGetter = new DungeonAOIRangeGetter();

	protected override void AddComponents()
	{
		AddComponent<EnemyWavePreloadSPC>();
	}

	protected override void OnStart()
	{
		AzurWorld.culTrialMgr.EnterCulTrial();
		AzurWorld.culTrialMgr.CheckReconnect();
		AzurWorld.scenarioManager?.EndlessTrial?.TryShowFormationPageOnEnter();
	}

	protected override void OnDispose(VarList varList)
	{
		m_IsInCulTrial = false;
		m_IsInfinityTrial = false;
		AzurWorld.culTrialMgr.ExitCulTrial(varList.GetInt(0));
		AzurWorld.AOI.RangeGetter = null;
	}

	public void PrepareProxy()
	{
		EnemyWavePreloadSPC component = GetComponent<EnemyWavePreloadSPC>();
		if (component != null)
		{
			if (ProxyHelper.ShouldUseDungeonParam(GetDungeonId()))
			{
				m_DungeonAOIRangeGetter.InitDungeonParam();
				AzurWorld.AOI.RangeGetter = m_DungeonAOIRangeGetter;
			}
			if (AzurWorld.culTrialMgr.dungeonId > 0 && AzurWorld.culTrialMgr.IsInCulTrial)
			{
				m_IsInCulTrial = true;
				m_IsInfinityTrial = AzurWorld.culTrialMgr.CheckInfinity();
				component.StartPreload(EWaveDataSource.CulTrialWave, AzurWorld.culTrialMgr.waves);
			}
		}
	}

	public bool ProxyPrepared()
	{
		return true;
	}

	public float GetPrepareProgress()
	{
		return 1f;
	}

	public void EnsureEnemyGroupBattleWaveComponent(bool waveMode)
	{
		if (AzurWorld.culTrialMgr.IsInCulTrial)
		{
			AzurWorld.culTrialMgr.EnsureEnemyGroupBattleWaveComponent(waveMode);
		}
	}

	public int GetDungeonId()
	{
		return AzurWorld.culTrialMgr.dungeonId;
	}

	public void UpdateBlackboardValue(VarList data)
	{
		AzurWorld.culTrialMgr.DispatchEvent(ECulTrialEvent.CulTrialRefreshBlackboard, data);
	}
}
