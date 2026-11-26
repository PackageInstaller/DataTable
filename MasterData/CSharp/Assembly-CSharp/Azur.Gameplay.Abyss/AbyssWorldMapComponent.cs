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

namespace Azur.Gameplay.Abyss;

public class AbyssWorldMapComponent : AzurUnitComponent
{
	private readonly List<int> m_CreateWorldObjectIds = new List<int>();

	private readonly List<int> m_CompleteIdList = new List<int>();

	private readonly List<int> m_CleanEntityIds = new List<int>();

	private AbyssManager m_AbyssMgr => AzurWorld.abyssMgr;

	private AbyssLevelUnit m_AbyssLevelUnit => m_Target as AbyssLevelUnit;

	private int m_graphOwnerRid => m_AbyssLevelUnit.abyssLevelData.graphOwnerRid;

	private int m_dungeonId => m_AbyssLevelUnit.abyssLevelData.dungeonId;

	private int m_worldId => AzurWorld.Instance.CurWorldId;

	protected override void OnCreate()
	{
		m_AbyssMgr.RegisterEvent(EAbyssEvent.AbyssGraphLoadEnd, OnAbyssGraphLoadEnd);
		m_AbyssMgr.RegisterEvent(EAbyssEvent.AbyssLeaveBattle, OnAbyssLeaveBattle);
		m_AbyssMgr.RegisterEvent(EAbyssEvent.AbyssWorldMapClean, OnAbyssWorldMapClean);
		EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.ServerDataSync, OnServerDataSync);
		EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.ServerWorldUnitAppear, OnServerWorldUnitAppear);
	}

	protected override void OnDispose()
	{
		m_AbyssMgr.UnregisterEvent(EAbyssEvent.AbyssGraphLoadEnd, OnAbyssGraphLoadEnd);
		m_AbyssMgr.UnregisterEvent(EAbyssEvent.AbyssLeaveBattle, OnAbyssLeaveBattle);
		m_AbyssMgr.UnregisterEvent(EAbyssEvent.AbyssWorldMapClean, OnAbyssWorldMapClean);
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.ServerDataSync, OnServerDataSync);
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.ServerWorldUnitAppear, OnServerWorldUnitAppear);
		m_CreateWorldObjectIds.Clear();
		m_CompleteIdList.Clear();
	}

	private void OnAbyssGraphLoadEnd(EAbyssEvent ev, VarList data)
	{
		AzurWorld.GraphOwnerMgr.UnRegisterGraphEvent(m_graphOwnerRid, EGraphSendEventType.CreateWorldMapObjects, OnCreateWorldMapByTags);
		AzurWorld.GraphOwnerMgr.RegisterGraphEvent(m_graphOwnerRid, EGraphSendEventType.CreateWorldMapObjects, OnCreateWorldMapByTags);
	}

	private void OnAbyssLeaveBattle(EAbyssEvent ev, VarList data)
	{
		if (m_CreateWorldObjectIds == null || m_CreateWorldObjectIds.Count == 0)
		{
			return;
		}
		for (int i = 0; i < m_CreateWorldObjectIds.Count; i++)
		{
			int num = m_CreateWorldObjectIds.get_Item(i);
			if (!m_CompleteIdList.Contains(num))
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

	private void OnAbyssWorldMapClean(EAbyssEvent ev, VarList data)
	{
		CleanCreatedWorldObjects();
	}

	private void OnCreateWorldMapByTags(EGraphSendEventType type, VarList args)
	{
		List<int> tags = args.GetObject(0) as List<int>;
		CreateWorldMapByTag(tags);
	}

	private void OnServerDataSync(EWorldObjectEvent id, VarList args)
	{
		int num = args.GetInt(0);
		ObjectServerData serverData = AzurWorld.service.map.GetServerData(num);
		if (serverData != null && serverData.complete)
		{
			TDWorldmap data = TDWorldmapTable.GetData(num, m_worldId);
			if (!(data == null) && data.spawnerId != 0 && !m_CompleteIdList.Contains(num))
			{
				m_CompleteIdList.Add(num);
				AzurWorld.GraphOwnerMgr.GraphDispatch(m_graphOwnerRid, EGraphSendEventType.WorldObjectDie, VarList.Get() < num < m_worldId);
			}
		}
	}

	private void OnServerWorldUnitAppear(EWorldObjectEvent id, VarList args)
	{
		int num = args.GetInt(0);
		ObjectServerData serverData = AzurWorld.service.map.GetServerData(num);
		if (serverData != null && !serverData.complete)
		{
			TDWorldmap data = TDWorldmapTable.GetData(num, m_worldId);
			if (!(data == null) && data.spawnerId != 0 && !m_CreateWorldObjectIds.Contains(num))
			{
				m_CompleteIdList.Contains(num);
				m_CreateWorldObjectIds.Add(num);
				(AzurWorld.proxyCenter.curProxy?.GetComponent<EnemyWavePreloadSPC>())?.TryPromoteToNextByMap(num);
				AzurWorld.visbleMgr.SetWorldObjectVisible(show: true, num, EEntityHideSource.DungeonPreloadHide);
				NotifyWorldMapCreated(num);
			}
		}
	}

	private void CleanCreatedWorldObjects()
	{
		if (m_CreateWorldObjectIds.Count != 0)
		{
			m_CleanEntityIds.Clear();
			int count = m_CreateWorldObjectIds.Count;
			for (int i = 0; i < count; i++)
			{
				int objId = m_CreateWorldObjectIds.get_Item(i);
				CollectEnemyGroupEntityIds(objId);
				AzurWorld.service.map.MarkObjectActiveState(objId, isActive: false, immediately: true);
			}
			for (int j = 0; j < m_CleanEntityIds.Count; j++)
			{
				EntityManager.RemoveImmediateEntityWithEntityId(m_CleanEntityIds.get_Item(j));
			}
			m_CleanEntityIds.Clear();
			m_CreateWorldObjectIds.Clear();
		}
	}

	private void CollectEnemyGroupEntityIds(int objId)
	{
		EnemyGroupUnit enemyGroupUnit = (AzurWorld.WorldMapMgr?.GetWorldMapUnit<WorldEnemyGroup>(objId))?.Group;
		if (enemyGroupUnit == null)
		{
			return;
		}
		List<EnemyUnit> enemyUnitList = enemyGroupUnit.GetEnemyUnitList();
		if (enemyUnitList == null)
		{
			return;
		}
		for (int i = 0; i < enemyUnitList.Count; i++)
		{
			int num = enemyUnitList.get_Item(i)?.EntityID ?? 0;
			if (num != 0 && !m_CleanEntityIds.Contains(num))
			{
				m_CleanEntityIds.Add(num);
			}
		}
	}

	private bool CreateWorldMapByTag(List<int> tags)
	{
		foreach (int tag in tags)
		{
			List<TDWorldmap> allDataByTagId = TDWorldmapTable.GetAllDataByTagId(m_worldId, tag);
			if (allDataByTagId != null)
			{
				foreach (TDWorldmap item in allDataByTagId)
				{
					if (!CreateWorldObject(item))
					{
						return false;
					}
				}
			}
			else
			{
				MJLog.LogError("tag:{0}在{1}场景下配置为空，策划检查下配置", tag, m_worldId, ELogModule.Abyss);
			}
		}
		return true;
	}

	public bool CreateWorldObject(TDWorldmap worldMap)
	{
		int id = worldMap.id;
		if (m_CreateWorldObjectIds.Contains(id))
		{
			return true;
		}
		if (worldMap.spawnerId == 0)
		{
			MJLog.LogError("[大世界对象组件][大世界物件：{0}创建失败][不存在对应worldMap配置或者spawnerId为0]", id, ELogModule.Abyss);
			return false;
		}
		if (TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(worldMap.spawnerId) == null)
		{
			MJLog.LogError("[大世界对象组件][大世界物件：{0}创建失败][不存在对应spawnerId配置{1}]", id, worldMap.spawnerId, ELogModule.Abyss);
			return false;
		}
		AzurWorld.visbleMgr.SetWorldObjectVisible(show: true, id, EEntityHideSource.DungeonPreloadHide);
		AzurWorld.service.map.MarkObjectActiveState(id, isActive: true);
		m_CreateWorldObjectIds.Add(id);
		NotifyWorldMapCreated(id);
		return true;
	}

	private void NotifyWorldMapCreated(int worldMapId)
	{
		m_AbyssMgr.DispatchEvent(EAbyssEvent.AbyssWorldMapCreated, VarList.Get() < worldMapId);
	}
}
