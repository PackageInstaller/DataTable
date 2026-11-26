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
using Azur.Gameplay.MapManager;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.World.Service.Map;
using Azur.Gameplay.WorldPlayable;
using Lens.Framework;
using Lens.Framework.Utility;
using Lens.Gameplay.KiboArea;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class MapStore : BaseStore
{
	private sealed class LuaMapStoreEventHandle
	{
		public EMapStoreEvent evtType;

		public IEventDispatcher<EMapStoreEvent>.Listener listener;

		public LuaFunction luaFunc;

		public void Dispose()
		{
			luaFunc?.Dispose();
			luaFunc = null;
			listener = null;
		}
	}

	private sealed class CollectionTraceQuery
	{
		public MapStore store;

		public int serial;

		public int sceneId;

		public int mapCollectionId;

		public bool isStartCheck;

		public void OnNodes(List<MapNodeBase> nodes)
		{
			if (isStartCheck)
			{
				store.ApplyCheckTraceCollectionIdInStart(serial, sceneId, mapCollectionId, nodes);
			}
			else
			{
				store.ApplyTraceNearestCollection(serial, sceneId, mapCollectionId, nodes);
			}
		}
	}

	private static readonly Dictionary<string, EMapStoreEvent> s_luaEventMap = new Dictionary<string, EMapStoreEvent>(StringComparer.Ordinal)
	{
		{
			"setMapMark",
			EMapStoreEvent.setMapMark
		},
		{
			"refreshTracing",
			EMapStoreEvent.refreshTracing
		},
		{
			"refreshNodeTrace",
			EMapStoreEvent.refreshNodeTrace
		},
		{
			"refreshSpecialPetNode",
			EMapStoreEvent.refreshSpecialPetNode
		},
		{
			"refreshMythicalPet",
			EMapStoreEvent.refreshMythicalPet
		},
		{
			"refreshTrackPet",
			EMapStoreEvent.refreshTrackPet
		},
		{
			"refreshCollection",
			EMapStoreEvent.refreshCollection
		},
		{
			"refreshCollectionTrace",
			EMapStoreEvent.refreshCollectionTrace
		},
		{
			"refreshCollectionTraceItem",
			EMapStoreEvent.refreshCollectionTraceItem
		},
		{
			"refreshExploreNodeTrace",
			EMapStoreEvent.refreshExploreNodeTrace
		},
		{
			"refreshByTypeNodes",
			EMapStoreEvent.refreshByTypeNodes
		},
		{
			"refreshBossNode",
			EMapStoreEvent.refreshBossNode
		},
		{
			"refreshBossFirstChestNode",
			EMapStoreEvent.refreshBossFirstChestNode
		},
		{
			"refreshManyKiboAppear",
			EMapStoreEvent.refreshManyKiboAppear
		},
		{
			"refreshBossRefreshInfo",
			EMapStoreEvent.refreshBossRefreshInfo
		},
		{
			"refreshMythicalPetExploreTip",
			EMapStoreEvent.refreshMythicalPetExploreTip
		}
	};

	private readonly Dictionary<int, LuaMapStoreEventHandle> m_luaEventHandles = new Dictionary<int, LuaMapStoreEventHandle>();

	private int m_luaEventHandleId;

	public Dictionary<uint, Dictionary<uint, MapPointItem>> m_markInfoDic;

	public Dictionary<uint, Dictionary<uint, int>> m_discoveredObjs;

	public Dictionary<uint, bool> m_dicTracing;

	public List<MythicalPetData> m_mythicalPets;

	public List<WorldSpecialMonster> m_specialPets;

	private readonly Dictionary<uint, ActiveDoorScene> m_activeDoorScenes = new Dictionary<uint, ActiveDoorScene>();

	private List<WorldSpecialMonster> m_specialPets_sunc;

	public MapAbbysNode m_mapAbbysNode;

	protected bool unlockAllArea;

	private NodeTargetInfo curTargetInfo = new NodeTargetInfo();

	private readonly List<NodeTargetInfo> exploreNodeTargetInfos = new List<NodeTargetInfo>();

	private readonly List<NodeTargetInfo> battleExploreTraceInfos = new List<NodeTargetInfo>();

	private readonly HashSet<int> battleExploreTraceBlockedPlayableIds = new HashSet<int>();

	private float battleExploreExpireAtRealtime;

	private int battleExploreExpireTimerId = -1;

	private int battleExploreTraceRequestSerial;

	private bool isBattleExploreTraceBlockedByFlightChase;

	private bool isBattleExploreTraceBlockEventRegistered;

	private HashSet<int> m_unlockBorthPoint;

	private int curTraceCollectionId;

	private int m_CollectionTraceQuerySerial;

	private const string TraceCollectionIdPrefsKeySuffix = "TRACE_COLLECTION_ID";

	private int filterType = 1;

	private Dictionary<int, bool> collectionDict = new Dictionary<int, bool>();

	private KiboTrackNodeInfo trackKiboNode;

	private KiboTrackNodeInfo previewKiboNode;

	private int popTrackKiboNodeId;

	private bool m_isValidatingTrackedKiboState;

	private bool catalogKiboTracking;

	private bool isShowMapLvChangeTips = true;

	private const int BattleExploreSearchTypeAll = 3;

	private const int BattleExploreSearchTypePetEgg = 1;

	private const int BattleExploreSearchTypeSpecialKibo = 2;

	private const int BattleExplorePetEggFilterMarkId = 9912;

	private const int BattleExploreSpecialKiboFilterMarkId = 9913;

	public List<ManyKiboAppearData> m_manyKiboAppears;

	private float m_manyKiboExpireAtRealtime;

	private int m_manyKiboExpireTimerId = -1;

	private int m_manyKiboPreStartTimerId = -1;

	private int m_manyKiboExpireRequestSerial;

	private readonly Dictionary<ulong, int> m_pendingManyKiboCatchWorldMapIds = new Dictionary<ulong, int>();

	private readonly Dictionary<int, int> m_pendingManyKiboCatchCountByWorldMapId = new Dictionary<int, int>();

	private readonly Dictionary<ulong, int> m_manyKiboCatchServerAtRegister = new Dictionary<ulong, int>();

	private const string MythicalPetExploreTipMapGameKey = "PET_SPECIAL_MAP";

	private const string MythicalPetExploreTipUnlockPrefsKey = "MYTHICAL_PET_EXPLORE_TIP_UNLOCK_{0}_{1}";

	private const string MythicalPetExploreTipCyclePrefsKey = "MYTHICAL_PET_EXPLORE_TIP_CYCLE_{0}_{1}";

	private const string MythicalPetExploreTipUnlockCustomOptionKey = "MythicalPetExploreTipUnlock_{0}";

	private const string MythicalPetExploreTipCycleCustomOptionKey = "MythicalPetExploreTipCycle_{0}";

	private const int MythicalPetExploreTipUnlockedValue = 1;

	private const string MythicalPetExploreTipUnlockedOptionValue = "1";

	private static HashSet<int> s_mythicalPetExploreTipMaps;

	private readonly Dictionary<int, bool> m_mythicalPetTipUnlockCache = new Dictionary<int, bool>(8);

	private readonly Dictionary<int, string> m_mythicalPetTipCycleCache = new Dictionary<int, string>(8);

	private bool m_mythicalPetTipEventsRegistered;

	private bool m_mythicalPetTipCustomOptionsSynced;

	public List<WorldSpecialMonster> specialMonsters => m_specialPets;

	public IReadOnlyCollection<ActiveDoorScene> activeDoorScenes => m_activeDoorScenes.Values;

	private void TryStartNavPointTraceGuide(uint guid)
	{
		int mapAreaId = AzurWorld.areaManager.GetMapAreaId();
		MapPointItem mapPointItem = ((mapAreaId > 0) ? GetMarkByMapInfo((uint)mapAreaId, guid) : null);
		if (mapPointItem != null && mapPointItem.markId == 99999 && mapPointItem.isSetPosY)
		{
			LuaTable table = LuaShitManager.GetTable("L_SceneGuideManager");
			if (table != null)
			{
				table.DoAction("startPathGuideByPos", new Vector3(mapPointItem.posX, mapPointItem.posY, mapPointItem.posZ));
			}
		}
	}

	private void EndNavPointTraceGuide()
	{
		LuaTable table = LuaShitManager.GetTable("L_SceneGuideManager");
		if (table != null)
		{
			table.DoAction("endPathGuide");
		}
	}

	public void ReqWorldMapMarkDel(uint[] guids, int areaId, OnNetMsgCallback callback = null)
	{
		WorldMapMarkDel worldMapMarkDel = ProtoFactory.Get<WorldMapMarkDel>();
		worldMapMarkDel.guids = guids;
		NetManager.SendMessage(CSProtoIDType.CSProtoWorldMapMarkDel, worldMapMarkDel, (int errorCode, object msgData) =>
		{
			if (errorCode == 0)
			{
				uint[] array = guids;
				foreach (uint curGuid in array)
				{
					SyncWorldMapMarkDel(curGuid, (uint)areaId);
				}
			}
			callback?.Invoke(errorCode, msgData);
		}, isMask: false);
	}

	public void ReqWorldMapMarkAdd(MapMarkInfo data, Action<MapMarkInfo> callback = null, Action onFailed = null)
	{
		if (data == null || !IsValidMapMarkId(data.markId))
		{
			onFailed?.Invoke();
			return;
		}
		NetManager.SendMessage(CSProtoIDType.CSProtoWorldMapMarkAdd, data, (int errorCode, object msgData) =>
		{
			switch (errorCode)
			{
			case 0:
				if (msgData is MapMarkInfo mapMarkInfo && IsValidMapMarkId(mapMarkInfo.markId))
				{
					SyncWorldMapMarkAdd(mapMarkInfo);
					callback?.Invoke(mapMarkInfo);
				}
				else
				{
					onFailed?.Invoke();
				}
				break;
			case 12019:
			{
				string value = TDWordsTable.GetValue("notice_mapAction");
				AzurWorld.FlymsgManager.ShowNormalMsg(value);
				onFailed?.Invoke();
				break;
			}
			default:
				onFailed?.Invoke();
				break;
			}
		}, isMask: false);
	}

	public void rsp_worldMapMarkListSync(CSWorldMapMark data)
	{
		SyncMarkInfos(data);
		AzurWorld.MapMgr?.SetEnableMark(enable: true);
	}

	public void req_worldMapMarkAdd(MapMarkInfo data, Action<MapMarkInfo> callback = null)
	{
		ReqWorldMapMarkAdd(data, callback);
	}

	public void ReqUpdateWorldMapMark(WorldMapMarkUpdate infos, Action<WorldMapMarkUpdate> callback = null)
	{
		NetManager.SendMessage(CSProtoIDType.CSProtoWorldMapMarkUpdate, infos, (int errorCode, object msgData) =>
		{
			if (errorCode != 0)
			{
				callback?.Invoke(infos);
			}
			else
			{
				bool flag = false;
				foreach (MapMarkInfo info in infos.infos)
				{
					MapPointItem markByMapInfo = GetMarkByMapInfo(info.mapId, info.guid);
					markByMapInfo.isSetPosY = true;
					markByMapInfo.posX = info.posX;
					markByMapInfo.posY = info.posY;
					markByMapInfo.posZ = info.posZ;
					if (GetTracing(info.guid))
					{
						flag = true;
					}
				}
				EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.setMapMark, VarList.Get() < value: false);
				if (flag)
				{
					EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshTracing);
				}
			}
		}, isMask: false);
	}

	public void ReqWorldMapMarkTracePointSet(uint guid, Action callback = null)
	{
		int mapAreaId = AzurWorld.areaManager.GetMapAreaId();
		MapPointItem mapPointItem = ((mapAreaId > 0) ? GetMarkByMapInfo((uint)mapAreaId, guid) : null);
		if (mapPointItem != null && mapPointItem.markId == 99999)
		{
			LuaTable table = LuaShitManager.GetTable("L_SceneGuideManager");
			if (table != null)
			{
				table.DoAction("removeDeepGuides");
			}
		}
		SyncWorldMapMarkTracePointSet(guid);
		callback?.Invoke();
	}

	public void req_worldMapMarkTracePointSet(uint guid, Action callback = null)
	{
		ReqWorldMapMarkTracePointSet(guid, callback);
	}

	public void ReqWorldMapMarkTraceDel(uint guid, Action callback = null)
	{
		SyncWorldMapMarkTraceDel(guid);
		callback?.Invoke();
	}

	public void req_worldMapMarkTraceDel(uint guid, Action callback = null)
	{
		ReqWorldMapMarkTraceDel(guid, callback);
	}

	private void ClearLuaEventHandles()
	{
		foreach (LuaMapStoreEventHandle value in m_luaEventHandles.Values)
		{
			if (value != null)
			{
				EventAdapter<EMapStoreEvent>.instance?.Cancel(value.evtType, value.listener);
				value.Dispose();
			}
		}
		m_luaEventHandles.Clear();
		m_luaEventHandleId = 0;
	}

	private static void InvokeLuaMapStoreEvent(LuaFunction luaFunc, LuaTable luaSelf, EMapStoreEvent evtType, VarList args)
	{
		if (luaFunc == null)
		{
			return;
		}
		switch (evtType)
		{
		case EMapStoreEvent.setMapMark:
		{
			bool flag = args != null && args.count > 0 && args.GetBool(0);
			uint num = ((args != null && args.count > 1) ? args.GetUint(1) : 0u);
			if (luaSelf != null)
			{
				luaFunc.Action(luaSelf, flag, num);
			}
			else
			{
				luaFunc.Action(flag, num);
			}
			return;
		}
		case EMapStoreEvent.refreshCollectionTraceItem:
		{
			int num2 = ((args != null && args.count > 0) ? args.GetInt(0) : 0);
			if (luaSelf != null)
			{
				luaFunc.Action(luaSelf, num2);
			}
			else
			{
				luaFunc.Action(num2);
			}
			return;
		}
		case EMapStoreEvent.refreshNodeTrace:
		case EMapStoreEvent.refreshExploreNodeTrace:
		{
			NodeTargetInfo nodeTargetInfo = ((args != null && args.count > 0) ? (args.GetObject(0) as NodeTargetInfo) : null);
			if (nodeTargetInfo != null)
			{
				if (luaSelf != null)
				{
					luaFunc.Action(luaSelf, nodeTargetInfo);
				}
				else
				{
					luaFunc.Action(nodeTargetInfo);
				}
				return;
			}
			break;
		}
		}
		if (luaSelf != null)
		{
			luaFunc.Action(luaSelf);
		}
		else
		{
			luaFunc.Action();
		}
	}

	public int listenCallFunc(string evtName, LuaFunction luaFunc, LuaTable luaSelf = null)
	{
		if (luaFunc == null)
		{
			return -1;
		}
		if (!s_luaEventMap.TryGetValue(evtName, out var evtType))
		{
			MJLog.LogError("MapStore 不存在的事件类型: {0}", evtName);
			return -1;
		}
		EventAdapter<EMapStoreEvent>.CreateInstance();
		IEventDispatcher<EMapStoreEvent>.Listener listener = (EMapStoreEvent _, VarList args) =>
		{
			InvokeLuaMapStoreEvent(luaFunc, luaSelf, evtType, args);
		};
		EventAdapter<EMapStoreEvent>.instance?.Listen(evtType, listener);
		int num = ++m_luaEventHandleId;
		m_luaEventHandles.set_Item(num, new LuaMapStoreEventHandle
		{
			evtType = evtType,
			listener = listener,
			luaFunc = luaFunc
		});
		return num;
	}

	public void unListenCallFunc(int handleId)
	{
		if (m_luaEventHandles.TryGetValue(handleId, out var value))
		{
			EventAdapter<EMapStoreEvent>.instance?.Cancel(value.evtType, value.listener);
			value.Dispose();
			m_luaEventHandles.Remove(handleId);
		}
	}

	public MapPointItem GetMark(uint sceneId, uint guid)
	{
		Dictionary<uint, MapPointItem> markByMapId = GetMarkByMapId(sceneId);
		if (markByMapId != null && markByMapId.Count > 0)
		{
			foreach (MapPointItem value in markByMapId.Values)
			{
				if (value.guid == guid)
				{
					return value;
				}
			}
		}
		return null;
	}

	public Dictionary<uint, MapPointItem> GetMarkByMapId(uint sceneId)
	{
		if (sceneId == 0)
		{
			return null;
		}
		if (!m_markInfoDic.TryGetValue(sceneId, out var value))
		{
			return null;
		}
		return value;
	}

	public Dictionary<uint, MapPointItem> GetMarkByMapAreaId(int mapAreaId)
	{
		if (mapAreaId <= 0)
		{
			return null;
		}
		int rootMainAreaId = TDWorldAreaTable.GetRootMainAreaId(mapAreaId);
		Dictionary<uint, MapPointItem> dictionary = new Dictionary<uint, MapPointItem>();
		foreach (KeyValuePair<uint, Dictionary<uint, MapPointItem>> item in m_markInfoDic)
		{
			if (TDWorldAreaTable.GetRootMainAreaId((int)item.Key) != rootMainAreaId)
			{
				continue;
			}
			foreach (KeyValuePair<uint, MapPointItem> item2 in item.Value)
			{
				dictionary.set_Item(item2.Key, item2.Value);
			}
		}
		return dictionary;
	}

	public MapPointItem GetMarkByMapAreaInfo(int mapAreaId, uint guid)
	{
		if (mapAreaId <= 0 || guid == 0)
		{
			return null;
		}
		Dictionary<uint, MapPointItem> markByMapAreaId = GetMarkByMapAreaId(mapAreaId);
		if (markByMapAreaId != null && markByMapAreaId.TryGetValue(guid, out var value))
		{
			return value;
		}
		return null;
	}

	public List<MapPointItem> GetMarkListByMapId(uint sceneId)
	{
		Dictionary<uint, MapPointItem> markByMapId = GetMarkByMapId(sceneId);
		if (markByMapId != null)
		{
			return new List<MapPointItem>(markByMapId.Values);
		}
		return null;
	}

	public Dictionary<uint, MapPointItem> getMarkBymapId(uint sceneId)
	{
		return GetMarkByMapId(sceneId);
	}

	public List<MapPointItem> getMarkListBymapId(uint sceneId)
	{
		return GetMarkListByMapId(sceneId);
	}

	public MapPointItem GetMarkByMapInfo(uint sceneId, uint guid)
	{
		if (sceneId == 0)
		{
			return null;
		}
		Dictionary<uint, MapPointItem> markByMapId = GetMarkByMapId(sceneId);
		if (markByMapId != null && markByMapId.TryGetValue(guid, out var value))
		{
			return value;
		}
		return null;
	}

	public MapPointItem getMarkBymapInfo(uint sceneId, uint guid)
	{
		return GetMarkByMapInfo(sceneId, guid);
	}

	public MapPointItem GetNavPointInfo(uint sceneId)
	{
		Dictionary<uint, MapPointItem> markByMapId = GetMarkByMapId(sceneId);
		if (markByMapId != null)
		{
			foreach (MapPointItem value in markByMapId.Values)
			{
				if (value.markId == 99999)
				{
					return value;
				}
			}
		}
		return null;
	}

	public List<MapPointItem> GetSelfNodeInfo(uint sceneId)
	{
		Dictionary<uint, MapPointItem> markByMapId = GetMarkByMapId(sceneId);
		if (markByMapId != null)
		{
			List<MapPointItem> list = new List<MapPointItem>();
			{
				foreach (MapPointItem value in markByMapId.Values)
				{
					if (value.markId == 99999)
					{
						list.Add(value);
					}
				}
				return list;
			}
		}
		return null;
	}

	public bool GetTracing(uint guid)
	{
		if (m_dicTracing.TryGetValue(guid, out var value))
		{
			return value;
		}
		return false;
	}

	public bool getTracing(uint guid)
	{
		return GetTracing(guid);
	}

	public NodeTargetInfo GetCurNodeTargetTracing()
	{
		ValidateTrackedKiboState();
		return curTargetInfo;
	}

	public NodeTargetInfo getCurNodeTargetTracing()
	{
		return GetCurNodeTargetTracing();
	}

	public bool GetUnlockAreaStatus()
	{
		return unlockAllArea;
	}

	public bool getUnlockAreaStatus()
	{
		return GetUnlockAreaStatus();
	}

	public void SetUnlockAreaStatus()
	{
		unlockAllArea = true;
	}

	public void setUnlockAllArea()
	{
		SetUnlockAreaStatus();
	}

	public bool getShowMapLvChangeTips()
	{
		return isShowMapLvChangeTips;
	}

	public void setShowMapLvChangeTips(bool isShow)
	{
		isShowMapLvChangeTips = isShow;
	}

	public void disposeNodeTarget()
	{
		DisposeNodeTarget();
	}

	public void disposeExploreNodeTarget()
	{
		DisposeExploreNodeTarget();
	}

	public void removeDeepGuide()
	{
		RemoveDeepGuide();
	}

	public bool CheckObjDiscovered(uint sceneId, uint guid)
	{
		if (m_discoveredObjs != null && m_discoveredObjs.TryGetValue(sceneId, out var value) && value != null && value.ContainsKey(guid))
		{
			return true;
		}
		return false;
	}

	public bool HasSpecialMonsterNew(uint mapId, uint objId, uint specialType)
	{
		if (m_specialPets_sunc != null)
		{
			for (int i = 0; i < m_specialPets_sunc.Count; i++)
			{
				WorldSpecialMonster worldSpecialMonster = m_specialPets_sunc.get_Item(i);
				if (worldSpecialMonster != null && !IsSpecialMonsterExpired(worldSpecialMonster) && worldSpecialMonster.mapId == mapId && worldSpecialMonster.objId == objId)
				{
					_ = worldSpecialMonster.specialType;
					return true;
				}
			}
		}
		return false;
	}

	public bool HasSpecialMonster(uint mapId, uint objId, uint specialType)
	{
		if (m_specialPets != null)
		{
			for (int i = 0; i < m_specialPets.Count; i++)
			{
				WorldSpecialMonster worldSpecialMonster = m_specialPets.get_Item(i);
				if (worldSpecialMonster != null && !IsSpecialMonsterExpired(worldSpecialMonster) && worldSpecialMonster.mapId == mapId && worldSpecialMonster.objId == objId)
				{
					_ = worldSpecialMonster.specialType;
					return true;
				}
			}
		}
		return HasSpecialMonsterInCurrentWorld(mapId, objId, specialType);
	}

	private bool HasSpecialMonsterInCurrentWorld(uint mapId, uint objId, uint specialType)
	{
		if (AzurWorld.Instance == null || AzurWorld.Instance.CurWorldId != mapId)
		{
			return false;
		}
		if (!AzurWorld.service.map.IsObjectActive((int)objId))
		{
			return false;
		}
		EnemyGroupSync enemyGroupSync = AzurWorld.service.map.GetServerData((int)objId)?.GetSyncData<EnemyGroupSync>();
		if (enemyGroupSync == null || enemyGroupSync.SpecialType <= 0)
		{
			return false;
		}
		_ = enemyGroupSync.SpecialType;
		_ = specialType;
		return true;
	}

	public bool hasSpecialMonster(uint mapId, uint objId, uint specialType)
	{
		return HasSpecialMonster(mapId, objId, specialType);
	}

	public bool IsTransPointUnlock(int pointId)
	{
		if (m_unlockBorthPoint.Contains(pointId))
		{
			return true;
		}
		TDWorldBorthpos data = TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetData(pointId);
		if (data == null)
		{
			return false;
		}
		return data.lockPoint == 1;
	}

	private bool ClosestUnlockPoint(IReadOnlyList<int> pointList, Vector3 currentPos, float sqrDistance, out int transId)
	{
		transId = 0;
		bool result = false;
		float num = sqrDistance;
		foreach (int point in pointList)
		{
			TDWorldBorthpos data = TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetData(point);
			if (!data.IsDisplayPoint() && (!data.GetIsLockPoint() || m_unlockBorthPoint.Contains(point)))
			{
				Vector3 birthPoint = data.birthPoint;
				float sqrMagnitude = (currentPos - birthPoint).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
					transId = point;
					result = true;
				}
			}
		}
		return result;
	}

	public bool GetClosestUnlockPoint(int mapId, Vector3 currentPos, float maxDistance, out int transId)
	{
		transId = 0;
		if (maxDistance != float.MaxValue)
		{
			maxDistance *= maxDistance;
		}
		IReadOnlyList<int> allIdsByMapId = TDWorldBorthposTable.GetAllIdsByMapId(mapId, -1);
		if (allIdsByMapId == null)
		{
			return false;
		}
		return ClosestUnlockPoint(allIdsByMapId, currentPos, maxDistance, out transId);
	}

	public bool GetClosestUnlockStarPoint(int mapId, Vector3 currentPos, float maxDistance, out int transId)
	{
		transId = 0;
		if (maxDistance != float.MaxValue)
		{
			maxDistance *= maxDistance;
		}
		IReadOnlyList<int> starVeinsByMapId = TDWorldBorthposTable.GetStarVeinsByMapId(mapId);
		if (starVeinsByMapId == null)
		{
			return false;
		}
		return ClosestUnlockPoint(starVeinsByMapId, currentPos, maxDistance, out transId);
	}

	public ActiveDoorScene GetActiveDoorSceneBySceneId(int sceneId)
	{
		foreach (ActiveDoorScene value in m_activeDoorScenes.Values)
		{
			if (value.sceneId == sceneId)
			{
				return value;
			}
		}
		return null;
	}

	private static string GetTraceCollectionIdPrefsKey()
	{
		return AzurWorld.playerMgr.myPlayerId + "TRACE_COLLECTION_ID";
	}

	public static bool IsValidMapMarkId(uint markId)
	{
		TDMapNode data = TDBaseTable<TDMapNodeTable, TDMapNode, int>.GetData((int)markId);
		if (data.rowOffset != 0 && data.icon != null)
		{
			return data.icon.Length != 0;
		}
		return false;
	}

	public override void Initialize()
	{
		ClearBattleExploreExpiryTimer();
		ClearLuaEventHandles();
		InitManyKiboAppearState();
		InitMythicalPetExploreTipState();
		m_markInfoDic = new Dictionary<uint, Dictionary<uint, MapPointItem>>();
		m_discoveredObjs = new Dictionary<uint, Dictionary<uint, int>>();
		m_dicTracing = new Dictionary<uint, bool>();
		m_mythicalPets = new List<MythicalPetData>();
		m_specialPets = new List<WorldSpecialMonster>();
		m_specialPets_sunc = new List<WorldSpecialMonster>();
		m_activeDoorScenes.Clear();
		m_unlockBorthPoint = new HashSet<int>();
		curTargetInfo = new NodeTargetInfo();
		exploreNodeTargetInfos.Clear();
		battleExploreTraceInfos.Clear();
		battleExploreTraceBlockedPlayableIds.Clear();
		battleExploreExpireAtRealtime = 0f;
		battleExploreExpireTimerId = -1;
		battleExploreTraceRequestSerial = 0;
		RefreshBattleExploreTraceBlockState();
		RegisterBattleExploreTraceBlockEvents();
		collectionDict = new Dictionary<int, bool>();
		curTraceCollectionId = 0;
		trackKiboNode = null;
		previewKiboNode = null;
		popTrackKiboNodeId = 0;
		catalogKiboTracking = false;
		filterType = 1;
	}

	public void SyncMarkInfos(CSWorldMapMark data)
	{
		if (data.marks.Count > 0)
		{
			foreach (MapMarkInfo mark in data.marks)
			{
				if (IsValidMapMarkId(mark.markId))
				{
					if (!m_markInfoDic.TryGetValue(mark.mapId, out var value))
					{
						value = new Dictionary<uint, MapPointItem>();
						m_markInfoDic.set_Item(mark.mapId, value);
					}
					if (!value.TryGetValue(mark.guid, out var value2) || value2 == null)
					{
						MapPointItem mapPointItem = new MapPointItem();
						mapPointItem.InitOrUpdate(mark);
						value.set_Item(mark.guid, mapPointItem);
					}
					else
					{
						value2.InitOrUpdate(mark);
					}
				}
			}
			EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.setMapMark, VarList.Get() < value: false);
			AzurWorld.MapMgr.SetEnableMark(enable: true);
		}
		if (data.delMarkLists != null && data.delMarkLists.Length != 0)
		{
			uint[] delMarkLists = data.delMarkLists;
			foreach (uint key in delMarkLists)
			{
				foreach (KeyValuePair<uint, Dictionary<uint, MapPointItem>> item in m_markInfoDic)
				{
					Dictionary<uint, MapPointItem> value3 = item.Value;
					if (value3.ContainsKey(key))
					{
						value3.Remove(key);
						break;
					}
				}
			}
			EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.setMapMark, VarList.Get() < value: false);
			AzurWorld.MapMgr.SetEnableMark(enable: true);
		}
		if (data.activeDoorScenes.Count > 0)
		{
			foreach (ActiveDoorScene activeDoorScene in data.activeDoorScenes)
			{
				if (activeDoorScene != null && activeDoorScene.doorObjId != 0)
				{
					m_activeDoorScenes.set_Item(activeDoorScene.doorObjId, activeDoorScene);
				}
			}
		}
		if (data.delActiveDoorSceneLists != null && data.delActiveDoorSceneLists.Length != 0)
		{
			uint[] delMarkLists = data.delActiveDoorSceneLists;
			foreach (uint key2 in delMarkLists)
			{
				m_activeDoorScenes.Remove(key2);
			}
		}
		if (data.trace != 0)
		{
			m_dicTracing.set_Item(data.trace, true);
			EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshTracing);
			TryStartNavPointTraceGuide(data.trace);
		}
		if (data.collectIds != null && data.collectIds.Length != 0)
		{
			uint[] delMarkLists = data.collectIds;
			for (int i = 0; i < delMarkLists.Length; i++)
			{
				int key3 = Convert.ToInt32(delMarkLists[i]);
				if (!collectionDict.ContainsKey(key3))
				{
					collectionDict.set_Item(key3, true);
				}
			}
			EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshCollection);
		}
		if (data.objs.Count > 0)
		{
			foreach (WorldObjDiscoveryMark obj in data.objs)
			{
				if (obj != null && obj.mapId != 0 && obj.objId != 0)
				{
					SetObjDiscovered(obj.mapId, obj.objId);
				}
			}
			EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshBossNode);
		}
		if (data.specialMonsters.Count > 0)
		{
			if (m_specialPets.Count == data.specialMonsters.Count)
			{
				foreach (WorldSpecialMonster specialMonster in data.specialMonsters)
				{
					foreach (WorldSpecialMonster specialPet in m_specialPets)
					{
						if (specialPet.mapId != specialMonster.mapId || specialPet.objId != specialMonster.objId || specialPet.specialType != specialMonster.specialType)
						{
							PreserveMailSpecialMonsterData(data.specialMonsters);
							m_specialPets.Clear();
							m_specialPets.AddRange(data.specialMonsters);
							EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshSpecialPetNode);
							return;
						}
					}
				}
				return;
			}
			PreserveMailSpecialMonsterData(data.specialMonsters);
			m_specialPets.Clear();
			m_specialPets.AddRange(data.specialMonsters);
			EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshSpecialPetNode);
		}
		else
		{
			if (m_specialPets.Count <= 0)
			{
				return;
			}
			for (int num = m_specialPets.Count - 1; num >= 0; num--)
			{
				WorldSpecialMonster worldSpecialMonster = m_specialPets.get_Item(num);
				if (worldSpecialMonster == null || !worldSpecialMonster.init || IsSpecialMonsterExpired(worldSpecialMonster))
				{
					m_specialPets.RemoveAt(num);
				}
			}
			if (m_specialPets.Count == 0 && GetCurNodeTargetTracing().nodeType == 99)
			{
				DisposeNodeTarget();
			}
			EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshSpecialPetNode);
		}
	}

	public void SyncMarkInfosSpecial(CSWorldMapMark data)
	{
		m_specialPets_sunc.Clear();
		if (data.specialMonsters.Count > 0)
		{
			m_specialPets_sunc.AddRange(data.specialMonsters);
		}
	}

	public void UpsertSpecialMonsterFromMail(uint mapId, uint objId, uint specialType, uint expireTime, Vector3 pos)
	{
		if (mapId == 0 || objId == 0 || specialType == 0 || (expireTime != 0 && TimeUtility.NowServer >= (double)expireTime))
		{
			return;
		}
		for (int i = 0; i < m_specialPets.Count; i++)
		{
			WorldSpecialMonster worldSpecialMonster = m_specialPets.get_Item(i);
			if (worldSpecialMonster != null && worldSpecialMonster.mapId == mapId && worldSpecialMonster.objId == objId)
			{
				worldSpecialMonster.specialType = specialType;
				worldSpecialMonster.expireTime = expireTime;
				worldSpecialMonster.init = true;
				SetSpecialMonsterPos(worldSpecialMonster, pos);
				EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshSpecialPetNode);
				return;
			}
		}
		WorldSpecialMonster worldSpecialMonster2 = new WorldSpecialMonster
		{
			mapId = mapId,
			objId = objId,
			specialType = specialType,
			expireTime = expireTime,
			init = true
		};
		SetSpecialMonsterPos(worldSpecialMonster2, pos);
		m_specialPets.Add(worldSpecialMonster2);
		EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshSpecialPetNode);
	}

	private void PreserveMailSpecialMonsterData(List<WorldSpecialMonster> incomingSpecialPets)
	{
		if (incomingSpecialPets == null || incomingSpecialPets.Count == 0 || m_specialPets == null || m_specialPets.Count == 0)
		{
			return;
		}
		for (int i = 0; i < incomingSpecialPets.Count; i++)
		{
			WorldSpecialMonster worldSpecialMonster = incomingSpecialPets.get_Item(i);
			if (worldSpecialMonster == null)
			{
				continue;
			}
			WorldSpecialMonster localMailSpecialMonster = GetLocalMailSpecialMonster(worldSpecialMonster.mapId, worldSpecialMonster.objId, worldSpecialMonster.specialType);
			if (localMailSpecialMonster != null)
			{
				if (worldSpecialMonster.pos == null && localMailSpecialMonster.pos != null)
				{
					worldSpecialMonster.pos = localMailSpecialMonster.pos;
				}
				if (worldSpecialMonster.expireTime == 0L && localMailSpecialMonster.expireTime != 0)
				{
					worldSpecialMonster.expireTime = localMailSpecialMonster.expireTime;
				}
				worldSpecialMonster.init = true;
			}
		}
	}

	private WorldSpecialMonster GetLocalMailSpecialMonster(uint mapId, uint objId, uint specialType)
	{
		for (int i = 0; i < m_specialPets.Count; i++)
		{
			WorldSpecialMonster worldSpecialMonster = m_specialPets.get_Item(i);
			if (worldSpecialMonster != null && worldSpecialMonster.init && worldSpecialMonster.mapId == mapId && worldSpecialMonster.objId == objId && worldSpecialMonster.specialType == specialType && !IsSpecialMonsterExpired(worldSpecialMonster))
			{
				return worldSpecialMonster;
			}
		}
		return null;
	}

	public void upsertSpecialMonsterFromMail(uint mapId, uint objId, uint specialType, uint expireTime, Vector3 pos)
	{
		UpsertSpecialMonsterFromMail(mapId, objId, specialType, expireTime, pos);
	}

	private static bool IsSpecialMonsterExpired(WorldSpecialMonster monster)
	{
		if (monster != null && monster.expireTime != 0)
		{
			return TimeUtility.NowServer >= (double)monster.expireTime;
		}
		return false;
	}

	private static void SetSpecialMonsterPos(WorldSpecialMonster monster, Vector3 pos)
	{
		if (monster != null && !(pos == Vector3.zero))
		{
			monster.pos = new Position
			{
				x = Mathf.RoundToInt(pos.x * 100f),
				y = Mathf.RoundToInt(pos.y * 100f),
				z = Mathf.RoundToInt(pos.z * 100f)
			};
		}
	}

	public void SyncWorldMapMarkDel(uint curGuid, uint mapId)
	{
		bool flag = false;
		bool flag2 = false;
		if (m_markInfoDic.TryGetValue(mapId, out var value) && value.TryGetValue(curGuid, out var value2) && value2 != null)
		{
			flag2 = value2.markId == 99999 && GetTracing(curGuid);
			value.Remove(curGuid);
			flag = true;
			EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.setMapMark, VarList.Get() < value: false);
		}
		bool flag3 = m_dicTracing.Remove(curGuid);
		AzurWorld.MapMgr.SetEnableMark(enable: true);
		if (flag | flag3)
		{
			EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshTracing);
		}
		if (flag2)
		{
			EndNavPointTraceGuide();
		}
	}

	public void SyncWorldMapMarkAdd(MapMarkInfo markInfo)
	{
		if (markInfo != null && IsValidMapMarkId(markInfo.markId))
		{
			bool flag = false;
			if (!m_markInfoDic.TryGetValue(markInfo.mapId, out var value))
			{
				value = new Dictionary<uint, MapPointItem>();
				m_markInfoDic.set_Item(markInfo.mapId, value);
				flag = true;
			}
			if (!value.TryGetValue(markInfo.guid, out var value2) || value2 == null)
			{
				MapPointItem mapPointItem = new MapPointItem();
				mapPointItem.InitOrUpdate(markInfo);
				value.set_Item(markInfo.guid, mapPointItem);
				flag = true;
			}
			else
			{
				value2.InitOrUpdate(markInfo);
			}
			EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.setMapMark, VarList.Get() < flag < markInfo.guid);
			AzurWorld.MapMgr.SetEnableMark(enable: true);
			if (markInfo.markId == 99999)
			{
				SyncWorldMapMarkTracePointSet(markInfo.guid);
			}
		}
	}

	public void SyncWorldMapMarkTracePointSet(uint guid)
	{
		if (m_dicTracing.Count > 0)
		{
			foreach (uint item in new List<uint>(m_dicTracing.Keys))
			{
				m_dicTracing.set_Item(item, false);
			}
		}
		m_dicTracing.set_Item(guid, true);
		EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshTracing);
		TryStartNavPointTraceGuide(guid);
	}

	public void SyncWorldMapMarkTraceDel(uint guid)
	{
		int mapAreaId = AzurWorld.areaManager.GetMapAreaId();
		MapPointItem mapPointItem = ((mapAreaId > 0) ? GetMarkByMapInfo((uint)mapAreaId, guid) : null);
		bool num = mapPointItem != null && mapPointItem.markId == 99999 && GetTracing(guid);
		m_dicTracing.Remove(guid);
		EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshTracing);
		if (num)
		{
			EndNavPointTraceGuide();
		}
	}

	public void SetMapCollectionTrace(int mapCollectionId = 0)
	{
		m_CollectionTraceQuerySerial++;
		curTraceCollectionId = mapCollectionId;
		PlayerPrefsUtility.SetInt(GetTraceCollectionIdPrefsKey(), curTraceCollectionId, forceNoEncrypt: true);
		EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshCollectionTrace);
	}

	public void DisposeCollectionTrace()
	{
		m_CollectionTraceQuerySerial++;
		curTraceCollectionId = 0;
		PlayerPrefsUtility.SetInt(GetTraceCollectionIdPrefsKey(), 0, forceNoEncrypt: true);
		EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshCollectionTrace);
		if (curTargetInfo != null && curTargetInfo.nodeType == 100)
		{
			ClearNodeTargetTracing();
		}
	}

	public void SetNodeTargetTracing(uint sceneId, MapNodeBase node)
	{
		bool flag = catalogKiboTracking;
		if (trackKiboNode != null && (node == null || node.type != trackKiboNode.nodeType || node.id != trackKiboNode.id))
		{
			ClearTrackKiboNode();
		}
		if (curTargetInfo == null)
		{
			curTargetInfo = new NodeTargetInfo();
		}
		curTargetInfo.InitOrUpdate(sceneId, node);
		if (node is MapKiboNode node2 && (flag || node.type == 42))
		{
			SetTrackKiboNode(node2, flag);
		}
		EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshNodeTrace, VarList.Get() < curTargetInfo);
	}

	public void setNodeTargetTracing(uint sceneId, MapNodeBase node)
	{
		SetNodeTargetTracing(sceneId, node);
	}

	public void SetNodeTargetTracingRaw(uint sceneId, int nodeType, int nodeId, Vector3 pos, string iconPath = "", string iconBg = "", string nodeName = "", string nodeDesc = "", int worldMapId = 0, int filterMarkId = 0, int param = 0)
	{
		MapNode mapNode = ClassManager.Get<MapNode>();
		mapNode.type = nodeType;
		mapNode.id = nodeId;
		mapNode.configPos = pos;
		mapNode.iconPath = iconPath ?? string.Empty;
		mapNode.iconBg = iconBg ?? string.Empty;
		mapNode.name = nodeName ?? string.Empty;
		mapNode.desc = nodeDesc ?? string.Empty;
		mapNode.sceneId = (int)sceneId;
		mapNode.worldMapId = worldMapId;
		mapNode.filterMarkId = filterMarkId;
		mapNode.param = param;
		SetNodeTargetTracing(sceneId, mapNode);
		ClassManager.Free(mapNode);
	}

	public void setNodeTargetTracingRaw(uint sceneId, int nodeType, int nodeId, Vector3 pos, string iconPath = "", string iconBg = "", string nodeName = "", string nodeDesc = "", int worldMapId = 0, int filterMarkId = 0, int param = 0)
	{
		SetNodeTargetTracingRaw(sceneId, nodeType, nodeId, pos, iconPath, iconBg, nodeName, nodeDesc, worldMapId, filterMarkId, param);
	}

	public void RefreshStpNpcNodeTargetTracing()
	{
		if (curTargetInfo != null && curTargetInfo.id != 0 && TryRefreshStpNpcTracePos(curTargetInfo))
		{
			EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshNodeTrace, VarList.Get() < curTargetInfo);
		}
	}

	private static bool TryRefreshStpNpcTracePos(NodeTargetInfo info)
	{
		if (info.sceneId == 0 || info.id == 0 || !IsStpNpcTraceNodeType(info.nodeType))
		{
			return false;
		}
		Vector3 worldNpcBornPos = WorldHelper.GetWorldNpcBornPos((info.worldMapId > 0) ? info.worldMapId : info.id, (int)info.sceneId);
		if (!IsStpNpcTracePosValid(worldNpcBornPos) || info.pos == worldNpcBornPos)
		{
			return false;
		}
		info.pos = worldNpcBornPos;
		return true;
	}

	private static bool IsStpNpcTraceNodeType(int type)
	{
		if (type != 18 && type != 5 && type != 3)
		{
			return type == 19;
		}
		return true;
	}

	private static bool IsStpNpcTracePosValid(Vector3 value)
	{
		if (value == Vector3.negativeInfinity)
		{
			return false;
		}
		if (value.x == 0f && value.y == 0f && value.z == 0f)
		{
			return false;
		}
		return true;
	}

	public void ClearNodeTargetTracing()
	{
		if (curTargetInfo == null)
		{
			curTargetInfo = new NodeTargetInfo();
		}
		curTargetInfo.Dispose();
		EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshNodeTrace, VarList.Get() < curTargetInfo);
	}

	public void DisposeNodeTarget()
	{
		catalogKiboTracking = false;
		ClearTrackKiboNode();
		ClearNodeTargetTracing();
	}

	public bool IsCurNodeTargetTracingWorldMapId(int worldMapId)
	{
		if (worldMapId <= 0 || curTargetInfo == null || curTargetInfo.id <= 0)
		{
			return false;
		}
		if (curTargetInfo.worldMapId > 0 && curTargetInfo.worldMapId == worldMapId)
		{
			return true;
		}
		return curTargetInfo.id == worldMapId;
	}

	public bool TryHandleTrackedKiboObjectInactive(int worldMapId)
	{
		if (worldMapId <= 0 || curTargetInfo == null || curTargetInfo.id <= 0)
		{
			return false;
		}
		if (curTargetInfo.nodeType != 42)
		{
			return false;
		}
		if (!IsCurNodeTargetTracingWorldMapId(worldMapId))
		{
			return false;
		}
		if (trackKiboNode != null && trackKiboNode.fromServerTrack)
		{
			trackKiboNode.hadBeenActiveLocally = true;
		}
		ValidateTrackedKiboState();
		return true;
	}

	public bool TryHandleTrackedCollectionObjectInactive(int worldMapId)
	{
		int num = GetCurTraceCollectionId();
		if (worldMapId <= 0 || num <= 0)
		{
			return false;
		}
		if (curTargetInfo == null || curTargetInfo.id <= 0)
		{
			return false;
		}
		if (curTargetInfo.nodeType != 100)
		{
			return false;
		}
		if (!IsCurNodeTargetTracingWorldMapId(worldMapId))
		{
			return false;
		}
		TraceNearestCollection(num);
		return true;
	}

	public bool TryDisposeNodeTargetIfTracingWorldMapId(int worldMapId, int restrictNodeType = 0)
	{
		if (worldMapId <= 0 || curTargetInfo == null || curTargetInfo.id <= 0)
		{
			return false;
		}
		if (restrictNodeType > 0 && curTargetInfo.nodeType != restrictNodeType)
		{
			return false;
		}
		if (!IsCurNodeTargetTracingWorldMapId(worldMapId))
		{
			return false;
		}
		DisposeNodeTarget();
		return true;
	}

	public void SetObjDiscovered(uint sceneId, uint guid)
	{
		if (!m_discoveredObjs.TryGetValue(sceneId, out var value))
		{
			value = new Dictionary<uint, int>();
			m_discoveredObjs.set_Item(sceneId, value);
		}
		if (!value.TryGetValue(guid, out var value2))
		{
			value2 = 1;
			value.set_Item(guid, value2);
		}
		else
		{
			value.set_Item(guid, 1);
		}
	}

	public void SetMythicalPet(MythicalPetData petData)
	{
		for (int num = m_mythicalPets.Count - 1; num >= 0; num--)
		{
			MythicalPetData mythicalPetData = m_mythicalPets.get_Item(num);
			if (curTargetInfo.id == mythicalPetData.id && (petData == null || petData.sceneId != (int)curTargetInfo.sceneId))
			{
				DisposeNodeTarget();
			}
			m_mythicalPets.Remove(mythicalPetData);
		}
		if (petData != null)
		{
			m_mythicalPets.Add(petData);
		}
		EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshMythicalPet);
	}

	public void SetMythicalPetEntity(WorldEntity entity)
	{
		MythicalPetData mythicalPet = new MythicalPetData(9910u, entity.data.entityId, AzurWorld.Instance.CurWorldId, entity.transform.position);
		SetMythicalPet(mythicalPet);
	}

	public void SyncUnlockMapPoint(CSRepeatedUint32 data)
	{
		if (data.u32s != null)
		{
			uint[] u32s = data.u32s;
			foreach (uint value in u32s)
			{
				m_unlockBorthPoint.Add(Convert.ToInt32(value));
			}
		}
	}

	public override void Clear()
	{
		m_markInfoDic.Clear();
		m_unlockBorthPoint.Clear();
		m_dicTracing.Clear();
		m_mythicalPets.Clear();
		m_specialPets.Clear();
		m_specialPets_sunc.Clear();
		m_activeDoorScenes.Clear();
		collectionDict.Clear();
		m_CollectionTraceQuerySerial++;
		curTraceCollectionId = 0;
		curTargetInfo = new NodeTargetInfo();
		exploreNodeTargetInfos.Clear();
		ClearBattleExploreExpiryTimer();
		battleExploreTraceInfos.Clear();
		battleExploreTraceBlockedPlayableIds.Clear();
		battleExploreExpireAtRealtime = 0f;
		battleExploreTraceRequestSerial++;
		RefreshBattleExploreTraceBlockState();
		trackKiboNode = null;
		previewKiboNode = null;
		popTrackKiboNodeId = 0;
		ClearMythicalPetExploreTipState();
	}

	public void setObjDiscovered(uint sceneId, uint guid)
	{
		SetObjDiscovered(sceneId, guid);
	}

	public void refreshCollectionItem(int worldMapId)
	{
		RefreshCollectionItem(worldMapId);
	}

	public bool checkObjDiscovered(uint sceneId, uint guid)
	{
		return CheckObjDiscovered(sceneId, guid);
	}

	public int GetFilterType()
	{
		return filterType;
	}

	public int GetCurTraceCollectionId()
	{
		return curTraceCollectionId;
	}

	public IReadOnlyList<NodeTargetInfo> GetExploreNodeTargetTracings()
	{
		return exploreNodeTargetInfos;
	}

	public NodeTargetInfo FindExploreNodeTargetTracing(int nodeType, int id)
	{
		for (int i = 0; i < exploreNodeTargetInfos.Count; i++)
		{
			NodeTargetInfo nodeTargetInfo = exploreNodeTargetInfos.get_Item(i);
			if (nodeTargetInfo != null && nodeTargetInfo.nodeType == nodeType && nodeTargetInfo.id == id)
			{
				return nodeTargetInfo;
			}
		}
		return null;
	}

	public bool IsExploreNodeTargetTracing(int nodeType, int id)
	{
		return FindExploreNodeTargetTracing(nodeType, id)?.isTracing ?? false;
	}

	public IReadOnlyList<NodeTargetInfo> GetBattleExploreTraceInfos()
	{
		return battleExploreTraceInfos;
	}

	public bool TryGetTraceDisplayPosition(NodeTargetInfo info, out Vector3 position)
	{
		position = info?.pos ?? Vector3.zero;
		if (info == null)
		{
			return false;
		}
		if (info.filterMarkId != 9913 && info.nodeType != 99)
		{
			return true;
		}
		int num = ((info.worldMapId > 0) ? info.worldMapId : info.id);
		if (num <= 0)
		{
			return false;
		}
		if (!TryGetSpecialPetEnemyIndex(info, num, out var specialIndex))
		{
			return !info.specialPetLivePositionResolved;
		}
		WorldEnemyGroup worldEnemyGroup = AzurWorld.WorldMapMgr?.GetWorldMapUnit<WorldEnemyGroup>(num);
		if (worldEnemyGroup == null || worldEnemyGroup.IsDispose() || worldEnemyGroup.Group == null)
		{
			return !info.specialPetLivePositionResolved;
		}
		EnemyUnit enemyUnitByEnemyIndex = worldEnemyGroup.Group.GetEnemyUnitByEnemyIndex(specialIndex);
		if (enemyUnitByEnemyIndex == null)
		{
			return !info.specialPetLivePositionResolved;
		}
		if (enemyUnitByEnemyIndex.StateType == EEnemyUnitStateType.FindPoint || enemyUnitByEnemyIndex.StateType == EEnemyUnitStateType.Loading)
		{
			return true;
		}
		if (enemyUnitByEnemyIndex.StateType != EEnemyUnitStateType.Loaded)
		{
			return false;
		}
		EntityHandle entity = enemyUnitByEnemyIndex.Entity;
		if (entity == null || !entity.IsValid())
		{
			return !info.specialPetLivePositionResolved;
		}
		AliveEntity entity2 = entity.GetEntity<AliveEntity>();
		if (entity2 == null)
		{
			return !info.specialPetLivePositionResolved;
		}
		position = entity2.transform.position;
		info.specialPetLivePositionResolved = true;
		return true;
	}

	private bool TryGetSpecialPetEnemyIndex(NodeTargetInfo info, int worldMapId, out int specialIndex)
	{
		EnemyGroupSync enemyGroupSync = AzurWorld.service.map.GetServerData(worldMapId)?.GetSyncData<EnemyGroupSync>();
		if (enemyGroupSync != null && enemyGroupSync.SpecialType > 0 && enemyGroupSync.SpecialIndex >= 0)
		{
			specialIndex = enemyGroupSync.SpecialIndex;
			return true;
		}
		uint sceneId = info.sceneId;
		for (int i = 0; i < m_specialPets.Count; i++)
		{
			WorldSpecialMonster worldSpecialMonster = m_specialPets.get_Item(i);
			if (worldSpecialMonster != null && worldSpecialMonster.mapId == sceneId && worldSpecialMonster.objId == worldMapId && !IsSpecialMonsterExpired(worldSpecialMonster))
			{
				specialIndex = (int)worldSpecialMonster.index;
				return true;
			}
		}
		specialIndex = -1;
		return false;
	}

	public bool IsBattleExploreTraceBlockedByFlightChase()
	{
		return isBattleExploreTraceBlockedByFlightChase;
	}

	private void RegisterBattleExploreTraceBlockEvents()
	{
		if (!isBattleExploreTraceBlockEventRegistered)
		{
			AzurWorld.PlayableUnitMgr.RegisterEvent(EPlayableEvent.OnPlayableStarted, OnPlayableStartedForBattleExploreTraceBlock);
			AzurWorld.PlayableUnitMgr.RegisterEvent(EPlayableEvent.OnFlightChaseRestart, OnFlightChaseStartForBattleExploreTraceBlock);
			AzurWorld.PlayableUnitMgr.RegisterEvent(EPlayableEvent.OnFlightChaseFail, OnFlightChaseEndForBattleExploreTraceBlock);
			AzurWorld.PlayableUnitMgr.RegisterEvent(EPlayableEvent.OnFlightChaseSuccess, OnFlightChaseEndForBattleExploreTraceBlock);
			AzurWorld.PlayableUnitMgr.RegisterEvent(EPlayableEvent.OnPlayableStopped, OnFlightChaseEndForBattleExploreTraceBlock);
			isBattleExploreTraceBlockEventRegistered = true;
		}
	}

	private void OnPlayableStartedForBattleExploreTraceBlock(EPlayableEvent id, VarList args)
	{
		int num = args.GetInt(0);
		PlayableUnit unit = AzurWorld.PlayableUnitMgr.GetUnit(num);
		if (!(unit?.Config == null) && unit.Config.type == 37)
		{
			battleExploreTraceBlockedPlayableIds.Add(num);
			RefreshBattleExploreTraceBlockState();
		}
	}

	private void OnFlightChaseStartForBattleExploreTraceBlock(EPlayableEvent id, VarList args)
	{
		battleExploreTraceBlockedPlayableIds.Add(args.GetInt(0));
		RefreshBattleExploreTraceBlockState();
	}

	private void OnFlightChaseEndForBattleExploreTraceBlock(EPlayableEvent id, VarList args)
	{
		battleExploreTraceBlockedPlayableIds.Remove(args.GetInt(0));
		RefreshBattleExploreTraceBlockState();
	}

	private void RefreshBattleExploreTraceBlockState()
	{
		isBattleExploreTraceBlockedByFlightChase = battleExploreTraceBlockedPlayableIds.Count > 0;
	}

	public Dictionary<int, bool> GetMapCollectionDict()
	{
		return collectionDict;
	}

	public KiboTrackNodeInfo GetTrackKiboNode()
	{
		ValidateTrackedKiboState();
		return trackKiboNode;
	}

	public bool IsCatalogKiboTracking()
	{
		return catalogKiboTracking;
	}

	public bool IsTrackedKiboClearedInGroup(int worldMapId, uint sceneId, int petId)
	{
		ObjectServerData serverData = AzurWorld.service.map.GetServerData(worldMapId);
		if (serverData == null)
		{
			return IsKiboGroupEmptyLocally(worldMapId);
		}
		if (!serverData.active)
		{
			return true;
		}
		return IsKiboGroupEmptyLocally(worldMapId);
	}

	private static bool IsKiboGroupEmptyLocally(int worldMapId)
	{
		EnemyGroupUnit enemyGroupUnit = AzurWorld.EnemyGroupMgr.GetEnemyGroupUnit(FightObjType.FOMonster, worldMapId);
		if (enemyGroupUnit == null)
		{
			return false;
		}
		return enemyGroupUnit.GetAliveEnemyCount() == 0;
	}

	private void ValidateTrackedKiboState()
	{
		if (m_isValidatingTrackedKiboState)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		uint num3 = 0u;
		bool flag = false;
		if (trackKiboNode != null && trackKiboNode.id > 0)
		{
			num = trackKiboNode.id;
			num2 = trackKiboNode.petId;
			num3 = trackKiboNode.sceneId;
			flag = trackKiboNode.fromServerTrack;
		}
		else if (curTargetInfo != null && curTargetInfo.nodeType == 42 && curTargetInfo.id > 0)
		{
			num = curTargetInfo.id;
			num3 = curTargetInfo.sceneId;
		}
		if (num <= 0 || AzurWorld.service?.map == null || (num3 != 0 && num3 != AzurWorld.Instance.CurWorldId))
		{
			return;
		}
		bool flag2 = AzurWorld.service.map.IsObjectActive(num);
		bool flag3 = IsTrackedKiboClearedInGroup(num, num3, num2);
		if (flag)
		{
			if (flag2 && !flag3)
			{
				trackKiboNode.hadBeenActiveLocally = true;
				return;
			}
			if (!trackKiboNode.hadBeenActiveLocally && !flag3)
			{
				return;
			}
		}
		else if (flag2 && !flag3)
		{
			return;
		}
		m_isValidatingTrackedKiboState = true;
		try
		{
			if (num2 > 0)
			{
				AzurWorld.MapMgr.getNextTrackKiboNode();
				return;
			}
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("residual_code_mapmanager_01"));
			DisposeNodeTarget();
		}
		finally
		{
			m_isValidatingTrackedKiboState = false;
		}
	}

	public void SetFilterType(int type)
	{
		filterType = type;
	}

	public void RemoveDeepGuide()
	{
		int mapAreaId = AzurWorld.areaManager.GetMapAreaId();
		Dictionary<uint, MapPointItem> dictionary = ((mapAreaId > 0) ? GetMarkByMapId((uint)mapAreaId) : null);
		if (dictionary == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, MapPointItem> item in dictionary)
		{
			if (item.Value.markId == 99999)
			{
				ReqWorldMapMarkTraceDel(item.Value.guid);
				break;
			}
		}
	}

	public static bool IsIndependentItemTraceType(int nodeType)
	{
		nodeType = GetItemTraceGroupType(nodeType);
		if (nodeType != 23 && nodeType != 22)
		{
			return nodeType == 90;
		}
		return true;
	}

	private static int GetItemTraceGroupType(int nodeType)
	{
		if (nodeType != 25)
		{
			return nodeType;
		}
		return 23;
	}

	public void SetExploreNodeTargetTracing(uint sceneId, MapNodeBase node)
	{
		if (node == null)
		{
			exploreNodeTargetInfos.Clear();
			EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshExploreNodeTrace);
			return;
		}
		NodeTargetInfo nodeTargetInfo = new NodeTargetInfo
		{
			sceneId = sceneId,
			nodeType = node.type,
			id = node.id,
			icon = node.iconPath,
			pos = node.configPos,
			iconBg = (node.iconBg ?? ""),
			name = node.name,
			desc = node.desc,
			deltaHeight = 0f,
			worldMapId = node.worldMapId,
			filterMarkId = node.filterMarkId,
			param = node.param,
			isTracing = true
		};
		UpsertExploreNodeTarget(nodeTargetInfo);
		EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshExploreNodeTrace, VarList.Get() < nodeTargetInfo);
	}

	public void DisposeExploreNodeTarget()
	{
		exploreNodeTargetInfos.Clear();
		EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshExploreNodeTrace);
	}

	public bool CancelExploreNodeTargetTracing(int nodeType, int id)
	{
		NodeTargetInfo nodeTargetInfo = FindExploreNodeTargetTracing(nodeType, id);
		if (nodeTargetInfo == null || !nodeTargetInfo.isTracing)
		{
			return false;
		}
		nodeTargetInfo.isTracing = false;
		EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshExploreNodeTrace);
		return true;
	}

	public bool DisposeExploreNodeTargetByNode(int nodeType, int id)
	{
		bool flag = false;
		for (int num = exploreNodeTargetInfos.Count - 1; num >= 0; num--)
		{
			NodeTargetInfo nodeTargetInfo = exploreNodeTargetInfos.get_Item(num);
			if (nodeTargetInfo != null && nodeTargetInfo.nodeType == nodeType && nodeTargetInfo.id == id)
			{
				exploreNodeTargetInfos.RemoveAt(num);
				flag = true;
			}
		}
		if (flag)
		{
			EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshExploreNodeTrace);
		}
		return flag;
	}

	public bool DisposeExploreNodeTargetByWorldMapId(int worldMapId, int restrictNodeType = 0)
	{
		if (worldMapId <= 0)
		{
			return false;
		}
		bool flag = false;
		for (int num = exploreNodeTargetInfos.Count - 1; num >= 0; num--)
		{
			NodeTargetInfo nodeTargetInfo = exploreNodeTargetInfos.get_Item(num);
			if (nodeTargetInfo != null && nodeTargetInfo.worldMapId == worldMapId && (restrictNodeType <= 0 || nodeTargetInfo.nodeType == restrictNodeType))
			{
				exploreNodeTargetInfos.RemoveAt(num);
				flag = true;
			}
		}
		if (flag)
		{
			EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshExploreNodeTrace);
		}
		return flag;
	}

	public void TickExploreNodeTargetProximity(Vector3 playerPos)
	{
		if (exploreNodeTargetInfos.Count == 0)
		{
			return;
		}
		int curWorldId = AzurWorld.Instance.CurWorldId;
		bool flag = false;
		for (int num = exploreNodeTargetInfos.Count - 1; num >= 0; num--)
		{
			NodeTargetInfo nodeTargetInfo = exploreNodeTargetInfos.get_Item(num);
			if (nodeTargetInfo != null && IsExploreNodeTargetInCurrentWorld(nodeTargetInfo, curWorldId))
			{
				if (nodeTargetInfo.worldMapId > 0 && AzurWorld.service.map.IsObjectComplete(nodeTargetInfo.worldMapId))
				{
					exploreNodeTargetInfos.RemoveAt(num);
					flag = true;
				}
				else
				{
					float num2 = ((nodeTargetInfo.nodeType == 22) ? 40f : 10f);
					if (!(Vector3.Distance(playerPos, nodeTargetInfo.pos) > num2))
					{
						exploreNodeTargetInfos.RemoveAt(num);
						flag = true;
					}
				}
			}
		}
		if (flag)
		{
			EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshExploreNodeTrace);
		}
	}

	private static bool IsExploreNodeTargetInCurrentWorld(NodeTargetInfo info, int curWorldId)
	{
		int sceneId = (int)info.sceneId;
		if (sceneId == curWorldId)
		{
			return true;
		}
		TDWorldArea data = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(sceneId);
		if (data.id != 0)
		{
			return data.sceneId == curWorldId;
		}
		return false;
	}

	private void UpsertExploreNodeTarget(NodeTargetInfo info)
	{
		int itemTraceGroupType = GetItemTraceGroupType(info.nodeType);
		for (int num = exploreNodeTargetInfos.Count - 1; num >= 0; num--)
		{
			NodeTargetInfo nodeTargetInfo = exploreNodeTargetInfos.get_Item(num);
			if (nodeTargetInfo != null && GetItemTraceGroupType(nodeTargetInfo.nodeType) == itemTraceGroupType)
			{
				exploreNodeTargetInfos.RemoveAt(num);
			}
		}
		exploreNodeTargetInfos.Add(info);
	}

	public void DisposeBattleExploreTrace()
	{
		battleExploreTraceRequestSerial++;
		ClearBattleExploreExpiryTimer();
		battleExploreTraceInfos.Clear();
		battleExploreExpireAtRealtime = 0f;
		EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshExploreNodeTrace);
	}

	public void RemoveBattleExploreTraceForCaughtMonster(MonsterEntity monsterEntity)
	{
		if (monsterEntity == null)
		{
			return;
		}
		TryMarkMythicalPetExploreTipProcessedByMonster(monsterEntity);
		int valueOrDefault = (monsterEntity.data.BelongUnit?.BelongGroup?.ObjID).GetValueOrDefault();
		int worldMapId = monsterEntity.data.worldMapId;
		if (monsterEntity.data.SpecialTypeParam != EMonsterSpecialType.Normal)
		{
			if (valueOrDefault > 0)
			{
				TryDisposeNodeTargetIfTracingWorldMapId(valueOrDefault, 99);
			}
			if (worldMapId > 0 && worldMapId != valueOrDefault)
			{
				TryDisposeNodeTargetIfTracingWorldMapId(worldMapId, 99);
			}
		}
		if (battleExploreTraceInfos.Count != 0)
		{
			if (valueOrDefault > 0)
			{
				RemoveBattleExploreTraceByWorldMapId(valueOrDefault);
			}
			if (worldMapId > 0 && worldMapId != valueOrDefault)
			{
				RemoveBattleExploreTraceByWorldMapId(worldMapId);
			}
		}
	}

	public bool RemoveBattleExploreTraceByWorldMapId(int worldMapId)
	{
		if (worldMapId <= 0 || battleExploreTraceInfos.Count == 0)
		{
			return false;
		}
		bool flag = false;
		for (int num = battleExploreTraceInfos.Count - 1; num >= 0; num--)
		{
			NodeTargetInfo nodeTargetInfo = battleExploreTraceInfos.get_Item(num);
			if (nodeTargetInfo != null && ((nodeTargetInfo.worldMapId > 0) ? nodeTargetInfo.worldMapId : nodeTargetInfo.id) == worldMapId)
			{
				battleExploreTraceInfos.RemoveAt(num);
				flag = true;
			}
		}
		if (!flag)
		{
			return false;
		}
		if (battleExploreTraceInfos.Count == 0)
		{
			ClearBattleExploreExpiryTimer();
			battleExploreExpireAtRealtime = 0f;
		}
		EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshExploreNodeTrace);
		return true;
	}

	public bool IsBattleExploreWorldMapTargetActive(int worldMapId, int markType, int filterMarkId = 0)
	{
		if (worldMapId <= 0)
		{
			return false;
		}
		if (!AzurWorld.service.map.IsObjectActive(worldMapId))
		{
			return false;
		}
		if (filterMarkId == 9913 || markType == 99)
		{
			return HasActiveSpecialPetAtWorldMap(worldMapId);
		}
		if (filterMarkId == 9912)
		{
			return true;
		}
		if (markType != 99)
		{
			return true;
		}
		return HasActiveSpecialPetAtWorldMap(worldMapId);
	}

	private static bool HasActiveSpecialPetAtWorldMap(int worldMapId)
	{
		ObjectServerData serverData = AzurWorld.service.map.GetServerData(worldMapId);
		if (serverData == null || !serverData.active)
		{
			return false;
		}
		EnemyGroupSync syncData = serverData.GetSyncData<EnemyGroupSync>();
		if (syncData == null || syncData.SpecialType <= 0)
		{
			return false;
		}
		if (syncData.VisibleEnemies != null && !syncData.VisibleEnemies.Contains(syncData.SpecialIndex))
		{
			return false;
		}
		return true;
	}

	public bool TryRemoveInvalidBattleExploreTraceForWorldMapId(int worldMapId)
	{
		if (worldMapId <= 0 || battleExploreTraceInfos.Count == 0)
		{
			return false;
		}
		bool flag = false;
		for (int num = battleExploreTraceInfos.Count - 1; num >= 0; num--)
		{
			NodeTargetInfo nodeTargetInfo = battleExploreTraceInfos.get_Item(num);
			if (nodeTargetInfo != null && ((nodeTargetInfo.worldMapId > 0) ? nodeTargetInfo.worldMapId : nodeTargetInfo.id) == worldMapId && !IsBattleExploreWorldMapTargetActive(worldMapId, nodeTargetInfo.nodeType, nodeTargetInfo.filterMarkId))
			{
				battleExploreTraceInfos.RemoveAt(num);
				flag = true;
			}
		}
		if (!flag)
		{
			return false;
		}
		if (battleExploreTraceInfos.Count == 0)
		{
			ClearBattleExploreExpiryTimer();
			battleExploreExpireAtRealtime = 0f;
		}
		EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshExploreNodeTrace);
		return true;
	}

	public KiboTrackNodeInfo GetPreviewKiboNode()
	{
		return previewKiboNode;
	}

	public void SetPreviewKiboNode(MapKiboNode node)
	{
		if (node == null)
		{
			ClearPreviewKiboNode();
			return;
		}
		if (previewKiboNode == null)
		{
			previewKiboNode = new KiboTrackNodeInfo();
		}
		previewKiboNode.InitOrUpdate(node);
	}

	public void ClearPreviewKiboNode()
	{
		previewKiboNode = null;
	}

	public void SetTrackKiboNode(MapKiboNode node, bool catalogSession = false)
	{
		if (node == null)
		{
			ClearTrackKiboNode();
			return;
		}
		if (trackKiboNode == null)
		{
			trackKiboNode = new KiboTrackNodeInfo();
		}
		trackKiboNode.InitOrUpdate(node);
		if (node.fromServerTrack)
		{
			trackKiboNode.hadBeenActiveLocally = AzurWorld.service.map.IsObjectActive(node.id);
		}
		else
		{
			trackKiboNode.hadBeenActiveLocally = false;
		}
		catalogKiboTracking = catalogSession;
		EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshTrackPet);
	}

	public void ClearTrackKiboNode()
	{
		if (trackKiboNode != null)
		{
			trackKiboNode = null;
			EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshTrackPet);
		}
	}

	public void ResetKiboTrackBeforeServerRequest()
	{
		catalogKiboTracking = false;
		ClearTrackKiboNode();
	}

	public void RefreshCollectionItem(int worldMapId)
	{
		EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshCollectionTraceItem, VarList.Get() < worldMapId);
	}

	public void SetMapDetectorTrace(int itemId)
	{
		List<int> useFunction = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(itemId).useFunction;
		if (useFunction != null)
		{
			int num = useFunction.get_Item(0);
			int num2 = useFunction.get_Item(1);
			if (num > 0 && num2 > 0)
			{
				TraceAreaDetectorType(num, num2);
			}
		}
	}

	public MapNodeBase SetMapDetectorTraceWithNode(int itemId, int worldMapId)
	{
		List<int> useFunction = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(itemId).useFunction;
		if (useFunction == null)
		{
			return null;
		}
		int num = useFunction.get_Item(0);
		int num2 = useFunction.get_Item(1);
		if (num <= 0 || num2 <= 0)
		{
			return null;
		}
		MapNodeBase mapNodeBase = AzurWorld.MapMgr.BuildDetectorTraceMapNode(worldMapId, num2);
		if (mapNodeBase == null)
		{
			return null;
		}
		SetExploreNodeTargetTracing((uint)num, mapNodeBase);
		return mapNodeBase;
	}

	public void TraceAreaDetectorType(int areaId, int detectorType)
	{
		MapNodeBase nearestChallengeExploreNode = AzurWorld.MapMgr.GetNearestChallengeExploreNode(detectorType);
		if (nearestChallengeExploreNode != null)
		{
			SetExploreNodeTargetTracing((uint)areaId, nearestChallengeExploreNode);
		}
	}

	public bool CheckHaveUnCompleteExploreNode(int detectorType)
	{
		return AzurWorld.MapMgr.GetNearestChallengeExploreNode(detectorType) != null;
	}

	private static bool IsCollectionNodeTraceable(MapNodeBase node)
	{
		if (node != null && AzurWorld.service.map.IsObjectActive(node.id))
		{
			return !AzurWorld.service.map.IsObjectComplete(node.id);
		}
		return false;
	}

	private static MapNodeBase FindNearestCollectionNode(IReadOnlyList<MapNodeBase> nodes, Vector3 playerPos)
	{
		if (nodes == null || nodes.Count == 0)
		{
			return null;
		}
		if (playerPos == Vector3.zero)
		{
			return nodes.get_Item(0);
		}
		MapNodeBase mapNodeBase = null;
		float num = float.MaxValue;
		for (int i = 0; i < nodes.Count; i++)
		{
			MapNodeBase mapNodeBase2 = nodes.get_Item(i);
			if (!(mapNodeBase2?.configPos == Vector3.zero))
			{
				float sqrMagnitude = (playerPos - mapNodeBase2.configPos).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
					mapNodeBase = mapNodeBase2;
				}
			}
		}
		return mapNodeBase ?? nodes.get_Item(0);
	}

	public void TraceNearestCollection(int mapCollectionId)
	{
		if (mapCollectionId <= 0)
		{
			DisposeCollectionTrace();
			return;
		}
		int curWorldId = AzurWorld.Instance.CurWorldId;
		int serial = ++m_CollectionTraceQuerySerial;
		CollectionTraceQuery collectionTraceQuery = new CollectionTraceQuery
		{
			store = this,
			serial = serial,
			sceneId = curWorldId,
			mapCollectionId = mapCollectionId,
			isStartCheck = false
		};
		AzurWorld.MapMgr.QueryCurMapCollectionItemNode(curWorldId, mapCollectionId, collectionTraceQuery.OnNodes);
	}

	private void ApplyTraceNearestCollection(int serial, int sceneId, int mapCollectionId, List<MapNodeBase> collectionNodes)
	{
		if (serial != m_CollectionTraceQuerySerial || sceneId != AzurWorld.Instance.CurWorldId)
		{
			Azur.Gameplay.MapManager.MapManager.ReleaseMapNodeList(collectionNodes);
		}
		else
		{
			if (collectionNodes == null)
			{
				return;
			}
			try
			{
				if (collectionNodes == null || collectionNodes.Count == 0)
				{
					DisposeCollectionTrace();
					AzurWorld.MapMgr.ShowCollectionCannotTraceTips(mapCollectionId);
					return;
				}
				List<MapNodeBase> list = new List<MapNodeBase>(collectionNodes.Count);
				foreach (MapNodeBase collectionNode in collectionNodes)
				{
					if (IsCollectionNodeTraceable(collectionNode))
					{
						list.Add(collectionNode);
					}
				}
				if (list.Count > 0)
				{
					Vector3 vector = AzurWorld.playerMgr.myPlayerData.mapData.GetPlayerPosition();
					if (vector == Vector3.zero)
					{
						vector = AzurWorld.playerMgr.myPlayerData.playerBirthPos;
					}
					MapNodeBase mapNodeBase = FindNearestCollectionNode(list, vector);
					if (mapNodeBase != null)
					{
						SetNodeTargetTracing((uint)sceneId, mapNodeBase);
						return;
					}
					DisposeCollectionTrace();
					AzurWorld.MapMgr.ShowCollectionCannotTraceTips(mapCollectionId);
				}
				else
				{
					DisposeCollectionTrace();
					AzurWorld.MapMgr.ShowCollectionCannotTraceTips(mapCollectionId);
				}
			}
			finally
			{
				Azur.Gameplay.MapManager.MapManager.ReleaseMapNodeList(collectionNodes);
			}
		}
	}

	public void CheckTraceNearestCollect()
	{
		int num = GetCurTraceCollectionId();
		if (num <= 0)
		{
			return;
		}
		NodeTargetInfo curNodeTargetTracing = GetCurNodeTargetTracing();
		if (curNodeTargetTracing != null && curNodeTargetTracing.id > 0 && curNodeTargetTracing.nodeType == 100)
		{
			int id = curNodeTargetTracing.id;
			if (!AzurWorld.service.map.IsObjectActive(id) || AzurWorld.service.map.IsObjectComplete(id))
			{
				TraceNearestCollection(num);
			}
		}
	}

	public bool TryCommitCollectionTrace(int sceneId, int collectionId, List<MapNodeBase> nodes)
	{
		if (collectionId <= 0 || sceneId != AzurWorld.Instance.CurWorldId || nodes == null || nodes.Count == 0)
		{
			return false;
		}
		List<MapNodeBase> value;
		using (AzurCollectionPool<List<MapNodeBase>, MapNodeBase>.Get(out value))
		{
			for (int i = 0; i < nodes.Count; i++)
			{
				if (IsCollectionNodeTraceable(nodes.get_Item(i)) && AzurWorld.service.map.GetObjectCompleteState(nodes.get_Item(i).id) == EObjectCompleteState.UnComplete)
				{
					value.Add(nodes.get_Item(i));
				}
			}
			if (value.Count == 0)
			{
				return false;
			}
			Vector3 vector = AzurWorld.playerMgr.myPlayerData.mapData.GetPlayerPosition();
			if (vector == Vector3.zero)
			{
				vector = AzurWorld.playerMgr.myPlayerData.playerBirthPos;
			}
			MapNodeBase mapNodeBase = FindNearestCollectionNode(value, vector);
			if (mapNodeBase == null)
			{
				return false;
			}
			SetMapCollectionTrace(collectionId);
			SetNodeTargetTracing((uint)sceneId, mapNodeBase);
			return true;
		}
	}

	public void CheckTraceCollectionIdInStart()
	{
		if (!MapCollectionTraceFlow.BlocksStartupRestore)
		{
			int num = PlayerPrefsUtility.GetInt(GetTraceCollectionIdPrefsKey(), 0, forceNoEncrypt: true);
			if (num != 0)
			{
				int curWorldId = AzurWorld.Instance.CurWorldId;
				int serial = ++m_CollectionTraceQuerySerial;
				CollectionTraceQuery collectionTraceQuery = new CollectionTraceQuery
				{
					store = this,
					serial = serial,
					sceneId = curWorldId,
					mapCollectionId = num,
					isStartCheck = true
				};
				AzurWorld.MapMgr.QueryCurMapCollectionItemNode(curWorldId, num, collectionTraceQuery.OnNodes);
			}
		}
	}

	private void ApplyCheckTraceCollectionIdInStart(int serial, int sceneId, int collectionId, List<MapNodeBase> collectionNodes)
	{
		if (serial != m_CollectionTraceQuerySerial || sceneId != AzurWorld.Instance.CurWorldId)
		{
			Azur.Gameplay.MapManager.MapManager.ReleaseMapNodeList(collectionNodes);
		}
		else
		{
			if (collectionNodes == null)
			{
				return;
			}
			try
			{
				if (collectionNodes != null && collectionNodes.Count > 0)
				{
					curTraceCollectionId = collectionId;
					EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshCollectionTrace);
					List<MapNodeBase> list = new List<MapNodeBase>(collectionNodes.Count);
					foreach (MapNodeBase collectionNode in collectionNodes)
					{
						if (IsCollectionNodeTraceable(collectionNode))
						{
							list.Add(collectionNode);
						}
					}
					if (list.Count > 0)
					{
						Vector3 playerBirthPos = AzurWorld.playerMgr.myPlayerData.playerBirthPos;
						MapNodeBase mapNodeBase = FindNearestCollectionNode(list, playerBirthPos);
						if (mapNodeBase != null)
						{
							SetNodeTargetTracing((uint)sceneId, mapNodeBase);
						}
						else
						{
							DisposeCollectionTrace();
						}
					}
					else
					{
						DisposeCollectionTrace();
					}
				}
				else
				{
					DisposeCollectionTrace();
				}
			}
			finally
			{
				Azur.Gameplay.MapManager.MapManager.ReleaseMapNodeList(collectionNodes);
			}
		}
	}

	public void TryTickBattleExploreTraceExpiry()
	{
		if (battleExploreTraceInfos.Count != 0 && !(battleExploreExpireAtRealtime <= 0f) && !(Time.realtimeSinceStartup < battleExploreExpireAtRealtime))
		{
			DisposeBattleExploreTrace();
		}
	}

	private void ClearBattleExploreExpiryTimer()
	{
		if (battleExploreExpireTimerId > 0)
		{
			TimerMgr.instance.Stop(battleExploreExpireTimerId);
			battleExploreExpireTimerId = -1;
		}
	}

	private void ResetBattleExploreExpiryTimer(float durationSeconds)
	{
		ClearBattleExploreExpiryTimer();
		battleExploreExpireAtRealtime = ((durationSeconds > 0f) ? (Time.realtimeSinceStartup + durationSeconds) : 0f);
		if (durationSeconds <= 0f)
		{
			return;
		}
		int requestSerial = battleExploreTraceRequestSerial;
		battleExploreExpireTimerId = TimerMgr.instance.Once((float _) =>
		{
			battleExploreExpireTimerId = -1;
			if (requestSerial == battleExploreTraceRequestSerial)
			{
				DisposeBattleExploreTrace();
			}
		}, durationSeconds, "battleExploreTraceExpiry");
	}

	public void StartBattleExploreMarkTrace(int searchType, float exploreMaxDistanceMeters, float durationSeconds)
	{
		StartBattleExploreMarkTrace(searchType, exploreMaxDistanceMeters, durationSeconds, 0);
	}

	public void StartBattleExploreMarkTrace(int searchType, float exploreMaxDistanceMeters, float durationSeconds, int searchCount)
	{
		if (!IsValidBattleExploreSearchType(searchType))
		{
			return;
		}
		if (IsBattleExploreTraceBlockedByFlightChase())
		{
			DispatchBattleExploreTraceNoTarget(durationSeconds);
			return;
		}
		TDWorldFilterMark seedMark = default;
		if (searchType != 3)
		{
			if (!TryGetBattleExploreFilterMarkId(searchType, out var worldFilterMarkId))
			{
				return;
			}
			seedMark = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(worldFilterMarkId);
			if (seedMark.id == 0 || seedMark.showIf != 0)
			{
				return;
			}
		}
		CSWorldObjSearchReq data = BuildBattleExploreSearchReq(searchType, exploreMaxDistanceMeters, searchCount);
		int sceneId = AzurWorld.Instance.CurWorldId;
		int requestSerial = ++battleExploreTraceRequestSerial;
		ClearBattleExploreExpiryTimer();
		battleExploreTraceInfos.Clear();
		battleExploreExpireAtRealtime = 0f;
		EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshExploreNodeTrace);
		NetManager.SendMessage(CSProtoIDType.CSProtoWorldObjSearch, data, (int errorCode, object msgData) =>
		{
			if (requestSerial == battleExploreTraceRequestSerial)
			{
				SCWorldObjSearchRsp sCWorldObjSearchRsp = msgData as SCWorldObjSearchRsp;
				if (errorCode != 0)
				{
					DispatchBattleExploreTraceNoTarget(durationSeconds);
				}
				else if (sCWorldObjSearchRsp == null)
				{
					DispatchBattleExploreTraceNoTarget(durationSeconds);
				}
				else
				{
					float durationSeconds2 = ((sCWorldObjSearchRsp.duration != 0) ? ((float)sCWorldObjSearchRsp.duration) : durationSeconds);
					ApplyBattleExploreSearchResults(seedMark, sceneId, exploreMaxDistanceMeters, durationSeconds2, sCWorldObjSearchRsp);
				}
			}
		}, isMask: false);
	}

	private static bool IsValidBattleExploreSearchType(int searchType)
	{
		if (searchType != 3 && searchType != 1)
		{
			return searchType == 2;
		}
		return true;
	}

	private static bool TryGetBattleExploreFilterMarkId(int searchType, out int worldFilterMarkId)
	{
		switch (searchType)
		{
		case 3:
			worldFilterMarkId = 0;
			return true;
		case 1:
			worldFilterMarkId = 9912;
			return true;
		case 2:
			worldFilterMarkId = 9913;
			return true;
		default:
			worldFilterMarkId = 0;
			return false;
		}
	}

	private static bool TryGetBattleExploreResultFilterMark(WorldObjSearchResult result, TDWorldFilterMark fallbackSeedMark, out TDWorldFilterMark seedMark)
	{
		int searchType = (int)result.searchType;
		if (searchType > 0 && TryGetBattleExploreFilterMarkId(searchType, out var worldFilterMarkId) && worldFilterMarkId > 0)
		{
			seedMark = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(worldFilterMarkId);
			if (seedMark.id != 0 && seedMark.showIf == 0)
			{
				return true;
			}
		}
		if (fallbackSeedMark.id != 0 && fallbackSeedMark.showIf == 0)
		{
			seedMark = fallbackSeedMark;
			return true;
		}
		seedMark = default;
		return false;
	}

	private static CSWorldObjSearchReq BuildBattleExploreSearchReq(int searchType, float exploreMaxDistanceMeters, int searchCount)
	{
		CSWorldObjSearchReq cSWorldObjSearchReq = ProtoFactory.Get<CSWorldObjSearchReq>();
		cSWorldObjSearchReq.searchType = (uint)searchType;
		if (searchCount > 0)
		{
			cSWorldObjSearchReq.searchCount = (uint)searchCount;
		}
		if (exploreMaxDistanceMeters > 0f)
		{
			cSWorldObjSearchReq.searchRange = (uint)Mathf.CeilToInt(exploreMaxDistanceMeters);
		}
		return cSWorldObjSearchReq;
	}

	private void ApplyBattleExploreSearchResults(TDWorldFilterMark seedMark, int sceneId, float exploreMaxDistanceMeters, float durationSeconds, SCWorldObjSearchRsp rsp)
	{
		battleExploreTraceInfos.Clear();
		List<WorldObjSearchResult> results = rsp.results;
		if (results == null || results.Count == 0)
		{
			DispatchBattleExploreTraceNoTarget(durationSeconds);
			return;
		}
		HashSet<int> hashSet = new HashSet<int>();
		for (int i = 0; i < results.Count; i++)
		{
			WorldObjSearchResult worldObjSearchResult = results.get_Item(i);
			if (worldObjSearchResult == null || worldObjSearchResult.objId == 0)
			{
				continue;
			}
			int objId = (int)worldObjSearchResult.objId;
			if (hashSet.Add(objId) && TryGetBattleExploreResultFilterMark(worldObjSearchResult, seedMark, out var seedMark2) && (sceneId != AzurWorld.Instance.CurWorldId || IsBattleExploreWorldMapTargetActive(objId, seedMark2.markType, seedMark2.id)))
			{
				NodeTargetInfo nodeTargetInfo = BuildBattleExploreTraceInfoFromServerResult(sceneId, objId, seedMark2, worldObjSearchResult);
				if (nodeTargetInfo != null)
				{
					InitBattleExploreTraceInfo(nodeTargetInfo, exploreMaxDistanceMeters, durationSeconds);
					battleExploreTraceInfos.Add(nodeTargetInfo);
				}
			}
		}
		if (battleExploreTraceInfos.Count == 0)
		{
			DispatchBattleExploreTraceNoTarget(durationSeconds);
			return;
		}
		ResetBattleExploreExpiryTimer(durationSeconds);
		EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshExploreNodeTrace);
	}

	private NodeTargetInfo BuildBattleExploreTraceInfoFromServerResult(int sceneId, int worldMapId, TDWorldFilterMark seedMark, WorldObjSearchResult result)
	{
		MapNodeBase mapNodeBase = AzurWorld.MapMgr.BuildBattleExploreTraceMapNode(sceneId, worldMapId, seedMark);
		if (mapNodeBase != null)
		{
			NodeTargetInfo nodeTargetInfo = new NodeTargetInfo();
			nodeTargetInfo.InitOrUpdate((uint)sceneId, mapNodeBase);
			if (result.pos != null)
			{
				nodeTargetInfo.pos = result.pos.ToClientPos();
			}
			mapNodeBase.OnReset();
			ClassManager.Free(mapNodeBase);
			return nodeTargetInfo;
		}
		if (result.pos == null || seedMark.icon == null || seedMark.icon.Length == 0)
		{
			return null;
		}
		return new NodeTargetInfo
		{
			sceneId = (uint)sceneId,
			nodeType = seedMark.markType,
			id = worldMapId,
			icon = seedMark.icon[0],
			pos = result.pos.ToClientPos(),
			iconBg = ((seedMark.iconBg != null && seedMark.iconBg.Length != 0) ? seedMark.iconBg[0] : null),
			name = seedMark.name.value,
			desc = seedMark.des.value,
			worldMapId = worldMapId,
			filterMarkId = seedMark.id,
			param = seedMark.param
		};
	}

	private static void InitBattleExploreTraceInfo(NodeTargetInfo traceInfo, float exploreMaxDistanceMeters, float durationSeconds)
	{
		traceInfo.battleExploreMaxDistance = ((exploreMaxDistanceMeters > 0f) ? exploreMaxDistanceMeters : 0f);
		traceInfo.battleExploreExpireAtRealtime = ((durationSeconds > 0f) ? (Time.realtimeSinceStartup + durationSeconds) : 0f);
		traceInfo.battleExploreDisableProximityDispose = true;
		traceInfo.battleExploreSnapshot = true;
		traceInfo.useSnapshotPosOnly = true;
	}

	private void DispatchBattleExploreTraceNoTarget(float durationSeconds)
	{
		ClearBattleExploreExpiryTimer();
		battleExploreTraceInfos.Clear();
		battleExploreExpireAtRealtime = ((durationSeconds > 0f) ? (Time.realtimeSinceStartup + durationSeconds) : 0f);
		EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshExploreNodeTrace);
	}

	public void SyncAffixBossMapNodesForSceneAsync(int sceneId, Action onCompleted)
	{
		MapService mapService = AzurWorld.service?.map;
		if (mapService == null)
		{
			onCompleted?.Invoke();
			return;
		}
		mapService.RequestDynamicMapObjectIds(sceneId, EWorldObjectType.AffixBoss, (List<int> _) =>
		{
			EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshByTypeNodes);
			onCompleted?.Invoke();
		});
	}

	public void SyncKiboEggMapNodesForSceneAsync(int sceneId, Action onCompleted)
	{
		MapService mapService = AzurWorld.service?.map;
		if (mapService == null)
		{
			onCompleted?.Invoke();
			return;
		}
		mapService.RequestDynamicMapObjectIds(sceneId, EWorldObjectType.KiboEgg, (List<int> _) =>
		{
			EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshByTypeNodes);
			onCompleted?.Invoke();
		});
	}

	private void InitManyKiboAppearState()
	{
		m_manyKiboAppears = new List<ManyKiboAppearData>();
		m_manyKiboExpireAtRealtime = 0f;
		m_manyKiboExpireTimerId = -1;
		m_manyKiboPreStartTimerId = -1;
		m_manyKiboExpireRequestSerial = 0;
		ClearManyKiboCatchProgress();
		EventAdapter<EKiboAreaEvent>.CreateInstance();
		EventAdapter<EKiboAreaEvent>.instance.Listen(EKiboAreaEvent.syncKiboAreaData, OnKiboAreaServerDataChanged);
		EventAdapter<EKiboAreaEvent>.instance.Listen(EKiboAreaEvent.kiboAreaDataRefresh, OnKiboAreaDataRefresh);
		EventAdapter<EKiboAreaEvent>.instance.Listen(EKiboAreaEvent.kiboAreaDurationStart, OnKiboAreaServerDataChanged);
		EventAdapter<EKiboAreaEvent>.instance.Listen(EKiboAreaEvent.kiboAreaDurationEnd, OnKiboAreaServerDataChanged);
		EventAdapter<EKiboAreaEvent>.instance.Listen(EKiboAreaEvent.kiboAreaTaskBlockChanged, OnKiboAreaServerDataChanged);
	}

	private void OnKiboAreaServerDataChanged(EKiboAreaEvent eventId, VarList args)
	{
		ResyncCachedManyKiboAppearScenes();
	}

	private void OnKiboAreaDataRefresh(EKiboAreaEvent eventId, VarList args)
	{
		int num = args.GetInt(0);
		if (num > 0)
		{
			if (m_pendingManyKiboCatchCountByWorldMapId.Count > 0)
			{
				TryPatchManyKiboAppearStarCatchCount(num);
			}
			else
			{
				ResyncCachedManyKiboAppearScenes();
			}
		}
	}

	public void SyncManyKiboAppearForScene(int sceneId)
	{
		AppendManyKiboAppearForScene(sceneId);
		if (sceneId == AzurWorld.Instance.CurWorldId)
		{
			AppendCurrentSceneManyKiboFromWorldObjects();
		}
		ResetManyKiboExpireTimerFromData();
		ResetManyKiboPreStartTimerFromManager();
		EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshManyKiboAppear);
	}

	public void SyncManyKiboAppearForSceneAsync(int sceneId, Action onCompleted)
	{
		AppendManyKiboAppearForScene(sceneId);
		RequestManyKiboDynamicObjectIds(sceneId, (List<int> dynamicIds) =>
		{
			AppendManyKiboAppearFromDynamicObjectIds(sceneId, dynamicIds);
			ResetManyKiboExpireTimerFromData();
			ResetManyKiboPreStartTimerFromManager();
			EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshManyKiboAppear);
			onCompleted?.Invoke();
		});
	}

	private void AppendCurrentSceneManyKiboFromWorldObjects()
	{
		MapService mapService = AzurWorld.service?.map;
		if (mapService != null)
		{
			int curWorldId = AzurWorld.Instance.CurWorldId;
			AppendManyKiboAppearFromDynamicObjectIds(curWorldId, mapService.GetObjectsIdByTypeFromRebornPos(EWorldObjectType.KiboArea));
		}
	}

	private void RequestManyKiboDynamicObjectIds(int sceneId, Action<List<int>> callback)
	{
		MapService mapService = AzurWorld.service?.map;
		if (mapService == null)
		{
			callback?.Invoke(null);
		}
		else if (sceneId == AzurWorld.Instance.CurWorldId)
		{
			callback?.Invoke(mapService.GetObjectsIdByTypeFromRebornPos(EWorldObjectType.KiboArea));
		}
		else
		{
			mapService.GetRemoteDynamicObjectsIdByType(sceneId, EWorldObjectType.KiboArea, callback);
		}
	}

	private void AppendManyKiboAppearFromDynamicObjectIds(int sceneId, List<int> dynamicIds)
	{
		if (dynamicIds == null || dynamicIds.Count == 0)
		{
			return;
		}
		bool flag = sceneId != AzurWorld.Instance.CurWorldId;
		HashSet<int> hashSet = new HashSet<int>();
		for (int i = 0; i < m_manyKiboAppears.Count; i++)
		{
			if (m_manyKiboAppears.get_Item(i).sceneId == sceneId)
			{
				hashSet.Add(m_manyKiboAppears.get_Item(i).instanceId);
			}
		}
		for (int j = 0; j < dynamicIds.Count; j++)
		{
			int num = dynamicIds.get_Item(j);
			if (hashSet.Contains(num) || AzurWorld.KiboAreaManager.GetKiboAreaData(sceneId, num) != null || !flag)
			{
				continue;
			}
			KiboAreaManager kiboAreaManager = AzurWorld.KiboAreaManager;
			if (kiboAreaManager != null && kiboAreaManager.GetKiboAreaDataBySceneId(sceneId) != null)
			{
				continue;
			}
			ManyKiboAppearData manyKiboAppearData = CreateManyKiboAppearFromDynamicObject(sceneId, num, flag);
			if (manyKiboAppearData != null)
			{
				KiboAreaData kiboAreaData = AzurWorld.KiboAreaManager.GetKiboAreaData(sceneId, num);
				if (kiboAreaData != null && IsManyKiboBigMapNodeVisible(kiboAreaData))
				{
					manyKiboAppearData.starCatchCount = kiboAreaData.StarCatchCount;
				}
				m_manyKiboAppears.Add(manyKiboAppearData);
				hashSet.Add(num);
			}
		}
	}

	private ManyKiboAppearData CreateManyKiboAppearFromDynamicObject(int sceneId, int worldMapId, bool useRemote)
	{
		MapService mapService = AzurWorld.service?.map;
		if (mapService == null)
		{
			return null;
		}
		WorldMapObjCfgData worldMapObjCfgData = (useRemote ? mapService.GetRemoteDynamicData(sceneId, worldMapId) : mapService.GetDynamicData(worldMapId));
		if (worldMapObjCfgData.spawnerId == 0 || worldMapObjCfgData.mapId != sceneId)
		{
			return null;
		}
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(worldMapObjCfgData.spawnerId);
		if (data == null || data.objectType != 500)
		{
			return null;
		}
		ObjectServerData objectServerData = (useRemote ? mapService.GetRemoteServerData(sceneId, worldMapId) : mapService.GetServerData(worldMapId));
		if (objectServerData == null || !objectServerData.active || objectServerData.complete)
		{
			return null;
		}
		TDKiboArea data2 = TDBaseTable<TDKiboAreaTable, TDKiboArea, int>.GetData(worldMapObjCfgData.expandId, showErrorTips: false);
		if (data2.rowOffset == 0)
		{
			return null;
		}
		TDKiboAreaRule tDKiboAreaRule = FindKiboAreaRuleByAreaId(worldMapObjCfgData.expandId);
		if (tDKiboAreaRule.rowOffset == 0)
		{
			return null;
		}
		int duration = tDKiboAreaRule.duration;
		double num = ((duration <= 0) ? int.MaxValue : (((double)objectServerData.nextRefreshTime > 0.0) ? objectServerData.nextRefreshTime : int.MaxValue));
		if (duration > 0 && TimeUtility.NowServer > num)
		{
			return null;
		}
		double startTime = objectServerData.lastInteractTime;
		double num2 = ((duration <= 0) ? 0.0 : (num - TimeUtility.NowServer));
		float expireAtRealtime = ((num2 > 0.0) ? (Time.realtimeSinceStartup + (float)num2) : 0f);
		return new ManyKiboAppearData(worldMapId, sceneId, tDKiboAreaRule.id, tDKiboAreaRule.mainKiboId, tDKiboAreaRule.mainKiboProbKey, worldMapObjCfgData.pos, data2.radius, expireAtRealtime, startTime, num, duration);
	}

	private static TDKiboAreaRule FindKiboAreaRuleByAreaId(int kiboAreaId)
	{
		foreach (KeyValuePair<int, TDKiboAreaRule> item in TDBaseTable<TDKiboAreaRuleTable, TDKiboAreaRule, int>.GetInstance())
		{
			TDKiboAreaRule value = item.Value;
			if (value.rowOffset == 0)
			{
				continue;
			}
			List<List<int>> kiboAreaId2 = value.kiboAreaId;
			if (kiboAreaId2 == null)
			{
				continue;
			}
			for (int i = 0; i < kiboAreaId2.Count; i++)
			{
				List<int> list = kiboAreaId2.get_Item(i);
				if (list == null)
				{
					continue;
				}
				for (int j = 0; j < list.Count; j++)
				{
					if (list.get_Item(j) == kiboAreaId && value.duration <= 0)
					{
						return value;
					}
				}
			}
		}
		return default;
	}

	private void ResyncCachedManyKiboAppearScenes()
	{
		HashSet<int> hashSet = new HashSet<int>();
		hashSet.Add(AzurWorld.Instance.CurWorldId);
		for (int i = 0; i < m_manyKiboAppears.Count; i++)
		{
			hashSet.Add(m_manyKiboAppears.get_Item(i).sceneId);
		}
		KiboAreaManager kiboAreaManager = AzurWorld.KiboAreaManager;
		if (kiboAreaManager != null)
		{
			foreach (int allSceneId in kiboAreaManager.GetAllSceneIds())
			{
				hashSet.Add(allSceneId);
			}
		}
		foreach (int item in hashSet)
		{
			AppendManyKiboAppearForScene(item);
		}
		AppendCurrentSceneManyKiboFromWorldObjects();
		ResetManyKiboExpireTimerFromData();
		ResetManyKiboPreStartTimerFromManager();
		EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshManyKiboAppear);
	}

	private void ResetManyKiboPreStartTimerFromManager()
	{
		ClearManyKiboPreStartTimer();
		KiboAreaManager kiboAreaManager = AzurWorld.KiboAreaManager;
		if (kiboAreaManager == null)
		{
			return;
		}
		double nowServer = TimeUtility.NowServer;
		float num = float.MaxValue;
		foreach (int allSceneId in kiboAreaManager.GetAllSceneIds())
		{
			Dictionary<int, KiboAreaData> kiboAreaDataBySceneId = kiboAreaManager.GetKiboAreaDataBySceneId(allSceneId);
			if (kiboAreaDataBySceneId == null)
			{
				continue;
			}
			foreach (KiboAreaData value in kiboAreaDataBySceneId.Values)
			{
				if (IsManyKiboBigMapNodeVisible(value) && !(nowServer >= (double)value.StartTime))
				{
					float num2 = (float)((double)value.StartTime - nowServer);
					if (num2 > 0f && num2 < num)
					{
						num = num2;
					}
				}
			}
		}
		if (num >= float.MaxValue)
		{
			return;
		}
		int mapSyncSerial = m_manyKiboExpireRequestSerial;
		m_manyKiboPreStartTimerId = TimerMgr.instance.Once((float _) =>
		{
			m_manyKiboPreStartTimerId = -1;
			if (mapSyncSerial == m_manyKiboExpireRequestSerial)
			{
				ResyncCachedManyKiboAppearScenes();
			}
		}, num, "manyKiboAppearPreStart");
	}

	private void AppendManyKiboAppearForScene(int sceneId)
	{
		Dictionary<int, ManyKiboAppearData> dictionary = new Dictionary<int, ManyKiboAppearData>();
		for (int num = m_manyKiboAppears.Count - 1; num >= 0; num--)
		{
			ManyKiboAppearData manyKiboAppearData = m_manyKiboAppears.get_Item(num);
			if (manyKiboAppearData.sceneId == sceneId)
			{
				if (m_pendingManyKiboCatchCountByWorldMapId.ContainsKey(manyKiboAppearData.instanceId))
				{
					dictionary.set_Item(manyKiboAppearData.instanceId, manyKiboAppearData);
				}
				m_manyKiboAppears.RemoveAt(num);
			}
		}
		KiboAreaManager kiboAreaManager = AzurWorld.KiboAreaManager;
		if (kiboAreaManager == null)
		{
			return;
		}
		Dictionary<int, KiboAreaData> kiboAreaDataBySceneId = kiboAreaManager.GetKiboAreaDataBySceneId(sceneId);
		if (kiboAreaDataBySceneId == null)
		{
			return;
		}
		foreach (KiboAreaData value2 in kiboAreaDataBySceneId.Values)
		{
			if (IsManyKiboBigMapNodeVisible(value2))
			{
				if (dictionary.TryGetValue(value2.WorldMapId, out var value))
				{
					m_manyKiboAppears.Add(value);
					continue;
				}
				double startTime = value2.StartTime;
				double num2 = value2.EndTime;
				int duration = value2.Duration;
				double num3 = ((duration <= 0) ? 0.0 : (num2 - TimeUtility.NowServer));
				float expireAtRealtime = ((num3 > 0.0) ? (Time.realtimeSinceStartup + (float)num3) : 0f);
				ManyKiboAppearData manyKiboAppearData2 = new ManyKiboAppearData(value2.WorldMapId, value2.SceneId, value2.kiboAreaRuleConfigId, value2.PetConfigId, value2.MainKiboProbKey, value2.WorldPosition, value2.Radius, expireAtRealtime, startTime, num2, duration);
				manyKiboAppearData2.starCatchCount = value2.StarCatchCount;
				m_manyKiboAppears.Add(manyKiboAppearData2);
			}
		}
	}

	public ManyKiboAppearData GetActiveManyKiboAppear(int sceneId)
	{
		for (int num = m_manyKiboAppears.Count - 1; num >= 0; num--)
		{
			ManyKiboAppearData manyKiboAppearData = m_manyKiboAppears.get_Item(num);
			if (manyKiboAppearData.sceneId == sceneId)
			{
				if (!manyKiboAppearData.IsExpired())
				{
					return manyKiboAppearData;
				}
				m_manyKiboAppears.RemoveAt(num);
			}
		}
		return null;
	}

	public ManyKiboAppearData GetInRangeActiveManyKiboAppear(int sceneId, Vector3 worldPosition)
	{
		for (int num = m_manyKiboAppears.Count - 1; num >= 0; num--)
		{
			ManyKiboAppearData manyKiboAppearData = m_manyKiboAppears.get_Item(num);
			if (manyKiboAppearData.sceneId == sceneId)
			{
				if (manyKiboAppearData.IsExpired())
				{
					m_manyKiboAppears.RemoveAt(num);
				}
				else if (!manyKiboAppearData.IsBeforeStart() && manyKiboAppearData.IsInRange(worldPosition))
				{
					return manyKiboAppearData;
				}
			}
		}
		return null;
	}

	private ManyKiboAppearData GetManyKiboAppearByCatchTarget(ulong targetId)
	{
		FightObjType objType = FightObjType.FONone;
		int containerObjID = 0;
		int index = 0;
		EntityManager.ConvertUUID2WorldObjInfo(targetId, ref objType, ref containerObjID, ref index);
		int curWorldId = AzurWorld.Instance.CurWorldId;
		for (int i = 0; i < m_manyKiboAppears.Count; i++)
		{
			ManyKiboAppearData manyKiboAppearData = m_manyKiboAppears.get_Item(i);
			if (manyKiboAppearData.sceneId == curWorldId && !manyKiboAppearData.IsExpired())
			{
				KiboAreaData kiboAreaData = AzurWorld.KiboAreaManager.GetKiboAreaData(manyKiboAppearData.sceneId, manyKiboAppearData.instanceId);
				if (kiboAreaData != null && kiboAreaData.ContainsKiboObject((uint)containerObjID))
				{
					return manyKiboAppearData;
				}
			}
		}
		return null;
	}

	public bool RegisterManyKiboCatchTarget(ulong targetId)
	{
		if (m_pendingManyKiboCatchWorldMapIds.ContainsKey(targetId))
		{
			return false;
		}
		ManyKiboAppearData manyKiboAppearByCatchTarget = GetManyKiboAppearByCatchTarget(targetId);
		if (manyKiboAppearByCatchTarget == null)
		{
			return false;
		}
		KiboAreaData kiboAreaData = AzurWorld.KiboAreaManager.GetKiboAreaData(manyKiboAppearByCatchTarget.sceneId, manyKiboAppearByCatchTarget.instanceId);
		if (kiboAreaData == null || !kiboAreaData.IsNowTimeValid())
		{
			return false;
		}
		m_pendingManyKiboCatchWorldMapIds.set_Item(targetId, manyKiboAppearByCatchTarget.instanceId);
		if (!m_pendingManyKiboCatchCountByWorldMapId.TryGetValue(manyKiboAppearByCatchTarget.instanceId, out var value))
		{
			value = 0;
		}
		m_pendingManyKiboCatchCountByWorldMapId.set_Item(manyKiboAppearByCatchTarget.instanceId, value + 1);
		m_manyKiboCatchServerAtRegister.set_Item(targetId, kiboAreaData.StarCatchCount);
		return true;
	}

	public void CancelManyKiboCatchTarget(ulong targetId)
	{
		ReleasePendingManyKiboCatch(targetId, applyServerCount: false);
	}

	public void CommitManyKiboCatchProgress(ulong targetId)
	{
		ReleasePendingManyKiboCatch(targetId, applyServerCount: true);
	}

	public void CommitAllPendingManyKiboCatchProgress()
	{
		HashSet<int> hashSet = new HashSet<int>(m_pendingManyKiboCatchWorldMapIds.Values);
		ClearManyKiboCatchProgress();
		foreach (int item in hashSet)
		{
			ApplyManyKiboStarCatchFromServer(item);
		}
	}

	public void ClearManyKiboCatchProgress()
	{
		m_pendingManyKiboCatchWorldMapIds.Clear();
		m_pendingManyKiboCatchCountByWorldMapId.Clear();
		m_manyKiboCatchServerAtRegister.Clear();
	}

	private void ReleasePendingManyKiboCatch(ulong targetId, bool applyServerCount)
	{
		if (!m_pendingManyKiboCatchWorldMapIds.Remove(targetId, out var value))
		{
			return;
		}
		if (m_pendingManyKiboCatchCountByWorldMapId.TryGetValue(value, out var value2))
		{
			value2--;
			if (value2 <= 0)
			{
				m_pendingManyKiboCatchCountByWorldMapId.Remove(value);
			}
			else
			{
				m_pendingManyKiboCatchCountByWorldMapId.set_Item(value, value2);
			}
		}
		bool flag = m_pendingManyKiboCatchCountByWorldMapId.ContainsKey(value);
		if (applyServerCount)
		{
			TryCommitManyKiboCatchDisplayStep(targetId, value);
		}
		else
		{
			m_manyKiboCatchServerAtRegister.Remove(targetId);
		}
		if (!flag)
		{
			ApplyManyKiboStarCatchFromServer(value);
		}
	}

	private bool TryPatchManyKiboAppearStarCatchCount(int worldMapId)
	{
		for (int i = 0; i < m_manyKiboAppears.Count; i++)
		{
			if (m_manyKiboAppears.get_Item(i).instanceId == worldMapId)
			{
				if (m_pendingManyKiboCatchCountByWorldMapId.ContainsKey(worldMapId))
				{
					return true;
				}
				return ApplyManyKiboStarCatchFromServer(worldMapId);
			}
		}
		return false;
	}

	private void TryCommitManyKiboCatchDisplayStep(ulong targetId, int worldMapId)
	{
		if (!m_manyKiboCatchServerAtRegister.Remove(targetId, out var value))
		{
			return;
		}
		for (int i = 0; i < m_manyKiboAppears.Count; i++)
		{
			ManyKiboAppearData manyKiboAppearData = m_manyKiboAppears.get_Item(i);
			if (manyKiboAppearData.instanceId == worldMapId)
			{
				KiboAreaData kiboAreaData = AzurWorld.KiboAreaManager.GetKiboAreaData(manyKiboAppearData.sceneId, worldMapId);
				int starCatchCount = manyKiboAppearData.starCatchCount;
				int starCatchCount2 = kiboAreaData.StarCatchCount;
				if (starCatchCount2 > value && starCatchCount < starCatchCount2)
				{
					manyKiboAppearData.starCatchCount = starCatchCount + 1;
					EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshManyKiboAppearProgress);
				}
				break;
			}
		}
	}

	private bool ApplyManyKiboStarCatchFromServer(int worldMapId)
	{
		for (int i = 0; i < m_manyKiboAppears.Count; i++)
		{
			ManyKiboAppearData manyKiboAppearData = m_manyKiboAppears.get_Item(i);
			if (manyKiboAppearData.instanceId == worldMapId)
			{
				KiboAreaData kiboAreaData = AzurWorld.KiboAreaManager.GetKiboAreaData(manyKiboAppearData.sceneId, worldMapId);
				manyKiboAppearData.starCatchCount = kiboAreaData.StarCatchCount;
				EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshManyKiboAppearProgress);
				return true;
			}
		}
		return false;
	}

	public void RemoveExpiredManyKiboAppears()
	{
		bool flag = false;
		for (int num = m_manyKiboAppears.Count - 1; num >= 0; num--)
		{
			if (m_manyKiboAppears.get_Item(num).IsExpired())
			{
				m_manyKiboAppears.RemoveAt(num);
				flag = true;
			}
		}
		if (flag)
		{
			EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshManyKiboAppear);
		}
	}

	private void ClearManyKiboAppearData()
	{
		ClearManyKiboExpireTimer();
		ClearManyKiboPreStartTimer();
		ClearManyKiboCatchProgress();
		m_manyKiboAppears.Clear();
		m_manyKiboExpireAtRealtime = 0f;
		m_manyKiboExpireRequestSerial++;
	}

	private void ClearManyKiboExpireTimer()
	{
		if (m_manyKiboExpireTimerId > 0)
		{
			TimerMgr.instance.Stop(m_manyKiboExpireTimerId);
			m_manyKiboExpireTimerId = -1;
		}
	}

	private void ClearManyKiboPreStartTimer()
	{
		if (m_manyKiboPreStartTimerId > 0)
		{
			TimerMgr.instance.Stop(m_manyKiboPreStartTimerId);
			m_manyKiboPreStartTimerId = -1;
		}
	}

	private void ResetManyKiboExpireTimerFromData()
	{
		ClearManyKiboExpireTimer();
		float num = float.MaxValue;
		for (int i = 0; i < m_manyKiboAppears.Count; i++)
		{
			float num2 = m_manyKiboAppears.get_Item(i).expireAtRealtime - Time.realtimeSinceStartup;
			if (num2 > 0f && num2 < num)
			{
				num = num2;
			}
		}
		if (num >= float.MaxValue)
		{
			return;
		}
		m_manyKiboExpireAtRealtime = Time.realtimeSinceStartup + num;
		int requestSerial = m_manyKiboExpireRequestSerial;
		m_manyKiboExpireTimerId = TimerMgr.instance.Once((float _) =>
		{
			m_manyKiboExpireTimerId = -1;
			if (requestSerial == m_manyKiboExpireRequestSerial)
			{
				ResyncCachedManyKiboAppearScenes();
			}
		}, num, "manyKiboAppearExpiry");
	}

	private static bool IsManyKiboBigMapNodeVisible(KiboAreaData data)
	{
		if (TimeUtility.NowServer <= (double)data.EndTime)
		{
			if (AzurWorld.KiboAreaManager != null)
			{
				return !AzurWorld.KiboAreaManager.IsAreaTaskBlocked(data.WorldMapId);
			}
			return true;
		}
		return false;
	}

	private void InitMythicalPetExploreTipState()
	{
		RegisterMythicalPetExploreTipEvents();
	}

	private void ClearMythicalPetExploreTipState()
	{
		m_mythicalPetTipUnlockCache.Clear();
		m_mythicalPetTipCycleCache.Clear();
		m_mythicalPetTipCustomOptionsSynced = false;
		UnregisterMythicalPetExploreTipEvents();
	}

	private void RegisterMythicalPetExploreTipEvents()
	{
		if (!m_mythicalPetTipEventsRegistered)
		{
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnSpecialMonsterDataRemove, OnMythicalPetExploreTipSpecialMonsterRemoved);
			m_mythicalPetTipEventsRegistered = true;
		}
	}

	private void UnregisterMythicalPetExploreTipEvents()
	{
		if (m_mythicalPetTipEventsRegistered)
		{
			EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnSpecialMonsterDataRemove, OnMythicalPetExploreTipSpecialMonsterRemoved);
			m_mythicalPetTipEventsRegistered = false;
		}
	}

	private void OnMythicalPetExploreTipSpecialMonsterRemoved(EWorldEvent id, VarList args)
	{
		int num = args.GetInt(0);
		int curWorldId = AzurWorld.Instance.CurWorldId;
		if (AzurWorld.MapMgr.IsMythicalPetWorldMap(curWorldId, num) && AzurWorld.service.map.IsObjectComplete(num))
		{
			MarkMythicalPetExploreTipProcessed(curWorldId);
		}
	}

	public void TryMarkMythicalPetExploreTipProcessedByMonster(MonsterEntity monsterEntity)
	{
		int curWorldId = AzurWorld.Instance.CurWorldId;
		int valueOrDefault = (monsterEntity.data.BelongUnit?.BelongGroup?.ObjID).GetValueOrDefault();
		int worldMapId = monsterEntity.data.worldMapId;
		if (AzurWorld.MapMgr.IsMythicalPetWorldMap(curWorldId, valueOrDefault) || AzurWorld.MapMgr.IsMythicalPetWorldMap(curWorldId, worldMapId))
		{
			MarkMythicalPetExploreTipProcessed(curWorldId);
		}
	}

	public bool CanShowMythicalPetExploreTip(int sceneId)
	{
		if (!m_mythicalPetTipCustomOptionsSynced || !IsMythicalPetExploreTipMap(sceneId))
		{
			return false;
		}
		if (!IsMythicalPetExploreTipUnlocked(sceneId))
		{
			return false;
		}
		return GetMythicalPetExploreTipProcessedCycle(sceneId) != BuildMythicalPetExploreTipCycleKey();
	}

	public static bool IsMythicalPetExploreTipMap(int sceneId)
	{
		HashSet<int> hashSet = s_mythicalPetExploreTipMaps;
		if (hashSet == null)
		{
			IReadOnlyList<int> listVal = TDGameTable.GetData("PET_SPECIAL_MAP").listVal;
			hashSet = new HashSet<int>(listVal.Count);
			for (int i = 0; i < listVal.Count; i++)
			{
				hashSet.Add(listVal.get_Item(i));
			}
			s_mythicalPetExploreTipMaps = hashSet;
		}
		return hashSet.Contains(sceneId);
	}

	private bool IsMythicalPetExploreTipUnlocked(int sceneId)
	{
		bool value;
		return m_mythicalPetTipUnlockCache.TryGetValue(sceneId, out value) & value;
	}

	private string GetMythicalPetExploreTipProcessedCycle(int sceneId)
	{
		if (!m_mythicalPetTipCycleCache.TryGetValue(sceneId, out var value))
		{
			return string.Empty;
		}
		return value;
	}

	private void MarkMythicalPetExploreTipProcessed(int sceneId)
	{
		string text = BuildMythicalPetExploreTipCycleKey();
		bool flag = IsMythicalPetExploreTipUnlocked(sceneId);
		string mythicalPetExploreTipProcessedCycle = GetMythicalPetExploreTipProcessedCycle(sceneId);
		if (!flag || !(mythicalPetExploreTipProcessedCycle == text))
		{
			if (!flag)
			{
				m_mythicalPetTipUnlockCache.set_Item(sceneId, true);
			}
			m_mythicalPetTipCycleCache.set_Item(sceneId, text);
			SaveMythicalPetExploreTipCustomOptions(sceneId, text);
			EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshMythicalPetExploreTip);
		}
	}

	public void SyncMythicalPetExploreTipCustomOptions(ClientCustomOptions options)
	{
		m_mythicalPetTipUnlockCache.Clear();
		m_mythicalPetTipCycleCache.Clear();
		ClientCustomOptions migrationOptions = null;
		IReadOnlyList<int> listVal = TDGameTable.GetData("PET_SPECIAL_MAP").listVal;
		for (int i = 0; i < listVal.Count; i++)
		{
			int num = listVal.get_Item(i);
			string mythicalPetExploreTipUnlockCustomOptionKey = GetMythicalPetExploreTipUnlockCustomOptionKey(num);
			string mythicalPetExploreTipCycleCustomOptionKey = GetMythicalPetExploreTipCycleCustomOptionKey(num);
			bool flag = false;
			bool flag2 = false;
			if (options != null && options.entries != null)
			{
				for (int j = 0; j < options.entries.Count; j++)
				{
					ClientCustomOptions.Entry entry = options.entries.get_Item(j);
					if (entry != null)
					{
						if (entry.key == mythicalPetExploreTipUnlockCustomOptionKey)
						{
							flag = true;
							m_mythicalPetTipUnlockCache.set_Item(num, entry.val == "1");
						}
						else if (entry.key == mythicalPetExploreTipCycleCustomOptionKey)
						{
							flag2 = true;
							m_mythicalPetTipCycleCache.set_Item(num, entry.val);
						}
						if (flag & flag2)
						{
							break;
						}
					}
				}
			}
			MigrateLegacyMythicalPetExploreTipState(num, flag, flag2, ref migrationOptions);
		}
		m_mythicalPetTipCustomOptionsSynced = true;
		if (migrationOptions != null)
		{
			NetManager.SendMessage(CSProtoIDType.CSProtoSetClientCustomOptions, migrationOptions);
		}
		EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshMythicalPetExploreTip);
	}

	private void MigrateLegacyMythicalPetExploreTipState(int sceneId, bool hasUnlockOption, bool hasCycleOption, ref ClientCustomOptions migrationOptions)
	{
		if (!hasUnlockOption)
		{
			string mythicalPetExploreTipUnlockPrefsKey = GetMythicalPetExploreTipUnlockPrefsKey(sceneId);
			if (PlayerPrefsUtility.HasKey(mythicalPetExploreTipUnlockPrefsKey) && PlayerPrefsUtility.GetInt(mythicalPetExploreTipUnlockPrefsKey, 0, forceNoEncrypt: true) == 1)
			{
				m_mythicalPetTipUnlockCache.set_Item(sceneId, true);
				if (migrationOptions == null)
				{
					migrationOptions = new ClientCustomOptions();
				}
				AddMythicalPetExploreTipCustomOption(migrationOptions, GetMythicalPetExploreTipUnlockCustomOptionKey(sceneId), "1");
			}
		}
		if (hasCycleOption)
		{
			return;
		}
		string mythicalPetExploreTipCyclePrefsKey = GetMythicalPetExploreTipCyclePrefsKey(sceneId);
		if (!PlayerPrefsUtility.HasKey(mythicalPetExploreTipCyclePrefsKey))
		{
			return;
		}
		string value = PlayerPrefsUtility.GetString(mythicalPetExploreTipCyclePrefsKey, string.Empty, forceNoEncrypt: true);
		if (!string.IsNullOrEmpty(value))
		{
			m_mythicalPetTipCycleCache.set_Item(sceneId, value);
			if (migrationOptions == null)
			{
				migrationOptions = new ClientCustomOptions();
			}
			AddMythicalPetExploreTipCustomOption(migrationOptions, GetMythicalPetExploreTipCycleCustomOptionKey(sceneId), value);
		}
	}

	private static void SaveMythicalPetExploreTipCustomOptions(int sceneId, string cycleKey)
	{
		ClientCustomOptions clientCustomOptions = new ClientCustomOptions();
		AddMythicalPetExploreTipCustomOption(clientCustomOptions, GetMythicalPetExploreTipUnlockCustomOptionKey(sceneId), "1");
		AddMythicalPetExploreTipCustomOption(clientCustomOptions, GetMythicalPetExploreTipCycleCustomOptionKey(sceneId), cycleKey);
		NetManager.SendMessage(CSProtoIDType.CSProtoSetClientCustomOptions, clientCustomOptions);
	}

	private static void AddMythicalPetExploreTipCustomOption(ClientCustomOptions options, string key, string value)
	{
		ClientCustomOptions.Entry item = new ClientCustomOptions.Entry
		{
			key = key,
			val = value
		};
		options.entries.Add(item);
	}

	private static string BuildMythicalPetExploreTipCycleKey()
	{
		DateTime dateTime = TimeUtility.TimestampToDateTime(TimeUtility.NowServer).AddHours(-TimeUtility.BusinessHour);
		int dayOfWeek = (int)dateTime.DayOfWeek;
		int num;
		if (dayOfWeek != 0)
		{
			num = ((dayOfWeek <= 3) ? (dayOfWeek - 1) : (dayOfWeek - 4));
		}
		else
		{
			num = 3;
		}
		return dateTime.Date.AddDays(-num).ToString("yyyyMMdd");
	}

	private static string GetMythicalPetExploreTipUnlockPrefsKey(int sceneId)
	{
		return StringTool.Format("MYTHICAL_PET_EXPLORE_TIP_UNLOCK_{0}_{1}", AzurWorld.playerMgr.myPlayerId, sceneId);
	}

	private static string GetMythicalPetExploreTipCyclePrefsKey(int sceneId)
	{
		return StringTool.Format("MYTHICAL_PET_EXPLORE_TIP_CYCLE_{0}_{1}", AzurWorld.playerMgr.myPlayerId, sceneId);
	}

	private static string GetMythicalPetExploreTipUnlockCustomOptionKey(int sceneId)
	{
		return StringTool.Format("MythicalPetExploreTipUnlock_{0}", sceneId);
	}

	private static string GetMythicalPetExploreTipCycleCustomOptionKey(int sceneId)
	{
		return StringTool.Format("MythicalPetExploreTipCycle_{0}", sceneId);
	}
}
