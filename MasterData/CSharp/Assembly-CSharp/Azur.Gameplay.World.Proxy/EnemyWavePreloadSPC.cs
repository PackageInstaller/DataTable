using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Service.Map;
using Cysharp.Text;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using UnityEngine;

namespace Azur.Gameplay.World.Proxy;

public class EnemyWavePreloadSPC : SProxyComponent
{
	public List<EnemyWaveInfo> enemyWaveInfoList = new List<EnemyWaveInfo>();

	public int currentWaveIndex = -1;

	public bool enableMultiPlayerTrigger;

	private EWaveDataSource m_DataSource;

	private HashSet<int> m_HiddenSet = new HashSet<int>();

	private Dictionary<int, EnemyGroupUnit> m_SubscribedUnits = new Dictionary<int, EnemyGroupUnit>();

	private HashSet<int> m_LoadedMapIds = new HashSet<int>();

	private HashSet<int> m_FullyLoadedFiredWaves = new HashSet<int>();

	private bool m_HasPendingPromote;

	private Action m_PendingPromoteCallback;

	private List<int> m_DynamicMapIds = new List<int>();

	private bool m_DynamicPreloadActive;

	private bool m_DynamicShowOnLoaded;

	private Action m_DynamicOnLoaded;

	public event Action<int, EnemyWaveInfo> EventOnCurrentWaveFullyLoaded;

