using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.World.Service.Map;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config.Base;
using Lens.Gameplay.UI;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using UnityEngine.Pool;

namespace Lens.Gameplay.KiboArea;

public class KiboAreaManager : BasePlay
{
	private class AreaEnemyStats
	{
		public int spawned;

		public int killed;

		public int caught;

		public HashSet<int> countedObjectIds = new HashSet<int>();
	}

	private const float EcologyReconcileInterval = 0.5f;

	private Dictionary<int, Dictionary<int, KiboAreaData>> kiboAreaDataMap = new Dictionary<int, Dictionary<int, KiboAreaData>>();

	private Dictionary<int, KiboAreaUnit> kiboAreaUnitMap = new Dictionary<int, KiboAreaUnit>();

	private Dictionary<int, KiboAreaUnit> m_NoInitUnit = new Dictionary<int, KiboAreaUnit>();

	private readonly Dictionary<int, Dictionary<int, HashSet<int>>> m_SceneAreaDynamicObjectIds = new Dictionary<int, Dictionary<int, HashSet<int>>>();

	private readonly Dictionary<int, List<KeyValuePair<int, int>>> m_AreaCreatedEnemies = new Dictionary<int, List<KeyValuePair<int, int>>>();

	private readonly Dictionary<int, AreaEnemyStats> m_AreaEnemyStats = new Dictionary<int, AreaEnemyStats>();

	private readonly HashSet<ulong> m_CaughtEnemyUuids = new HashSet<ulong>();

	private readonly Dictionary<int, int> m_AreaObjectAliveCounts = new Dictionary<int, int>();

	private int m_WaveRefreshBatchId;

	private readonly Dictionary<int, KeyValuePair<int, int>> m_AreaLastWaveRefresh = new Dictionary<int, KeyValuePair<int, int>>();

	private readonly HashSet<int> m_AreaEndFlymsgShownIds = new HashSet<int>();

	private readonly HashSet<int> m_DesiredEcologyAreaIds = new HashSet<int>();

	private KiboAreaEcologyProcessor m_EcologyProcessor;

	private float m_EcologyReconcileTimer;

	private ManyKiboCatchProgressBridge m_manyKiboCatchProgressBridge;

	private readonly List<TaskClearShape> m_TaskClearShapes = new List<TaskClearShape>();

	private readonly HashSet<int> m_TaskBlockedAreaIds = new HashSet<int>();

	private readonly HashSet<int> m_TaskBlockNextBuffer = new HashSet<int>();

	private readonly List<int> m_TaskBlockRemoveBuffer = new List<int>();

	private static Dictionary<int, List<KeyValuePair<int, Vector3>>> s_KiboCandidatePoints;

	protected override void OnCreate()
	{
		EventAdapter<EKiboAreaEvent>.CreateInstance();
		m_EcologyProcessor = new KiboAreaEcologyProcessor();
		m_EcologyReconcileTimer = 0f;
		m_manyKiboCatchProgressBridge = new ManyKiboCatchProgressBridge();
		m_manyKiboCatchProgressBridge.Bind(AzurWorld.PetCatchManagerMgr);
		EventAdapter<EKiboAreaEvent>.instance.Listen(EKiboAreaEvent.kiboAreaDurationStart, OnKiboAreaDurationStart);
		EventAdapter<EKiboAreaEvent>.instance.Listen(EKiboAreaEvent.kiboAreaDurationEnd, OnKiboAreaDurationEnd);
		EventAdapter<EKiboAreaEvent>.instance.Listen(EKiboAreaEvent.kiboAreaUnInit, OnKiboAreaUnInit);
		ListenNetMsg(CSProtoIDType.SCProtoMassKiboSync, OnReceiveKiboDataTotal);
		ListenNetMsg(CSProtoIDType.SCProtoMassKiboModify, OnReceiveKiboDataIncremental);
		ListenNetMsg(CSProtoIDType.SCProtoMassKiboDelete, OnReceiveKiboDataDelete);
		ListenNetMsg(CSProtoIDType.SCProtoMassKiboUsedPosReq, OnReceiveMassKiboUsedPosReq);
		TaskBlockInit();
	}

	protected override void OnUpdate(float deltaTime)
	{
		m_EcologyReconcileTimer -= deltaTime;
		if (!(m_EcologyReconcileTimer > 0f))
		{
			m_EcologyReconcileTimer = 0.5f;
			ReconcileEcologyAreas();
			m_EcologyProcessor?.ProcessPending();
			m_EcologyProcessor?.UpdateBattleBlock();
		}
	}

	protected override void OnDispose()
	{
		m_manyKiboCatchProgressBridge?.Unbind(AzurWorld.PetCatchManagerMgr);
		m_manyKiboCatchProgressBridge = null;
		EventAdapter<EKiboAreaEvent>.instance.Cancel(EKiboAreaEvent.kiboAreaDurationStart, OnKiboAreaDurationStart);
		EventAdapter<EKiboAreaEvent>.instance.Cancel(EKiboAreaEvent.kiboAreaDurationEnd, OnKiboAreaDurationEnd);
		EventAdapter<EKiboAreaEvent>.instance.Cancel(EKiboAreaEvent.kiboAreaUnInit, OnKiboAreaUnInit);
		CancelNetMsg(CSProtoIDType.SCProtoMassKiboSync, OnReceiveKiboDataTotal);
		CancelNetMsg(CSProtoIDType.SCProtoMassKiboModify, OnReceiveKiboDataIncremental);
		CancelNetMsg(CSProtoIDType.SCProtoMassKiboDelete, OnReceiveKiboDataDelete);
		CancelNetMsg(CSProtoIDType.SCProtoMassKiboUsedPosReq, OnReceiveMassKiboUsedPosReq);
		TaskBlockDispose();
		m_EcologyProcessor?.Dispose();
		m_EcologyProcessor = null;
		m_DesiredEcologyAreaIds.Clear();
		ClearDynamicObjectCache();
		ClearAllKiboAreaData();
		ClearAllKiboAreaUnit();
	}

