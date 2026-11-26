using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Flows;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using UnityEngine;

namespace Azur.Gameplay.World.Proxy;

public class DungeonPreloadSPC : SProxyComponent
{
	private HashSet<int> m_WorldMapSet = new HashSet<int>();

	private HashSet<int> m_LoadingEndSet = new HashSet<int>();

	private Dictionary<int, EnemyGroupUnit> m_SubscribedUnits = new Dictionary<int, EnemyGroupUnit>();

	private bool m_IsDone;

	private const float MAX_LOADING_TIME = 6f;

	private float m_StartPreloadTime = -1f;

	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
		OnReset();
		foreach (int item in m_WorldMapSet)
		{
			AzurWorld.visbleMgr.SetWorldObjectVisible(show: true, item, EEntityHideSource.DungeonPreloadHide);
		}
	}

	private void OnReset()
	{
		foreach (KeyValuePair<int, EnemyGroupUnit> subscribedUnit in m_SubscribedUnits)
		{
			if (subscribedUnit.Value != null)
			{
				subscribedUnit.Value.EventOnAllEnemyCreated.Remove(OnEnemyEntityCreated);
				subscribedUnit.Value.EventOnAllEnemyRemoved.Remove(OnEnemyEntityRemoved);
			}
		}
		m_WorldMapSet.Clear();
		m_LoadingEndSet.Clear();
		m_SubscribedUnits.Clear();
		m_IsDone = false;
		m_StartPreloadTime = -1f;
	}

	public void StartPreload()
	{
		OnReset();
		m_StartPreloadTime = Time.time;
		PreloadWorldMap();
	}

	private void OnAOIUpdateStart(EGameFlowEvent id, VarList args)
	{
		PreloadWorldMap();
	}

	private void PreloadWorldMap()
	{
		if (!Macro.DUNGEON_PRELOAD)
		{
			return;
		}
		int cityId = ((targetProxy == null || targetProxy.worldId == 0) ? AzurWorld.Instance.CurWorldId : targetProxy.worldId);
		foreach (int item in TDWorldmapTable.GetWorldMapsByCityId(cityId))
		{
			if (m_WorldMapSet.Contains(item) || AzurWorld.WorldMapMgr.GetWorldMapUnit(item) != null)
			{
				continue;
			}
			TDWorldmap data = TDWorldmapTable.GetData(item, cityId);
			if (data == null)
			{
				continue;
			}
			TDWorldSpawner data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnerId);
			if (data2 == null || data.spawnerId == 99901 || (data2.ObjectType != EWorldObjectType.FixedEnemies && data2.ObjectType != EWorldObjectType.AffixBoss && data2.ObjectType != EWorldObjectType.RandomEnemies))
			{
				continue;
			}
			AzurWorld.visbleMgr.SetWorldObjectVisible(show: false, item, EEntityHideSource.DungeonPreloadHide);
			AzurWorld.service.map.MarkObjectActiveState(item, isActive: true);
			EnemyGroupUnit enemyGroupUnit = AzurWorld.EnemyGroupMgr.GetEnemyGroupUnit(FightObjType.FOMonster, item);
			if (enemyGroupUnit != null)
			{
				m_WorldMapSet.Add(item);
				if (m_SubscribedUnits.TryGetValue(item, out var value) && value != null)
				{
					value.EventOnAllEnemyCreated.Remove(OnEnemyEntityCreated);
					value.EventOnAllEnemyRemoved.Remove(OnEnemyEntityRemoved);
				}
				enemyGroupUnit.EventOnAllEnemyCreated.Add(OnEnemyEntityCreated);
				enemyGroupUnit.EventOnAllEnemyRemoved.Add(OnEnemyEntityRemoved);
				m_SubscribedUnits.set_Item(item, enemyGroupUnit);
				if (enemyGroupUnit.IsAllEnemyEntityCreated())
				{
					OnEnemyEntityCreated(enemyGroupUnit);
				}
			}
		}
	}

	private void OnEnemyEntityCreated(EnemyGroupUnit unit)
	{
		if (m_WorldMapSet.Contains(unit.ObjID) && !m_LoadingEndSet.Contains(unit.ObjID))
		{
			m_LoadingEndSet.Add(unit.ObjID);
			m_IsDone = m_WorldMapSet.Count > 0 && IsAllLoaded(m_WorldMapSet, m_LoadingEndSet);
			unit.EventOnAllEnemyCreated.Remove(OnEnemyEntityCreated);
			unit.EventOnAllEnemyRemoved.Remove(OnEnemyEntityRemoved);
			m_SubscribedUnits.Remove(unit.ObjID);
		}
	}

	private void OnEnemyEntityRemoved(EnemyGroupUnit unit)
	{
		if (m_WorldMapSet.Contains(unit.ObjID) && !m_LoadingEndSet.Contains(unit.ObjID))
		{
			m_LoadingEndSet.Add(unit.ObjID);
			m_IsDone = m_WorldMapSet.Count > 0 && IsAllLoaded(m_WorldMapSet, m_LoadingEndSet);
			unit.EventOnAllEnemyCreated.Remove(OnEnemyEntityCreated);
			unit.EventOnAllEnemyRemoved.Remove(OnEnemyEntityRemoved);
			m_SubscribedUnits.Remove(unit.ObjID);
		}
	}

	public bool IsLoadDone()
	{
		if (!Macro.DUNGEON_PRELOAD)
		{
			return true;
		}
		if (m_WorldMapSet.Count == 0)
		{
			return true;
		}
		if (AzurWorld.DungeonMgr != null && AzurWorld.DungeonMgr.IsInDungeonTask() && m_StartPreloadTime >= 0f && Time.time - m_StartPreloadTime >= 6f)
		{
			return true;
		}
		return m_IsDone;
	}

	public float GetProgress()
	{
		if (!Macro.DUNGEON_PRELOAD)
		{
			return 1f;
		}
		if (m_WorldMapSet.Count == 0)
		{
			return 1f;
		}
		return (float)m_LoadingEndSet.Count / (float)m_WorldMapSet.Count;
	}

	private static bool IsAllLoaded(HashSet<int> required, HashSet<int> loaded)
	{
		foreach (int item in required)
		{
			if (!loaded.Contains(item))
			{
				return false;
			}
		}
		return true;
	}
}
