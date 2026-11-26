using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config.Base;
using Protocal.Cs;
using UnityEngine;

namespace Azur.Gameplay.World.Service.Map;

public class ServerMap
{
	private enum ObjectQueryState
	{
		Queued,
		Pending,
		Completed,
		Failed
	}

	private struct ObjectQueryRequestState
	{
		public ObjectQueryState state;

		public ulong batchId;
	}

	private struct ObjectQueryCompletion
	{
		public int objectId;

		public bool success;
	}

	private sealed class ObjectCompleteQuery : IClass
	{
		public int objectId;

		public HashSet<int> pendingObjectIds;

		public Action<bool, EObjectServerCompleteState> objectCallback;

		public Action<EObjectCompleteQueryResult> objectsCallback;

		public int successCount;

		public int failureCount;

		public EObjectServerCompleteState completeState;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public static ObjectCompleteQuery Get()
		{
			ObjectCompleteQuery objectCompleteQuery = ClassManager.Get<ObjectCompleteQuery>();
			objectCompleteQuery.pendingObjectIds = AzurCollectionPool<HashSet<int>, int>.Get();
			return objectCompleteQuery;
		}

		public void OnReset()
		{
			if (pendingObjectIds != null)
			{
				AzurCollectionPool<HashSet<int>, int>.Release(pendingObjectIds);
				pendingObjectIds = null;
			}
			objectCallback = null;
			objectsCallback = null;
			objectId = 0;
			successCount = 0;
			failureCount = 0;
			completeState = EObjectServerCompleteState.Unknown;
		}

		public void Recycle()
		{
			OnReset();
			ClassManager.Free(this);
		}

		public void InvokeCallback()
		{
			try
			{
				if (objectCallback != null)
				{
					objectCallback(failureCount == 0, completeState);
				}
				if (objectsCallback != null)
				{
					EObjectCompleteQueryResult obj = ((failureCount == 0) ? EObjectCompleteQueryResult.Success : ((successCount != 0) ? EObjectCompleteQueryResult.PartialSuccess : EObjectCompleteQueryResult.Failed));
					objectsCallback(obj);
				}
			}
			catch (Exception ex)
			{
				MJLog.LogError("[WorldObjQuery][CallbackException] objId:{0} successCount:{1} failureCount:{2} exception:{3}", objectId, successCount, failureCount, ex, ELogModule.World);
				Debug.LogException(ex);
			}
			finally
			{
				Recycle();
			}
		}
	}

	private List<EWorldObjectType> m_LocalRefreshMask = new List<EWorldObjectType> { EWorldObjectType.RandomEnemies };

	private Dictionary<EWorldObjectType, Type> m_SyncDataTypes = new Dictionary<EWorldObjectType, Type>
	{
		{
			EWorldObjectType.FixedEnemies,
			typeof(EnemyGroupSync)
		},
		{
			EWorldObjectType.AffixBoss,
			typeof(EnemyGroupSync)
		},
		{
			EWorldObjectType.ChestEnemies,
			typeof(EnemyGroupSync)
		},
		{
			EWorldObjectType.RandomEnemies,
			typeof(RandomEnemyGroupSync)
		},
		{
			EWorldObjectType.SuYaDungeonEntry,
			typeof(SuYaDungeonSync)
		}
	};

	internal Dictionary<int, ObjectServerData> m_ObjectServerDatas;

	private List<int> m_InRefershObjects;

	private List<int> m_LockObjects;

	private HashSet<int> m_PendingDeleteObjects;

	private byte m_RefreshInterval;

	private Dictionary<int, WorldMapObjCfgData> m_DynamicWorldObj;

	private readonly List<int> m_DynamicTypeQueryBuffer = new List<int>();

	private Dictionary<int, int> m_DynamicCountRecorder;

	private Dictionary<ulong, EntityServerData> m_UnitServerDatas;

	private HashSet<ulong> m_ControlObjects;

	private Dictionary<int, HashSet<ulong>> m_SceneCreateObjectAgents;

	private bool m_IsDisposed;

	private readonly Queue<int> m_PendingQueryIdQueue = new Queue<int>();

	private readonly Dictionary<int, ObjectQueryRequestState> m_QueryStateDic = new Dictionary<int, ObjectQueryRequestState>();

	private ulong m_NextQueryBatchId;

	private List<ObjectCompleteQuery> m_ObjectCompleteQueries = new List<ObjectCompleteQuery>();

