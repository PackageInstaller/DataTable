using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.DungeonDebug;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.World.Service.Map;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Pool;

namespace Azur.Gameplay.World;

public class WorldMapMgr : BasePlay
{
	public enum EResourceCategory
	{
		MonsterGroup,
		NPC,
		Object,
		Playable,
		Other
	}

	private Dictionary<int, WorldUnit> m_AllWorldMapUnits;

	private Dictionary<int, int> m_WorldMapId2BriefIdDict = new Dictionary<int, int>();

	private List<WorldUnit> m_DeleteUnits;

	private Dictionary<int, EWorldBasicType> m_UnitTypeCache = new Dictionary<int, EWorldBasicType>();

	private Dictionary<EWorldBasicType, IWorldUnitSubTypeManager> m_subTypeManager = new Dictionary<EWorldBasicType, IWorldUnitSubTypeManager>();

	private Action<AOIWorldMapCreateData> m_DynamicUnitCreateCallback;

	private Action<AOIWorldMapCreateData> m_StaticUnitCreateCallback;

	public static float MonsterGroupPercentage = 1f;

	public static float NPCPercentage = 1f;

	public static float ObjectPercentage = 1f;

	public static float PlayablePercentage = 1f;

	public static float OtherPercentage = 1f;

	private readonly HashSet<int> m_FilteredOutIds = new HashSet<int>();

	public static bool IsPercentageFilterActive
	{
		get
		{
			if (!(MonsterGroupPercentage < 1f) && !(NPCPercentage < 1f) && !(ObjectPercentage < 1f) && !(PlayablePercentage < 1f))
			{
				return OtherPercentage < 1f;
			}
			return true;
		}
	}

	protected override void OnCreate()
	{
		m_DynamicUnitCreateCallback = CreateDynamicUnit;
		m_StaticUnitCreateCallback = CreateUnit;
		m_AllWorldMapUnits = new Dictionary<int, WorldUnit>();
		m_DeleteUnits = new List<WorldUnit>();
	}

	protected override void OnDispose()
	{
		m_subTypeManager.Clear();
		m_DynamicUnitCreateCallback = null;
		m_StaticUnitCreateCallback = null;
		m_AllWorldMapUnits.Clear();
		m_WorldMapId2BriefIdDict.Clear();
		m_DeleteUnits.Clear();
		m_UnitTypeCache.Clear();
		DynamicEnemyGroupSlotsResolver.ClearCache();
	}

	public void InitWorldMapUnits()
	{
		AzurWorld.AreaCheckMgr.ClearBelongToArea();
		int curWorldId = AzurWorld.Instance.CurWorldId;
		if (IsPercentageFilterActive)
		{
			RefreshResourceLoadPercentage();
		}
		IReadOnlyList<int> worldMapsByCityId = TDWorldmapTable.GetWorldMapsByCityId(curWorldId);
		if (worldMapsByCityId != null)
		{
			for (int i = 0; i < worldMapsByCityId.Count; i++)
			{
				int worldMapId = worldMapsByCityId.get_Item(i);
				TryRegisterWorldUnitGroup(worldMapId);
			}
			OnAllUnitGroupRegistered();
			foreach (int item in worldMapsByCityId)
			{
				if (AzurWorld.service.map.IsObjectActive(item))
				{
					if (AzurWorld.AreaCheckMgr.IsBelongToArea(curWorldId, item, out var areaId))
					{
						AzurWorld.AreaCheckMgr.AddBelongToArea(curWorldId, item, areaId);
					}
					else
					{
						CreateWorldMap(curWorldId, item, default);
					}
				}
			}
		}
		List<int> dynamicObjects = AzurWorld.service.map.GetDynamicObjects();
		if (dynamicObjects == null)
		{
			return;
		}
		foreach (int item2 in dynamicObjects)
		{
			CreateDynamicBriefItem(item2);
		}
	}

	public void CreateWorldMap(int mapId, int objId, AOIWorldMapOverrideData overrideData)
	{
		if (!IsFilteredByPercentage(objId) && AzurWorld.service.map.IsObjectActive(objId))
		{
			if (AzurWorld.WorldUnitGroupManager.IsSubUnitWithPlatform(objId))
			{
				overrideData.directlyCreateUnit = true;
			}
			if (TryGetWorldUnitSubTypeMgr(mapId, objId, out var mgr))
			{
				mgr.TryCreateBriefItem(objId, overrideData);
			}
			else
			{
				CreateBriefItem(objId, overrideData);
			}
		}
	}

	public void DestroyWorldMap(int mapId, int objId)
	{
		if (TryGetWorldUnitSubTypeMgr(mapId, objId, out var mgr))
		{
			mgr.TryRemove(objId);
		}
		else
		{
			DestroyWorldMapUnit(objId);
		}
	}