	public bool IsSystemOpen()
	{
		return StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(511);
	}

	public KiboAreaData GetKiboAreaData(int sceneId, int worldMapId)
	{
		if (!kiboAreaDataMap.TryGetValue(sceneId, out var value))
		{
			return null;
		}
		if (!value.TryGetValue(worldMapId, out var value2))
		{
			return null;
		}
		return value2;
	}

	public Dictionary<int, KiboAreaData> GetKiboAreaDataBySceneId(int sceneId)
	{
		if (!kiboAreaDataMap.TryGetValue(sceneId, out var value))
		{
			return null;
		}
		return value;
	}

	public IEnumerable<int> GetAllSceneIds()
	{
		return kiboAreaDataMap.Keys;
	}

	public void ReqMassKiboUseItem(int itemId, OnNetMsgCallback callback)
	{
		MassKiboUseItemReq massKiboUseItemReq = ProtoFactory.Get<MassKiboUseItemReq>();
		massKiboUseItemReq.itemId = (uint)itemId;
		massKiboUseItemReq.usedPosLists = BuildBlockedPosArray();
		NetManager.SendMessage(CSProtoIDType.CSProtoMassKiboUseItem, massKiboUseItemReq, callback);
	}

	private void RefreshKiboAreaData(MassKiboRecord record)
	{
		TDWorldRebornPos data = TDBaseTable<TDWorldRebornPosTable, TDWorldRebornPos, int>.GetData((int)record.rebornPosId);
		_ = data.rowOffset != 0;
		int sceneId = data.sceneId;
		int spawnerObjectId = (int)record.spawnerObjectId;
		CacheDynamicObjects(sceneId, spawnerObjectId, record);
		if (!kiboAreaDataMap.TryGetValue(sceneId, out var value))
		{
			value = new Dictionary<int, KiboAreaData>();
			kiboAreaDataMap.Add(sceneId, value);
		}
		if (value.TryGetValue(spawnerObjectId, out var value2))
		{
			value2.Refresh(record);
		}
		else
		{
			KiboAreaData kiboAreaData = new KiboAreaData();
			kiboAreaData.Refresh(record);
			value.Add(spawnerObjectId, kiboAreaData);
			TryInitKiboAreaUnit(spawnerObjectId);
		}
		VarList varList = VarList.Get() < spawnerObjectId;
		EventAdapter<EKiboAreaEvent>.instance.Dispatch(EKiboAreaEvent.kiboAreaDataRefresh, varList);
	}

	private bool ClearKiboAreaData(int sceneId, int worldMapId)
	{
		if (!kiboAreaDataMap.TryGetValue(sceneId, out var value))
		{
			return false;
		}
		if (!value.TryGetValue(worldMapId, out var value2))
		{
			return false;
		}
		value2.Destroy();
		value.Remove(worldMapId);
		if (value.Count == 0)
		{
			kiboAreaDataMap.Remove(sceneId);
		}
		m_EcologyProcessor?.DeactivateArea(worldMapId);
		return true;
	}

	private void ClearAllKiboAreaData()
	{
		foreach (Dictionary<int, KiboAreaData> value in kiboAreaDataMap.Values)
		{
			foreach (KiboAreaData value2 in value.Values)
			{
				value2.Destroy();
			}
		}
		kiboAreaDataMap.Clear();
		m_AreaEndFlymsgShownIds.Clear();
	}

	private void OnReceiveKiboDataTotal(int errorCode, object protodata)
	{
		OnSyncKiboAreaData(CSProtoIDType.SCProtoMassKiboSync, errorCode, protodata);
	}

	private void OnReceiveKiboDataIncremental(int errorCode, object protodata)
	{
		OnSyncKiboAreaData(CSProtoIDType.SCProtoMassKiboModify, errorCode, protodata);
	}

	private void OnReceiveKiboDataDelete(int errorCode, object protodata)
	{
		OnSyncKiboAreaData(CSProtoIDType.SCProtoMassKiboDelete, errorCode, protodata);
	}

	private void OnSyncKiboAreaData(CSProtoIDType msgid, int errorCode, object protodata)
	{
		if (!(protodata is MassKiboSync kiboAreaSync))
		{
			MJLog.LogError("[KiboArea][AreaSync] 协议解析失败，msgId:{0} errorCode:{1}", (int)msgid, errorCode, ELogModule.World);
		}
		else if (errorCode == 0)
		{
			switch (msgid)
			{
			case CSProtoIDType.SCProtoMassKiboSync:
				OnSyncKiboDataTotal(kiboAreaSync);
				break;
			case CSProtoIDType.SCProtoMassKiboModify:
				OnSyncKiboDataIncremental(kiboAreaSync);
				break;
			case CSProtoIDType.SCProtoMassKiboDelete:
				OnDeleteKiboData(kiboAreaSync);
				break;
			}
			if (msgid != CSProtoIDType.SCProtoMassKiboModify)
			{
				EventAdapter<EKiboAreaEvent>.instance.Dispatch(EKiboAreaEvent.syncKiboAreaData);
			}
		}
	}

