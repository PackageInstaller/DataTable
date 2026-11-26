using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.EMP;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.World.Proxy;

public class EMPPreloadSPC : SProxyComponent
{
	private HashSet<int> m_WorldMapSet = new HashSet<int>();

	private HashSet<int> m_LoadingEndSet = new HashSet<int>();

	private Dictionary<int, EMPUnit> m_SubscribedUnits = new Dictionary<int, EMPUnit>();

	private bool m_IsDone;

	private const float MAX_LOADING_TIME = 6f;

	private float m_StartPreloadTime = -1f;

	private int m_EMPEntityCount;

	private int m_EMPEntityLoaded;

	protected override void OnCreate()
	{
		EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.EMPActionEntityPreloadStart, OnEMPActionEntityPreloadStart);
		EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.EMPActionEntityPreloadFinish, OnEMPActionEntityPreloadFinish);
	}

	protected override void OnDispose()
	{
		OnReset();
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.EMPActionEntityPreloadStart, OnEMPActionEntityPreloadStart);
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.EMPActionEntityPreloadFinish, OnEMPActionEntityPreloadFinish);
		foreach (int item in m_WorldMapSet)
		{
			AzurWorld.visbleMgr.SetWorldObjectVisible(show: true, item, EEntityHideSource.DungeonPreloadHide);
		}
	}

	private void OnReset()
	{
		foreach (KeyValuePair<int, EMPUnit> subscribedUnit in m_SubscribedUnits)
		{
			if (subscribedUnit.Value != null)
			{
				EMPUnit value = subscribedUnit.Value;
				value.EventOnEMPCreated = (Action<EMPUnit>)Delegate.Remove(value.EventOnEMPCreated, new Action<EMPUnit>(OnEMPCreated));
			}
		}
		m_WorldMapSet.Clear();
		m_LoadingEndSet.Clear();
		m_SubscribedUnits.Clear();
		m_IsDone = false;
		m_StartPreloadTime = -1f;
		m_EMPEntityCount = 0;
		m_EMPEntityLoaded = 0;
	}

	public void StartPreload()
	{
		OnReset();
		m_StartPreloadTime = Time.time;
		PreloadWorldMap();
	}

	private void PreloadWorldMap()
	{
		int curWorldId = AzurWorld.Instance.CurWorldId;
		AzurWorld.EMPMgr.BeforePreloadSceneEMP(curWorldId);
		foreach (int item in TDWorldmapTable.GetWorldMapsByCityId(curWorldId))
		{
			if (m_WorldMapSet.Contains(item) || AzurWorld.WorldMapMgr.GetWorldMapUnit(item) != null)
			{
				continue;
			}
			TDWorldmap data = TDWorldmapTable.GetData(item, curWorldId);
			if (data == null)
			{
				continue;
			}
			TDWorldSpawner data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnerId);
			if (data2 == null || data.spawnerId == 99901 || data2.ObjectType != EWorldObjectType.EMP)
			{
				continue;
			}
			AzurWorld.visbleMgr.SetWorldObjectVisible(show: false, item, EEntityHideSource.DungeonPreloadHide);
			AzurWorld.service.map.MarkObjectActiveState(item, isActive: true);
			int expandId = data.expandId;
			EMPUnit eMPUnit = AzurWorld.EMPMgr.GetEMPUnit(expandId);
			if (eMPUnit != null)
			{
				m_WorldMapSet.Add(item);
				if (m_SubscribedUnits.TryGetValue(item, out var value) && value != null)
				{
					EMPUnit eMPUnit2 = value;
					eMPUnit2.EventOnEMPCreated = (Action<EMPUnit>)Delegate.Remove(eMPUnit2.EventOnEMPCreated, new Action<EMPUnit>(OnEMPCreated));
				}
				eMPUnit.EventOnEMPCreated = (Action<EMPUnit>)Delegate.Remove(eMPUnit.EventOnEMPCreated, new Action<EMPUnit>(OnEMPCreated));
				eMPUnit.EventOnEMPCreated = (Action<EMPUnit>)Delegate.Combine(eMPUnit.EventOnEMPCreated, new Action<EMPUnit>(OnEMPCreated));
				m_SubscribedUnits.set_Item(item, eMPUnit);
				if (eMPUnit.IsPlayAssetLoaded())
				{
					OnEMPCreated(eMPUnit);
				}
				else
				{
					eMPUnit.CalcImmediately();
				}
			}
		}
		AzurWorld.EMPMgr.AfterPreloadSceneEMP(curWorldId);
	}

	private void OnEMPCreated(EMPUnit unit)
	{
		if (m_WorldMapSet.Contains(unit.WorldMapId) && !m_LoadingEndSet.Contains(unit.WorldMapId))
		{
			m_LoadingEndSet.Add(unit.WorldMapId);
			m_IsDone = m_WorldMapSet.Count > 0 && IsAllLoaded(m_WorldMapSet, m_LoadingEndSet);
			unit.EventOnEMPCreated = (Action<EMPUnit>)Delegate.Remove(unit.EventOnEMPCreated, new Action<EMPUnit>(OnEMPCreated));
			m_SubscribedUnits.Remove(unit.WorldMapId);
			unit.PreloadAction();
		}
	}

	private void OnEMPActionEntityPreloadStart(EWorldObjectEvent id, VarList args)
	{
		m_EMPEntityCount++;
	}

	private void OnEMPActionEntityPreloadFinish(EWorldObjectEvent id, VarList args)
	{
		m_EMPEntityLoaded++;
	}

	public bool IsLoadDone()
	{
		if (m_StartPreloadTime >= 0f && Time.time - m_StartPreloadTime >= 6f)
		{
			return true;
		}
		if (m_WorldMapSet.Count == 0)
		{
			return true;
		}
		if (m_EMPEntityCount == 0)
		{
			return m_IsDone;
		}
		if (m_IsDone)
		{
			return m_EMPEntityLoaded == m_EMPEntityCount;
		}
		return false;
	}

	public float GetProgress()
	{
		if (m_WorldMapSet.Count == 0)
		{
			return 1f;
		}
		if (m_LoadingEndSet.Count < m_WorldMapSet.Count)
		{
			return (float)m_LoadingEndSet.Count / (float)m_WorldMapSet.Count / 2f;
		}
		if (m_EMPEntityCount == 0)
		{
			return 1f;
		}
		return 0.5f + (float)m_EMPEntityLoaded / (float)m_EMPEntityCount / 2f;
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