	protected override void OnCreate()
	{
		EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.WorldObjectPreloadUnhide, OnWorldObjectPreloadUnhide);
	}

	protected override void OnDispose()
	{
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.WorldObjectPreloadUnhide, OnWorldObjectPreloadUnhide);
		UnsubscribeAll();
		RestoreHiddenMaps(activatePreCreated: false);
		m_LoadedMapIds.Clear();
		m_FullyLoadedFiredWaves.Clear();
		EventOnCurrentWaveFullyLoaded = null;
		enemyWaveInfoList?.Clear();
		currentWaveIndex = -1;
		m_HasPendingPromote = false;
		m_PendingPromoteCallback = null;
		m_DynamicMapIds.Clear();
		m_DynamicPreloadActive = false;
		m_DynamicShowOnLoaded = false;
		m_DynamicOnLoaded = null;
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_DataSource == EWaveDataSource.WorldMap)
		{
			TrySkipServerCompletedWaves();
		}
		int num = currentWaveIndex + 1;
		if (num >= 0 && num < enemyWaveInfoList.Count)
		{
			EnemyWaveInfo enemyWaveInfo = enemyWaveInfoList.get_Item(num);
			if (enemyWaveInfo != null && enemyWaveInfo.state == EnemyWaveState.None && IsAnyPlayerInRange(enemyWaveInfo))
			{
				PreloadWave(enemyWaveInfo);
			}
		}
	}

	public void StartPreload(EWaveDataSource dataSource = EWaveDataSource.WorldMap, int startWaveId = 0)
	{
		m_DataSource = dataSource;
		switch (dataSource)
		{
		default:
			return;
		case EWaveDataSource.Disable:
			return;
		case EWaveDataSource.WorldMap:
			CollectWavesFromWorldMap();
			break;
		case EWaveDataSource.CulTrialWave:
			CollectWavesFromCulTrialWave();
			break;
		}
		enemyWaveInfoList.Sort((EnemyWaveInfo wave1, EnemyWaveInfo wave2) => wave1.waveId.CompareTo(wave2.waveId));
		if (startWaveId > 0)
		{
			AlignWaveProgressTo(startWaveId);
		}
		else if (dataSource == EWaveDataSource.WorldMap)
		{
			AlignWaveProgressByServerState();
		}
	}

	public static List<int> GetWorldMapIdsByCommonTags(List<int> commonTags)
	{
		List<int> list = new List<int>();
		if (commonTags == null || commonTags.Count == 0)
		{
			return list;
		}
		int curWorldId = AzurWorld.Instance.CurWorldId;
		IReadOnlyList<int> worldMapsByCityId = TDWorldmapTable.GetWorldMapsByCityId(curWorldId);
		if (worldMapsByCityId == null || worldMapsByCityId.Count == 0)
		{
			return list;
		}
		HashSet<int> hashSet = new HashSet<int>(commonTags);
		for (int i = 0; i < worldMapsByCityId.Count; i++)
		{
			int num = worldMapsByCityId.get_Item(i);
			TDWorldmap data = TDWorldmapTable.GetData(num, curWorldId);
			if (data == null)
			{
				continue;
			}
			List<int> commonTag = data.commonTag;
			if (commonTag == null || commonTag.Count == 0)
			{
				continue;
			}
			bool flag = false;
			for (int j = 0; j < commonTag.Count; j++)
			{
				if (hashSet.Contains(commonTag.get_Item(j)))
				{
					flag = true;
					break;
				}
			}
			if (flag && IsPreloadableEnemyMap(data))
			{
				list.Add(num);
			}
		}
		return list;
	}

	private static bool IsPreloadableEnemyMap(TDWorldmap worldMap)
	{
		if (worldMap.spawnerId == 99901)
		{
			return false;
		}
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(worldMap.spawnerId);
		if (data == null)
		{
			return false;
		}
		if (data.ObjectType != EWorldObjectType.FixedEnemies && data.ObjectType != EWorldObjectType.AffixBoss)
		{
			return data.ObjectType == EWorldObjectType.RandomEnemies;
		}
		return true;
	}

	private void CollectWavesFromWorldMap()
	{
		int curWorldId = AzurWorld.Instance.CurWorldId;
		IReadOnlyList<int> worldMapsByCityId = TDWorldmapTable.GetWorldMapsByCityId(curWorldId);
		if (worldMapsByCityId == null || worldMapsByCityId.Count == 0)
		{
			return;
		}
		float maxWalkSpeed = AzurWorld.playerMgr.myPlayerData.playerEntity.GetEntity<AliveEntity>().data.characterControlProperty.maxWalkSpeed;
		for (int i = 0; i < worldMapsByCityId.Count; i++)
		{
			int num = worldMapsByCityId.get_Item(i);
			TDWorldmap data = TDWorldmapTable.GetData(num, curWorldId);
			if (!(data == null) && IsPreloadableEnemyMap(data))
			{
				int mapWaveID = GetMapWaveID(data);
				EnemyWaveInfo enemyWaveInfo = FindWaveByWaveId(mapWaveID);
				if (enemyWaveInfo != null)
				{
					enemyWaveInfo.AddMapId(num);
					continue;
				}
				EnemyWaveInfo enemyWaveInfo2 = ClassManager.Get<EnemyWaveInfo>();
				enemyWaveInfo2.Init(mapWaveID, data.Position, num, maxWalkSpeed);
				enemyWaveInfoList.Add(enemyWaveInfo2);
			}
		}
	}

	private void CollectWavesFromCulTrialWave()
	{
		int trialId = ((!AzurWorld.scenarioManager.EndlessTrial.IsInTrial) ? AzurWorld.scenarioManager.RuntimeData.GetCurTrialID() : AzurWorld.scenarioManager.EndlessTrial.TrialId);
		List<TDGameEventsCulTrialWave> wavesByTrialId = TDBaseTable<TDGameEventsCulTrialWaveTable, TDGameEventsCulTrialWave, int>.GetInstance().GetWavesByTrialId(trialId);
		if (wavesByTrialId == null || wavesByTrialId.Count == 0)
		{
			return;
		}
		float maxWalkSpeed = AzurWorld.playerMgr.myPlayerData.playerEntity.GetEntity<AliveEntity>().data.characterControlProperty.maxWalkSpeed;
		for (int i = 0; i < wavesByTrialId.Count; i++)
		{
			TDGameEventsCulTrialWave tDGameEventsCulTrialWave = wavesByTrialId.get_Item(i);
			int waveId = tDGameEventsCulTrialWave.waveId;
			List<int> worldMapId = tDGameEventsCulTrialWave.worldMapId;
			if (worldMapId == null || worldMapId.Count == 0)
			{
				continue;
			}
			EnemyWaveInfo enemyWaveInfo = FindWaveByWaveId(waveId);
			for (int j = 0; j < worldMapId.Count; j++)
			{
				int num = worldMapId.get_Item(j);
				if (enemyWaveInfo != null)
				{
					enemyWaveInfo.AddMapId(num);
					continue;
				}
				TDWorldmap data = TDWorldmapTable.GetData(num, AzurWorld.Instance.CurWorldId);
				Vector3 position = ((data != null) ? data.Position : Vector3.zero);
				EnemyWaveInfo enemyWaveInfo2 = ClassManager.Get<EnemyWaveInfo>();
				enemyWaveInfo2.Init(waveId, position, num, maxWalkSpeed);
				enemyWaveInfoList.Add(enemyWaveInfo2);
				enemyWaveInfo = enemyWaveInfo2;
			}
		}
	}

	public void PromoteToNextWave(Action onPromoted = null)
	{
		int num = currentWaveIndex + 1;
		if (num < 0 || num >= enemyWaveInfoList.Count)
		{
			onPromoted?.Invoke();
			return;
		}
		EnemyWaveInfo enemyWaveInfo = enemyWaveInfoList.get_Item(num);
		if (enemyWaveInfo == null)
		{
			onPromoted?.Invoke();
			return;
		}
		if (enemyWaveInfo.state != EnemyWaveState.Ready)
		{
			if (enemyWaveInfo.state == EnemyWaveState.None)
			{
				PreloadWave(enemyWaveInfo);
			}
			if (enemyWaveInfo.state != EnemyWaveState.Ready)
			{
				m_HasPendingPromote = true;
				if (onPromoted != null || m_PendingPromoteCallback == null)
				{
					m_PendingPromoteCallback = onPromoted;
				}
				return;
			}
		}
		DoPromote(onPromoted);
	}

	public bool TryPromoteToNextByMap(int worldMapId, Action onPromoted = null)
	{
		int num = currentWaveIndex + 1;
		if (num < 0 || num >= enemyWaveInfoList.Count)
		{
			return false;
		}
		EnemyWaveInfo enemyWaveInfo = enemyWaveInfoList.get_Item(num);
		if (enemyWaveInfo == null || !enemyWaveInfo.mapIds.Contains(worldMapId))
		{
			return false;
		}
		PromoteToNextWave(onPromoted);
		return true;
	}

	public bool IsCurrentWaveReady()
	{
		int num = currentWaveIndex + 1;
		if (num >= enemyWaveInfoList.Count)
		{
			return true;
		}
		if (num < 0)
		{
			return false;
		}
		return enemyWaveInfoList.get_Item(num).state == EnemyWaveState.Ready;
	}

	private void DoPromote(Action onPromoted)
	{
		m_HasPendingPromote = false;
		m_PendingPromoteCallback = null;
		currentWaveIndex++;
		if (currentWaveIndex < 0 || currentWaveIndex >= enemyWaveInfoList.Count)
		{
			onPromoted?.Invoke();
			return;
		}
		EnemyWaveInfo wave = enemyWaveInfoList.get_Item(currentWaveIndex);
		ShowWave(wave);
		onPromoted?.Invoke();
	}

	private void TryFlushPendingPromote()
	{
		if (!m_HasPendingPromote)
		{
			return;
		}
		int num = currentWaveIndex + 1;
		if (num < 0 || num >= enemyWaveInfoList.Count)
		{
			Action pendingPromoteCallback = m_PendingPromoteCallback;
			m_HasPendingPromote = false;
			m_PendingPromoteCallback = null;
			pendingPromoteCallback?.Invoke();
		}
		else
		{
			EnemyWaveInfo enemyWaveInfo = enemyWaveInfoList.get_Item(num);
			if (enemyWaveInfo != null && enemyWaveInfo.state == EnemyWaveState.Ready)
			{
				DoPromote(m_PendingPromoteCallback);
			}
		}
	}

	private void ShowWave(EnemyWaveInfo wave)
	{
		if (wave == null)
		{
			return;
		}
		for (int i = 0; i < wave.mapIds.Count; i++)
		{
			int num = wave.mapIds.get_Item(i);
			if (m_HiddenSet.Remove(num))
			{
				AzurWorld.service.map.RemoveObjectPreload(num);
				AzurWorld.visbleMgr.SetWorldObjectVisible(show: true, num, EEntityHideSource.DungeonPreloadHide);
				SetPreloadIgnoreAOI(num, ignore: false);
				TryActivatePreCreatedMonsters(num);
			}
			TryClearStaleServerData(num);
			AzurWorld.service.map.MarkObjectActiveState(num, isActive: true);
			TryTrackMapIdLoading(num);
		}
		wave.SetState(EnemyWaveState.Ready);
		TryFireCurrentWaveFullyLoaded(wave);
	}

	private void PreloadWave(EnemyWaveInfo wave)
	{
		if (wave == null || wave.state != EnemyWaveState.None)
		{
			return;
		}
		wave.SetState(EnemyWaveState.Loading);
		for (int i = 0; i < wave.mapIds.Count; i++)
		{
			int num = wave.mapIds.get_Item(i);
			if (AzurWorld.WorldMapMgr.GetWorldMapUnit(num) != null)
			{
				m_LoadedMapIds.Add(num);
				continue;
			}
			AzurWorld.service.map.AddObjectPreload(num);
			AzurWorld.visbleMgr.SetWorldObjectVisible(show: false, num, EEntityHideSource.DungeonPreloadHide);
			TryClearStaleServerData(num);
			AzurWorld.service.map.MarkObjectActiveState(num, isActive: true);
			m_HiddenSet.Add(num);
			EnemyGroupUnit enemyGroupUnit = AzurWorld.EnemyGroupMgr.GetEnemyGroupUnit(FightObjType.FOMonster, num);
			if (enemyGroupUnit == null)
			{
				AzurWorld.service.map.RemoveObjectPreload(num);
				m_LoadedMapIds.Add(num);
				continue;
			}
			if (m_SubscribedUnits.TryGetValue(num, out var value) && value != null)
			{
				value.EventOnAllEnemyCreated.Remove(OnEnemyEntityCreated);
				value.EventOnAllEnemyRemoved.Remove(OnEnemyEntityRemoved);
			}
			enemyGroupUnit.EventOnAllEnemyCreated.Add(OnEnemyEntityCreated);
			enemyGroupUnit.EventOnAllEnemyRemoved.Add(OnEnemyEntityRemoved);
			m_SubscribedUnits.set_Item(num, enemyGroupUnit);
			SetPreloadIgnoreAOI(num, ignore: true);
			if (enemyGroupUnit.IsAllEnemyEntityCreated())
			{
				OnEnemyEntityCreated(enemyGroupUnit);
			}
		}
		if (IsWaveAllMapLoaded(wave))
		{
			wave.SetState(EnemyWaveState.Ready);
			TryFireCurrentWaveFullyLoaded(wave);
		}
	}

	public void ClearExecutingWaves()
	{
		enemyWaveInfoList.Clear();
		currentWaveIndex = -1;
		m_HasPendingPromote = false;
		m_PendingPromoteCallback = null;
		UnsubscribeAll();
		RestoreHiddenMaps(activatePreCreated: true);
		m_LoadedMapIds.Clear();
		m_FullyLoadedFiredWaves.Clear();
		m_DynamicMapIds.Clear();
		m_DynamicPreloadActive = false;
		m_DynamicShowOnLoaded = false;
		m_DynamicOnLoaded = null;
	}

	private void RestoreHiddenMaps(bool activatePreCreated)
	{
		foreach (int item in new List<int>(m_HiddenSet))
		{
			AzurWorld.service.map.RemoveObjectPreload(item);
			AzurWorld.visbleMgr.SetWorldObjectVisible(show: true, item, EEntityHideSource.DungeonPreloadHide);
			SetPreloadIgnoreAOI(item, ignore: false);
			if (activatePreCreated)
			{
				TryActivatePreCreatedMonsters(item);
			}
		}
		m_HiddenSet.Clear();
	}

	private void OnWorldObjectPreloadUnhide(EWorldObjectEvent id, VarList args)
	{
		int num = args.GetInt(0);
		if (m_HiddenSet.Remove(num))
		{
			AzurWorld.service.map.RemoveObjectPreload(num);
			SetPreloadIgnoreAOI(num, ignore: false);
			TryActivatePreCreatedMonsters(num);
		}
	}

	private static void SetPreloadIgnoreAOI(int worldMapId, bool ignore)
	{
		EnemyGroupUnit enemyGroupUnit = AzurWorld.EnemyGroupMgr.GetEnemyGroupUnit(FightObjType.FOMonster, worldMapId);
		if (enemyGroupUnit != null)
		{
			List<EnemyUnit> enemyUnitList = enemyGroupUnit.GetEnemyUnitList();
			for (int i = 0; i < enemyUnitList.Count; i++)
			{
				enemyUnitList.get_Item(i)?.SetIgnoreAOI(ignore, EEnemyIgnoreAOIReason.Preload);
			}
		}
	}

	private static void TryActivatePreCreatedMonsters(int worldMapId)
	{
		EnemyGroupUnit enemyGroupUnit = AzurWorld.EnemyGroupMgr.GetEnemyGroupUnit(FightObjType.FOMonster, worldMapId);
		if (enemyGroupUnit == null)
		{
			return;
		}
		List<EnemyUnit> enemyUnitList = enemyGroupUnit.GetEnemyUnitList();
		for (int i = 0; i < enemyUnitList.Count; i++)
		{
			EnemyUnit enemyUnit = enemyUnitList.get_Item(i);
			if (enemyUnit != null && enemyUnit.EntityID != 0)
			{
				EntityManager.ActivatePreMonsterEntity(enemyUnit.EntityID);
			}
		}
	}

	public void StartDynamicPreload(List<int> worldMapIds, bool showOnLoaded = true, Action onLoaded = null)
	{
		ClearExecutingWaves();
		if (worldMapIds != null)
		{
			m_DynamicMapIds.AddRange(worldMapIds);
		}
		m_DynamicShowOnLoaded = showOnLoaded;
		m_DynamicOnLoaded = onLoaded;
		m_DynamicPreloadActive = true;
		for (int i = 0; i < m_DynamicMapIds.Count; i++)
		{
			int num = m_DynamicMapIds.get_Item(i);
			if (AzurWorld.WorldMapMgr.GetWorldMapUnit(num) != null)
			{
				m_LoadedMapIds.Add(num);
				continue;
			}
			AzurWorld.service.map.AddObjectPreload(num);
			AzurWorld.visbleMgr.SetWorldObjectVisible(show: false, num, EEntityHideSource.DungeonPreloadHide);
			TryClearStaleServerData(num);
			AzurWorld.service.map.MarkObjectActiveState(num, isActive: true);
			m_HiddenSet.Add(num);
			EnemyGroupUnit enemyGroupUnit = AzurWorld.EnemyGroupMgr.GetEnemyGroupUnit(FightObjType.FOMonster, num);
			if (enemyGroupUnit == null)
			{
				AzurWorld.service.map.RemoveObjectPreload(num);
				m_LoadedMapIds.Add(num);
				continue;
			}
			if (m_SubscribedUnits.TryGetValue(num, out var value) && value != null)
			{
				value.EventOnAllEnemyCreated.Remove(OnEnemyEntityCreated);
				value.EventOnAllEnemyRemoved.Remove(OnEnemyEntityRemoved);
			}
			enemyGroupUnit.EventOnAllEnemyCreated.Add(OnEnemyEntityCreated);
			enemyGroupUnit.EventOnAllEnemyRemoved.Add(OnEnemyEntityRemoved);
			m_SubscribedUnits.set_Item(num, enemyGroupUnit);
			SetPreloadIgnoreAOI(num, ignore: true);
			if (enemyGroupUnit.IsAllEnemyEntityCreated())
			{
				OnEnemyEntityCreated(enemyGroupUnit);
			}
		}
		TryFinishDynamicPreload();
	}

	public void ShowDynamicMaps(List<int> worldMapIds)
	{
		if (worldMapIds == null || worldMapIds.Count == 0)
		{
			return;
		}
		for (int i = 0; i < worldMapIds.Count; i++)
		{
			int num = worldMapIds.get_Item(i);
			if (m_HiddenSet.Remove(num))
			{
				AzurWorld.service.map.RemoveObjectPreload(num);
				AzurWorld.visbleMgr.SetWorldObjectVisible(show: true, num, EEntityHideSource.DungeonPreloadHide);
				SetPreloadIgnoreAOI(num, ignore: false);
			}
			TryClearStaleServerData(num);
			AzurWorld.service.map.MarkObjectActiveState(num, isActive: true);
			TryActivatePreCreatedMonsters(num);
			TryTrackMapIdLoading(num);
		}
	}

	private void TryFinishDynamicPreload()
	{
		if (!m_DynamicPreloadActive)
		{
			return;
		}
		for (int i = 0; i < m_DynamicMapIds.Count; i++)
		{
			if (!m_LoadedMapIds.Contains(m_DynamicMapIds.get_Item(i)))
			{
				return;
			}
		}
		FinishDynamicPreload();
	}

	private void FinishDynamicPreload()
	{
		m_DynamicPreloadActive = false;
		if (m_DynamicShowOnLoaded)
		{
			ShowDynamicMaps(m_DynamicMapIds);
		}
		Action dynamicOnLoaded = m_DynamicOnLoaded;
		m_DynamicOnLoaded = null;
		dynamicOnLoaded?.Invoke();
	}

	private void TryTrackMapIdLoading(int worldMapId)
	{
		if (m_LoadedMapIds.Contains(worldMapId) || m_SubscribedUnits.ContainsKey(worldMapId))
		{
			return;
		}
		EnemyGroupUnit enemyGroupUnit = AzurWorld.EnemyGroupMgr.GetEnemyGroupUnit(FightObjType.FOMonster, worldMapId);
		if (enemyGroupUnit != null)
		{
			enemyGroupUnit.EventOnAllEnemyCreated.Add(OnEnemyEntityCreated);
			enemyGroupUnit.EventOnAllEnemyRemoved.Add(OnEnemyEntityRemoved);
			m_SubscribedUnits.set_Item(worldMapId, enemyGroupUnit);
			if (enemyGroupUnit.IsAllEnemyEntityCreated())
			{
				HandleUnitFinished(enemyGroupUnit);
			}
		}
	}

	private void OnEnemyEntityCreated(EnemyGroupUnit unit)
	{
		HandleUnitFinished(unit);
	}

	private void OnEnemyEntityRemoved(EnemyGroupUnit unit)
	{
		if (unit != null)
		{
			unit.EventOnAllEnemyCreated.Remove(OnEnemyEntityCreated);
			unit.EventOnAllEnemyRemoved.Remove(OnEnemyEntityRemoved);
			m_SubscribedUnits.Remove(unit.ObjID);
			if (m_DynamicPreloadActive && m_DynamicMapIds.Contains(unit.ObjID) && m_LoadedMapIds.Add(unit.ObjID))
			{
				TryFinishDynamicPreload();
			}
		}
	}

	private void HandleUnitFinished(EnemyGroupUnit unit)
	{
		if (unit != null && m_LoadedMapIds.Add(unit.ObjID))
		{
			if (!m_HiddenSet.Contains(unit.ObjID))
			{
				TryActivatePreCreatedMonsters(unit.ObjID);
			}
			unit.EventOnAllEnemyCreated.Remove(OnEnemyEntityCreated);
			unit.EventOnAllEnemyRemoved.Remove(OnEnemyEntityRemoved);
			m_SubscribedUnits.Remove(unit.ObjID);
			EnemyWaveInfo enemyWaveInfo = FindWaveByMapId(unit.ObjID);
			if (enemyWaveInfo != null && enemyWaveInfo.state == EnemyWaveState.Loading && IsWaveAllMapLoaded(enemyWaveInfo))
			{
				enemyWaveInfo.SetState(EnemyWaveState.Ready);
				TryFlushPendingPromote();
			}
			TryFireCurrentWaveFullyLoaded(enemyWaveInfo);
			TryFinishDynamicPreload();
		}
	}

	private void TryFireCurrentWaveFullyLoaded(EnemyWaveInfo wave)
	{
		if (wave != null)
		{
			int waveId = wave.waveId;
			if (!m_FullyLoadedFiredWaves.Contains(waveId) && wave != null && IsWaveAllMapLoaded(wave))
			{
				m_FullyLoadedFiredWaves.Add(waveId);
				EventOnCurrentWaveFullyLoaded?.Invoke(waveId, wave);
			}
		}
	}

	private int GetMapWaveID(TDWorldmap worldMap)
	{
		List<int> commonTag = worldMap.commonTag;
		if (commonTag == null || commonTag.Count <= 0)
		{
			return 0;
		}
		return worldMap.commonTag.get_Item(0);
	}

	private EnemyWaveInfo FindWaveByMapId(int mapId)
	{
		for (int i = 0; i < enemyWaveInfoList.Count; i++)
		{
			EnemyWaveInfo enemyWaveInfo = enemyWaveInfoList.get_Item(i);
			if (enemyWaveInfo != null && enemyWaveInfo.mapIds != null && enemyWaveInfo.mapIds.Contains(mapId))
			{
				return enemyWaveInfo;
			}
		}
		return null;
	}

	private EnemyWaveInfo FindWaveByWaveId(int waveId)
	{
		for (int i = 0; i < enemyWaveInfoList.Count; i++)
		{
			EnemyWaveInfo enemyWaveInfo = enemyWaveInfoList.get_Item(i);
			if (enemyWaveInfo != null && enemyWaveInfo.waveId == waveId)
			{
				return enemyWaveInfo;
			}
		}
		return null;
	}

	private int FindWaveIndexByWaveId(int waveId)
	{
		for (int i = 0; i < enemyWaveInfoList.Count; i++)
		{
			EnemyWaveInfo enemyWaveInfo = enemyWaveInfoList.get_Item(i);
			if (enemyWaveInfo != null && enemyWaveInfo.waveId == waveId)
			{
				return i;
			}
		}
		return -1;
	}

	private void AlignWaveProgressTo(int waveId)
	{
		int num = FindWaveIndexByWaveId(waveId);
		if (num < 0)
		{
			return;
		}
		for (int i = 0; i < num; i++)
		{
			EnemyWaveInfo enemyWaveInfo = enemyWaveInfoList.get_Item(i);
			if (enemyWaveInfo != null)
			{
				enemyWaveInfo.SetState(EnemyWaveState.Ready);
				for (int j = 0; j < enemyWaveInfo.mapIds.Count; j++)
				{
					m_LoadedMapIds.Add(enemyWaveInfo.mapIds.get_Item(j));
				}
			}
		}
		currentWaveIndex = num;
		EnemyWaveInfo enemyWaveInfo2 = enemyWaveInfoList.get_Item(num);
		enemyWaveInfo2.SetState(EnemyWaveState.Ready);
		for (int k = 0; k < enemyWaveInfo2.mapIds.Count; k++)
		{
			int num2 = enemyWaveInfo2.mapIds.get_Item(k);
			if (AzurWorld.EnemyGroupMgr.GetEnemyGroupUnit(FightObjType.FOMonster, num2) != null)
			{
				m_LoadedMapIds.Add(num2);
			}
		}
		TryFireCurrentWaveFullyLoaded(enemyWaveInfo2);
	}

	private void TryClearStaleServerData(int worldMapId)
	{
		ObjectServerData serverData = AzurWorld.service.map.GetServerData(worldMapId);
		if (serverData != null && !serverData.active)
		{
			AzurWorld.service.map.RemoveObjectServerDataForReuse(worldMapId);
		}
	}

	private bool IsWaveAllMapLoaded(EnemyWaveInfo wave)
	{
		if (wave == null || wave.mapIds == null || wave.mapIds.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < wave.mapIds.Count; i++)
		{
			if (!m_LoadedMapIds.Contains(wave.mapIds.get_Item(i)))
			{
				return false;
			}
		}
		return true;
	}

	private void AlignWaveProgressByServerState()
	{
		if (AzurWorld.service?.map != null && TrySkipServerCompletedWaves(initialAlign: true) == 0)
		{
			LogAlignNotApplied();
		}
	}

	private int TrySkipServerCompletedWaves(bool initialAlign = false)
	{
		if (AzurWorld.service?.map == null)
		{
			return 0;
		}
		int num = 0;
		while (true)
		{
			int num2 = currentWaveIndex + 1;
			if (num2 < 0 || num2 >= enemyWaveInfoList.Count)
			{
				break;
			}
			EnemyWaveInfo enemyWaveInfo = enemyWaveInfoList.get_Item(num2);
			if (enemyWaveInfo == null || !IsWaveAllMapServerCompleted(enemyWaveInfo))
			{
				break;
			}
			MarkCompletedWavePassed(num2, enemyWaveInfo);
			currentWaveIndex = num2;
			num++;
		}
		if (num > 0)
		{
			EnemyWaveInfo wave = enemyWaveInfoList.get_Item(currentWaveIndex);
			TryFlushPendingPromote();
			if (!initialAlign)
			{
				TryFireCurrentWaveFullyLoaded(wave);
			}
		}
		return num;
	}

	private void MarkCompletedWavePassed(int waveIndex, EnemyWaveInfo wave)
	{
		wave.SetState(EnemyWaveState.Ready);
		for (int i = 0; i < wave.mapIds.Count; i++)
		{
			int num = wave.mapIds.get_Item(i);
			m_LoadedMapIds.Add(num);
			UnsubscribeMapId(num);
			AzurWorld.service.map.RemoveObjectPreload(num);
			SetPreloadIgnoreAOI(num, ignore: false);
		}
	}

	private void UnsubscribeMapId(int worldMapId)
	{
		if (m_SubscribedUnits.TryGetValue(worldMapId, out var value))
		{
			if (value != null)
			{
				value.EventOnAllEnemyCreated.Remove(OnEnemyEntityCreated);
				value.EventOnAllEnemyRemoved.Remove(OnEnemyEntityRemoved);
			}
			m_SubscribedUnits.Remove(worldMapId);
		}
	}

	private void LogAlignNotApplied()
	{
		if (enemyWaveInfoList.Count == 0)
		{
			return;
		}
		EnemyWaveInfo enemyWaveInfo = enemyWaveInfoList.get_Item(0);
		if (enemyWaveInfo?.mapIds == null || enemyWaveInfo.mapIds.Count == 0)
		{
			return;
		}
		using Utf16ValueStringBuilder utf16ValueStringBuilder = ZString.CreateStringBuilder();
		for (int i = 0; i < enemyWaveInfo.mapIds.Count; i++)
		{
			int num = enemyWaveInfo.mapIds.get_Item(i);
			ObjectServerData serverData = AzurWorld.service.map.GetServerData(num);
			if (i > 0)
			{
				utf16ValueStringBuilder.Append(',');
			}
			utf16ValueStringBuilder.Append(num);
			string value;
			if (serverData == null)
			{
				value = ":no_server_data";
			}
			else
			{
				value = (serverData.complete ? ":complete" : ":not_completed");
			}
			utf16ValueStringBuilder.Append(value);
		}
	}

	private bool IsWaveAllMapServerCompleted(EnemyWaveInfo wave)
	{
		if (wave?.mapIds == null || wave.mapIds.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < wave.mapIds.Count; i++)
		{
			ObjectServerData serverData = AzurWorld.service.map.GetServerData(wave.mapIds.get_Item(i));
			if (serverData == null || !serverData.complete)
			{
				return false;
			}
		}
		return true;
	}

	private static string MapIdsToString(EnemyWaveInfo wave)
	{
		if (wave?.mapIds == null || wave.mapIds.Count == 0)
		{
			return string.Empty;
		}
		return string.Join(",", wave.mapIds);
	}

	private bool IsAnyPlayerInRange(EnemyWaveInfo wave)
	{
		PlayerDataCenter playerDataCenter = AzurWorld.playerMgr.playerDataCenter;
		if (!enableMultiPlayerTrigger || playerDataCenter.presentPlayerIds.Count == 0)
		{
			return (AzurWorld.playerMgr.myPlayerData.mainControlPosition - wave.position).sqrMagnitude <= wave.preloadDisSqr;
		}
		foreach (KeyValuePair<uint, AzurPlayerData> allPlayerData in playerDataCenter.allPlayerDatas)
		{
			AzurPlayerData value = allPlayerData.Value;
			if (value != null && (value.mapData.GetPlayerPosition() - wave.position).sqrMagnitude <= wave.preloadDisSqr)
			{
				return true;
			}
		}
		return false;
	}

	private void UnsubscribeAll()
	{
		foreach (KeyValuePair<int, EnemyGroupUnit> subscribedUnit in m_SubscribedUnits)
		{
			if (subscribedUnit.Value != null)
			{
				subscribedUnit.Value.EventOnAllEnemyCreated.Remove(OnEnemyEntityCreated);
				subscribedUnit.Value.EventOnAllEnemyRemoved.Remove(OnEnemyEntityRemoved);
			}
		}
		m_SubscribedUnits.Clear();
	}
}