	private void OnSyncKiboDataTotal(MassKiboSync kiboAreaSync)
	{
		ClearAllKiboAreaData();
		foreach (MassKiboRecord record in kiboAreaSync.records)
		{
			RefreshKiboAreaData(record);
		}
		List<int> list = CollectionPool<List<int>, int>.Get();
		Dictionary<int, KiboAreaData> kiboAreaDataBySceneId = GetKiboAreaDataBySceneId(AzurWorld.Instance.CurWorldId);
		foreach (int key in kiboAreaUnitMap.Keys)
		{
			if (kiboAreaDataBySceneId == null || !kiboAreaDataBySceneId.ContainsKey(key))
			{
				list.Add(key);
			}
		}
		foreach (int item in list)
		{
			KiboAreaUnit kiboAreaUnit = kiboAreaUnitMap.get_Item(item);
			kiboAreaUnit.SetUnInit();
			kiboAreaUnitMap.Remove(item);
			m_NoInitUnit.Add(item, kiboAreaUnit);
		}
		list.Clear();
		CollectionPool<List<int>, int>.Release(list);
		ReconcileEcologyAreas();
	}

	private void OnSyncKiboDataIncremental(MassKiboSync kiboAreaSync)
	{
		foreach (MassKiboRecord record in kiboAreaSync.records)
		{
			RefreshKiboAreaData(record);
			int spawnerObjectId = (int)record.spawnerObjectId;
			VarList varList = VarList.Get() < spawnerObjectId;
			EventAdapter<EKiboAreaEvent>.instance.Dispatch(EKiboAreaEvent.massKiboIncrementalModify, varList);
		}
		ReconcileEcologyAreas();
	}

	private void OnDeleteKiboData(MassKiboSync kiboAreaSync)
	{
		foreach (MassKiboRecord record in kiboAreaSync.records)
		{
			if (!TryGetKiboAreaDataKey(record, out var sceneId, out var worldMapId))
			{
				continue;
			}
			KiboAreaData kiboAreaData = GetKiboAreaData(sceneId, worldMapId);
			if (ClearKiboAreaData(sceneId, worldMapId))
			{
				if (kiboAreaUnitMap.TryGetValue(worldMapId, out var value))
				{
					value.SetUnInit();
					kiboAreaUnitMap.Remove(worldMapId);
					m_NoInitUnit.Add(worldMapId, value);
				}
				else
				{
					ClearDynamicObjects(sceneId, worldMapId, (int)record.rebornPosId);
				}
				TryShowAreaEndFlymsg(worldMapId, "9182", kiboAreaData);
			}
		}
	}

	private bool TryGetKiboAreaDataKey(MassKiboRecord record, out int sceneId, out int worldMapId)
	{
		sceneId = TDBaseTable<TDWorldRebornPosTable, TDWorldRebornPos, int>.GetData((int)record.rebornPosId).sceneId;
		worldMapId = 0;
		if (!kiboAreaDataMap.TryGetValue(sceneId, out var value))
		{
			return false;
		}
		foreach (KeyValuePair<int, KiboAreaData> item in value)
		{
			KiboAreaData value2 = item.Value;
			if (value2.kiboAreaConfigId == (int)record.areaId && value2.kiboAreaRuleConfigId == (int)record.ruleId && value2.worldRebornPosConfigId == (int)record.rebornPosId)
			{
				worldMapId = item.Key;
				return true;
			}
		}
		return false;
	}

	public KiboAreaUnit GetKiboAreaUnit(int worldMapId)
	{
		if (!kiboAreaUnitMap.TryGetValue(worldMapId, out var value))
		{
			return null;
		}
		return value;
	}

	public void OnCreateKiboAreaUnit(KiboAreaUnit unit)
	{
		int worldMapId = unit.WorldMapId;
		if (!kiboAreaUnitMap.ContainsKey(worldMapId) && !m_NoInitUnit.ContainsKey(worldMapId))
		{
			m_NoInitUnit.Add(worldMapId, unit);
			TryInitKiboAreaUnit(worldMapId);
		}
	}

	private void TryInitKiboAreaUnit(int worldMapId)
	{
		if (m_NoInitUnit.TryGetValue(worldMapId, out var value))
		{
			m_NoInitUnit.Remove(worldMapId);
			kiboAreaUnitMap.Add(worldMapId, value);
			if (!value.TryInit())
			{
				kiboAreaUnitMap.Remove(worldMapId);
				m_NoInitUnit.Add(worldMapId, value);
			}
			else
			{
				VarList varList = VarList.Get() < worldMapId;
				EventAdapter<EKiboAreaEvent>.instance.Dispatch(EKiboAreaEvent.kiboAreaInitFinish, varList);
			}
		}
	}

	public void OnDisposeKiboAreaUnit(KiboAreaUnit unit)
	{
		int worldMapId = unit.WorldMapId;
		kiboAreaUnitMap.Remove(worldMapId);
		m_NoInitUnit.Remove(worldMapId);
	}

	internal void OnWorldMapCleared()
	{
		m_EcologyProcessor?.Clear();
		m_DesiredEcologyAreaIds.Clear();
		ClearDynamicObjectCache();
		m_EcologyReconcileTimer = 0f;
		TaskBlockClearOnWorldMapCleared();
	}

	private void CacheDynamicObjects(int sceneId, int worldMapId, MassKiboRecord record)
	{
		if (sceneId <= 0 || worldMapId <= 0 || record == null || record.kiboObjects.Count == 0)
		{
			return;
		}
		if (!m_SceneAreaDynamicObjectIds.TryGetValue(sceneId, out var value))
		{
			value = new Dictionary<int, HashSet<int>>();
			m_SceneAreaDynamicObjectIds.Add(sceneId, value);
		}
		if (!value.TryGetValue(worldMapId, out var value2))
		{
			value2 = new HashSet<int>();
			value.Add(worldMapId, value2);
		}
		int num = 0;
		List<int> list = null;
		for (int i = 0; i < record.kiboObjects.Count; i++)
		{
			MassKiboObjToExpand massKiboObjToExpand = record.kiboObjects.get_Item(i);
			if (massKiboObjToExpand == null || massKiboObjToExpand.objectId == 0 || massKiboObjToExpand.objectId > int.MaxValue)
			{
				continue;
			}
			int objectId = (int)massKiboObjToExpand.objectId;
			if (TDWorldmapTable.IsDynamicObject(objectId) && value2.Add(objectId))
			{
				if (list == null)
				{
					list = CollectionPool<List<int>, int>.Get();
				}
				list.Add(objectId);
				num++;
			}
		}
		if (num > 0)
		{
			CollectionPool<List<int>, int>.Release(list);
		}
	}

