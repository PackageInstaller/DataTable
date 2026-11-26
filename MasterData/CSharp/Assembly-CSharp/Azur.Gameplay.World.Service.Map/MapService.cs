using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.World.Proxy;
using Azur.Gameplay.World.WorldInteract;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config.Base;
using Lens.Gameplay.Story;
using Lens.Gameplay.UI;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Azur.Gameplay.World.Service.Map;

public class MapService
{
	private sealed class ObjectCompleteQueryCallback : IClass
	{
		public MapService map;

		public int objectId;

		public Action<bool, bool> callback;

		public readonly Action<bool, EObjectServerCompleteState> serverCallback;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public ObjectCompleteQueryCallback()
		{
			serverCallback = OnComplete;
		}

		public void OnReset()
		{
			map = null;
			objectId = 0;
			callback = null;
		}

		public void Recycle()
		{
			OnReset();
			ClassManager.Free(this);
		}

		private void OnComplete(bool success, EObjectServerCompleteState state)
		{
			try
			{
				bool arg = success && map.ResolveObjectCompleteState(objectId, state) == EObjectCompleteState.Complete;
				callback?.Invoke(success, arg);
			}
			finally
			{
				Recycle();
			}
		}
	}

	private bool m_IsPauseCollectInteractCacheList;

	private List<CSWorldMapObjInteract.WorldMapObjInteract> m_WorldMapInteractList;

	private List<CSWorldMapObjInteract.WorldMapObjInteract> m_WorldMapInteractCacheList;

	private Dictionary<int, Dictionary<EWorldObjectType, List<int>>> m_SceneTypeObjectCache;

	private Dictionary<int, Dictionary<EWorldObjectType, Dictionary<long, List<int>>>> m_SceneTypeAreaObjectCache;

	private float cacheTimer;

	private const float kCacheInterval = 0.1f;

	private const float kObjectQueryInterval = 0.3f;

	private const int kObjectQueryBatchSize = 100;

	private float m_ObjectQueryTimer;

	private List<int> m_ObjectQueryBatch = AzurCollectionPool<List<int>, int>.Get();

	internal LocalMap m_Local;

	internal ServerMap m_Server;

	internal MapObjectDetect m_MapObjectDetect;

	private readonly MapBossRefreshInfo m_bossRefreshInfo = new MapBossRefreshInfo();

	private bool m_ScenePrepared;

	private Dictionary<int, Dictionary<int, WorldMapObjCfgData>> m_RemoteDynamicObjCache;

	private Dictionary<int, Dictionary<int, ObjectServerData>> m_RemoteServerDataCache;

	private Dictionary<int, List<Action<int>>> m_RemoteDynamicCallbacks;

	private readonly List<int> m_RemoteDynamicTypeQueryBuffer = new List<int>();

	public MapObjectDetect mapObjectDetect => m_MapObjectDetect;

	public bool IsScenePrepared => m_ScenePrepared;

	public MapService()
	{
		m_WorldMapInteractList = new List<CSWorldMapObjInteract.WorldMapObjInteract>();
		m_WorldMapInteractCacheList = new List<CSWorldMapObjInteract.WorldMapObjInteract>();
		cacheTimer = 0f;
		m_Local = new LocalMap();
		m_Local.Create();
		m_Server = new ServerMap();
		m_Server.Create();
		m_MapObjectDetect = new MapObjectDetect();
		m_MapObjectDetect.Create();
		InitRemoteDynamic();
		m_SceneTypeObjectCache = new Dictionary<int, Dictionary<EWorldObjectType, List<int>>>();
		AzurWorld.service.net.AddListener(CSProtoIDType.CSProtoSpawnerInteractSync, OnSpawnerInteract);
		AzurWorld.service.net.AddListener(CSProtoIDType.CSProtoSpawnerInteractNtf, OnSpawnerInteract);
		GameFlow.flowEvent.Listen(EGameFlowEvent.StartScnensOperation, OnStartScnensOperation);
		GameFlow.flowEvent.Listen(EGameFlowEvent.CutWorldEnd, OnCutWorldEnd);
		GameFlow.flowEvent.Listen(EGameFlowEvent.TransferSceneComplete, OnCutWorldEnd);
	}