	private bool m_IsClearingObjectQueries;

	private readonly Dictionary<int, ObjectQueryServerData> m_ObjectQueryServerDataDic = new Dictionary<int, ObjectQueryServerData>();

	internal void Create()
	{
		m_ObjectServerDatas = new Dictionary<int, ObjectServerData>();
		m_UnitServerDatas = new Dictionary<ulong, EntityServerData>();
		m_InRefershObjects = new List<int>();
		m_LockObjects = new List<int>();
		m_PendingDeleteObjects = new HashSet<int>();
		m_DynamicWorldObj = new Dictionary<int, WorldMapObjCfgData>();
		m_DynamicCountRecorder = new Dictionary<int, int>();
		m_ControlObjects = new HashSet<ulong>();
		m_SceneCreateObjectAgents = new Dictionary<int, HashSet<ulong>>();
	}

	internal bool TrySyncDataType(EWorldObjectType objectType)
	{
		Type value;
		return m_SyncDataTypes.TryGetValue(objectType, out value);
	}

	internal void Dispose()
	{
		m_IsDisposed = true;
		ClearWorldMapData();
	}

	internal void ClearWorldMapData()
	{
		foreach (ObjectServerData value in m_ObjectServerDatas.Values)
		{
			value.OnReset();
			ClassManager.Free(value);
		}
		m_ObjectServerDatas.Clear();
		foreach (KeyValuePair<ulong, EntityServerData> unitServerData in m_UnitServerDatas)
		{
			ClassManager.Free(unitServerData.Value);
		}
		m_UnitServerDatas.Clear();
		m_InRefershObjects.Clear();
		m_LockObjects.Clear();
		m_PendingDeleteObjects.Clear();
		m_DynamicWorldObj.Clear();
		m_DynamicTypeQueryBuffer.Clear();
		m_ControlObjects.Clear();
		m_SceneCreateObjectAgents.Clear();
		ClearObjectQueries();
	}