	private void CacheDynamicObjectForBattleBlockExempt(int rebornPosId, int objectId)
	{
		if (!TDWorldmapTable.IsDynamicObject(objectId))
		{
			return;
		}
		TDWorldRebornPos data = TDBaseTable<TDWorldRebornPosTable, TDWorldRebornPos, int>.GetData(rebornPosId);
		if (data.rowOffset == 0)
		{
			return;
		}
		int sceneId = data.sceneId;
		if (!kiboAreaDataMap.TryGetValue(sceneId, out var value))
		{
			return;
		}
		int num = 0;
		foreach (KeyValuePair<int, KiboAreaData> item in value)
		{
			if (item.Value != null && item.Value.worldRebornPosConfigId == rebornPosId)
			{
				num = item.Key;
				break;
			}
		}
		if (num > 0)
		{
			if (!m_SceneAreaDynamicObjectIds.TryGetValue(sceneId, out var value2))
			{
				value2 = new Dictionary<int, HashSet<int>>();
				m_SceneAreaDynamicObjectIds.Add(sceneId, value2);
			}
			if (!value2.TryGetValue(num, out var value3))
			{
				value3 = new HashSet<int>();
				value2.Add(num, value3);
			}
			value3.Add(objectId);
		}
	}

	private void ClearDynamicObjects(int sceneId, int worldMapId, int rebornPosId)
	{
		if (!m_SceneAreaDynamicObjectIds.TryGetValue(sceneId, out var value) || !value.TryGetValue(worldMapId, out var value2))
		{
			return;
		}
		int count = value2.Count;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		MapService mapService = AzurWorld.service?.map;
		if (sceneId == AzurWorld.Instance.CurWorldId && mapService == null)
		{
			return;
		}
		value.Remove(worldMapId);
		if (value.Count == 0)
		{
			m_SceneAreaDynamicObjectIds.Remove(sceneId);
		}
		if (sceneId == AzurWorld.Instance.CurWorldId)
		{
			foreach (int item in value2)
			{
				WorldMapObjCfgData dynamicData = mapService.GetDynamicData(item);
				if (dynamicData.worldMapId != item)
				{
					num3++;
					AzurWorld.WorldMapMgr?.DestroyKiboAreaDynamicWorldMapObject(item);
					continue;
				}
				if (dynamicData.mapId != sceneId || (dynamicData.dynamicRefreshPosId > 0 && dynamicData.dynamicRefreshPosId != rebornPosId))
				{
					num3++;
					continue;
				}
				if (IsSpecialKiboEnemyGroup(mapService, item))
				{
					num4++;
					continue;
				}
				bool flag = mapService.IsObjStateLocked(item);
				mapService.ParseDelObject(item);
				if (flag)
				{
					num2++;
					continue;
				}
				if (dynamicData.dynamicRefreshPosId <= 0)
				{
					AzurWorld.WorldMapMgr?.DestroyKiboAreaDynamicWorldMapObject(item);
				}
				num++;
			}
		}
		else
		{
			_ = 0;
		}
		string.Join(",", value2);
		foreach (int item2 in value2)
		{
			m_AreaObjectAliveCounts.Remove(item2);
		}
		value2.Clear();
		m_AreaCreatedEnemies.Remove(rebornPosId);
		m_AreaEnemyStats.Remove(rebornPosId);
		m_AreaLastWaveRefresh.Remove(rebornPosId);
	}

	private static bool IsSpecialKiboEnemyGroup(MapService mapService, int objectId)
	{
		ObjectServerData serverData = mapService.GetServerData(objectId);
		if (serverData == null)
		{
			return false;
		}
		EnemyGroupSync syncData = serverData.GetSyncData<EnemyGroupSync>();
		if (syncData != null)
		{
			if (syncData.SpecialType <= 0)
			{
				return syncData.ColorfulId > 0;
			}
			return true;
		}
		return false;
	}

	private void ClearDynamicObjectCache()
	{
		foreach (Dictionary<int, HashSet<int>> value in m_SceneAreaDynamicObjectIds.Values)
		{
			foreach (HashSet<int> value2 in value.Values)
			{
				value2.Clear();
			}
			value.Clear();
		}
		m_SceneAreaDynamicObjectIds.Clear();
		m_AreaCreatedEnemies.Clear();
		m_AreaEnemyStats.Clear();
		m_CaughtEnemyUuids.Clear();
		m_AreaObjectAliveCounts.Clear();
		m_AreaLastWaveRefresh.Clear();
	}

	internal void EnsureAreaEnemyCapacity(int rebornPosId, int areaConfigId, int incomingEnemyCount)
	{
		TDKiboArea data = TDBaseTable<TDKiboAreaTable, TDKiboArea, int>.GetData(areaConfigId);
		int num = 0;
		if (data.rowOffset != 0)
		{
			num = Math.Max(data.miniEnemyCount + data.relienishEnemyCount, data.initEnemyCount);
		}
		if (num <= 0 || incomingEnemyCount <= 0 || !m_AreaCreatedEnemies.TryGetValue(rebornPosId, out var value))
		{
			return;
		}
		int num2 = 0;
		foreach (KeyValuePair<int, int> item in value)
		{
			num2 += ResolveAliveEnemyCount(item.Key, item.Value);
		}
		_ = num2 + incomingEnemyCount - num;
		_ = 0;
	}

