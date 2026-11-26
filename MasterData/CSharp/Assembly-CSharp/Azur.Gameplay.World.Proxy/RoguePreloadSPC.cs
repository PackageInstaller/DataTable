using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using UnityEngine;

namespace Azur.Gameplay.World.Proxy;

public class RoguePreloadSPC : SProxyComponent
{
	private HashSet<int> m_WorldMapSet = new HashSet<int>();

	private HashSet<int> m_LoadingEndSet = new HashSet<int>();

	private Dictionary<int, EnemyGroupUnit> m_SubscribedUnits = new Dictionary<int, EnemyGroupUnit>();

	private HashSet<int> m_PlayableUnitSet = new HashSet<int>();

	private HashSet<int> m_PlayableUnitPreloadEndSet = new HashSet<int>();

	private Dictionary<int, PlayableUnit> m_PlayableUnits = new Dictionary<int, PlayableUnit>();

	private int m_PlayableUnitPreloadingCount;

	private bool m_IsWorldMapDone = true;

	private bool m_IsPlayableUnitDone = true;

	private const float MAX_LOADING_TIME = 20f;

	private float m_StartPreloadTime = -1f;

	private float m_OverTime = -1f;

	protected override void OnCreate()
	{
		EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.WorldUnitGameObjectChange, OnWorldObjChange);
	}

	protected override void OnDispose()
	{
		foreach (int item in m_WorldMapSet)
		{
			AzurWorld.visbleMgr.SetWorldObjectVisible(show: true, item, EEntityHideSource.DungeonPreloadHide);
		}
		OnReset();
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.WorldUnitGameObjectChange, OnWorldObjChange);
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
		m_PlayableUnitSet.Clear();
		m_PlayableUnitPreloadEndSet.Clear();
		m_PlayableUnits.Clear();
		m_PlayableUnitPreloadingCount = 0;
		m_IsWorldMapDone = true;
		m_IsPlayableUnitDone = true;
		m_StartPreloadTime = -1f;
		m_OverTime = -1f;
	}

	public void StartPreload()
	{
		if (Macro.DUNGEON_PRELOAD)
		{
			OnReset();
			m_StartPreloadTime = Time.time;
			m_OverTime = m_StartPreloadTime + 20f;
			PreloadWorldMap();
			PreloadPlayableUnits();
		}
	}

	private void PreloadWorldMap()
	{
		int curWorldId = AzurWorld.Instance.CurWorldId;
		foreach (int item in TDWorldmapTable.GetWorldMapsByCityId(curWorldId))
		{
			if (m_WorldMapSet.Contains(item))
			{
				continue;
			}
			TDWorldmap data = TDWorldmapTable.GetData(item, curWorldId);
			if (data == null || data.spawnerId == 99901)
			{
				continue;
			}
			TDWorldSpawner data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnerId);
			if (data2 == null)
			{
				continue;
			}
			if (data2.ObjectType == EWorldObjectType.Playable)
			{
				AzurWorld.PlayableUnitMgr.CreateUnit(data.expandId, data.Position).SetIgnoreAoi(ignore: true);
				continue;
			}
			AzurWorld.visbleMgr.SetWorldObjectVisible(show: false, item, EEntityHideSource.DungeonPreloadHide);
			AzurWorld.service.map.MarkObjectActiveState(item, isActive: true);
			if (!data.referObject)
			{
				continue;
			}
			m_IsWorldMapDone = false;
			if (data2.ObjectType != EWorldObjectType.FixedEnemies && data2.ObjectType != EWorldObjectType.AffixBoss && data2.ObjectType != EWorldObjectType.RandomEnemies)
			{
				if (!m_WorldMapSet.Contains(item))
				{
					m_WorldMapSet.Add(item);
					AzurWorld.WorldMapMgr.GetWorldMapUnit(item);
				}
			}
			else
			{
				if (Macro.DUNGEON_WAVE_PRELOAD)
				{
					continue;
				}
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
	}

	private void PreloadPlayableUnits()
	{
		CheckAndPreloadNewPlayableUnits();
	}

	private void CheckAndPreloadNewPlayableUnits()
	{
	}

	private void OnEnemyEntityCreated(EnemyGroupUnit unit)
	{
		if (m_WorldMapSet.Contains(unit.ObjID) && !m_LoadingEndSet.Contains(unit.ObjID))
		{
			m_LoadingEndSet.Add(unit.ObjID);
			m_IsWorldMapDone = m_WorldMapSet.Count > 0 && IsAllLoaded(m_WorldMapSet, m_LoadingEndSet);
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
			m_IsWorldMapDone = m_WorldMapSet.Count > 0 && IsAllLoaded(m_WorldMapSet, m_LoadingEndSet);
			unit.EventOnAllEnemyCreated.Remove(OnEnemyEntityCreated);
			unit.EventOnAllEnemyRemoved.Remove(OnEnemyEntityRemoved);
			m_SubscribedUnits.Remove(unit.ObjID);
		}
	}

	private void OnPlayableUnitPreloadCallback()
	{
		if (m_PlayableUnitPreloadingCount > 0)
		{
			m_PlayableUnitPreloadingCount--;
		}
		if (m_PlayableUnitPreloadingCount != 0 || m_PlayableUnitSet.Count <= 0)
		{
			return;
		}
		foreach (int item in m_PlayableUnitSet)
		{
			if (!m_PlayableUnitPreloadEndSet.Contains(item))
			{
				m_PlayableUnitPreloadEndSet.Add(item);
			}
		}
		m_IsPlayableUnitDone = true;
	}

	public bool IsLoadDone()
	{
		if (!Macro.DUNGEON_PRELOAD)
		{
			return true;
		}
		CheckAndPreloadNewPlayableUnits();
		if (m_WorldMapSet.Count == 0 && m_PlayableUnitSet.Count == 0)
		{
			return true;
		}
		if (m_IsWorldMapDone)
		{
			return m_IsPlayableUnitDone;
		}
		return false;
	}

	public float GetProgress()
	{
		if (!Macro.DUNGEON_PRELOAD)
		{
			return 1f;
		}
		int num = m_WorldMapSet.Count + m_PlayableUnitSet.Count;
		if (num == 0)
		{
			return 1f;
		}
		return (float)(m_LoadingEndSet.Count + m_PlayableUnitPreloadEndSet.Count) / (float)num;
	}

	private void OnWorldObjChange(EWorldObjectEvent id, VarList args)
	{
		if (Macro.DUNGEON_PRELOAD)
		{
			args.GetUlong(0);
			int num = args.GetInt(1);
			if (args.GetBool(2) && m_WorldMapSet.Contains(num) && !m_SubscribedUnits.ContainsKey(num) && !m_LoadingEndSet.Contains(num))
			{
				m_LoadingEndSet.Add(num);
				m_IsWorldMapDone = m_WorldMapSet.Count > 0 && IsAllLoaded(m_WorldMapSet, m_LoadingEndSet);
			}
		}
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