	internal void ResetObjectServerData(int refreshId)
	{
		if (TDWorldmapTable.IsDynamicObject(refreshId))
		{
			DeleteDynamicObject(refreshId);
			return;
		}
		TDWorldmap data = TDWorldmapTable.GetData(refreshId, AzurWorld.Instance.CurWorldId);
		if (data == null)
		{
			MJLog.LogError(StringTool.Format("无法找到对应的worldMapData-{0}-{1}", refreshId, AzurWorld.Instance.CurWorldId));
			return;
		}
		EWorldObjectType objectType = (EWorldObjectType)TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnerId).objectType;
		ObjectServerData objectServerData = GetServerData(refreshId);
		if (objectServerData == null)
		{
			objectServerData = CreateServerData(refreshId);
		}
		if (TrySyncDataType(objectType))
		{
			objectServerData.ResetSyncData();
		}
		else
		{
			objectServerData.SetDefault();
		}
		objectServerData.objectId = refreshId;
		objectServerData.active = !data.referObject;
		objectServerData.dirty = true;
		AzurWorld.service.entity.RemoveWorldData(refreshId);
		if (!m_LockObjects.Contains(refreshId))
		{
			AzurWorld.service.map.RefreshMapObjectState(refreshId, objectServerData, immediately: false, isSvrSync: false, 0uL);
			objectServerData.dirty = false;
		}
	}

	internal void ParseObjectServerData(WorldObj obj, bool refreshLogic, WorldMapCmdType cmd)
	{
		int curWorldId = AzurWorld.Instance.CurWorldId;
		int objId = (int)obj.objId;
		ObjectServerData objectServerData = GetServerData(objId);
		if (objectServerData == null)
		{
			objectServerData = CreateServerData(objId);
		}
		bool flag = cmd == WorldMapCmdType.WmctSpecial;
		bool flag2 = cmd == WorldMapCmdType.WmctDynamicRefresh;
		if (((cmd == WorldMapCmdType.WmctTimer) | flag) && !objectServerData.active && obj.active)
		{
			AzurWorld.service.entity.RemoveWorldData(objId);
		}
		if (cmd == WorldMapCmdType.WmctTimer || cmd == WorldMapCmdType.WmctSpecial || cmd == WorldMapCmdType.WmctGmResetItem)
		{
			AzurWorld.service.entity.RemoveCacheBy9103Call((int)obj.objId);
		}
		objectServerData.mapId = curWorldId;
		objectServerData.active = obj.active;
		objectServerData.complete = obj.complete;
		objectServerData.lastInteractTime = obj.time;
		objectServerData.nextRefreshTime = obj.nextTime + 10;
		objectServerData.stateData = CommonState.ParseStateData(obj.state_data);
		if (obj.pos != null)
		{
			objectServerData.bornPosition = obj.pos.ToClientPos();
			objectServerData.hasBornPositionSet = true;
		}
		TDWorldSpawner data2;
		if (obj.expand_data != null && obj.expand_data.dynamicObj != null)
		{
			int spawnerId = (int)obj.expand_data.dynamicObj.spawnerId;
			int expandId = (int)obj.expand_data.dynamicObj.expandId;
			int refreshPosId = (int)obj.expand_data.dynamicObj.refreshPosId;
			TDWorldRebornPos data = TDBaseTable<TDWorldRebornPosTable, TDWorldRebornPos, int>.GetData(refreshPosId);
			data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(spawnerId);
			Vector3 vector = objectServerData.bornPosition;
			Quaternion rot = default;
			if (flag2)
			{
				List<float> position = data.position;
				List<float> rotation = data.rotation;
				if (data.id != 0 && data.sceneId == curWorldId && data2.id != 0 && position != null && position.Count >= 3 && rotation != null && rotation.Count >= 3)
				{
					vector = position.ToVec3();
					rot = Quaternion.Euler(rotation.ToVec3());
					objectServerData.bornPosition = vector;
					objectServerData.hasBornPositionSet = true;
				}
			}
			else
			{
				rot = Quaternion.Euler(data.rotation.ToVec3());
			}
			if (!flag2 && m_DynamicCountRecorder.TryGetValue(spawnerId, out var value) && data2.DynamicLimitCount > 0 && value >= data2.DynamicLimitCount)
			{
				return;
			}
			int num = (flag2 ? refreshPosId : 0);
			WorldMapObjCfgData value2;
			if (data2.GetObjectType() == EWorldObjectType.KiboEgg)
			{
				num = refreshPosId;
			}
			else if (num <= 0 && m_DynamicWorldObj.TryGetValue(objId, out value2) && value2.dynamicRefreshPosId > 0)
			{
				num = value2.dynamicRefreshPosId;
			}
			WorldMapObjCfgData value3 = new WorldMapObjCfgData
			{
				worldMapId = objId,
				mapId = curWorldId,
				pos = vector,
				rot = rot,
				spawnerId = spawnerId,
				expandId = expandId,
				dynamicRefreshPosId = num
			};
			m_DynamicWorldObj.set_Item(objId, value3);
			if (!flag2)
			{
			}
		}
		else
		{
			TDWorldmap data3 = TDWorldmapTable.GetData(objId, curWorldId);
			if (data3 == null)
			{
				MJLog.LogError(StringTool.Format("无法找到对应的worldMapData-{0}-{1}", objId, curWorldId));
				return;
			}
			int spawnerId = data3.spawnerId;
			data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(spawnerId);
		}
		EWorldObjectType objectType = data2.GetObjectType();
		if (m_SyncDataTypes.TryGetValue(objectType, out var value4))
		{
			objectServerData.ParseSyncData(obj.expand_data, value4);
		}
		if (!m_LocalRefreshMask.Contains(objectType))
		{
			if (!objectServerData.active && objectServerData.nextRefreshTime > 0 && objectServerData.nextRefreshTime > objectServerData.lastInteractTime)
			{
				if (!m_InRefershObjects.Contains(objId))
				{
					m_InRefershObjects.Add(objId);
				}
			}
			else if (m_InRefershObjects.Contains(objId))
			{
				m_InRefershObjects.Remove(objId);
			}
		}
		if (refreshLogic)
		{
			objectServerData.dirty = true;
			if (!m_LockObjects.Contains(objId))
			{
				AzurWorld.service.map.RefreshMapObjectState(objId, objectServerData, immediately: false, isSvrSync: false, 0uL);
				objectServerData.dirty = false;
			}
			VarList varList = VarList.Get();
			varList.AddInt(objId);
			varList.AddObject(objectServerData);
			EventAdapter<EWorldObjectEvent>.instance.Dispatch(EWorldObjectEvent.ServerDataSync, varList);
		}
	}

	internal void RemoveObjectServerDataForReuse(int objId)
	{
		RemoveServerData(objId);
	}

	internal void UpdateObjectRefreshTime()
	{
		if (m_RefreshInterval > 0)
		{
			m_RefreshInterval--;
			return;
		}
		double nowServer = TimeUtility.NowServer;
		for (int i = 0; i < m_InRefershObjects.Count; i++)
		{
			int objId = m_InRefershObjects.get_Item(i);
			ObjectServerData serverData = GetServerData(objId);
			bool flag = false;
			if (serverData == null)
			{
				flag = true;
			}
			else if ((double)serverData.nextRefreshTime < nowServer && !MapBossRefreshInfo.ShouldHoldInactiveForDailyRefresh((serverData.mapId > 0) ? serverData.mapId : AzurWorld.Instance.CurWorldId, serverData.objectId))
			{
				flag = true;
			}
			if (flag)
			{
				m_InRefershObjects.RemoveAt(i);
				i--;
				RemoveServerData(objId);
			}
		}
		m_RefreshInterval = 5;
	}

	internal ObjectServerData GetServerData(int objId)
	{
		if (m_ObjectServerDatas.TryGetValue(objId, out var value))
		{
			return value;
		}
		return null;
	}

	internal bool HaveServerData(int objId)
	{
		return m_ObjectServerDatas.ContainsKey(objId);
	}

	internal WorldMapObjCfgData GetDynamicServerData(int dynamicId)
	{
		return m_DynamicWorldObj.GetValueOrDefault(dynamicId);
	}

	internal ObjectServerData CreateServerData(int objId)
	{
		if (m_ObjectServerDatas.TryGetValue(objId, out var value))
		{
			return value;
		}
		value = ClassManager.Get<ObjectServerData>();
		value.OnReset();
		value.objectId = objId;
		m_ObjectServerDatas.Add(objId, value);
		return value;
	}

	internal void RemoveServerData(int objId)
	{
		if (m_ObjectServerDatas.TryGetValue(objId, out var value))
		{
			AzurWorld.service.entity.RemoveWorldData(objId);
			value.OnReset();
			ClassManager.Free(value);
			m_ObjectServerDatas.Remove(objId);
			AzurWorld.service.map.RefreshMapObjectState(objId, null, immediately: false, isSvrSync: false, 0uL);
		}
	}

	internal bool IsObjectActive(int id)
	{
		if (TDWorldmapTable.IsDynamicObject(id) && !m_DynamicWorldObj.ContainsKey(id))
		{
			return false;
		}
		ObjectServerData serverData = GetServerData(id);
		if (serverData == null)
		{
			if (TryGetObjectQueryActiveState(id, out var isActive))
			{
				return isActive;
			}
			if (TDWorldmapTable.GetData(id, AzurWorld.Instance.CurWorldId).expandParams.ContainsKey("specialRandomBornPos"))
			{
				return false;
			}
			return true;
		}
		if (!serverData.active && !TDWorldmapTable.IsDynamicObject(id))
		{
			return TDWorldmapTable.GetData(id, AzurWorld.Instance.CurWorldId).KeepOnComplete;
		}
		return serverData.active;
	}

	internal EObjectServerCompleteState GetObjectServerCompleteState(int id)
	{
		ObjectServerData serverData = GetServerData(id);
		if (serverData != null)
		{
			if (!serverData.complete)
			{
				return EObjectServerCompleteState.UnComplete;
			}
			return EObjectServerCompleteState.Complete;
		}
		if (m_ObjectQueryServerDataDic.TryGetValue(id, out var value))
		{
			switch (value.state)
			{
			case QueryObjState.QueryObjStateInvalid:
				return EObjectServerCompleteState.NoData;
			case QueryObjState.QueryObjStateUnComplete:
				return EObjectServerCompleteState.UnComplete;
			case QueryObjState.QueryObjStateComplete:
				return EObjectServerCompleteState.Complete;
			}
		}
		return EObjectServerCompleteState.Unknown;
	}

	internal bool IsObjectMemberActive(int id, int index)
	{
		if (!IsObjectActive(id))
		{
			return false;
		}
		ObjectServerData serverData = GetServerData(id);
		if (serverData != null)
		{
			EnemyGroupSync syncData = serverData.GetSyncData<EnemyGroupSync>();
			if (syncData != null && syncData.VisibleEnemies != null)
			{
				return syncData.VisibleEnemies.Contains(index);
			}
		}
		return true;
	}

	internal void LockObjState(int objId)
	{
		if (!m_LockObjects.Contains(objId))
		{
			m_LockObjects.Add(objId);
		}
	}

	internal ObjectServerData UnlockObjState(int objId)
	{
		if (m_LockObjects.Contains(objId))
		{
			m_LockObjects.Remove(objId);
			return GetServerData(objId);
		}
		return null;
	}

	internal bool IsObjStateLocked(int objId)
	{
		return m_LockObjects.Contains(objId);
	}

	internal void MarkPendingDelete(int objId)
	{
		m_PendingDeleteObjects.Add(objId);
	}

	internal bool ConsumePendingDelete(int objId)
	{
		return m_PendingDeleteObjects.Remove(objId);
	}

	internal List<int> GetDynamicObjectsIdByType(EWorldObjectType objectType)
	{
		m_DynamicTypeQueryBuffer.Clear();
		foreach (KeyValuePair<int, WorldMapObjCfgData> item in m_DynamicWorldObj)
		{
			TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(item.Value.spawnerId);
			if (data != null && data.objectType == (int)objectType)
			{
				m_DynamicTypeQueryBuffer.Add(item.Key);
			}
		}
		if (m_DynamicTypeQueryBuffer.Count <= 0)
		{
			return null;
		}
		return m_DynamicTypeQueryBuffer;
	}

	internal List<int> GetDynamicObjects()
	{
		return m_DynamicWorldObj.Keys.ToList();
	}

	internal void ClearDynamicRecorder()
	{
		m_DynamicCountRecorder.Clear();
	}

	internal bool RefreshDynamicRecorder(int spawnerId, int newCount)
	{
		m_DynamicCountRecorder.set_Item(spawnerId, newCount);
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(spawnerId);
		if (data.DynamicLimitCount > 0 && newCount >= data.DynamicLimitCount)
		{
			List<int> list = new List<int>();
			foreach (KeyValuePair<int, WorldMapObjCfgData> item in m_DynamicWorldObj)
			{
				if (item.Value.spawnerId == spawnerId)
				{
					list.Add(item.Key);
				}
			}
			foreach (int item2 in list)
			{
				DeleteDynamicObject(item2);
			}
			return true;
		}
		return false;
	}

	internal void DeleteDynamicObject(int id)
	{
		if (m_DynamicWorldObj.TryGetValue(id, out var value))
		{
			_ = value.dynamicRefreshPosId > 0;
		}
		else
			_ = 0;
		m_DynamicWorldObj.Remove(id);
		AzurWorld.service.entity.RemoveWorldData(id);
		if (m_ObjectServerDatas.TryGetValue(id, out var value2))
		{
			value2.active = false;
			AzurWorld.service.map.RefreshMapObjectState(id, null, immediately: false, isSvrSync: false, 0uL);
		}
	}

	internal EntityServerData GenUnitServerData(ulong uuid)
	{
		if (!m_UnitServerDatas.TryGetValue(uuid, out var value))
		{
			value = ClassManager.Get<EntityServerData>();
			value.Init(uuid);
			m_UnitServerDatas.set_Item(uuid, value);
		}
		return value;
	}

	internal void AddControlObjID(int objId, FightObjType objType)
	{
		ulong monsterUUID = EntityManager.GetMonsterUUID(objId, 0, objType);
		m_ControlObjects.Add(monsterUUID);
	}

	internal void RemoveControlObjID(int objId, FightObjType objType)
	{
		ulong monsterUUID = EntityManager.GetMonsterUUID(objId, 0, objType);
		m_ControlObjects.Remove(monsterUUID);
	}

	internal bool IsControlObjID(int objId, FightObjType objType)
	{
		ulong monsterUUID = EntityManager.GetMonsterUUID(objId, 0, objType);
		return m_ControlObjects.Contains(monsterUUID);
	}

	internal void ClearControlObjID()
	{
		m_ControlObjects.Clear();
	}

	public void AddCreateObject(int objId, ulong agentUid, int objIndex = -1)
	{
		if (!m_SceneCreateObjectAgents.TryGetValue(objId, out var value))
		{
			value = new HashSet<ulong>();
			m_SceneCreateObjectAgents.Add(objId, value);
		}
		if (value.Add(agentUid))
		{
			ObjectServerData objectServerData = GetServerData(objId);
			if (objectServerData == null)
			{
				objectServerData = CreateServerData(objId);
			}
			objectServerData.AddPresenceData(agentUid, objIndex, ESvrObjPresenceState.Appear);
			AzurWorld.service.map.RefreshMapObjectState(objId, objectServerData, immediately: true, isSvrSync: true, agentUid);
			if (value.Count == 1)
			{
				VarList varList = VarList.Get();
				varList.AddInt(objId);
				EventAdapter<EWorldObjectEvent>.instance.Dispatch(EWorldObjectEvent.ServerWorldUnitAppear, varList);
			}
		}
	}

	public void RemoveCreateObject(int objId, ulong agentUid)
	{
		if (m_SceneCreateObjectAgents.TryGetValue(objId, out var value) && value.Remove(agentUid))
		{
			if (value.Count == 0)
			{
				m_SceneCreateObjectAgents.Remove(objId);
			}
			ObjectServerData objectServerData = GetServerData(objId);
			if (objectServerData == null)
			{
				objectServerData = CreateServerData(objId);
			}
			objectServerData.SetPresenceData(agentUid, ESvrObjPresenceState.Disappear);
			objectServerData.dirty = true;
			AzurWorld.service.map.RefreshMapObjectState(objId, objectServerData, immediately: true, isSvrSync: true, agentUid);
			if (!m_LockObjects.Contains(objId))
			{
				objectServerData.dirty = false;
			}
			objectServerData.RemovePresenceData(agentUid);
		}
	}

	public bool IsObjNeedCreate(int objId)
	{
		return m_SceneCreateObjectAgents.ContainsKey(objId);
	}

	private void ClearObjectQueries()
	{
		if (m_IsClearingObjectQueries || m_ObjectCompleteQueries == null)
		{
			return;
		}
		m_IsClearingObjectQueries = true;
		try
		{
			m_PendingQueryIdQueue.Clear();
			m_QueryStateDic.Clear();
			foreach (ObjectQueryServerData value2 in m_ObjectQueryServerDataDic.Values)
			{
				ClassManager.Free(value2);
			}
			m_ObjectQueryServerDataDic.Clear();
			List<ObjectCompleteQuery> value;
			using (AzurCollectionPool<List<ObjectCompleteQuery>, ObjectCompleteQuery>.Get(out value))
			{
				value.AddRange(m_ObjectCompleteQueries);
				m_ObjectCompleteQueries.Clear();
				foreach (ObjectCompleteQuery item in value)
				{
					item.failureCount += item.pendingObjectIds.Count + item.successCount;
					item.successCount = 0;
					item.completeState = EObjectServerCompleteState.Unknown;
					item.pendingObjectIds.Clear();
					item.InvokeCallback();
				}
			}
		}
		finally
		{
			m_IsClearingObjectQueries = false;
			if (m_IsDisposed && m_ObjectCompleteQueries != null)
			{
				AzurCollectionPool<List<ObjectCompleteQuery>, ObjectCompleteQuery>.Release(m_ObjectCompleteQueries);
				m_ObjectCompleteQueries = null;
			}
		}
	}

	internal bool RequestObjectInfoIfNeeded(int objId)
	{
		if (m_IsDisposed || m_IsClearingObjectQueries || !ShouldQueryObjectInfo(objId) || GetServerData(objId) != null)
		{
			return false;
		}
		if (m_QueryStateDic.ContainsKey(objId))
		{
			return true;
		}
		if (m_ObjectQueryServerDataDic.ContainsKey(objId))
		{
			return false;
		}
		m_QueryStateDic.Add(objId, new ObjectQueryRequestState
		{
			state = ObjectQueryState.Queued
		});
		m_PendingQueryIdQueue.Enqueue(objId);
		return true;
	}

	internal bool TryQueryObjectServerComplete(int objId, Action<bool, EObjectServerCompleteState> callback)
	{
		if (m_IsDisposed || m_IsClearingObjectQueries)
		{
			return false;
		}
		EObjectServerCompleteState objectServerCompleteState = GetObjectServerCompleteState(objId);
		if (objectServerCompleteState != EObjectServerCompleteState.Unknown)
		{
			try
			{
				callback?.Invoke(arg1: true, objectServerCompleteState);
			}
			catch (Exception ex)
			{
				MJLog.LogError("[WorldObjQuery][CallbackException] objId:{0} cached:true exception:{1}", objId, ex, ELogModule.World);
				Debug.LogException(ex);
			}
			return true;
		}
		if (!RequestObjectInfoIfNeeded(objId))
		{
			return false;
		}
		if (callback != null)
		{
			ObjectCompleteQuery objectCompleteQuery = ObjectCompleteQuery.Get();
			objectCompleteQuery.objectId = objId;
			objectCompleteQuery.objectCallback = callback;
			objectCompleteQuery.pendingObjectIds.Add(objId);
			m_ObjectCompleteQueries.Add(objectCompleteQuery);
		}
		return true;
	}

	internal bool TryQueryObjectsComplete(IReadOnlyList<int> objIds, Action<EObjectCompleteQueryResult> callback)
	{
		if (m_IsDisposed || m_IsClearingObjectQueries || objIds == null)
		{
			return false;
		}
		HashSet<int> value;
		using (AzurCollectionPool<HashSet<int>, int>.Get(out value))
		{
			ObjectCompleteQuery objectCompleteQuery = ObjectCompleteQuery.Get();
			bool flag = true;
			try
			{
				objectCompleteQuery.objectsCallback = callback;
				for (int i = 0; i < objIds.Count; i++)
				{
					int num = objIds.get_Item(i);
					if (value.Add(num))
					{
						if (GetObjectServerCompleteState(num) != EObjectServerCompleteState.Unknown)
						{
							objectCompleteQuery.successCount++;
						}
						else if (RequestObjectInfoIfNeeded(num))
						{
							objectCompleteQuery.pendingObjectIds.Add(num);
						}
						else
						{
							objectCompleteQuery.failureCount++;
						}
					}
				}
				if (objectCompleteQuery.successCount == 0 && objectCompleteQuery.pendingObjectIds.Count == 0)
				{
					return false;
				}
				if (objectCompleteQuery.pendingObjectIds.Count == 0)
				{
					flag = false;
					objectCompleteQuery.InvokeCallback();
				}
				else if (callback != null)
				{
					m_ObjectCompleteQueries.Add(objectCompleteQuery);
					flag = false;
				}
				return true;
			}
			catch (Exception arg)
			{
				MJLog.LogError("[WorldObjQuery][BatchStartException] exception:{0}", arg, ELogModule.World);
				throw;
			}
			finally
			{
				if (flag)
				{
					objectCompleteQuery.Recycle();
				}
			}
		}
	}

	internal ObjectQueryServerData GetObjectQueryServerData(int objId)
	{
		m_ObjectQueryServerDataDic.TryGetValue(objId, out var value);
		return value;
	}

	private bool ShouldQueryObjectInfo(int objId)
	{
		TDWorldmap data = TDWorldmapTable.GetData(objId, AzurWorld.Instance.CurWorldId);
		if (data == null)
		{
			return false;
		}
		TDWorldSpawner data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnerId);
		if (data2 == null)
		{
			return false;
		}
		return data2.basicType == 2;
	}

	internal bool TryGetObjectQueryBatch(List<int> objectIds, int maxCount, out ulong batchId)
	{
		objectIds.Clear();
		batchId = 0uL;
		if (m_IsDisposed || m_IsClearingObjectQueries || maxCount <= 0 || m_PendingQueryIdQueue.Count == 0)
		{
			return false;
		}
		batchId = checked(++m_NextQueryBatchId);
		while (objectIds.Count < maxCount && m_PendingQueryIdQueue.Count > 0)
		{
			int num = m_PendingQueryIdQueue.Dequeue();
			if (m_QueryStateDic.TryGetValue(num, out var value) && value.state == ObjectQueryState.Queued)
			{
				m_QueryStateDic.set_Item(num, new ObjectQueryRequestState
				{
					state = ObjectQueryState.Pending,
					batchId = batchId
				});
				objectIds.Add(num);
			}
		}
		return objectIds.Count > 0;
	}

	internal void ApplyObjectQueryResponse(ulong batchId, SCClientQueryObjInfo response)
	{
		if (m_IsDisposed || m_IsClearingObjectQueries || batchId == 0L)
		{
			return;
		}
		List<ObjectQueryCompletion> value;
		using (AzurCollectionPool<List<ObjectQueryCompletion>, ObjectQueryCompletion>.Get(out value))
		{
			if (response?.dataLists == null)
			{
				ApplyObjectQueryError(batchId);
				return;
			}
			foreach (ClientQueryData dataList in response.dataLists)
			{
				if (dataList == null)
				{
					continue;
				}
				int objId = (int)dataList.objId;
				if (!m_QueryStateDic.TryGetValue(objId, out var value2) || value2.state != ObjectQueryState.Pending || value2.batchId != batchId)
				{
					continue;
				}
				QueryObjState state = dataList.state;
				if ((uint)state > 2u)
				{
					m_QueryStateDic.set_Item(objId, new ObjectQueryRequestState
					{
						state = ObjectQueryState.Failed,
						batchId = batchId
					});
					m_QueryStateDic.Remove(objId);
					value.Add(new ObjectQueryCompletion
					{
						objectId = objId,
						success = false
					});
					continue;
				}
				m_QueryStateDic.set_Item(objId, new ObjectQueryRequestState
				{
					state = ObjectQueryState.Completed,
					batchId = batchId
				});
				if (!m_ObjectQueryServerDataDic.TryGetValue(objId, out var value3))
				{
					value3 = ClassManager.Get<ObjectQueryServerData>();
					m_ObjectQueryServerDataDic.Add(objId, value3);
				}
				value3.state = dataList.state;
				m_QueryStateDic.Remove(objId);
				value.Add(new ObjectQueryCompletion
				{
					objectId = objId,
					success = true
				});
			}
			int count = value.Count;
			CollectPendingQueryFailures(batchId, value);
			_ = value.Count;
			CompleteObjectQueries(value);
		}
	}

	internal void ApplyObjectQueryError(ulong batchId)
	{
		if (m_IsDisposed || m_IsClearingObjectQueries || batchId == 0L)
		{
			return;
		}
		List<ObjectQueryCompletion> value;
		using (AzurCollectionPool<List<ObjectQueryCompletion>, ObjectQueryCompletion>.Get(out value))
		{
			CollectPendingQueryFailures(batchId, value);
			CompleteObjectQueries(value);
		}
	}

	private void CollectPendingQueryFailures(ulong batchId, List<ObjectQueryCompletion> completions)
	{
		int count = completions.Count;
		foreach (KeyValuePair<int, ObjectQueryRequestState> item in m_QueryStateDic)
		{
			if (item.Value.state == ObjectQueryState.Pending && item.Value.batchId == batchId)
			{
				completions.Add(new ObjectQueryCompletion
				{
					objectId = item.Key,
					success = false
				});
			}
		}
		for (int i = count; i < completions.Count; i++)
		{
			int objectId = completions.get_Item(i).objectId;
			m_QueryStateDic.set_Item(objectId, new ObjectQueryRequestState
			{
				state = ObjectQueryState.Failed,
				batchId = batchId
			});
			m_QueryStateDic.Remove(objectId);
		}
	}

	private void CompleteObjectQueries(List<ObjectQueryCompletion> completions)
	{
		if (completions.Count == 0)
		{
			return;
		}
		List<ObjectCompleteQuery> value;
		using (AzurCollectionPool<List<ObjectCompleteQuery>, ObjectCompleteQuery>.Get(out value))
		{
			for (int num = m_ObjectCompleteQueries.Count - 1; num >= 0; num--)
			{
				ObjectCompleteQuery objectCompleteQuery = m_ObjectCompleteQueries.get_Item(num);
				foreach (ObjectQueryCompletion completion in completions)
				{
					if (objectCompleteQuery.pendingObjectIds.Remove(completion.objectId))
					{
						if (completion.success)
						{
							objectCompleteQuery.successCount++;
							objectCompleteQuery.completeState = GetObjectServerCompleteState(completion.objectId);
						}
						else
						{
							objectCompleteQuery.failureCount++;
						}
					}
				}
				if (objectCompleteQuery.pendingObjectIds.Count == 0)
				{
					m_ObjectCompleteQueries.RemoveAt(num);
					value.Add(objectCompleteQuery);
				}
			}
			foreach (ObjectCompleteQuery item in value)
			{
				item.InvokeCallback();
			}
		}
	}

	private bool TryGetObjectQueryActiveState(int objId, out bool isActive)
	{
		isActive = false;
		if (!ShouldQueryObjectInfo(objId) || !m_ObjectQueryServerDataDic.TryGetValue(objId, out var value) || value.state == QueryObjState.QueryObjStateInvalid)
		{
			return false;
		}
		isActive = value.state != QueryObjState.QueryObjStateComplete || TDWorldmapTable.GetData(objId, AzurWorld.Instance.CurWorldId).KeepOnComplete;
		return true;
	}
}