	private static int ResolveAliveEnemyCount(int objectId, int createdCount)
	{
		WorldEnemyGroup worldEnemyGroup = AzurWorld.WorldMapMgr?.GetWorldMapUnit<WorldEnemyGroup>(objectId);
		if (worldEnemyGroup != null && !worldEnemyGroup.IsDispose() && worldEnemyGroup.Group != null)
		{
			return worldEnemyGroup.Group.GetAliveEnemyCount();
		}
		return createdCount;
	}

	internal void OnAreaEnemyGroupCreated(int rebornPosId, int objectId, int enemyCount)
	{
		if (rebornPosId <= 0 || objectId <= 0 || enemyCount <= 0)
		{
			return;
		}
		CacheDynamicObjectForBattleBlockExempt(rebornPosId, objectId);
		TaskBlockOnAreaEnemyGroupCreated(rebornPosId, objectId);
		if (!m_AreaCreatedEnemies.TryGetValue(rebornPosId, out var value))
		{
			value = new List<KeyValuePair<int, int>>();
			m_AreaCreatedEnemies.Add(rebornPosId, value);
		}
		value.Add(new KeyValuePair<int, int>(objectId, enemyCount));
		if (!m_AreaEnemyStats.TryGetValue(rebornPosId, out var value2))
		{
			value2 = new AreaEnemyStats();
			m_AreaEnemyStats.Add(rebornPosId, value2);
		}
		if (value2.countedObjectIds.Add(objectId))
		{
			value2.spawned += enemyCount;
			if (m_AreaLastWaveRefresh.TryGetValue(rebornPosId, out var value3) && value3.Key == m_WaveRefreshBatchId)
			{
				m_AreaLastWaveRefresh.set_Item(rebornPosId, new KeyValuePair<int, int>(m_WaveRefreshBatchId, value3.Value + enemyCount));
			}
			else
			{
				m_AreaLastWaveRefresh.set_Item(rebornPosId, new KeyValuePair<int, int>(m_WaveRefreshBatchId, enemyCount));
			}
		}
	}

	internal void BeginWaveRefreshBatch()
	{
		m_WaveRefreshBatchId++;
	}

	internal int GetAreaLastWaveRefreshCount(int rebornPosId)
	{
		if (!m_AreaLastWaveRefresh.TryGetValue(rebornPosId, out var value))
		{
			return 0;
		}
		return value.Value;
	}

	internal void OnAreaEnemyKilled(int rebornPosId, ulong entityUuid = 0uL)
	{
		if (rebornPosId > 0 && (entityUuid == 0L || !m_CaughtEnemyUuids.Contains(entityUuid)) && m_AreaEnemyStats.TryGetValue(rebornPosId, out var value))
		{
			value.killed++;
		}
	}

	internal void OnAreaEnemyCaught(int rebornPosId, ulong entityUuid = 0uL)
	{
		if (entityUuid != 0L)
		{
			m_CaughtEnemyUuids.Add(entityUuid);
		}
		if (rebornPosId > 0 && m_AreaEnemyStats.TryGetValue(rebornPosId, out var value))
		{
			value.caught++;
		}
	}

	public bool IsEnemyUuidCaught(ulong entityUuid)
	{
		if (entityUuid != 0L)
		{
			return m_CaughtEnemyUuids.Contains(entityUuid);
		}
		return false;
	}

	internal void RecordObjectAliveCount(int objectId, int aliveCount)
	{
		if (objectId > 0 && aliveCount >= 0)
		{
			m_AreaObjectAliveCounts.set_Item(objectId, aliveCount);
		}
	}

	internal void RemoveObjectAliveCount(int objectId)
	{
		if (objectId > 0)
		{
			m_AreaObjectAliveCounts.Remove(objectId);
		}
	}

	internal int GetAreaAliveCountFromServer(int sceneId, int worldMapId)
	{
		if (!m_SceneAreaDynamicObjectIds.TryGetValue(sceneId, out var value) || !value.TryGetValue(worldMapId, out var value2))
		{
			return 0;
		}
		MapService mapService = AzurWorld.service?.map;
		if (mapService == null)
		{
			return 0;
		}
		int num = 0;
		foreach (int item in value2)
		{
			if (mapService.GetDynamicData(item).worldMapId != 0 && m_AreaObjectAliveCounts.TryGetValue(item, out var value3))
			{
				num += value3;
			}
		}
		return num;
	}

	internal int FindKiboAreaRebornPosId(ulong entityUuid)
	{
		if (entityUuid == 0L || !m_SceneAreaDynamicObjectIds.TryGetValue(AzurWorld.Instance.CurWorldId, out var value))
		{
			return 0;
		}
		foreach (HashSet<int> value2 in value.Values)
		{
			foreach (int item in value2)
			{
				WorldEnemyGroup worldEnemyGroup = AzurWorld.WorldMapMgr?.GetWorldMapUnit<WorldEnemyGroup>(item);
				if (worldEnemyGroup == null || worldEnemyGroup.IsDispose() || worldEnemyGroup.Group == null)
				{
					continue;
				}
				List<EnemyUnit> enemyUnitList = worldEnemyGroup.Group.GetEnemyUnitList();
				int num = 0;
				while (enemyUnitList != null && num < enemyUnitList.Count)
				{
					AliveEntity aliveEntity = enemyUnitList.get_Item(num)?.Entity?.GetEntity<AliveEntity>();
					if (aliveEntity != null && aliveEntity.data.UUID == entityUuid)
					{
						return FindRebornPosIdByObjectId(item);
					}
					num++;
				}
			}
		}
		return 0;
	}