	private void CreateBriefItem(int worldMapId, AOIWorldMapOverrideData overrideData)
	{
		TDWorldmap data = TDWorldmapTable.GetData(worldMapId, AzurWorld.Instance.CurWorldId);
		if (null == data)
		{
			return;
		}
		if (!AzurWorld.service.map.IsOwningMultiPlayerMode() && AzurWorld.Instance.IsMulitPlayerOnlineMode && AzurWorld.service.map.IsObjectControl(worldMapId))
		{
			CreateWorldMapUnit(worldMapId, overrideData);
			return;
		}
		if (data.expandParams.ContainsKey("specialRandomBornPos"))
		{
			ObjectServerData serverData = AzurWorld.service.map.GetServerData(data.id);
			if (serverData == null || !serverData.hasBornPositionSet)
			{
				return;
			}
		}
		AOIBaseInfo data2 = GenerateAoiCreateData(data);
		AOIWorldMapCreateData createData = new AOIWorldMapCreateData
		{
			worldMapId = worldMapId,
			createCb = m_StaticUnitCreateCallback
		};
		if (data.AlwaysShow || overrideData.forceAlwaysShow || overrideData.directlyCreateUnit)
		{
			CreateWorldMapUnit(worldMapId, overrideData);
		}
		else if (!m_WorldMapId2BriefIdDict.ContainsKey(worldMapId))
		{
			int value = AzurWorld.AOI.CreateBriefItem(data2, createData);
			m_WorldMapId2BriefIdDict.set_Item(worldMapId, value);
		}
	}

	private void CreateUnit(AOIWorldMapCreateData entityCreateData)
	{
		m_WorldMapId2BriefIdDict.Remove(entityCreateData.worldMapId);
		bool isFromServerSync = entityCreateData.isFromServerSync || AzurWorld.service.map.IsServerObjectNeedCreate(entityCreateData.worldMapId);
		CreateWorldMapUnit(entityCreateData.worldMapId, default, needLogretun: false, isFromServerSync);
	}

	public void ClearUnits(bool removeBrief = true)
	{
		m_DeleteUnits.AddRange(m_AllWorldMapUnits.Values);
		m_AllWorldMapUnits.Clear();
		foreach (WorldUnit deleteUnit in m_DeleteUnits)
		{
			AzurWorld.worldUnitMgr.DestroyWorldUnit(deleteUnit, immediately: true);
		}
		if (removeBrief)
		{
			foreach (KeyValuePair<int, int> item in m_WorldMapId2BriefIdDict)
			{
				AzurWorld.AOI.RemoveItem(item.Value);
			}
			m_WorldMapId2BriefIdDict.Clear();
		}
		m_DeleteUnits.Clear();
		m_UnitTypeCache.Clear();
		m_FilteredOutIds.Clear();
		ClearAllSubMgrData();
		AzurWorld.PlayableUnitMgr.ClearAllPlayables();
		AzurWorld.visbleMgr.ClearMapDisposalData();
		DynamicEnemyGroupSlotsResolver.ClearCache();
	}

	public bool GetWorldMapCreatePos(int worldmapId, out Vector3 pos)
	{
		pos = Vector3.zero;
		TDWorldmap data = TDWorldmapTable.GetData(worldmapId, AzurWorld.Instance.CurWorldId);
		if (data == null)
		{
			return false;
		}
		pos = data.Position;
		ObjectServerData serverData = AzurWorld.service.map.GetServerData(worldmapId);
		if (serverData != null)
		{
			Vector3 bornPosition = serverData.bornPosition;
			if (bornPosition != default(Vector3))
			{
				pos = bornPosition;
			}
		}
		return true;
	}

