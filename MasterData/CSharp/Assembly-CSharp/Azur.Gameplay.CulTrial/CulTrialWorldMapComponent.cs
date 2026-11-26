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
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Scenario;

namespace Azur.Gameplay.CulTrial;

public class CulTrialWorldMapComponent : AzurUnitComponent
{
	private readonly List<int> m_CreateWorldObjectIds = new List<int>();

	private readonly HashSet<int> m_CompleteIdDict = new HashSet<int>();

	private int m_CurWaveIndex;

	private int m_DifficultyFactorInt;

	private int m_TotalWaveCount;

	private CulTrialManager m_CulTrialMgr => AzurWorld.culTrialMgr;

	private CulTrialLevelUnit m_CulTrialLevelUnit => m_Target as CulTrialLevelUnit;

	private int m_graphOwnerRid => m_CulTrialLevelUnit.culTrialLevelData.graphOwnerRid;

	private int m_worldId => AzurWorld.Instance.CurWorldId;

	protected override void OnCreate()
	{
		if (m_CulTrialLevelUnit.CheckInfinity())
		{
			m_CulTrialLevelUnit.EnsureEnemyGroupBattleWaveComponent(waveMode: true);
		}
		m_CulTrialMgr.RegisterEvent(ECulTrialEvent.CulTrialGraphLoadEnd, OnCulTrialGraphLoadEnd);
		m_CulTrialMgr.RegisterEvent(ECulTrialEvent.CulTrialCreateWorldMapByTags, OnCreateWorldMapByTagsEvent);
		m_CulTrialMgr.RegisterEvent(ECulTrialEvent.CulTrialSetDifficultyFactor, OnSetDifficultyFactor);
		m_CulTrialMgr.RegisterEvent(ECulTrialEvent.CulTrialLeaveBattle, OnCulTrialLeaveBattle);
		m_CulTrialMgr.RegisterEvent(ECulTrialEvent.CulTrialReconnect, OnCulTrialReconnect);
		EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.ServerDataSync, OnServerDataSync);
	}

	protected override void OnDispose()
	{
		m_CulTrialMgr.UnregisterEvent(ECulTrialEvent.CulTrialGraphLoadEnd, OnCulTrialGraphLoadEnd);
		m_CulTrialMgr.UnregisterEvent(ECulTrialEvent.CulTrialCreateWorldMapByTags, OnCreateWorldMapByTagsEvent);
		m_CulTrialMgr.UnregisterEvent(ECulTrialEvent.CulTrialSetDifficultyFactor, OnSetDifficultyFactor);
		m_CulTrialMgr.UnregisterEvent(ECulTrialEvent.CulTrialLeaveBattle, OnCulTrialLeaveBattle);
		m_CulTrialMgr.UnregisterEvent(ECulTrialEvent.CulTrialReconnect, OnCulTrialReconnect);
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.ServerDataSync, OnServerDataSync);
		for (int i = 0; i < m_CreateWorldObjectIds.Count; i++)
		{
			AzurWorld.service.map.MarkObjectActiveState(m_CreateWorldObjectIds.get_Item(i), isActive: false, immediately: true);
		}
		m_CreateWorldObjectIds.Clear();
		m_CompleteIdDict.Clear();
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
		if (m_CreateWorldObjectIds == null || m_CreateWorldObjectIds.Count == 0)
		{
			return;
		}
		for (int i = 0; i < m_CreateWorldObjectIds.Count; i++)
		{
			int num = m_CreateWorldObjectIds.get_Item(i);
			if (!m_CompleteIdDict.Contains(num))
			{
				WorldEnemyGroup worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit<WorldEnemyGroup>(num);
				if (worldMapUnit != null && worldMapUnit.Group != null)
				{
					worldMapUnit.Group.IsForbidEnterBattle = true;
					worldMapUnit.Group.CutOutBattle();
				}
			}
		}
	}

	private void OnCulTrialReconnect(ECulTrialEvent ev, VarList args)
	{
		if (m_CurWaveIndex > 0)
		{
			m_CreateWorldObjectIds.Clear();
			CreateWorldMapByTag(m_CurWaveIndex);
		}
	}

	private void OnCreateWorldMapByTagsEvent(ECulTrialEvent ev, VarList args)
	{
		uint num = args.GetUint(0);
		if (num == 0 || m_CurWaveIndex == num)
		{
			return;
		}
		m_CurWaveIndex = (int)num;
		if (m_worldId <= 0)
		{
			return;
		}
		SceneProxy curProxy = AzurWorld.proxyCenter.curProxy;
		if (curProxy != null && curProxy.proxyType == EWorldType.CulTrial)
		{
			CreateWorldMapByTag(m_CurWaveIndex);
			AzurWorld.proxyCenter.curProxy.GetComponent<EnemyWavePreloadSPC>()?.PromoteToNextWave();
			if (m_CulTrialLevelUnit.CheckInfinity())
			{
				AzurWorld.scenarioManager.Dispatch(EScenarioEvent.OnEndlessTrialWaveChange, VarList.Get() < m_CurWaveIndex);
			}
		}
	}

	private void OnCulTrialGraphLoadEnd(ECulTrialEvent ev, VarList data)
	{
		AzurWorld.GraphOwnerMgr.UnRegisterGraphEvent(m_graphOwnerRid, EGraphSendEventType.CreateWorldMapObjects, OnCreateWorldMapByTags);
		AzurWorld.GraphOwnerMgr.RegisterGraphEvent(m_graphOwnerRid, EGraphSendEventType.CreateWorldMapObjects, OnCreateWorldMapByTags);
	}

	private void OnCreateWorldMapByTags(EGraphSendEventType type, VarList args)
	{
		if (args.GetObject(0) is List<int> { Count: not 0 } list)
		{
			CreateWorldMapByTag(list);
		}
	}

	private void OnServerDataSync(EWorldObjectEvent id, VarList args)
	{
		int num = args.GetInt(0);
		ObjectServerData serverData = AzurWorld.service.map.GetServerData(num);
		if (serverData != null && serverData.complete && m_CreateWorldObjectIds.Contains(num) && !m_CompleteIdDict.Contains(num))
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
		int trialId = m_CulTrialMgr.GetTrialId();
		TDGameEventsCulTrialWave config = TDBaseTable<TDGameEventsCulTrialWaveTable, TDGameEventsCulTrialWave, int>.GetInstance().GetConfig(trialId, waveIndex);
		if (config.worldMapId == null || config.worldMapId.Count == 0)
		{
			MJLog.LogError("trialId:{0} waveId:{1}配置的worldMapId为空，策划检查下配置", trialId, waveIndex, ELogModule.CulTrial);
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

	private void CreateWorldMapByTag(List<int> tags)
	{
		foreach (int tag in tags)
		{
			List<TDWorldmap> allDataByTagId = TDWorldmapTable.GetAllDataByTagId(m_worldId, tag);
			if (allDataByTagId == null)
			{
				MJLog.LogError("tag:{0}在{1}场景下配置为空，策划检查下配置", tag, m_worldId, ELogModule.CulTrial);
				continue;
			}
			foreach (TDWorldmap item in allDataByTagId)
			{
				CreateWorldObject(item);
			}
		}
	}

	public List<int> GetCreatedWorldMapIdsBySpawnerId(int spawnerId)
	{
		List<int> list = new List<int>();
		if (spawnerId == 0)
		{
			return list;
		}
		for (int i = 0; i < m_CreateWorldObjectIds.Count; i++)
		{
			int num = m_CreateWorldObjectIds.get_Item(i);
			TDWorldmap data = TDWorldmapTable.GetData(num, m_worldId);
			if (data != null && data.spawnerId == spawnerId)
			{
				list.Add(num);
			}
		}
		return list;
	}

	private bool CreateWorldObject(TDWorldmap worldMap)
	{
		int id = worldMap.id;
		if (m_CreateWorldObjectIds.Contains(id))
		{
			return true;
		}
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
		ObjectServerData serverData = AzurWorld.service.map.GetServerData(id);
		if (serverData != null && !serverData.active)
		{
			AzurWorld.service.map.RemoveObjectServerDataForReuse(id);
		}
		AzurWorld.visbleMgr.SetWorldObjectVisible(show: true, id, EEntityHideSource.DungeonPreloadHide);
		AzurWorld.service.map.MarkObjectActiveState(id, isActive: true);
		m_CreateWorldObjectIds.Add(id);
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