	internal bool IsKiboAreaDynamicObject(int objId)
	{
		if (!m_SceneAreaDynamicObjectIds.TryGetValue(AzurWorld.Instance.CurWorldId, out var value))
		{
			return false;
		}
		foreach (HashSet<int> value2 in value.Values)
		{
			if (value2.Contains(objId))
			{
				return true;
			}
		}
		return false;
	}

	private int FindRebornPosIdByObjectId(int objectId)
	{
		foreach (KeyValuePair<int, List<KeyValuePair<int, int>>> areaCreatedEnemy in m_AreaCreatedEnemies)
		{
			foreach (KeyValuePair<int, int> item in areaCreatedEnemy.Value)
			{
				if (item.Key == objectId)
				{
					return areaCreatedEnemy.Key;
				}
			}
		}
		return 0;
	}

	internal int GetAreaTotalSpawnedEnemies(int rebornPosId)
	{
		if (!m_AreaEnemyStats.TryGetValue(rebornPosId, out var value))
		{
			return 0;
		}
		return value.spawned;
	}

	internal int GetAreaCaughtEnemies(int rebornPosId)
	{
		if (!m_AreaEnemyStats.TryGetValue(rebornPosId, out var value))
		{
			return 0;
		}
		return value.caught;
	}

	internal int GetAreaKilledEnemies(int rebornPosId)
	{
		if (!m_AreaEnemyStats.TryGetValue(rebornPosId, out var value))
		{
			return 0;
		}
		return value.killed;
	}

	internal void OnAreaEnemyGroupRemoved(int rebornPosId, int objectId)
	{
		if (rebornPosId <= 0 || objectId <= 0 || !m_AreaCreatedEnemies.TryGetValue(rebornPosId, out var value))
		{
			return;
		}
		for (int i = 0; i < value.Count; i++)
		{
			if (value.get_Item(i).Key == objectId)
			{
				value.RemoveAt(i);
				break;
			}
		}
	}

	private void OnKiboAreaUnInit(EKiboAreaEvent eventId, VarList args)
	{
		if (args == null || args.count < 2)
		{
			return;
		}
		int num = args.GetInt(0);
		int num2 = args.GetInt(1);
		if (num > 0 && num2 > 0)
		{
			TDWorldRebornPos data = TDBaseTable<TDWorldRebornPosTable, TDWorldRebornPos, int>.GetData(num2);
			if (data.rowOffset != 0)
			{
				int sceneId = data.sceneId;
				ClearDynamicObjects(sceneId, num, num2);
			}
		}
	}

	private void OnKiboAreaDurationStart(EKiboAreaEvent eventId, VarList args)
	{
		if (args == null || args.count == 0)
		{
			return;
		}
		int worldMapId = args.GetInt(0);
		KiboAreaData kiboAreaData = GetKiboAreaData(AzurWorld.Instance.CurWorldId, worldMapId);
		if (kiboAreaData == null)
		{
			m_EcologyReconcileTimer = 0f;
		}
		else if (!IsAreaTaskBlocked(worldMapId))
		{
			if (m_EcologyProcessor == null || !m_EcologyProcessor.TryActivateOrRefresh(kiboAreaData))
			{
				m_EcologyReconcileTimer = 0f;
			}
			else
			{
				m_EcologyProcessor.ProcessPending();
			}
		}
	}

	private void TryShowAreaEndFlymsg(int worldMapId, string source, KiboAreaData areaData)
	{
		if (areaData != null)
		{
			TryShowAreaEndFlymsg(worldMapId, source, areaData.Progress, areaData.KiboNumLimit);
		}
	}

	private void TryShowAreaEndFlymsg(int worldMapId, string source, MassKiboProgress progress, int kiboNumLimit)
	{
		if (worldMapId > 0 && progress != null && (int)progress.generatedCount >= kiboNumLimit && m_AreaEndFlymsgShownIds.Add(worldMapId))
		{
			AzurWorld.FlymsgManager.Enqueue("manyKiboAreaEndTips", TDWordsTable.GetValue("ui_kibo_area_tips_12"), isChangeSceneClear: true);
		}
	}

	private void OnKiboAreaDurationEnd(EKiboAreaEvent eventId, VarList args)
	{
		if (args != null && args.count != 0)
		{
			int num = args.GetInt(0);
			KiboAreaData kiboAreaData = GetKiboAreaData(AzurWorld.Instance.CurWorldId, num);
			TryShowAreaEndFlymsg(num, "Timer", kiboAreaData);
			if (m_EcologyProcessor != null)
			{
				m_EcologyProcessor.DeactivateArea(num);
				_ = kiboAreaData?.worldRebornPosConfigId;
			}
		}
	}

	private void ClearAllKiboAreaUnit()
	{
		kiboAreaUnitMap.Clear();
		m_NoInitUnit.Clear();
	}

	private void ReconcileEcologyAreas()
	{
		if (m_EcologyProcessor == null || AzurWorld.service?.map == null || !AzurWorld.service.map.IsScenePrepared)
		{
			return;
		}
		double nowServer = TimeUtility.NowServer;
		m_DesiredEcologyAreaIds.Clear();
		Dictionary<int, KiboAreaData> kiboAreaDataBySceneId = GetKiboAreaDataBySceneId(AzurWorld.Instance.CurWorldId);
		TaskBlockReconcile();
		if (kiboAreaDataBySceneId != null)
		{
			foreach (KiboAreaData value in kiboAreaDataBySceneId.Values)
			{
				if (!(nowServer < (double)value.StartTime) && !(nowServer >= (double)value.EndTime) && !IsAreaTaskBlocked(value.WorldMapId) && m_EcologyProcessor.TryActivateOrRefresh(value))
				{
					m_DesiredEcologyAreaIds.Add(value.WorldMapId);
				}
			}
		}
		m_EcologyProcessor.DeactivateAreasExcept(m_DesiredEcologyAreaIds);
		m_DesiredEcologyAreaIds.Clear();
	}

