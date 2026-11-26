using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.World.Proxy;
using Azur.Gameplay.World.Service.Map;
using Azur.Gameplay.WorldGraph;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;

namespace Azur.Gameplay.CulTrial;

public class CulTrialInfinityWorldMapComponent : AzurUnitComponent
{
	private int m_CurWaveIndex;

	private int m_DifficultyFactorInt;

	private int m_TotalWaveCount;

	private readonly HashSet<int> m_CompleteIdDict = new HashSet<int>();

	private readonly HashSet<int> m_CreatedWorldObjectIds = new HashSet<int>();

	private CulTrialManager m_CulTrialMgr => AzurWorld.culTrialMgr;

	private CulTrialLevelUnit m_CulTrialLevelUnit => m_Target as CulTrialLevelUnit;

	private int m_graphOwnerRid => m_CulTrialLevelUnit.culTrialLevelData.graphOwnerRid;

	private int m_worldId => AzurWorld.Instance.CurWorldId;

	protected override void OnCreate()
	{
		m_CulTrialLevelUnit.EnsureEnemyGroupBattleWaveComponent(waveMode: true);
		m_CulTrialMgr.RegisterEvent(ECulTrialEvent.CulTrialCreateWorldMapByTags, OnCreateWorldMapByTagsEvent);
		m_CulTrialMgr.RegisterEvent(ECulTrialEvent.CulTrialSetDifficultyFactor, OnSetDifficultyFactor);
		m_CulTrialMgr.RegisterEvent(ECulTrialEvent.CulTrialLeaveBattle, OnCulTrialLeaveBattle);
		EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.ServerDataSync, OnServerDataSync);
	}

	protected override void OnDispose()
	{
		m_CulTrialMgr.UnregisterEvent(ECulTrialEvent.CulTrialCreateWorldMapByTags, OnCreateWorldMapByTagsEvent);
		m_CulTrialMgr.UnregisterEvent(ECulTrialEvent.CulTrialSetDifficultyFactor, OnSetDifficultyFactor);
		m_CulTrialMgr.UnregisterEvent(ECulTrialEvent.CulTrialLeaveBattle, OnCulTrialLeaveBattle);
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.ServerDataSync, OnServerDataSync);
		foreach (int createdWorldObjectId in m_CreatedWorldObjectIds)
		{
			AzurWorld.service.map.MarkObjectActiveState(createdWorldObjectId, isActive: false, immediately: true);
		}
		m_CompleteIdDict.Clear();
		m_CreatedWorldObjectIds.Clear();
		m_CurWaveIndex = 0;
		m_DifficultyFactorInt = 0;
		m_TotalWaveCount = 0;
	}

	private void OnSetDifficultyFactor(ECulTrialEvent ev, VarList args)
	{
		int.TryParse(args.GetString(0), out m_DifficultyFactorInt);
		m_TotalWaveCount = args.GetInt(1);
	}

	private void OnCulTrialLeaveBattle(ECulTrialEvent ev, VarList args)
	{
		if (m_CreatedWorldObjectIds == null || m_CreatedWorldObjectIds.Count == 0)
		{
			return;
		}
		foreach (int createdWorldObjectId in m_CreatedWorldObjectIds)
		{
			if (!m_CompleteIdDict.Contains(createdWorldObjectId))
			{
				WorldEnemyGroup worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit<WorldEnemyGroup>(createdWorldObjectId);
				if (worldMapUnit != null && worldMapUnit.Group != null)
				{
					worldMapUnit.Group.IsForbidEnterBattle = true;
					worldMapUnit.Group.CutOutBattle();
				}
			}
		}
	}

	private void OnCreateWorldMapByTagsEvent(ECulTrialEvent ev, VarList args)
	{
		uint num = args.GetUint(0);
		if (num != 0 && m_CurWaveIndex != num)
		{
			m_CurWaveIndex = (int)num;
			CreateWorldMapByTag(m_CurWaveIndex);
			AzurWorld.proxyCenter.curProxy.GetComponent<EnemyWavePreloadSPC>()?.PromoteToNextWave();
			AzurWorld.scenarioManager.Dispatch(EScenarioEvent.OnEndlessTrialWaveChange, VarList.Get() < m_CurWaveIndex);
		}
	}

	private void OnServerDataSync(EWorldObjectEvent id, VarList args)
	{
		int num = args.GetInt(0);
		ObjectServerData serverData = AzurWorld.service.map.GetServerData(num);
		if (serverData == null || !serverData.complete)
		{
			return;
		}
		TDWorldmap data = TDWorldmapTable.GetData(num, AzurWorld.Instance.CurWorldId);
		if (data == null)
		{
			return;
		}
		TDWorldSpawner data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnerId);
		if (data2 == null)
		{
			return;
		}
		EWorldObjectType objectType = (EWorldObjectType)data2.objectType;
		if ((objectType == EWorldObjectType.FixedEnemies || objectType == EWorldObjectType.AffixBoss || objectType == EWorldObjectType.RandomEnemies) && !m_CreatedWorldObjectIds.Contains(num) && !m_CompleteIdDict.Contains(num))
		{
			m_CompleteIdDict.Add(num);
			if (m_graphOwnerRid > 0)
			{
				AzurWorld.GraphOwnerMgr.GraphDispatch(m_graphOwnerRid, EGraphSendEventType.WorldObjectDie, VarList.Get() < num < m_worldId);
			}
		}
	}

	private void CreateWorldMapByTag(int waveIndex)
	{
		int num = 0;
		num = ((!AzurWorld.scenarioManager.EndlessTrial.IsInTrial) ? AzurWorld.scenarioManager.RuntimeData.GetCurTrialID() : AzurWorld.scenarioManager.EndlessTrial.TrialId);
		TDGameEventsCulTrialWave config = TDBaseTable<TDGameEventsCulTrialWaveTable, TDGameEventsCulTrialWave, int>.GetInstance().GetConfig(num, waveIndex);
		if (config.worldMapId == null || config.worldMapId.Count == 0)
		{
			MJLog.LogError("trialId:{0} waveId:{1}配置的worldMapId为空，策划检查下配置", num, waveIndex, ELogModule.CulTrial);
			return;
		}
		foreach (int item in config.worldMapId)
		{
			TDWorldmap data = TDWorldmapTable.GetData(item, m_worldId);
			if (data == null)
			{
				MJLog.LogError("worldMapId:{0}在{1}场景下不存在，策划检查下配置", item, m_worldId, ELogModule.CulTrial);
			}
			else
			{
				CreateWorldObject(data);
			}
		}
	}

	private bool CreateWorldObject(TDWorldmap worldMap)
	{
		int id = worldMap.id;
		if (worldMap.spawnerId == 0)
		{
			MJLog.LogError("[养成试炼对象组件][大世界物件：{0}创建失败][spawnerId为0]", id, ELogModule.CulTrial);
			return false;
		}
		if (TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(worldMap.spawnerId) == null)
		{
			MJLog.LogError("[养成试炼对象组件][大世界物件：{0}创建失败][不存在spawnerId配置{1}]", id, worldMap.spawnerId, ELogModule.CulTrial);
			return false;
		}
		if (m_CreatedWorldObjectIds.Contains(id))
		{
			return false;
		}
		m_CreatedWorldObjectIds.Add(id);
		AzurWorld.service.map.MarkObjectActiveState(id, isActive: true);
		m_CulTrialMgr.DispatchEvent(ECulTrialEvent.CulTrialWorldMapCreated, VarList.Get() < id);
		return true;
	}

	public int GetCurrentWave()
	{
		return m_CurWaveIndex;
	}

	public int GetDifficultyFactor()
	{
		return m_DifficultyFactorInt;
	}
}