	public void Dispose()
	{
		AzurWorld.service.net.RemoveListener(CSProtoIDType.CSProtoSpawnerInteractSync, OnSpawnerInteract);
		AzurWorld.service.net.RemoveListener(CSProtoIDType.CSProtoSpawnerInteractNtf, OnSpawnerInteract);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.StartScnensOperation, OnStartScnensOperation);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.CutWorldEnd, OnCutWorldEnd);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.TransferSceneComplete, OnCutWorldEnd);
		m_WorldMapInteractList.Clear();
		m_WorldMapInteractCacheList.Clear();
		m_WorldMapInteractList = null;
		m_WorldMapInteractCacheList = null;
		m_IsPauseCollectInteractCacheList = false;
		cacheTimer = 0f;
		m_Server.Dispose();
		m_Server = null;
		AzurCollectionPool<List<int>, int>.Release(m_ObjectQueryBatch);
		m_ObjectQueryBatch = null;
		m_Local.Dispose();
		m_Local = null;
		DisposeRemoteDynamic();
		m_MapObjectDetect.Dispose();
		m_MapObjectDetect = null;
		m_SceneTypeObjectCache?.Clear();
		m_SceneTypeObjectCache = null;
		m_SceneTypeAreaObjectCache?.Clear();
		m_SceneTypeAreaObjectCache = null;
		m_bossRefreshInfo.Clear();
	}

	public void PrepareWorldMapData()
	{
		m_Local.InitWorldMapData();
		m_ScenePrepared = true;
		m_SceneTypeObjectCache?.Clear();
		m_SceneTypeAreaObjectCache?.Clear();
	}

	public void ClearWorldMapData()
	{
		AzurWorld.KiboAreaManager?.OnWorldMapCleared();
		m_ScenePrepared = false;
		m_Server.ClearWorldMapData();
		m_Local.ClearWorldMapData();
		m_WorldMapInteractCacheList.Clear();
		m_SceneTypeObjectCache?.Clear();
		m_SceneTypeAreaObjectCache?.Clear();
	}

	public void ResetWorldMapData()
	{
		AzurWorld.KiboAreaManager?.OnWorldMapCleared();
		m_Server.ClearWorldMapData();
		m_Local.ClearWorldMapData();
		m_Local.InitWorldMapData();
		AzurWorld.service.entity.ClearWorldData();
		m_SceneTypeObjectCache?.Clear();
		m_SceneTypeAreaObjectCache?.Clear();
	}

	public void ParseDelObject(int id)
	{
		if (m_Server.IsObjStateLocked(id))
		{
			m_Server.MarkPendingDelete(id);
		}
		else
		{
			DeleteDynamicObjectAndUnit(id);
		}
	}

	private void DeleteDynamicObjectAndUnit(int id)
	{
		WorldMapObjCfgData dynamicServerData = m_Server.GetDynamicServerData(id);
		bool num = dynamicServerData.worldMapId == id && dynamicServerData.dynamicRefreshPosId > 0;
		m_Server.DeleteDynamicObject(id);
		if (num && m_ScenePrepared && AzurWorld.WorldMapMgr != null)
		{
			AzurWorld.WorldMapMgr.DestroyKiboAreaDynamicWorldMapObject(id);
		}
	}

	public void ApplyDynamicWorldObject(WorldObj worldObj)
	{
		if (worldObj != null && m_Server != null)
		{
			uint objId = worldObj.objId;
			if (objId <= int.MaxValue && TDWorldmapTable.IsDynamicObject((int)objId) && worldObj.expand_data?.dynamicObj != null)
			{
				m_Server.ParseObjectServerData(worldObj, refreshLogic: true, WorldMapCmdType.WmctDynamicRefresh);
			}
		}
	}

	public void SyncMapInfoOnEnterScene(WorldMap mapInfo, bool reSync, WorldMapCmdType cmd)
	{
		List<WorldObj> objs = mapInfo.objs;
		if (objs == null)
		{
			return;
		}
		foreach (WorldObj item in objs)
		{
			m_Server.ParseObjectServerData(item, reSync, cmd);
		}
	}

	public void RefreshMapInfo(WorldMap mapInfo, WorldMapCmdType cmd)
	{
		uint[] delObjs = mapInfo.delObjs;
		if (delObjs != null)
		{
			uint[] array = delObjs;
			for (int i = 0; i < array.Length; i++)
			{
				int num = (int)array[i];
				ParseDelObject(num);
				EventAdapter<EWorldObjectEvent>.instance.Dispatch(EWorldObjectEvent.ServerDynamicObjDel, VarList.Get() < num < (int)mapInfo.mapId);
			}
		}
		uint[] defaultObjs = mapInfo.defaultObjs;
		if (defaultObjs != null)
		{
			uint[] array = defaultObjs;
			for (int i = 0; i < array.Length; i++)
			{
				int refreshId = (int)array[i];
				m_Server.ResetObjectServerData(refreshId);
			}
		}
		List<WorldObj> objs = mapInfo.objs;
		if (objs == null)
		{
			return;
		}
		foreach (WorldObj item in objs)
		{
			m_Server.ParseObjectServerData(item, refreshLogic: true, cmd);
		}
	}

	public void RemoveObjectServerDataForReuse(int objId)
	{
		if (AzurWorld.proxyCenter.curProxy.proxyType == EWorldType.CulTrial)
		{
			m_Server.RemoveObjectServerDataForReuse(objId);
		}
	}

	public ObjectServerData GetServerData(int objId)
	{
		return m_Server.GetServerData(objId);
	}

	public void SyncBossRefreshInfos(IList<BossRefreshInfo> infos, int mapId)
	{
		m_bossRefreshInfo.Sync(infos, mapId);
		EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshBossRefreshInfo);
	}

	public uint GetBossRefreshCount(int mapId, uint bossId)
	{
		return m_bossRefreshInfo.GetRefreshCount(mapId, bossId);
	}

	public bool TryGetBossRefreshCount(int mapId, uint bossId, out uint refreshCount)
	{
		return m_bossRefreshInfo.TryGetRefreshCount(mapId, bossId, out refreshCount);
	}

	public uint[] GetMonsterRandPropSkills(int worldMapId, int monsterIndex = 0)
	{
		ObjectServerData serverData = m_Server.GetServerData(worldMapId);
		if (serverData == null)
		{
			return null;
		}
		EnemyGroupSync syncData = serverData.GetSyncData<EnemyGroupSync>();
		if (syncData == null || syncData.MonsterRandPropSkills == null)
		{
			return null;
		}
		if (monsterIndex < 0 || monsterIndex >= syncData.MonsterRandPropSkills.Count)
		{
			return null;
		}
		return syncData.MonsterRandPropSkills.get_Item(monsterIndex);
	}

	public IReadOnlyList<uint[]> GetMonsterRandPropSkillsList(int worldMapId)
	{
		return m_Server.GetServerData(worldMapId)?.GetSyncData<EnemyGroupSync>()?.MonsterRandPropSkills;
	}

	public bool HaveServerData(int objId)
	{
		return m_Server.HaveServerData(objId);
	}

	public WorldMapObjCfgData GetDynamicData(int dynamicId)
	{
		return m_Server.GetDynamicServerData(dynamicId);
	}

	public bool IsObjectActive(int id)
	{
		if (m_Local.IsObjectActive(id) && m_Server.IsObjectActive(id))
		{
			return IsObjectNeedCreate(id);
		}
		return false;
	}

	public bool IsLocalObjectActive(int id)
	{
		return m_Local.IsObjectActive(id);
	}

	public string GetObjectActiveDebugInfo(int id)
	{
		string arg = m_Local.IsObjectActive(id).ToString();
		string arg2 = m_Server.IsObjectActive(id).ToString();
		string arg3 = IsObjectNeedCreate(id).ToString();
		return $"local-{arg} - server-{arg2} - isObject{arg3}";
	}

	public bool IsObjectMemberActive(int id, int index)
	{
		return m_Server.IsObjectMemberActive(id, index);
	}

	public bool IsObjectComplete(int id)
	{
		return GetObjectCompleteState(id) == EObjectCompleteState.Complete;
	}

	public EObjectCompleteState GetObjectCompleteState(int id)
	{
		return ResolveObjectCompleteState(id, m_Server?.GetObjectServerCompleteState(id) ?? EObjectServerCompleteState.Unknown);
	}

	private EObjectCompleteState ResolveObjectCompleteState(int id, EObjectServerCompleteState state)
	{
		switch (state)
		{
		case EObjectServerCompleteState.Complete:
			return EObjectCompleteState.Complete;
		case EObjectServerCompleteState.UnComplete:
			return EObjectCompleteState.UnComplete;
		case EObjectServerCompleteState.NoData:
			if (m_Local == null || !m_Local.IsObjectDefaultComplete(id))
			{
				return EObjectCompleteState.UnComplete;
			}
			return EObjectCompleteState.Complete;
		case EObjectServerCompleteState.Unknown:
			if (m_Local == null || !m_Local.IsObjectDefaultComplete(id))
			{
				return EObjectCompleteState.Unknown;
			}
			return EObjectCompleteState.Complete;
		default:
			return EObjectCompleteState.Unknown;
		}
	}

	public bool TryQueryObjectComplete(int objId, Action<bool, bool> callback)
	{
		if (m_Server == null)
		{
			return false;
		}
		if (callback == null)
		{
			return m_Server.TryQueryObjectServerComplete(objId, null);
		}
		ObjectCompleteQueryCallback objectCompleteQueryCallback = ClassManager.Get<ObjectCompleteQueryCallback>();
		objectCompleteQueryCallback.map = this;
		objectCompleteQueryCallback.objectId = objId;
		objectCompleteQueryCallback.callback = callback;
		bool flag = false;
		try
		{
			flag = m_Server.TryQueryObjectServerComplete(objId, objectCompleteQueryCallback.serverCallback);
			return flag;
		}
		finally
		{
			if (!flag)
			{
				objectCompleteQueryCallback.Recycle();
			}
		}
	}

	public bool TryQueryObjectsComplete(IReadOnlyList<int> objIds, Action<EObjectCompleteQueryResult> callback)
	{
		if (m_Server != null)
		{
			return m_Server.TryQueryObjectsComplete(objIds, callback);
		}
		return false;
	}

	public bool IsObjectNeedCreate(int id)
	{
		if (TDWorldmapTable.IsDynamicObject(id))
		{
			return true;
		}
		if (!m_Local.IsObjNeedCreate(id))
		{
			return m_Server.IsObjNeedCreate(id);
		}
		return true;
	}

	public bool IsServerObjectNeedCreate(int id)
	{
		return m_Server.IsObjNeedCreate(id);
	}

	public void MarkObjectActiveState(int objId, bool isActive, bool immediately = false)
	{
		m_Local.MarkObjectActiveState(objId, isActive);
		RefreshMapObjectState(objId, null, immediately, isSvrSync: false, 0uL);
	}

	public void Refreshing(float deltaTime)
	{
		cacheTimer += deltaTime;
		if (cacheTimer > 0.1f)
		{
			cacheTimer = 0f;
			if (!m_IsPauseCollectInteractCacheList)
			{
				SendChangeData(m_WorldMapInteractCacheList);
			}
			else if (m_WorldMapInteractCacheList.Count > 0)
			{
				m_WorldMapInteractCacheList.Clear();
			}
		}
		SendChangeData(m_WorldMapInteractList);
		m_Server.UpdateObjectRefreshTime();
		UpdateObjectQuery(deltaTime);
	}

	private void UpdateObjectQuery(float deltaTime)
	{
		m_ObjectQueryTimer += deltaTime;
		ServerMap server = m_Server;
		if (server == null || m_ObjectQueryTimer < 0.3f || !server.TryGetObjectQueryBatch(m_ObjectQueryBatch, 100, out var batchId))
		{
			return;
		}
		m_ObjectQueryTimer = 0f;
		CSClientQueryObjInfo cSClientQueryObjInfo = ProtoFactory.Get<CSClientQueryObjInfo>();
		cSClientQueryObjInfo.objIds = new uint[m_ObjectQueryBatch.Count];
		for (int i = 0; i < m_ObjectQueryBatch.Count; i++)
		{
			cSClientQueryObjInfo.objIds[i] = (uint)m_ObjectQueryBatch.get_Item(i);
		}
		try
		{
			NetManager.SendMessage(CSProtoIDType.CSProtoClientQueryObjInfo, cSClientQueryObjInfo, (int errorCode, object msgData) =>
			{
				OnObjectQueryInfo(server, batchId, errorCode, msgData);
			}, isMask: false);
		}
		catch (Exception arg)
		{
			MJLog.LogError("[WorldObjQuery][SendException] batchId:{0} exception:{1}", batchId, arg, ELogModule.World);
			throw;
		}
	}

	private static void OnObjectQueryInfo(ServerMap server, ulong batchId, int errorCode, object msgData)
	{
		try
		{
			if (errorCode != 0 || !(msgData is SCClientQueryObjInfo response))
			{
				server.ApplyObjectQueryError(batchId);
			}
			else
			{
				server.ApplyObjectQueryResponse(batchId, response);
			}
		}
		catch (Exception arg)
		{
			MJLog.LogError("[WorldObjQuery][ResponseException] batchId:{0} exception:{1}", batchId, arg, ELogModule.World);
			throw;
		}
	}

	private void SendChangeData(List<CSWorldMapObjInteract.WorldMapObjInteract> list)
	{
		if (list != null && list.Count > 0)
		{
			StoreManager.GetStore<WorldObjStore>().InteractObject(list);
			list.Clear();
		}
	}

	public void LockObjState(int objId)
	{
		m_Server.LockObjState(objId);
	}

	public void UnlockObjState(int objId, bool forceRefresh = false)
	{
		bool flag = m_Server.ConsumePendingDelete(objId);
		ObjectServerData objectServerData = m_Server.UnlockObjState(objId);
		if (flag)
		{
			if (objectServerData != null)
			{
				objectServerData.dirty = false;
			}
			DeleteDynamicObjectAndUnit(objId);
		}
		else if (objectServerData != null && (objectServerData.dirty | forceRefresh))
		{
			RefreshMapObjectState(objId, objectServerData, immediately: false, isSvrSync: false, 0uL);
		}
	}

	public void RefreshMapObjectState(int objId, ObjectServerData data = null, bool immediately = false, bool isSvrSync = false, ulong serverAgentUid = 0uL)
	{
		if (m_ScenePrepared)
		{
			AzurWorld.WorldMapMgr.RefreshMapObjectState(objId, data, immediately, isSvrSync, serverAgentUid);
		}
	}

	public bool IsObjStateLocked(int objId)
	{
		return m_Server.IsObjStateLocked(objId);
	}

	private void OnSpawnerInteract(int errorcode, object msgdata)
	{
		List<SpawnerInteractInfo> list = null;
		bool flag = false;
		if (msgdata is CSSpawnerInteractSync cSSpawnerInteractSync)
		{
			m_Server.ClearDynamicRecorder();
			list = cSSpawnerInteractSync.infos;
		}
		if (msgdata is CSSpawnerInteractNtf cSSpawnerInteractNtf)
		{
			list = cSSpawnerInteractNtf.infos;
			flag = true;
		}
		if (list == null)
		{
			return;
		}
		foreach (SpawnerInteractInfo item in list)
		{
			int id = (int)item.id;
			int count = (int)item.count;
			if (m_Server.RefreshDynamicRecorder(id, count) & flag)
			{
				WorldAdapter.ShowFlyMsg(TDWordsTable.Get("notice_item_reachlimit", TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(id).name));
			}
		}
	}

	public void TryInteractObject(int worldObjectId, int entityId = 0, bool isAddList = false, WorldObjInteractType isOperation = WorldObjInteractType.InteractNormal, bool isCache = false, OnNetMsgCallback callBack = null, int toolTypeId = 0, int toolCfgId = 0, ExtWorldContext extraContext = null, uint elementId = 0u, uint dropType = 0u)
	{
		TryInteractObject(InteractType.Default, 0, worldObjectId, entityId, isAddList, isOperation, isCache, callBack, toolTypeId, toolCfgId, extraContext, elementId, dropType);
	}

	public void TryInteractObject(InteractType interactType, int interactId, int worldObjectId, int entityId = 0, bool isAddList = false, WorldObjInteractType isOperation = WorldObjInteractType.InteractNormal, bool isCache = false, OnNetMsgCallback callBack = null, int toolTypeId = 0, int toolCfgId = 0, ExtWorldContext extraContext = null, uint elementId = 0u, uint dropType = 0u)
	{
		StoreManager.GetStore<WorldObjStore>();
		Vector3 zero = Vector3.zero;
		int num = 0;
		if (entityId == 0)
		{
			WorldUnit worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit(worldObjectId);
			zero = worldMapUnit.BornPos;
			num = worldMapUnit.SpawnerId;
			TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(num);
			foreach (int item in TDGameExtend.listVal(TDGameTable.GetData("WORLD_INTERACT_OBJECT_TYPE_MOVING")))
			{
				if (data.objectType == item)
				{
					zero = worldMapUnit.GetCurrentPos();
					break;
				}
			}
		}
		else
		{
			Entity entity = EntityManager.GetEntity(entityId).entity;
			zero = entity.data.transform.position;
			if (entity.data is WorldEntityData worldEntityData)
			{
				num = worldEntityData.spawnerId;
			}
		}
		TryInteractObjectAtPosition(worldObjectId, num, zero, callBack, extraContext, interactId, isAddList, isOperation, isCache, toolTypeId, toolCfgId, elementId, dropType);
	}

	public void TryInteractObjectAtPosition(int worldObjectId, int spawnerId, Vector3 objPos, OnNetMsgCallback callBack = null, ExtWorldContext extraContext = null, int interactId = 0, bool isAddList = false, WorldObjInteractType isOperation = WorldObjInteractType.InteractNormal, bool isCache = false, int toolTypeId = 0, int toolCfgId = 0, uint elementId = 0u, uint dropType = 0u)
	{
		WorldObjStore store = StoreManager.GetStore<WorldObjStore>();
		objPos.y += WorldHelper.GetRewradHeight(spawnerId);
		WorldObj worldObj = ProtoFactory.Get<WorldObj>();
		worldObj.objId = (uint)worldObjectId;
		worldObj.state_data = ProtoFactory.Get<WorldObj.StateData>();
		worldObj.complete = true;
		worldObj.pos = objPos.ToServerPos();
		CSWorldMapObjInteract.WorldMapObjInteract worldMapObjInteract = ProtoFactory.Get<CSWorldMapObjInteract.WorldMapObjInteract>();
		worldMapObjInteract.obj = worldObj;
		worldMapObjInteract.pos = objPos.ToServerPos();
		worldMapObjInteract.interactType = (uint)isOperation;
		worldMapObjInteract.toolType = toolTypeId;
		worldMapObjInteract.interactId = (uint)interactId;
		worldMapObjInteract.toolCfgId = (uint)toolCfgId;
		worldMapObjInteract.extContext = extraContext;
		worldMapObjInteract.elementId = elementId;
		worldMapObjInteract.dropType = dropType;
		if (isAddList)
		{
			if (isCache)
			{
				m_WorldMapInteractCacheList.Add(worldMapObjInteract);
			}
			else
			{
				m_WorldMapInteractList.Add(worldMapObjInteract);
			}
		}
		else
		{
			store.InteractObject(worldMapObjInteract, callBack);
		}
	}

	public void TryGetStepReward(uint step, int interactId, int worldObjectId, int entityId = 0, bool isAddList = false, WorldObjInteractType isOperation = WorldObjInteractType.InteractNormal, bool isCache = false, OnNetMsgCallback callBack = null)
	{
		WorldObjStore store = StoreManager.GetStore<WorldObjStore>();
		Vector3 zero = Vector3.zero;
		int num = 0;
		if (entityId == 0)
		{
			WorldUnit worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit(worldObjectId);
			if (worldMapUnit == null)
			{
				return;
			}
			zero = worldMapUnit.BornPos;
			num = worldMapUnit.SpawnerId;
			TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(num);
			foreach (int item in TDGameExtend.listVal(TDGameTable.GetData("WORLD_INTERACT_OBJECT_TYPE_MOVING")))
			{
				if (data.objectType == item)
				{
					zero = worldMapUnit.GetCurrentPos();
					break;
				}
			}
		}
		else
		{
			Entity entity = EntityManager.GetEntity(entityId).entity;
			zero = entity.data.transform.position;
			if (entity.data is WorldEntityData worldEntityData)
			{
				num = worldEntityData.spawnerId;
			}
		}
		zero.y += WorldHelper.GetRewradHeight(num);
		WorldObj worldObj = ProtoFactory.Get<WorldObj>();
		worldObj.objId = (uint)worldObjectId;
		worldObj.state_data = ProtoFactory.Get<WorldObj.StateData>();
		worldObj.state_data.step = step;
		worldObj.state_data.complete = true;
		worldObj.complete = false;
		worldObj.pos = zero.ToServerPos();
		CSWorldMapObjInteract.WorldMapObjInteract worldMapObjInteract = ProtoFactory.Get<CSWorldMapObjInteract.WorldMapObjInteract>();
		worldMapObjInteract.obj = worldObj;
		worldMapObjInteract.pos = zero.ToServerPos();
		worldMapObjInteract.interactType = (uint)isOperation;
		worldMapObjInteract.interactId = (uint)interactId;
		if (isAddList)
		{
			if (isCache)
			{
				m_WorldMapInteractCacheList.Add(worldMapObjInteract);
			}
			else
			{
				m_WorldMapInteractList.Add(worldMapObjInteract);
			}
		}
		else
		{
			store.InteractObject(worldMapObjInteract, callBack);
		}
	}

	public EntityServerData GenUnitServerData(ulong uuid)
	{
		return m_Server.GenUnitServerData(uuid);
	}

	public List<int> GetAllInActiveObj()
	{
		Dictionary<int, ObjectServerData> objectServerDatas = m_Server.m_ObjectServerDatas;
		if (objectServerDatas == null)
		{
			return null;
		}
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, ObjectServerData> item in objectServerDatas)
		{
			ObjectServerData value = item.Value;
			TDWorldmap data = TDWorldmapTable.GetData(value.objectId, AzurWorld.Instance.CurWorldId);
			if (!(data == null) && data.GetCommonTagList.Contains(StoryConst.StoryAlwaysShowTag) && !value.active)
			{
				list.Add(value.objectId);
			}
		}
		return list;
	}

	public List<int> GetObjectsIdByTypeFromRebornPos(EWorldObjectType objectType)
	{
		return m_Server.GetDynamicObjectsIdByType(objectType);
	}

	public static bool IsDynamicMapObjectType(EWorldObjectType objectType)
	{
		if (objectType != EWorldObjectType.AffixBoss)
		{
			return objectType == EWorldObjectType.KiboEgg;
		}
		return true;
	}

	public List<int> GetObjectsIdByType(EWorldObjectType objectType)
	{
		return GetObjectsIdByType(AzurWorld.Instance.CurWorldId, objectType);
	}

	public List<int> GetObjectsIdByType(int sceneId, EWorldObjectType objectType)
	{
		return GetObjectsIdByType(sceneId, objectType, null);
	}

	public List<int> GetObjectsIdByType(int sceneId, EWorldObjectType objectType, params int[] worldAreaIdsFilter)
	{
		bool num = worldAreaIdsFilter != null && worldAreaIdsFilter.Length != 0;
		List<int> orBuildObjectsIdByTypeBase = GetOrBuildObjectsIdByTypeBase(sceneId, objectType);
		if (!num)
		{
			return orBuildObjectsIdByTypeBase;
		}
		if (orBuildObjectsIdByTypeBase == null || orBuildObjectsIdByTypeBase.Count == 0)
		{
			return null;
		}
		return GetOrBuildObjectsIdByTypeArea(sceneId, objectType, orBuildObjectsIdByTypeBase, worldAreaIdsFilter);
	}

	private List<int> GetOrBuildObjectsIdByTypeBase(int sceneId, EWorldObjectType objectType)
	{
		if (m_SceneTypeObjectCache != null && m_SceneTypeObjectCache.TryGetValue(sceneId, out var value) && value != null && value.TryGetValue(objectType, out var value2))
		{
			return value2;
		}
		List<int> list = BuildObjectsIdByTypeBase(sceneId, objectType);
		if (list == null && sceneId == AzurWorld.Instance.CurWorldId && !m_ScenePrepared)
		{
			return list;
		}
		if (m_SceneTypeObjectCache == null)
		{
			m_SceneTypeObjectCache = new Dictionary<int, Dictionary<EWorldObjectType, List<int>>>();
		}
		if (!m_SceneTypeObjectCache.TryGetValue(sceneId, out value) || value == null)
		{
			value = new Dictionary<EWorldObjectType, List<int>>();
			m_SceneTypeObjectCache.set_Item(sceneId, value);
		}
		value.set_Item(objectType, list);
		return list;
	}

	private List<int> BuildObjectsIdByTypeBase(int sceneId, EWorldObjectType objectType)
	{
		bool flag = objectType == EWorldObjectType.Playable;
		int curWorldId = AzurWorld.Instance.CurWorldId;
		if (sceneId == curWorldId)
		{
			List<int> objectsIdByType = m_Local.GetObjectsIdByType(objectType);
			if (objectsIdByType == null || objectsIdByType.Count == 0)
			{
				return null;
			}
			List<int> list = new List<int>(objectsIdByType.Count);
			for (int i = 0; i < objectsIdByType.Count; i++)
			{
				int num = objectsIdByType.get_Item(i);
				TDWorldmap data = TDWorldmapTable.GetData(num, sceneId);
				if (!ShouldSkipWorldMapInTypeQuery(data) && (!flag || IsPlayableShowOnMap(data)))
				{
					list.Add(num);
				}
			}
			if (list.Count <= 0)
			{
				return null;
			}
			return list;
		}
		TDWorldmapTable.ChangeLoadedWorldMapTable(sceneId, isAddition: true);
		IReadOnlyList<int> worldMapsByCityId = TDWorldmapTable.GetWorldMapsByCityId(sceneId);
		if (worldMapsByCityId == null || worldMapsByCityId.Count == 0)
		{
			return null;
		}
		List<int> list2 = new List<int>();
		for (int j = 0; j < worldMapsByCityId.Count; j++)
		{
			int num2 = worldMapsByCityId.get_Item(j);
			TDWorldmap data2 = TDWorldmapTable.GetData(num2, sceneId);
			if (!ShouldSkipWorldMapInTypeQuery(data2))
			{
				TDWorldSpawner data3 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data2.spawnerId);
				if (!(data3 == null) && data3.objectType == (int)objectType && (!flag || IsPlayableShowOnMap(data2)))
				{
					list2.Add(num2);
				}
			}
		}
		if (list2.Count <= 0)
		{
			return null;
		}
		return list2;
	}

	private List<int> GetOrBuildObjectsIdByTypeArea(int sceneId, EWorldObjectType objectType, List<int> baseList, int[] worldAreaIdsFilter)
	{
		long key = ComputeWorldAreaFilterKey(worldAreaIdsFilter);
		if (m_SceneTypeAreaObjectCache != null && m_SceneTypeAreaObjectCache.TryGetValue(sceneId, out var value) && value != null && value.TryGetValue(objectType, out var value2) && value2 != null && value2.TryGetValue(key, out var value3))
		{
			return value3;
		}
		List<int> list = new List<int>(baseList.Count);
		for (int i = 0; i < baseList.Count; i++)
		{
			int num = baseList.get_Item(i);
			TDWorldmap data = TDWorldmapTable.GetData(num, sceneId);
			if (!(data == null) && MatchesWorldAreaIdsFilter(data, worldAreaIdsFilter))
			{
				list.Add(num);
			}
		}
		List<int> list2 = ((list.Count > 0) ? list : null);
		if (m_SceneTypeAreaObjectCache == null)
		{
			m_SceneTypeAreaObjectCache = new Dictionary<int, Dictionary<EWorldObjectType, Dictionary<long, List<int>>>>();
		}
		if (!m_SceneTypeAreaObjectCache.TryGetValue(sceneId, out value) || value == null)
		{
			value = new Dictionary<EWorldObjectType, Dictionary<long, List<int>>>();
			m_SceneTypeAreaObjectCache.set_Item(sceneId, value);
		}
		if (!value.TryGetValue(objectType, out value2) || value2 == null)
		{
			value2 = new Dictionary<long, List<int>>();
			value.set_Item(objectType, value2);
		}
		value2.set_Item(key, list2);
		return list2;
	}

	private static long ComputeWorldAreaFilterKey(int[] worldAreaIdsFilter)
	{
		long num = 17L;
		for (int i = 0; i < worldAreaIdsFilter.Length; i++)
		{
			num = num * 31 + worldAreaIdsFilter[i];
		}
		return num * 31 + worldAreaIdsFilter.Length;
	}

	private static bool ShouldSkipWorldMapInTypeQuery(TDWorldmap mapData)
	{
		if (!(mapData == null))
		{
			return mapData.isstory == 1;
		}
		return true;
	}

	private static bool IsPlayableShowOnMap(TDWorldmap mapData)
	{
		if (mapData.expandId == 0)
		{
			return false;
		}
		TDPlayable data = TDBaseTable<TDPlayableTable, TDPlayable, int>.GetData(mapData.expandId, showErrorTips: false);
		if (data == null)
		{
			return false;
		}
		if (TDGameTable.IsExcludePlayableType(data.type))
		{
			return false;
		}
		TDPlayableType data2 = TDBaseTable<TDPlayableTypeTable, TDPlayableType, int>.GetData(data.type, showErrorTips: false);
		if (data2 == null)
		{
			return false;
		}
		return data2.isShowOnMap;
	}

	private static bool MatchesWorldAreaIdsFilter(TDWorldmap mapData, int[] worldAreaIdsFilter)
	{
		if (worldAreaIdsFilter == null || worldAreaIdsFilter.Length == 0)
		{
			return false;
		}
		List<int> worldAreaIds = mapData.worldAreaIds;
		if (worldAreaIds == null || worldAreaIds.Count == 0)
		{
			return false;
		}
		foreach (int item in worldAreaIdsFilter)
		{
			if (worldAreaIds.Contains(item))
			{
				return true;
			}
		}
		return false;
	}

	public List<int> GetDynamicObjects()
	{
		return m_Server.GetDynamicObjects();
	}

	public void TryInteractState(int objId, CommonState.StateData stateData, Vector3 targetPos, DestructibleAttack attackRecords = null, bool isAddList = true, bool isCache = true)
	{
		WorldObj worldObj = ProtoFactory.Get<WorldObj>();
		worldObj.objId = (uint)objId;
		worldObj.state_data = ProtoFactory.Get<WorldObj.StateData>();
		CommonState.ParseStateProtoData(worldObj.state_data, stateData);
		CSWorldMapObjInteract.WorldMapObjInteract worldMapObjInteract = ProtoFactory.Get<CSWorldMapObjInteract.WorldMapObjInteract>();
		worldMapObjInteract.obj = worldObj;
		worldMapObjInteract.pos = targetPos.ToServerPos();
		worldMapObjInteract.interactType = (uint)stateData.interactType;
		worldMapObjInteract.toolType = stateData.toolInteractType;
		worldMapObjInteract.toolCfgId = (uint)stateData.toolInteractCfgId;
		if (attackRecords != null)
		{
			worldMapObjInteract.roleAttack = attackRecords;
		}
		if (isAddList)
		{
			if (isCache)
			{
				m_WorldMapInteractCacheList.Add(worldMapObjInteract);
			}
			else
			{
				m_WorldMapInteractList.Add(worldMapObjInteract);
			}
			if (m_IsPauseCollectInteractCacheList)
			{
				m_WorldMapInteractCacheList.Clear();
			}
		}
	}

	private void OnStartScnensOperation(EGameFlowEvent id, VarList args = null)
	{
		m_IsPauseCollectInteractCacheList = true;
		m_WorldMapInteractCacheList.Clear();
		m_WorldMapInteractList.Clear();
	}

	private void OnCutWorldEnd(EGameFlowEvent id, VarList args = null)
	{
		m_IsPauseCollectInteractCacheList = false;
	}

	public bool IsObjectControl(int objId, FightObjType objtype = FightObjType.FOMonster)
	{
		if (IsOwningMultiPlayerMode())
		{
			return true;
		}
		if (AzurWorld.Instance.IsMulitPlayerOnlineMode)
		{
			return m_Server.IsControlObjID(objId, objtype);
		}
		return true;
	}

	public bool IsOwningMultiPlayerMode()
	{
		if (AzurWorld.Instance.OnlineMode == SceneMode.SceneModeMultiWorld)
		{
			return true;
		}
		return false;
	}

	private void HandleControlOwner(MultipleAoiRecord dt, bool isAdd, ulong agentUid)
	{
		switch (dt.objType)
		{
		case FightObjType.FOMonster:
		case FightObjType.FOMobMonster:
			HandleMonsterControl(dt, isAdd, agentUid);
			break;
		case FightObjType.FOKiboDuelPet:
		case FightObjType.FOKiboDuelTower:
		case FightObjType.FOKiboDuelThisClam:
			if (AzurWorld.NestCoopKiboDuelMgr.IsInKiboDuel())
			{
				AzurWorld.NestCoopKiboDuelMgr.HandleOwnerControl(dt, isAdd, agentUid);
			}
			if (AzurWorld.KiboDuelArenaMgr.IsInKiBoDuel())
			{
				AzurWorld.KiboDuelArenaMgr.HandleOwnerControl(dt, isAdd, agentUid);
			}
			break;
		case FightObjType.FOSummoner:
			ServiceProxy.Instance.Get<SummonService>().HandleOwnerControl(dt, isAdd, agentUid);
			break;
		case FightObjType.FOMapItem:
		{
			EPlayerNetworkState ePlayerNetworkState = ((!isAdd) ? EPlayerNetworkState.RemoteControlled : EPlayerNetworkState.LocalControlled);
			dt.playerNetworkState = ePlayerNetworkState;
			AliveEntity aliveEntity = EntityManager.GetAliveEntityByUUIDFast(dt.entityGuid)?.GetEntity<AliveEntity>();
			if (aliveEntity != null)
			{
				aliveEntity.data.SetPlayerNetworkState(ePlayerNetworkState);
				if (aliveEntity.data.entityType == EEntityType.WeatherEntity)
				{
					aliveEntity.Transmit(ETransmitType.SyncWeatherControlState, null);
				}
			}
			break;
		}
		}
	}

	private void HandleMonsterControl(MultipleAoiRecord dt, bool isAdd, ulong agentUid)
	{
		int objId = (int)dt.objId;
		if (isAdd)
		{
			m_Server.AddControlObjID(objId, dt.objType);
		}
		else
		{
			m_Server.RemoveControlObjID(objId, dt.objType);
		}
		if (dt.objType == FightObjType.FOMobMonster)
		{
			AzurWorld.EnemyGroupMgr.RefreshObjectControl(agentUid);
		}
		else
		{
			AzurWorld.WorldMapMgr.RefreshMapObjectControl(objId);
		}
	}

	public void SyncControlOwnerAdd(SCControlChangeByAdd scControlChangeByAdd)
	{
		ulong agentUid = scControlChangeByAdd.agentUid;
		if (AzurWorld.service.TryGetMultipleAoiRecord(agentUid, out var dt))
		{
			HandleControlOwner(dt, isAdd: true, agentUid);
		}
	}

	public void SyncControlOwnerDel(SCControlChangeByDel scControlChangeByDel)
	{
		ulong agentUid = scControlChangeByDel.agentUid;
		if (AzurWorld.service.TryGetMultipleAoiRecord(agentUid, out var dt))
		{
			HandleControlOwner(dt, isAdd: false, agentUid);
		}
	}

	private void InitRemoteDynamic()
	{
		m_RemoteDynamicObjCache = new Dictionary<int, Dictionary<int, WorldMapObjCfgData>>();
		m_RemoteServerDataCache = new Dictionary<int, Dictionary<int, ObjectServerData>>();
		m_RemoteDynamicCallbacks = new Dictionary<int, List<Action<int>>>();
		AzurWorld.service.net.AddListener(CSProtoIDType.SCProtoDynamicObjInfosSync, OnRemoteDynamicObjInfosSync);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnServerDayChange, OnDayChangeClearRemoteCache);
	}

	private void DisposeRemoteDynamic()
	{
		AzurWorld.service.net.RemoveListener(CSProtoIDType.SCProtoDynamicObjInfosSync, OnRemoteDynamicObjInfosSync);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnServerDayChange, OnDayChangeClearRemoteCache);
		m_RemoteDynamicObjCache.Clear();
		m_RemoteDynamicObjCache = null;
		m_RemoteServerDataCache.Clear();
		m_RemoteServerDataCache = null;
		m_RemoteDynamicCallbacks.Clear();
		m_RemoteDynamicCallbacks = null;
	}

	private void RequestRemoteDynamicObjects(int sceneId, Action<int> callback)
	{
		if (sceneId == AzurWorld.Instance.CurWorldId)
		{
			return;
		}
		if (m_RemoteDynamicObjCache.ContainsKey(sceneId))
		{
			callback?.Invoke(sceneId);
			return;
		}
		bool flag = m_RemoteDynamicCallbacks.TryGetValue(sceneId, out var value);
		if (!flag)
		{
			value = new List<Action<int>>();
			m_RemoteDynamicCallbacks.set_Item(sceneId, value);
		}
		if (callback != null)
		{
			value.Add(callback);
		}
		if (!flag)
		{
			CSUint32 cSUint = ProtoFactory.Get<CSUint32>();
			cSUint.u32 = (uint)sceneId;
			NetManager.SendMessage(CSProtoIDType.SCProtoDynamicObjInfosReq, cSUint, null, isMask: false);
		}
	}

	private void OnRemoteDynamicObjInfosSync(int errorcode, object msgdata)
	{
		if (!(msgdata is SCDynamicObjInfosSync sCDynamicObjInfosSync))
		{
			return;
		}
		int mapId = (int)sCDynamicObjInfosSync.mapId;
		if (!m_RemoteDynamicObjCache.TryGetValue(mapId, out var value))
		{
			value = new Dictionary<int, WorldMapObjCfgData>();
			m_RemoteDynamicObjCache.set_Item(mapId, value);
		}
		if (!m_RemoteServerDataCache.TryGetValue(mapId, out var value2))
		{
			value2 = new Dictionary<int, ObjectServerData>();
			m_RemoteServerDataCache.set_Item(mapId, value2);
		}
		foreach (WorldObj obj in sCDynamicObjInfosSync.objs)
		{
			int objId = (int)obj.objId;
			ObjectServerData objectServerData = new ObjectServerData
			{
				objectId = objId,
				mapId = mapId,
				active = obj.active,
				complete = obj.complete,
				lastInteractTime = obj.time,
				nextRefreshTime = obj.nextTime,
				stateData = CommonState.ParseStateData(obj.state_data)
			};
			if (obj.pos != null)
			{
				objectServerData.bornPosition = obj.pos.ToClientPos();
				objectServerData.hasBornPositionSet = true;
			}
			value2.set_Item(objId, objectServerData);
			if (obj.expand_data?.dynamicObj != null)
			{
				int spawnerId = (int)obj.expand_data.dynamicObj.spawnerId;
				int expandId = (int)obj.expand_data.dynamicObj.expandId;
				int refreshPosId = (int)obj.expand_data.dynamicObj.refreshPosId;
				TDWorldRebornPos data = TDBaseTable<TDWorldRebornPosTable, TDWorldRebornPos, int>.GetData(refreshPosId);
				WorldMapObjCfgData value3 = new WorldMapObjCfgData
				{
					worldMapId = objId,
					mapId = mapId,
					pos = objectServerData.bornPosition,
					rot = ((data != null) ? Quaternion.Euler(data.rotation.ToVec3()) : Quaternion.identity),
					spawnerId = spawnerId,
					expandId = expandId,
					dynamicRefreshPosId = refreshPosId
				};
				value.set_Item(objId, value3);
			}
		}
		if (sCDynamicObjInfosSync.extra != null)
		{
			SyncBossRefreshInfos(sCDynamicObjInfosSync.extra.bossRefreshInfos, mapId);
		}
		if (!m_RemoteDynamicCallbacks.TryGetValue(mapId, out var value4))
		{
			return;
		}
		foreach (Action<int> item in value4)
		{
			item?.Invoke(mapId);
		}
		value4.Clear();
		m_RemoteDynamicCallbacks.Remove(mapId);
	}

	private List<int> QueryRemoteDynamicObjectsIdByType(int sceneId, EWorldObjectType objectType)
	{
		m_RemoteDynamicTypeQueryBuffer.Clear();
		if (!m_RemoteDynamicObjCache.TryGetValue(sceneId, out var value))
		{
			return null;
		}
		foreach (KeyValuePair<int, WorldMapObjCfgData> item in value)
		{
			TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(item.Value.spawnerId);
			if (data != null && data.objectType == (int)objectType)
			{
				m_RemoteDynamicTypeQueryBuffer.Add(item.Key);
			}
		}
		if (m_RemoteDynamicTypeQueryBuffer.Count <= 0)
		{
			return null;
		}
		return m_RemoteDynamicTypeQueryBuffer;
	}

	public void GetRemoteDynamicObjectsIdByType(int sceneId, EWorldObjectType objectType, Action<List<int>> callback = null)
	{
		RequestRemoteDynamicObjects(sceneId, (int _) =>
		{
			List<int> obj = QueryRemoteDynamicObjectsIdByType(sceneId, objectType);
			callback?.Invoke(obj);
		});
	}

	public void RequestRemoteBossRefreshInfos(int sceneId)
	{
		if (sceneId != AzurWorld.Instance.CurWorldId)
		{
			RequestRemoteDynamicObjects(sceneId, null);
		}
	}

	public WorldMapObjCfgData GetRemoteDynamicData(int sceneId, int worldmapId)
	{
		if (m_RemoteDynamicObjCache.TryGetValue(sceneId, out var value))
		{
			return value.GetValueOrDefault(worldmapId);
		}
		return default;
	}

	public ObjectServerData GetRemoteServerData(int sceneId, int worldmapId)
	{
		if (m_RemoteServerDataCache.TryGetValue(sceneId, out var value))
		{
			return value.GetValueOrDefault(worldmapId);
		}
		return null;
	}

	public bool HasRemoteDynamicData(int sceneId)
	{
		return m_RemoteDynamicObjCache.ContainsKey(sceneId);
	}

	public void RequestDynamicMapObjectIds(int sceneId, EWorldObjectType objectType, Action<List<int>> callback)
	{
		if (sceneId == AzurWorld.Instance.CurWorldId)
		{
			callback?.Invoke(GetObjectsIdByTypeFromRebornPos(objectType));
		}
		else
		{
			GetRemoteDynamicObjectsIdByType(sceneId, objectType, callback);
		}
	}

	public List<int> GetCachedRemoteDynamicObjectsIdByType(int sceneId, EWorldObjectType objectType)
	{
		if (!HasRemoteDynamicData(sceneId))
		{
			return null;
		}
		return QueryRemoteDynamicObjectsIdByType(sceneId, objectType);
	}

	public bool IsDynamicObjectActive(int sceneId, int worldMapId)
	{
		if (sceneId == AzurWorld.Instance.CurWorldId)
		{
			return IsObjectActive(worldMapId);
		}
		return GetRemoteServerData(sceneId, worldMapId)?.active ?? false;
	}

	public int GetDynamicRefreshPosId(int sceneId, int worldMapId)
	{
		if (sceneId == AzurWorld.Instance.CurWorldId)
		{
			return GetDynamicData(worldMapId).dynamicRefreshPosId;
		}
		return GetRemoteDynamicData(sceneId, worldMapId).dynamicRefreshPosId;
	}

	private void OnDayChangeClearRemoteCache(EWorldEvent eventId, VarList args)
	{
		m_RemoteDynamicObjCache.Clear();
		m_RemoteServerDataCache.Clear();
		m_RemoteDynamicCallbacks.Clear();
	}

	public void AddObjectPreload(int objId)
	{
		m_Local.AddObjectPreload(objId);
	}

	public void RemoveObjectPreload(int objId)
	{
		m_Local.RemoveObjectPreload(objId);
	}

	public bool IsPreloadObject(int objId)
	{
		return m_Local.IsPreloadObject(objId);
	}

	public void SyncObjectAppear(int objId, ulong agentUid, int objIndex = -1)
	{
		m_Server.AddCreateObject(objId, agentUid, objIndex);
	}

	public void SyncObjectDisappear(int objId, ulong agentUid)
	{
		m_Server.RemoveCreateObject(objId, agentUid);
	}
}