	private void TaskBlockInit()
	{
		if (AzurWorld.TaskMgr != null)
		{
			AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskClearWorldStart, OnTaskClearWorldStart);
			AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskClearWorldFinish, OnTaskClearWorldFinish);
		}
	}

	private void TaskBlockDispose()
	{
		if (AzurWorld.TaskMgr != null)
		{
			AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskClearWorldStart, OnTaskClearWorldStart);
			AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskClearWorldFinish, OnTaskClearWorldFinish);
		}
		m_TaskClearShapes.Clear();
		m_TaskBlockedAreaIds.Clear();
	}

	private void TaskBlockClearOnWorldMapCleared()
	{
		m_TaskClearShapes.Clear();
		m_TaskBlockedAreaIds.Clear();
		m_TaskBlockNextBuffer.Clear();
		m_TaskBlockRemoveBuffer.Clear();
	}

	private void OnTaskClearWorldStart(ETaskEvent id, VarList args)
	{
		if (args == null || args.count < 3)
		{
			return;
		}
		int num = args.GetInt(0);
		int num2 = args.GetInt(1);
		List<TaskClearShape> list = (List<TaskClearShape>)args.GetObject(2);
		for (int num3 = m_TaskClearShapes.Count - 1; num3 >= 0; num3--)
		{
			if (m_TaskClearShapes.get_Item(num3).taskId == num && m_TaskClearShapes.get_Item(num3).nodeId == num2)
			{
				m_TaskClearShapes.RemoveAt(num3);
			}
		}
		for (int i = 0; i < list.Size(); i++)
		{
			TaskClearShape item = list.get_Item(i);
			m_TaskClearShapes.Add(item);
		}
		ReconcileEcologyAreas();
	}

	private void OnTaskClearWorldFinish(ETaskEvent id, VarList args)
	{
		if (args == null || args.count < 2)
		{
			return;
		}
		int num = args.GetInt(0);
		int num2 = args.GetInt(1);
		bool flag = false;
		for (int num3 = m_TaskClearShapes.Count - 1; num3 >= 0; num3--)
		{
			if (m_TaskClearShapes.get_Item(num3).taskId == num && m_TaskClearShapes.get_Item(num3).nodeId == num2)
			{
				m_TaskClearShapes.RemoveAt(num3);
				flag = true;
			}
		}
		if (flag)
		{
			ReconcileEcologyAreas();
		}
	}

	public bool IsAreaTaskBlocked(int worldMapId)
	{
		return m_TaskBlockedAreaIds.Contains(worldMapId);
	}

	private void TaskBlockReconcile()
	{
		m_TaskBlockNextBuffer.Clear();
		if (m_TaskClearShapes.Count > 0)
		{
			Dictionary<int, KiboAreaData> kiboAreaDataBySceneId = GetKiboAreaDataBySceneId(AzurWorld.Instance.CurWorldId);
			if (kiboAreaDataBySceneId != null)
			{
				foreach (KeyValuePair<int, KiboAreaData> item in kiboAreaDataBySceneId)
				{
					KiboAreaData value = item.Value;
					if (value == null)
					{
						continue;
					}
					for (int i = 0; i < m_TaskClearShapes.Count; i++)
					{
						if (ShapeIntersectsKiboArea(m_TaskClearShapes.get_Item(i), value.WorldPosition, value.Radius))
						{
							m_TaskBlockNextBuffer.Add(item.Key);
							break;
						}
					}
				}
			}
		}
		bool flag = false;
		foreach (int item2 in m_TaskBlockNextBuffer)
		{
			if (m_TaskBlockedAreaIds.Add(item2))
			{
				flag = true;
				SetAreaEnemiesTaskBlockHidden(item2, hidden: true);
			}
		}
		m_TaskBlockRemoveBuffer.Clear();
		foreach (int taskBlockedAreaId in m_TaskBlockedAreaIds)
		{
			if (!m_TaskBlockNextBuffer.Contains(taskBlockedAreaId))
			{
				m_TaskBlockRemoveBuffer.Add(taskBlockedAreaId);
			}
		}
		for (int j = 0; j < m_TaskBlockRemoveBuffer.Count; j++)
		{
			int num = m_TaskBlockRemoveBuffer.get_Item(j);
			m_TaskBlockedAreaIds.Remove(num);
			flag = true;
			SetAreaEnemiesTaskBlockHidden(num, hidden: false);
		}
		if (flag)
		{
			EventAdapter<EKiboAreaEvent>.instance.Dispatch(EKiboAreaEvent.kiboAreaTaskBlockChanged);
		}
	}

	private void SetAreaEnemiesTaskBlockHidden(int worldMapId, bool hidden)
	{
		if (!m_SceneAreaDynamicObjectIds.TryGetValue(AzurWorld.Instance.CurWorldId, out var value) || !value.TryGetValue(worldMapId, out var value2))
		{
			return;
		}
		foreach (int item in value2)
		{
			AzurWorld.visbleMgr?.SetWorldObjectVisible(!hidden, item, EEntityHideSource.KiboAreaTaskBlock);
		}
	}

	private void TaskBlockOnAreaEnemyGroupCreated(int rebornPosId, int objectId)
	{
		if (m_TaskBlockedAreaIds.Count != 0 && TryGetAreaWorldMapIdByRebornPosId(rebornPosId, out var worldMapId) && m_TaskBlockedAreaIds.Contains(worldMapId))
		{
			AzurWorld.visbleMgr?.SetWorldObjectVisible(show: false, objectId, EEntityHideSource.KiboAreaTaskBlock);
		}
	}

	private bool TryGetAreaWorldMapIdByRebornPosId(int rebornPosId, out int worldMapId)
	{
		worldMapId = 0;
		if (!kiboAreaDataMap.TryGetValue(AzurWorld.Instance.CurWorldId, out var value))
		{
			return false;
		}
		foreach (KeyValuePair<int, KiboAreaData> item in value)
		{
			if (item.Value != null && item.Value.worldRebornPosConfigId == rebornPosId)
			{
				worldMapId = item.Key;
				return true;
			}
		}
		return false;
	}

	private static bool ShapeIntersectsKiboArea(in TaskClearShape shape, Vector3 areaCenter, float areaRadius)
	{
		switch (shape.rangeType)
		{
		case 0:
		{
			float num5 = areaRadius + shape.radius;
			return DistanceSqrXZ(shape.center, areaCenter) <= num5 * num5;
		}
		case 2:
		{
			float num4 = areaRadius + shape.radius;
			return (shape.center - areaCenter).sqrMagnitude <= num4 * num4;
		}
		case 1:
		{
			float num = shape.rangeSize.x * 0.5f + areaRadius;
			float num2 = shape.rangeSize.y * 0.5f + areaRadius;
			float num3 = shape.rangeSize.z * 0.5f + areaRadius;
			if (Mathf.Abs(areaCenter.x - shape.center.x) <= num && Mathf.Abs(areaCenter.y - shape.center.y) <= num2)
			{
				return Mathf.Abs(areaCenter.z - shape.center.z) <= num3;
			}
			return false;
		}
		default:
			return false;
		}
	}

	private static bool IsPointInClearShape(in TaskClearShape shape, Vector3 point)
	{
		switch (shape.rangeType)
		{
		case 0:
			return DistanceSqrXZ(shape.center, point) <= shape.radius * shape.radius;
		case 1:
			if (Mathf.Abs(point.x - shape.center.x) <= shape.rangeSize.x * 0.5f && Mathf.Abs(point.y - shape.center.y) <= shape.rangeSize.y * 0.5f)
			{
				return Mathf.Abs(point.z - shape.center.z) <= shape.rangeSize.z * 0.5f;
			}
			return false;
		case 2:
			return (shape.center - point).sqrMagnitude <= shape.radius * shape.radius;
		default:
			return false;
		}
	}

	private static float DistanceSqrXZ(Vector3 a, Vector3 b)
	{
		float num = a.x - b.x;
		float num2 = a.z - b.z;
		return num * num + num2 * num2;
	}

	private void CollectTaskBlockedRebornPosIds(List<int> result)
	{
		result.Clear();
		if (m_TaskClearShapes.Count == 0)
		{
			return;
		}
		List<KeyValuePair<int, Vector3>> kiboCandidatePoints = GetKiboCandidatePoints(AzurWorld.Instance.CurWorldId);
		if (kiboCandidatePoints == null || kiboCandidatePoints.Count == 0)
		{
			return;
		}
		for (int i = 0; i < kiboCandidatePoints.Count; i++)
		{
			for (int j = 0; j < m_TaskClearShapes.Count; j++)
			{
				if (IsPointInClearShape(m_TaskClearShapes.get_Item(j), kiboCandidatePoints.get_Item(i).Value))
				{
					result.Add(kiboCandidatePoints.get_Item(i).Key);
					break;
				}
			}
		}
	}

	private uint[] BuildBlockedPosArray()
	{
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		CollectTaskBlockedRebornPosIds(list);
		uint[] array = new uint[list.Count];
		for (int i = 0; i < list.Count; i++)
		{
			array[i] = (uint)list.get_Item(i);
		}
		AzurCollectionPool<List<int>, int>.Release(list);
		return array;
	}

	private static List<KeyValuePair<int, Vector3>> GetKiboCandidatePoints(int sceneId)
	{
		if (s_KiboCandidatePoints == null)
		{
			s_KiboCandidatePoints = new Dictionary<int, List<KeyValuePair<int, Vector3>>>();
			foreach (KeyValuePair<int, TDWorldRebornPos> item in TDBaseTable<TDWorldRebornPosTable, TDWorldRebornPos, int>.GetInstance())
			{
				TDWorldRebornPos value = item.Value;
				if (value.rowOffset != 0 && value.sceneId > 0 && value.extraConfig != null && value.extraConfig.ContainsKey("displaySlots") && value.position != null && value.position.Count >= 3)
				{
					if (!s_KiboCandidatePoints.TryGetValue(value.sceneId, out var value2))
					{
						value2 = new List<KeyValuePair<int, Vector3>>();
						s_KiboCandidatePoints.Add(value.sceneId, value2);
					}
					value2.Add(new KeyValuePair<int, Vector3>(value.id, value.position.ToVec3()));
				}
			}
		}
		s_KiboCandidatePoints.TryGetValue(sceneId, out var value3);
		return value3;
	}

	private void OnReceiveMassKiboUsedPosReq(int errorCode, object protodata)
	{
		if (!(protodata is MassKiboUsedPosReq massKiboUsedPosReq))
		{
			MJLog.LogError("[KiboArea][TaskBlock] 9184 协议解析失败，errorCode:{0}", errorCode, ELogModule.World);
			return;
		}
		MassKiboUsedPosRes massKiboUsedPosRes = ProtoFactory.Get<MassKiboUsedPosRes>();
		massKiboUsedPosRes.reqKey = massKiboUsedPosReq.reqKey;
		massKiboUsedPosRes.usedPosLists = BuildBlockedPosArray();
		NetManager.SendMessage(CSProtoIDType.CSProtoMassKiboUsedPosRes, massKiboUsedPosRes);
	}
}