	private void CreateWorldMapUnit(int objId, AOIWorldMapOverrideData overrideData, bool needLogretun = false, bool isFromServerSync = false)
	{
		DungeonDebugLogMarker.LogIfDungeon("CreateCheck", "obj:{0} phase:worldmap_dispatch ok:true fromServer:{1}", objId, isFromServerSync);
		if (m_AllWorldMapUnits.ContainsKey(objId))
		{
			DungeonDebugLogMarker.LogIfDungeon("CreateCheck", "obj:{0} phase:worldmap_dispatch ok:true result:already_exists", objId);
			return;
		}
		if (!AzurWorld.service.map.IsObjectActive(objId))
		{
			DungeonDebugLogMarker.LogIfDungeon("CreateCheck", "obj:{0} phase:active_check ok:false reason:object_inactive fromServer:{1}", objId, isFromServerSync);
			if (needLogretun)
			{
				_ = string.Empty;
				AzurWorld.service.map.GetServerData(objId)?.active.ToString();
			}
			return;
		}
		TDWorldmap data = TDWorldmapTable.GetData(objId, AzurWorld.Instance.CurWorldId);
		if (data == null)
		{
			DungeonDebugLogMarker.LogIfDungeon("CreateCheck", "obj:{0} phase:config ok:false reason:worldmap_config_missing map:{1}", objId, AzurWorld.Instance.CurWorldId);
			return;
		}
		TDWorldSpawner data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnerId);
		if (data2 == null)
		{
			DungeonDebugLogMarker.LogIfDungeon("CreateCheck", "obj:{0} phase:config ok:false reason:spawner_config_missing spawner:{1}", objId, data.spawnerId);
			return;
		}
		if (data2.objectType == 101)
		{
			if (data.expandId == 0)
			{
				MJLog.LogError("玩法创建失败, 呼叫策划! worldmap id = {0}, 玩法 id = 0", data.id);
			}
			else if (!AzurWorld.PlayableUnitMgr.HasUnit(data.expandId))
			{
				AzurWorld.PlayableUnitMgr.CreateUnit(data.expandId, data.Position, EPlayableCreateReason.Worldmap, objId, isDisableNodeAoiMode: false, data.AlwaysShow || overrideData.forceAlwaysShow)?.InitAppearCond(data.AppearCondList, data.DisappearCondList);
			}
			DungeonDebugLogMarker.LogIfDungeon("CreateCheck", "obj:{0} phase:worldmap_dispatch ok:{1} result:routed type:Playable expand:{2}", objId, data.expandId != 0, data.expandId);
			return;
		}
		if (data2.objectType == 102)
		{
			int expandId = data.expandId;
			if (expandId == 0)
			{
				MJLog.LogError("EMP创建失败, 呼叫策划! worldmap id = {0}, EMP id = {1}", data.id, expandId);
			}
			else
			{
				AzurWorld.EMPMgr.CreateEMPUnit(expandId, data.spawnerId, objId);
			}
			DungeonDebugLogMarker.LogIfDungeon("CreateCheck", "obj:{0} phase:worldmap_dispatch ok:{1} result:routed type:EMP expand:{2}", objId, expandId != 0, expandId);
			return;
		}
		EWorldObjectType objectType = (EWorldObjectType)data2.objectType;
		bool flag = isFromServerSync || (AzurWorld.Instance.IsWorldmapObjectNeedSync && (objectType == EWorldObjectType.FixedEnemies || objectType == EWorldObjectType.AffixBoss || objectType == EWorldObjectType.RandomEnemies));
		WorldUnitCreateData worldUnitCreateData = WorldUnitCreateData.Get();
		worldUnitCreateData.worldmapId = objId;
		worldUnitCreateData.serverCreateContext = WorldItemServerCreateContext.ForWorldMap(objId);
		worldUnitCreateData.spawnerId = data.spawnerId;
		worldUnitCreateData.expandId = data.expandId;
		worldUnitCreateData.isFromServerSync = flag;
		worldUnitCreateData.pos = data.Position;
		ObjectServerData serverData = AzurWorld.service.map.GetServerData(objId);
		if (serverData != null)
		{
			Vector3 bornPosition = serverData.bornPosition;
			if (serverData.hasBornPositionSet)
			{
				worldUnitCreateData.pos = bornPosition;
			}
		}
		worldUnitCreateData.rot = data.Rotation;
		if (!WorldHelper.SingleEquals(data.scale, 0f))
		{
			worldUnitCreateData.scale = data.Scale;
		}
		worldUnitCreateData.aiId = data.aiTree;
		worldUnitCreateData.fsmId = data.fsm;
		worldUnitCreateData.blueprintId = data.blueprint;
		worldUnitCreateData.alwaysShow = data.AlwaysShow || overrideData.forceAlwaysShow;
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.CreateWorldUnit(worldUnitCreateData);
		if (worldUnit == null)
		{
			DungeonDebugLogMarker.LogIfDungeon("CreateCheck", "obj:{0} phase:world_unit ok:false reason:create_world_unit_failed type:{1}", objId, objectType);
			return;
		}
		m_AllWorldMapUnits.Add(objId, worldUnit);
		DungeonDebugLogMarker.LogIfDungeon("CreateCheck", "obj:{0} phase:world_unit ok:true type:{1} fromServer:{2}", objId, objectType, flag);
		if (worldUnit is WorldEnemyGroup worldEnemyGroup)
		{
			if (worldEnemyGroup.Group != null)
			{
				DungeonDebugLogMarker.LogIfDungeon("GroupState", "obj:{0} state:ready ok:true spawner:{1} expand:{2} reason:created", objId, data.spawnerId, data.expandId);
			}
			else
			{
				DungeonDebugLogMarker.LogIfDungeon("GroupState", "obj:{0} state:pending ok:true spawner:{1} expand:{2} reason:appear_condition_or_initialization", objId, data.spawnerId, data.expandId);
			}
		}
		if (objectType == EWorldObjectType.FixedEnemies || objectType == EWorldObjectType.RandomEnemies || objectType == EWorldObjectType.AffixBoss)
		{
			DungeonDebugLogMarker.LogIfDungeon("Create", "obj:{0} reason:worldmap type:{1}", objId, objectType);
		}
		worldUnit.IsFromServerSync = flag;
		ApplyServerPresenceStates(worldUnit, serverData, 0uL);
		if (serverData != null)
		{
			worldUnit.GetComponent<MapObjSyncComponent>().RefreshSyncStateData(serverData);
		}
	}

	public void DestroyWorldMapUnit(int objId, bool immediately = false)
	{
		WorldUnit worldMapUnit = GetWorldMapUnit(objId);
		if (worldMapUnit != null && !worldMapUnit.IsDispose())
		{
			if (worldMapUnit.ObjectType == EWorldObjectType.FixedEnemies || worldMapUnit.ObjectType == EWorldObjectType.RandomEnemies || worldMapUnit.ObjectType == EWorldObjectType.AffixBoss)
			{
				DungeonDebugLogMarker.LogIfDungeon("Destroy", "obj:{0} reason:worldmap", objId);
			}
			AzurWorld.worldUnitMgr.DestroyWorldUnit(worldMapUnit, immediately);
			m_AllWorldMapUnits.Remove(objId);
		}
		else if (immediately)
		{
			AzurWorld.worldUnitMgr.ImmediatelyRecycleDestroyingUnitByWorldmapID(objId);
		}
	}

	public void DestroyKiboAreaDynamicWorldMapObject(int objId, bool immediately = false)
	{
		bool flag = false;
		if (m_WorldMapId2BriefIdDict.TryGetValue(objId, out var value))
		{
			m_WorldMapId2BriefIdDict.Remove(objId);
			AzurWorld.AOI.RemoveItem(value);
			flag = true;
		}
		bool flag2 = GetWorldMapUnit(objId) != null;
		DestroyWorldMapUnit(objId, immediately);
		_ = flag2 | flag;
	}

	public WorldUnit GetWorldMapUnit(int objId)
	{
		int curWorldId = AzurWorld.Instance.CurWorldId;
		if (curWorldId == -1)
		{
			return null;
		}
		if (TryGetWorldUnitSubTypeMgr(curWorldId, objId, out var mgr) && mgr.TryGetUnit(objId, out var npcUnit))
		{
			return npcUnit;
		}
		return m_AllWorldMapUnits.GetValueOrDefault(objId);
	}

	public bool IsWorldMapExist(int objId)
	{
		WorldUnit worldMapUnit = GetWorldMapUnit(objId);
		if (worldMapUnit != null)
		{
			return true;
		}
		int curWorldId = AzurWorld.Instance.CurWorldId;
		if (curWorldId == -1)
		{
			return false;
		}
		if (TryGetWorldUnitSubTypeMgr(curWorldId, objId, out var mgr))
		{
			return mgr.IsWorldMapExist(objId);
		}
		return m_WorldMapId2BriefIdDict.ContainsKey(objId);
	}

	public T GetWorldMapUnit<T>(int objId) where T : WorldUnit
	{
		int curWorldId = AzurWorld.Instance.CurWorldId;
		if (TryGetWorldUnitSubTypeMgr(curWorldId, objId, out var mgr) && mgr.TryGetUnit(objId, out var npcUnit))
		{
			return npcUnit as T;
		}
		return m_AllWorldMapUnits.GetValueOrDefault(objId) as T;
	}

	public int GetItemAreaId(int cityId, int worldMapId)
	{
		TDWorldArea worldArea = WorldMapDataHelper.GetWorldArea(cityId, worldMapId);
		if (worldArea == null)
		{
			return 0;
		}
		return worldArea.id;
	}

	public int GetItemAreaIdWithPos(int cityId, Vector3 pos)
	{
		return TDWorldAreaTable.CalculateBelongArea(cityId, pos);
	}

	public void RefreshAllMapObjectState()
	{
		List<int> list = CollectionPool<List<int>, int>.Get();
		list.AddRange(m_AllWorldMapUnits.Keys);
		foreach (int item in list)
		{
			RefreshMapObjectState(item, null, immediately: false, isSvrSync: false, 0uL);
		}
		list.Clear();
		CollectionPool<List<int>, int>.Release(list);
	}

	public void RefreshMapObjectState(int objId, ObjectServerData serverData = null, bool immediately = false, bool isSvrSync = false, ulong serverAgentUid = 0uL)
	{
		WorldUnit worldUnit = GetWorldMapUnit(objId);
		ESvrObjPresenceState eSvrObjPresenceState = ESvrObjPresenceState.None;
		if (serverAgentUid != 0L && serverData != null && serverData.TryGetPresenceData(serverAgentUid, out var presenceData))
		{
			eSvrObjPresenceState = presenceData.state;
		}
		if (eSvrObjPresenceState == ESvrObjPresenceState.Disappear && worldUnit is Azur.Gameplay.Units.World.WorldItem)
		{
			ApplyServerPresenceStates(worldUnit, serverData, serverAgentUid);
		}
		if (eSvrObjPresenceState != ESvrObjPresenceState.Disappear && worldUnit != null && serverData != null)
		{
			Vector3 bornPosition = serverData.bornPosition;
			if (serverData.hasBornPositionSet && worldUnit.HasBornPosSet && Vector3.Distance(bornPosition, worldUnit.BornPos) > 3f)
			{
				int curWorldId = AzurWorld.Instance.CurWorldId;
				if (TDWorldmapTable.GetData(objId, curWorldId).spawnerId == 99015)
				{
					EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnKibossMonsterRefreshPos, VarList.Get() < objId);
				}
				DestroyWorldMapUnit(objId, immediately: true);
				worldUnit = null;
			}
		}
		if (worldUnit == null)
		{
			if (eSvrObjPresenceState != ESvrObjPresenceState.Disappear && !IsWorldMapExist(objId) && !IsFilteredByPercentage(objId))
			{
				if (TDWorldmapTable.IsDynamicObject(objId))
				{
					CreateDynamicBriefItem(objId, isSvrSync);
					return;
				}
				AzurWorld.worldUnitMgr.ImmediatelyRecycleDestroyingUnitByWorldmapID(objId);
				CreateWorldMapUnit(objId, default, needLogretun: false, isSvrSync);
			}
		}
		else if (!AzurWorld.service.map.IsObjectActive(objId) && (!isSvrSync || AzurWorld.Instance.IsWorldmapObjectNeedSync))
		{
			DestroyWorldMapUnit(objId, immediately);
		}
		else
		{
			MapObjSyncComponent component = worldUnit.GetComponent<MapObjSyncComponent>();
			ApplyServerPresenceStates(worldUnit, serverData, serverAgentUid);
			if (eSvrObjPresenceState != ESvrObjPresenceState.Disappear)
			{
				component.RefreshSyncStateData(serverData);
			}
		}
	}

	public void RefreshMapObjectControl(int objId)
	{
		WorldUnit worldMapUnit = GetWorldMapUnit(objId);
		if (worldMapUnit == null)
		{
			if (m_WorldMapId2BriefIdDict.TryGetValue(objId, out var value))
			{
				m_WorldMapId2BriefIdDict.Remove(objId);
				AzurWorld.AOI.RemoveItem(value);
				CreateWorldMapUnit(objId, default);
			}
		}
		else
		{
			worldMapUnit.GetComponent<MapObjSyncComponent>()?.RefreshObjectControlState();
		}
	}

	public EntityHandle TryGetEntity(int objId)
	{
		int curWorldId = AzurWorld.Instance.CurWorldId;
		if (TryGetWorldUnitSubTypeMgr(curWorldId, objId, out var mgr) && mgr.TryGetEntity(objId, out var handle))
		{
			return handle;
		}
		WorldUnit worldMapUnit = GetWorldMapUnit(objId);
		if (worldMapUnit != null)
		{
			WorldEntity instance = worldMapUnit.GetInstance<WorldEntity>();
			if (instance != null)
			{
				return instance.BindHandle;
			}
		}
		return null;
	}

	private AOIBaseInfo GenerateAoiCreateData(TDWorldmap td)
	{
		AOIBaseInfo result = new AOIBaseInfo
		{
			pos = td.Position,
			isAlways = td.AlwaysShow
		};
		ObjectServerData serverData = AzurWorld.service.map.GetServerData(td.id);
		if (serverData != null)
		{
			Vector3 bornPosition = serverData.bornPosition;
			if (bornPosition != default(Vector3))
			{
				result.pos = bornPosition;
			}
		}
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(td.spawnerId);
		if (data != null)
		{
			result.aoiRange = data.aoiRange;
			result.ignoreAoiHeightLimit = data.aoiHeight;
			if (data.objectType == 101 && PlayableUtilities.TryGetPlayableAoiRange(td.expandId, td.AlwaysShow, out var offset, out var radius))
			{
				result.pos = td.Position + offset;
				result.aoiRange = radius;
			}
		}
		return result;
	}

	private void CreateDynamicBriefItem(int dynamicId, bool isFromServerSync = false)
	{
		if (!IsFilteredByPercentage(dynamicId))
		{
			WorldMapObjCfgData dynamicData = AzurWorld.service.map.GetDynamicData(dynamicId);
			if (dynamicData.worldMapId != 0 && !m_WorldMapId2BriefIdDict.ContainsKey(dynamicData.worldMapId))
			{
				AOIBaseInfo data = new AOIBaseInfo
				{
					pos = dynamicData.pos,
					isAlways = false
				};
				AOIWorldMapCreateData createData = new AOIWorldMapCreateData
				{
					worldMapId = dynamicData.worldMapId,
					isFromServerSync = isFromServerSync,
					createCb = m_DynamicUnitCreateCallback
				};
				int value = AzurWorld.AOI.CreateBriefItem(data, createData);
				m_WorldMapId2BriefIdDict.set_Item(dynamicData.worldMapId, value);
			}
		}
	}

	private void CreateDynamicUnit(AOIWorldMapCreateData entityCreateData)
	{
		m_WorldMapId2BriefIdDict.Remove(entityCreateData.worldMapId);
		bool isFromServerSync = entityCreateData.isFromServerSync || AzurWorld.service.map.IsServerObjectNeedCreate(entityCreateData.worldMapId);
		CreateDynamicWorldMapUnit(entityCreateData.worldMapId, isFromServerSync);
	}

	private void CreateDynamicWorldMapUnit(int objId, bool isFromServerSync = false)
	{
		if (m_AllWorldMapUnits.ContainsKey(objId) || !AzurWorld.service.map.IsObjectActive(objId))
		{
			return;
		}
		WorldMapObjCfgData dynamicData = AzurWorld.service.map.GetDynamicData(objId);
		if (dynamicData.worldMapId == 0)
		{
			return;
		}
		WorldUnitCreateData worldUnitCreateData = WorldUnitCreateData.Get();
		worldUnitCreateData.worldmapId = dynamicData.worldMapId;
		worldUnitCreateData.serverCreateContext = WorldItemServerCreateContext.ForWorldMap(dynamicData.worldMapId);
		worldUnitCreateData.spawnerId = dynamicData.spawnerId;
		worldUnitCreateData.expandId = dynamicData.expandId;
		worldUnitCreateData.dynamicRefreshPosId = dynamicData.dynamicRefreshPosId;
		worldUnitCreateData.isFromServerSync = isFromServerSync;
		worldUnitCreateData.pos = dynamicData.pos;
		worldUnitCreateData.rot = dynamicData.rot;
		ObjectServerData serverData = AzurWorld.service.map.GetServerData(dynamicData.worldMapId);
		if (serverData != null)
		{
			Vector3 bornPosition = serverData.bornPosition;
			if (bornPosition != default(Vector3))
			{
				worldUnitCreateData.pos = bornPosition;
			}
		}
		if (!WorldHelper.SingleEquals(1f, 0f))
		{
			worldUnitCreateData.scale = Vector3.one;
		}
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.CreateWorldUnit(worldUnitCreateData);
		if (worldUnit != null)
		{
			m_AllWorldMapUnits.Add(dynamicData.worldMapId, worldUnit);
			worldUnit.IsFromServerSync = isFromServerSync;
			ApplyServerPresenceStates(worldUnit, serverData, 0uL);
			if (serverData != null)
			{
				worldUnit.GetComponent<MapObjSyncComponent>().RefreshSyncStateData(serverData);
			}
		}
	}

	private static void ApplyServerPresenceStates(WorldUnit worldUnit, ObjectServerData serverData, ulong serverAgentUid = 0uL)
	{
		if (serverData == null || !(worldUnit is IServerPresenceStateHandler serverPresenceStateHandler))
		{
			return;
		}
		if (serverAgentUid != 0L && serverData.TryGetPresenceData(serverAgentUid, out var presenceData))
		{
			serverPresenceStateHandler.SetServerPresenceState(serverAgentUid, presenceData.state, presenceData.svrObjIndex);
			return;
		}
		foreach (KeyValuePair<ulong, ServerPresenceData> presenceAgent in serverData.presenceAgents)
		{
			serverPresenceStateHandler.SetServerPresenceState(presenceAgent.Key, presenceAgent.Value.state, presenceAgent.Value.svrObjIndex);
		}
	}

	public void RegisterWorldUnitSubTypeMgr(EWorldBasicType type, IWorldUnitSubTypeManager mgr)
	{
		m_subTypeManager.set_Item(type, mgr);
	}

	public void DeregisterWorldUnitSubTypeMgr(EWorldBasicType type)
	{
		m_subTypeManager.Remove(type);
	}

	public EWorldBasicType GetWorldMapUnitBasicType(int mapId, int worldMapId)
	{
		if (mapId == AzurWorld.Instance.CurWorldId && m_UnitTypeCache.TryGetValue(worldMapId, out var value))
		{
			return value;
		}
		TDWorldmap data = TDWorldmapTable.GetData(worldMapId, mapId);
		if (data == null)
		{
			return EWorldBasicType.None;
		}
		TDWorldSpawner data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnerId);
		if (data2 == null)
		{
			return EWorldBasicType.None;
		}
		m_UnitTypeCache.set_Item(worldMapId, data2.BasicType);
		return data2.BasicType;
	}

	private IWorldUnitSubTypeManager GetWorldUnitSubTypeMgr(int mapId, int worldMapId)
	{
		EWorldBasicType worldMapUnitBasicType = GetWorldMapUnitBasicType(mapId, worldMapId);
		if (m_subTypeManager.TryGetValue(worldMapUnitBasicType, out var value))
		{
			return value;
		}
		return null;
	}

	private bool TryGetWorldUnitSubTypeMgr(int mapId, int worldMapId, out IWorldUnitSubTypeManager mgr)
	{
		EWorldBasicType worldMapUnitBasicType = GetWorldMapUnitBasicType(mapId, worldMapId);
		if (m_subTypeManager.TryGetValue(worldMapUnitBasicType, out mgr))
		{
			return true;
		}
		return false;
	}

	private void ClearAllSubMgrData()
	{
		foreach (IWorldUnitSubTypeManager value in m_subTypeManager.Values)
		{
			value.ClearUnits();
		}
	}

	public int GetAllWorldMapUnitCount()
	{
		return m_AllWorldMapUnits.Count;
	}

	public WorldUnit GetAllEnemyGroupWorldUnitInfoForDebug(int worldMapId = 0)
	{
		foreach (KeyValuePair<int, WorldUnit> allWorldMapUnit in m_AllWorldMapUnits)
		{
			int key = allWorldMapUnit.Key;
			WorldUnit value = allWorldMapUnit.Value;
			if (worldMapId != 0)
			{
				if (key == worldMapId)
				{
					return value;
				}
				continue;
			}
			return value;
		}
		return null;
	}

	private void TryRegisterWorldUnitGroup(int worldMapId)
	{
		TDWorldmap data = TDWorldmapTable.GetData(worldMapId, AzurWorld.Instance.CurWorldId);
		if (data == null)
		{
			MJLog.LogError("[WorldMapMgr] 注册单位组失败, worldMapId: {0} 不存在", worldMapId, ELogModule.WorldUnitGroup);
			return;
		}
		string expandParam = data.GetExpandParam("master");
		if (!string.IsNullOrEmpty(expandParam))
		{
			bool isPlatform = !string.IsNullOrEmpty(data.GetExpandParam("platform"));
			AzurWorld.WorldUnitGroupManager.RegisterUnitGroupMaster(expandParam, worldMapId, EWorldUnitGroupUnitType.WorldUnit, isPlatform);
		}
		string expandParam2 = data.GetExpandParam("sub");
		if (!string.IsNullOrEmpty(expandParam2))
		{
			AzurWorld.WorldUnitGroupManager.RegisterUnitGroupSub(expandParam2, worldMapId, EWorldUnitGroupUnitType.WorldUnit);
		}
		string expandParam3 = data.GetExpandParam("eventGroup");
		if (!string.IsNullOrEmpty(expandParam3))
		{
			AzurWorld.WorldUnitGroupManager.RegisterEventGroupWorldMapId(expandParam3, worldMapId);
		}
		string expandParam4 = data.GetExpandParam("switch");
		if (!string.IsNullOrEmpty(expandParam4))
		{
			string[] array = expandParam4.Split("~");
			foreach (string switchGroupParams in array)
			{
				AzurWorld.WorldUnitGroupManager.RegisterSwitchGroupSwitch(switchGroupParams, worldMapId);
			}
		}
		string expandParam5 = data.GetExpandParam("switchTarget");
		if (!string.IsNullOrEmpty(expandParam5))
		{
			AzurWorld.WorldUnitGroupManager.RegisterSwitchGroupTargetWorldMapId(expandParam5, worldMapId);
		}
	}

	private void OnAllUnitGroupRegistered()
	{
		AzurWorld.WorldUnitGroupManager.OnAllUnitGroupRegistered();
	}

	private bool IsFilteredByPercentage(int worldMapId)
	{
		if (IsPercentageFilterActive)
		{
			return m_FilteredOutIds.Contains(worldMapId);
		}
		return false;
	}

	public EResourceCategory GetObjectCategory(int mapId, int worldMapId)
	{
		TDWorldmap data = TDWorldmapTable.GetData(worldMapId, mapId);
		if (data == null)
		{
			return EResourceCategory.Other;
		}
		TDWorldSpawner data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnerId);
		if (data2 == null)
		{
			return EResourceCategory.Other;
		}
		switch ((EWorldObjectType)data2.objectType)
		{
		case EWorldObjectType.Playable:
		case EWorldObjectType.EMP:
			return EResourceCategory.Playable;
		case EWorldObjectType.FixedEnemies:
		case EWorldObjectType.RandomEnemies:
		case EWorldObjectType.ChestEnemies:
		case EWorldObjectType.AffixBoss:
			return EResourceCategory.MonsterGroup;
		case EWorldObjectType.Npc:
		case EWorldObjectType.NpcKiBo:
			return EResourceCategory.NPC;
		case EWorldObjectType.Item:
		case EWorldObjectType.Environment:
		case EWorldObjectType.BreakableItem:
		case EWorldObjectType.PuzzleItem:
		case EWorldObjectType.RepairItem:
		case EWorldObjectType.VehicleItem:
		case EWorldObjectType.PlatformItem:
		case EWorldObjectType.MoveVehicleItem:
		case EWorldObjectType.PuzzleChestItem:
		case EWorldObjectType.RepairVehicleItem:
		case EWorldObjectType.Chest:
		case EWorldObjectType.KiboEgg:
		case EWorldObjectType.ChestWooden:
		case EWorldObjectType.ChestSilver:
		case EWorldObjectType.ChestIron:
		case EWorldObjectType.ChestGold:
		case EWorldObjectType.PlayableBreakableItem:
		case EWorldObjectType.Oculus:
		case EWorldObjectType.BounceItem:
			return EResourceCategory.Object;
		default:
			return EResourceCategory.Other;
		}
	}

	public static float GetCategoryPercentage(EResourceCategory category)
	{
		return category switch
		{
			EResourceCategory.MonsterGroup => MonsterGroupPercentage, 
			EResourceCategory.NPC => NPCPercentage, 
			EResourceCategory.Object => ObjectPercentage, 
			EResourceCategory.Playable => PlayablePercentage, 
			_ => OtherPercentage, 
		};
	}

	private static bool ShouldFilterByPercentage(EResourceCategory category, int worldMapId)
	{
		float categoryPercentage = GetCategoryPercentage(category);
		if (categoryPercentage >= 1f)
		{
			return false;
		}
		if (categoryPercentage <= 0f)
		{
			return true;
		}
		return (float)((uint)(worldMapId * -1640531535) >> 1) / 2.1474836E+09f >= categoryPercentage;
	}

	public void RefreshResourceLoadPercentage()
	{
		int curWorldId = AzurWorld.Instance.CurWorldId;
		if (curWorldId == -1 || (!IsPercentageFilterActive && m_FilteredOutIds.Count == 0))
		{
			return;
		}
		List<int> list = CollectionPool<List<int>, int>.Get();
		IReadOnlyList<int> worldMapsByCityId = TDWorldmapTable.GetWorldMapsByCityId(curWorldId);
		if (worldMapsByCityId != null)
		{
			list.AddRange(worldMapsByCityId);
		}
		List<int> dynamicObjects = AzurWorld.service.map.GetDynamicObjects();
		if (dynamicObjects != null)
		{
			foreach (int item in dynamicObjects)
			{
				if (!list.Contains(item))
				{
					list.Add(item);
				}
			}
		}
		HashSet<int> hashSet = CollectionPool<HashSet<int>, int>.Get();
		for (int i = 0; i < list.Count; i++)
		{
			int num = list.get_Item(i);
			if (ShouldFilterByPercentage(GetObjectCategory(curWorldId, num), num))
			{
				hashSet.Add(num);
			}
		}
		foreach (int item2 in hashSet)
		{
			DestroyFilteredObject(curWorldId, item2);
		}
		List<int> list2 = CollectionPool<List<int>, int>.Get();
		foreach (int filteredOutId in m_FilteredOutIds)
		{
			if (!hashSet.Contains(filteredOutId))
			{
				list2.Add(filteredOutId);
			}
		}
		m_FilteredOutIds.Clear();
		foreach (int item3 in hashSet)
		{
			m_FilteredOutIds.Add(item3);
		}
		CollectionPool<HashSet<int>, int>.Release(hashSet);
		CollectionPool<List<int>, int>.Release(list);
		foreach (int item4 in list2)
		{
			if (AzurWorld.service.map.IsObjectActive(item4))
			{
				if (TDWorldmapTable.IsDynamicObject(item4))
				{
					CreateDynamicBriefItem(item4);
				}
				else
				{
					CreateWorldMap(curWorldId, item4, default);
				}
			}
		}
		CollectionPool<List<int>, int>.Release(list2);
	}

	private void DestroyFilteredObject(int mapId, int objId)
	{
		if (TryGetWorldUnitSubTypeMgr(mapId, objId, out var mgr) && mgr.IsWorldMapExist(objId))
		{
			mgr.TryRemove(objId);
		}
		if (m_AllWorldMapUnits.ContainsKey(objId))
		{
			DestroyWorldMapUnit(objId, immediately: true);
		}
		if (m_WorldMapId2BriefIdDict.TryGetValue(objId, out var value))
		{
			AzurWorld.AOI.RemoveItem(value);
			m_WorldMapId2BriefIdDict.Remove(objId);
		}
		TDWorldmap data = TDWorldmapTable.GetData(objId, mapId);
		if (data == null || data.expandId == 0)
		{
			return;
		}
		TDWorldSpawner data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnerId);
		if (data2 == null)
		{
			return;
		}
		switch ((EWorldObjectType)data2.objectType)
		{
		case EWorldObjectType.Playable:
		{
			PlayableUnit unit = AzurWorld.PlayableUnitMgr.GetUnit(data.expandId);
			if (unit != null)
			{
				AzurWorld.PlayableUnitMgr.DestroyUnit(unit);
			}
			break;
		}
		case EWorldObjectType.EMP:
			if (AzurWorld.EMPMgr.GetEMPUnit(data.expandId) != null)
			{
				AzurWorld.EMPMgr.DestroyEMPUnit(data.expandId);
			}
			break;
		}
	}
}
