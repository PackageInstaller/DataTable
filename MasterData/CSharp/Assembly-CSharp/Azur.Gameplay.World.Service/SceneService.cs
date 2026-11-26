using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.DungeonDebug;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.World.Proxy;
using Azur.Gameplay.World.Service.Map;
using Azur.Gameplay.World.Service.Middleware;
using Lens.Gameplay.Login;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Azur.Gameplay.World.Service;

public class SceneService
{
	private Dictionary<WorldMapCmdType, SceneCMDHandler> m_SceneCMDHandlerDict;

	public MapService map;

	public EntityService entity;

	private ServiceEvent m_Event;

	public ServiceMiddleware net;

	private readonly Dictionary<ulong, WorldItemServerInstanceComponent> m_ServerItemOwners = new Dictionary<ulong, WorldItemServerInstanceComponent>();

	public Action<CSProtoIDType, OnNetMsgCallback> NetRegister { get; private set; }

	public bool inScene { get; private set; }

	public Dictionary<ulong, MultipleAoiRecord> multipleAoiRecordDict { get; private set; }

	public void Create(EServerType serverType = EServerType.Server)
	{
		EventAdapter<EServiceEvent>.CreateInstance();
		net = new ServiceMiddleware(serverType);
		NetRegister = net.NetRegister;
		map = new MapService();
		entity = new EntityService();
		multipleAoiRecordDict = new Dictionary<ulong, MultipleAoiRecord>();
		SetCMDHandlers();
		net.AddListener(CSProtoIDType.CSProtoWorldMapSync, OnSyncWorldMapData);
		net.AddListener(CSProtoIDType.CSProtoWorldMapInfoSync, OnSyncDefaultScene);
		net.AddListener(CSProtoIDType.CSProtoMapViewSync, OnMapViewSync);
		net.AddListener(CSProtoIDType.SCProtoControlChangeByAddNtf, OnSyncControlChangeByAdd);
		net.AddListener(CSProtoIDType.SCProtoControlChangeByDelNtf, OnSyncControlChangeByDel);
		net.AddListener(CSProtoIDType.SCProtoBatchControlOwnerChangeNtf, OnSyncControlOwnerChange);
		net.AddListener(CSProtoIDType.SCProtoNormalWorldBatchObjAppearSync, OnNormalWorldBatchObjAppearSync);
		net.AddListener(CSProtoIDType.SCProtoObjAppearNtf, OnSyncObjAppear);
		net.AddListener(CSProtoIDType.SCProtoObjDisappearNtf, OnSyncObjDisappear);
		net.AddListener(CSProtoIDType.SCProtoBatchObjAppearNtf, OnSyncBatchObjAppear);
		net.AddListener(CSProtoIDType.CSProtoObjAppearReq, OnObjAppearReqResponse);
		net.AddListener(CSProtoIDType.SCProtoBatchObjDisappearNtf, OnSyncBatchObjDisappear);
		net.AddListener(CSProtoIDType.CSProtoSceneModeChange, OnOnlineModeChange);
		net.AddListener(CSProtoIDType.CSProtoTryCreateWorldObj, OnTryCreateWorldObj);
		NetManager.RegisterGameConnectEvent(EGameConnectStatus.StartFullReconnect, OnStartFullReconnect);
	}

	private void OnTryCreateWorldObj(int errorCode, object msgData)
	{
		if (msgData is TryCreateWorldObjRsp tryCreateWorldObjRsp && tryCreateWorldObjRsp.agentUid != 0 && !tryCreateWorldObjRsp.isNew && multipleAoiRecordDict.TryGetValue(tryCreateWorldObjRsp.agentUid, out var value))
		{
			WorldUnit worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit((int)value.objId);
			if (worldMapUnit != null)
			{
				ObjectServerData serverData = AzurWorld.service.map.GetServerData((int)value.objId);
				AzurWorld.service.map.RefreshMapObjectState((int)value.objId, serverData, immediately: false, isSvrSync: false, 0uL);
			}
		}
	}

	private void SetCMDHandlers()
	{
		m_SceneCMDHandlerDict = new Dictionary<WorldMapCmdType, SceneCMDHandler> { 
		{
			WorldMapCmdType.WmctPlayer,
			OnPlayerRefresh
		} };
	}

	public void Dispose()
	{
		NetManager.UnregisterGameConnectEvent(EGameConnectStatus.StartFullReconnect, OnStartFullReconnect);
		m_SceneCMDHandlerDict.Clear();
		m_SceneCMDHandlerDict = null;
		map.Dispose();
		map = null;
		entity.Dispose();
		entity = null;
		net.OnDispose();
		net = null;
		EventAdapter<EServiceEvent>.instance.Dispose();
		NetRegister = null;
		ClearMultipleData();
		multipleAoiRecordDict = null;
		m_ServerItemOwners.Clear();
	}

	private void OnSyncWorldMapData(int msgid, object protodata)
	{
		WorldMapNotify worldMapNotify = protodata as WorldMapNotify;
		WorldMapCmdType cmd = (WorldMapCmdType)worldMapNotify.cmd;
		if (cmd == WorldMapCmdType.WmctReloadWorldFlow || cmd == WorldMapCmdType.WmctEnter)
		{
			EnterScene(worldMapNotify);
		}
		else
		{
			WorldMap worldMap = worldMapNotify?.mapInfo;
			if (worldMap != null && worldMap.mapId == (uint)AzurWorld.Instance.CurWorldId)
			{
				map.RefreshMapInfo(worldMap, cmd);
				if (cmd == WorldMapCmdType.WmctSpecial)
				{
					EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnProto9103WmctSpecialFire);
				}
			}
			if (m_SceneCMDHandlerDict.TryGetValue(cmd, out var value))
			{
				value(worldMapNotify);
			}
		}
		if (worldMapNotify.extraData != null && worldMapNotify.extraData.activityAttr != null && worldMapNotify.extraData.activityAttr.attrs != null)
		{
			foreach (FightAttrOne attr in worldMapNotify.extraData.activityAttr.attrs)
			{
				GlobalParamManager.SetActivityAttr(attr.attrId, (int)attr.attrVal);
			}
		}
		SyncBossRefreshInfo(worldMapNotify);
	}

	private void SyncBossRefreshInfo(WorldMapNotify mapNotify)
	{
		if (mapNotify != null && mapNotify.bossRefreshInfos.Count != 0)
		{
			map.SyncBossRefreshInfos(mapNotify.bossRefreshInfos, (int)mapNotify.mapId);
		}
	}

	private void OnMapViewSync(int errorcode, object msgdata)
	{
		if (msgdata is MapViewSync { enterInfos: not null } mapViewSync)
		{
			MapViewPlayerInfoList mapViewPlayerInfoList = new MapViewPlayerInfoList();
			for (int i = 0; i < mapViewSync.enterInfos.Count; i++)
			{
				MapViewEnterInfo mapViewEnterInfo = mapViewSync.enterInfos.get_Item(i);
				mapViewPlayerInfoList.players.Add(new MapViewOtherPlayerInfo
				{
					playerInfo = new WorldMapPlayer
					{
						playerId = mapViewEnterInfo.playerId
					}
				});
				net.SendMessage(CSProtoIDType.CSProtoMapViewGetPlayerInfo, mapViewPlayerInfoList);
			}
		}
	}

	private void EnterScene(WorldMapNotify notifyData)
	{
		EnterSceneInternal(notifyData);
	}

	private void EnterSceneInternal(WorldMapNotify notifyData)
	{
		int mapId = (int)notifyData.mapId;
		AzurWorld.areaManager.RspSwicthScene(mapId);
		ETranslateLoadingType clientTransData = (ETranslateLoadingType)notifyData.clientTransData;
		bool flag = mapId == AzurWorld.Instance.CurWorldId;
		if (!flag)
		{
			TDWorldmapTable.ChangeLoadedWorldMapTable(mapId);
		}
		if (AzurWorld.MultiPlayerCityMgr.OnWorldMapSync(notifyData) & flag)
		{
			ClearMultipleData();
			GameFlow.StartFlow(EFlowType.MultiPlayerCityChange);
			inScene = true;
			AzurWorld.mountMgr.SetReconnectToMountForbidScene(value: false);
			GameTime.OnEnterScene();
		}
		else
		{
			AzurWorld.playerMgr.SyncMyPlayerMoveOnEnterScene(notifyData);
			AzurWorld.proxyCenter.CutWorld(mapId, clientTransData, flag);
			ClearMultipleData();
			map.SyncMapInfoOnEnterScene(notifyData.mapInfo, flag, (WorldMapCmdType)notifyData.cmd);
			AzurWorld.positionMgr.SyncPlayerState(notifyData);
			inScene = true;
			AzurWorld.mountMgr.SetReconnectToMountForbidScene(value: false);
			GameTime.OnEnterScene();
		}
	}

	private void OnPlayerRefresh(WorldMapNotify data)
	{
		if (data.mapId == AzurWorld.Instance.CurWorldId)
		{
			Vector3 mainControlPosition = AzurWorld.playerMgr.myPlayerData.mainControlPosition;
			AzurWorld.positionMgr.SyncPlayerState(data);
			AzurWorld.proxyCenter.TransferPlayer(data, mainControlPosition);
		}
	}

	private void OnSyncDefaultScene(int msgid, object protodata)
	{
		WorldMap worldMap = protodata as WorldMap;
		AzurWorld.proxyCenter.defaultSceneId = (int)worldMap.mapId;
		LoginManager.creatorId = worldMap.creatorId;
		ProxyManager proxyCenter = AzurWorld.proxyCenter;
		CSCampaignStart campaignStart = worldMap.campaignStart;
		proxyCenter.hasLoginCampaign = campaignStart != null && campaignStart.groupId != 0;
		if (AzurWorld.proxyCenter.hasLoginCampaign)
		{
			int groupId = (int)worldMap.campaignStart.groupId;
			int difficulty = (int)worldMap.campaignStart.difficulty;
			AzurWorld.DungeonMgr.CreateDungeon(groupId, difficulty);
		}
	}

	public void RequestEnterScene(int worldId, int pointId, ETranslateLoadingType showType = ETranslateLoadingType.Default, bool isReconnect = false, int areaId = 0, int areaLine = 0, OnNetMsgCallback cb = null, uint bitReason = 0u, int taskId = 0, int nodeId = 0)
	{
		if (isReconnect)
		{
			AzurWorld.mountMgr.SetReconnectToMountForbidScene(worldId);
		}
		inScene = false;
		CSEnterWorldMap cSEnterWorldMap = ProtoFactory.Get<CSEnterWorldMap>();
		cSEnterWorldMap.mapId = (uint)worldId;
		cSEnterWorldMap.pointId = pointId;
		cSEnterWorldMap.clientTransData = (uint)showType;
		cSEnterWorldMap.creatorId = LoginManager.creatorId;
		cSEnterWorldMap.reconnect = isReconnect;
		cSEnterWorldMap.areaId = (uint)areaId;
		cSEnterWorldMap.areaLine = (uint)areaLine;
		cSEnterWorldMap.biReason = bitReason;
		if (taskId > 0)
		{
			cSEnterWorldMap.taskId = (uint)taskId;
			cSEnterWorldMap.nodeId = (uint)nodeId;
		}
		net.SendMessage(CSProtoIDType.CSProtoEnterWorldMap, cSEnterWorldMap, cb, isMask: false);
		AzurWorld.buffMgr.Dispatch(EPlayerEvent.OnCutWorldStart);
	}

	private void OnOnlineModeChange(int errorcode, object msgdata)
	{
		if (msgdata is SceneModeChange sceneModeChange)
		{
			AzurWorld.proxyCenter.UpdateOnlineMode((SceneMode)sceneModeChange.mode);
		}
	}

	private void OnSyncControlChangeByAdd(int msgid, object protodata)
	{
		SCControlChangeByAdd sCControlChangeByAdd = protodata as SCControlChangeByAdd;
		entity.SyncClientControlData(sCControlChangeByAdd.cliData);
		map.SyncControlOwnerAdd(sCControlChangeByAdd);
	}

	private void OnSyncControlChangeByDel(int msgid, object protodata)
	{
		SCControlChangeByDel scControlChangeByDel = protodata as SCControlChangeByDel;
		map.SyncControlOwnerDel(scControlChangeByDel);
	}

	private void OnSyncControlOwnerChange(int msgid, object protodata)
	{
		SCBatchControlOwnerChange sCBatchControlOwnerChange = protodata as SCBatchControlOwnerChange;
		foreach (SCControlChangeByDel delData in sCBatchControlOwnerChange.delDatas)
		{
			OnSyncControlChangeByDel(msgid, delData);
		}
		foreach (SCControlChangeByAdd addData in sCBatchControlOwnerChange.addDatas)
		{
			OnSyncControlChangeByAdd(msgid, addData);
		}
	}

	private void OnStartFullReconnect(EGameConnectStatus id, VarList args)
	{
		inScene = false;
	}

	private void OnSyncBatchObjAppear(int msgid, object protodata)
	{
		foreach (SCObjAppear obj in (protodata as SCBatchObjAppear).objs)
		{
			OnSyncObjAppear(msgid, obj);
		}
	}

	private void OnObjAppearReqResponse(int errorcode, object protodata)
	{
		if (errorcode != 0)
		{
			AzurWorld.playerMgr.OnObjAppearReqError();
		}
		else
		{
			OnSyncBatchObjAppear(errorcode, protodata);
		}
	}

	private void OnSyncBatchObjDisappear(int msgid, object protodata)
	{
		foreach (SCObjDisappear obj in (protodata as SCBatchObjDisappear).objs)
		{
			OnSyncObjDisappear(msgid, obj);
		}
	}

	private void OnSyncObjAppear(int msgid, object protodata)
	{
		if (protodata is SCObjAppear scObjAppear)
		{
			OnSyncObjAppearInternal(scObjAppear);
		}
	}

	private void OnSyncObjAppearInternal(SCObjAppear scObjAppear)
	{
		try
		{
			LogDungeonAppearReceived(scObjAppear);
			RefreshRecord(scObjAppear, out var isFirstAppear);
			if (RefreshObjData(scObjAppear, isFirstAppear))
			{
				LogDungeonAppearBound(scObjAppear, GetObjIndex(scObjAppear));
				return;
			}
			switch ((AgentType)scObjAppear.agentType)
			{
			case AgentType.Player:
				_ = scObjAppear.player?.playerId;
				AzurWorld.playerMgr.SyncMapViewOtherPlayerInfo(scObjAppear.player);
				break;
			case AgentType.Hero:
				_ = scObjAppear.player?.playerId;
				AzurWorld.playerMgr.SyncMapViewOtherPlayerInfo(scObjAppear.player);
				break;
			default:
			{
				int objIndex = GetObjIndex(scObjAppear);
				map.SyncObjectAppear((int)ResolveWorldItemObjId(scObjAppear), scObjAppear.agentUid, objIndex);
				LogDungeonAppearBound(scObjAppear, objIndex);
				break;
			}
			case AgentType.None:
				break;
			}
		}
		catch (Exception e)
		{
			LogDungeonAppearProcessError(scObjAppear, e);
			throw;
		}
	}

	private static void LogDungeonAppearReceived(SCObjAppear scObjAppear)
	{
		if (scObjAppear?.obj == null)
		{
			return;
		}
		int objId = (int)scObjAppear.obj.objId;
		if (objId > 0)
		{
			int a = -1;
			ulong a2 = 0uL;
			ObjAppearIndexData objAppearIndexData = ((scObjAppear.obj.objDatas != null && scObjAppear.obj.objDatas.Count > 0) ? scObjAppear.obj.objDatas.get_Item(0) : null);
			if (objAppearIndexData != null)
			{
				a = (int)objAppearIndexData.objIndex;
				a2 = ((objAppearIndexData.cliBattleData != null) ? objAppearIndexData.cliBattleData.unitId : 0);
			}
			DungeonDebugLogMarker.LogIfDungeon("ServerState", "obj:{0} index:{1} state:appear_received ok:true agent:{2} unitId:{3} objType:{4}", objId, a, scObjAppear.agentUid, a2, (int)scObjAppear.obj.objType);
		}
	}

	private static void LogDungeonAppearBound(SCObjAppear scObjAppear, int objIndex)
	{
		if (scObjAppear?.obj != null && scObjAppear.agentUid != 0L)
		{
			int objId = (int)scObjAppear.obj.objId;
			if (objId > 0)
			{
				DungeonDebugLogMarker.LogIfDungeon("ServerState", "obj:{0} index:{1} state:appear_bound ok:true agent:{2}", objId, objIndex, scObjAppear.agentUid);
			}
		}
	}

	private static void LogDungeonAppearProcessError(SCObjAppear scObjAppear, Exception e)
	{
		int a = (int)((scObjAppear?.obj != null) ? scObjAppear.obj.objId : 0);
		int a2 = -1;
		ulong a3 = scObjAppear?.agentUid ?? 0;
		if (scObjAppear?.obj?.objDatas != null && scObjAppear.obj.objDatas.Count > 0)
		{
			a2 = (int)scObjAppear.obj.objDatas.get_Item(0).objIndex;
		}
		string a4 = ((e != null) ? e.GetType().Name : "exception");
		DungeonDebugLogMarker.LogIfDungeon("ServerState", "obj:{0} index:{1} state:appear_process_error ok:false reason:{2} agent:{3}", a, a2, a4, a3);
	}

	private void RefreshRecord(SCObjAppear scObjAppear, out bool isFirstAppear)
	{
		isFirstAppear = !multipleAoiRecordDict.TryGetValue(scObjAppear.agentUid, out var value);
		if (isFirstAppear)
		{
			value = PoolManager.Instance.FastGet<MultipleAoiRecord>();
			value.Populate(scObjAppear);
			multipleAoiRecordDict.set_Item(scObjAppear.agentUid, value);
		}
	}

	private bool RefreshObjData(SCObjAppear scObjAppear, bool isFirstAppear)
	{
		ObjAppearData obj = scObjAppear.obj;
		if (obj == null)
		{
			return false;
		}
		if (obj.objDatas != null)
		{
			foreach (ObjAppearIndexData objData in obj.objDatas)
			{
				entity.SyncBattleEntitySyncInfo(objData.cliBattleData, isAppear: true, scObjAppear.lv);
			}
		}
		switch (obj.objType)
		{
		case FightObjType.FOPuzzleObj:
		{
			if (TryGetMultipleAoiRecord(scObjAppear.agentUid, out var dt))
			{
				return RefreshPlayableItem(dt, appear: true);
			}
			return false;
		}
		case FightObjType.FOMobMonster:
			AzurWorld.EnemyGroupMgr.ServerAddUnit(scObjAppear.obj, scObjAppear.agentUid, scObjAppear);
			return true;
		case FightObjType.FOTaskMonster:
			RefreshTaskMonster(scObjAppear, isFirstAppear);
			return true;
		case FightObjType.FODungeonItem:
			AzurWorld.popperPartyMgr.OnObjAppear(scObjAppear);
			return true;
		case FightObjType.FOKiboDuelPet:
		case FightObjType.FOKiboDuelTower:
		case FightObjType.FOKiboDuelThisClam:
		case FightObjType.FOBotHero:
		{
			ClientKiboDuelType kiboDuelType = KiboDuelAPI.kiboDuelType;
			if (kiboDuelType == ClientKiboDuelType.KiboRing_PVP || kiboDuelType == ClientKiboDuelType.KiboRing_PVE)
			{
				return AzurWorld.KiboDuelArenaMgr.OnObjAppear(obj);
			}
			return AzurWorld.NestCoopKiboDuelMgr.OnObjAppear(obj);
		}
		default:
			return false;
		}
	}

	private void RefreshTaskMonster(SCObjAppear scObjAppear, bool isFirstAppear)
	{
		int objId = (int)scObjAppear.obj.objId;
		AzurWorld.EnemyGroupMgr.GetEnemyGroupUnit(FightObjType.FOTaskMonster, objId)?.SetServerPresenceState(scObjAppear.agentUid, ESvrObjPresenceState.Appear, GetObjIndex(scObjAppear));
	}

	private int GetObjIndex(SCObjAppear scObjAppear)
	{
		int index = -1;
		ObjAppearIndexData objAppearIndexData = scObjAppear.obj.objDatas.SafeGetDataSlient(0);
		if (objAppearIndexData?.cliBattleData != null)
		{
			FightObjType objType = FightObjType.FONone;
			int containerObjID = 0;
			EntityManager.ConvertUUID2WorldObjInfo(objAppearIndexData.cliBattleData.unitId, ref objType, ref containerObjID, ref index);
			if (containerObjID != (int)scObjAppear.obj.objId || objType != scObjAppear.obj.objType)
			{
				index = -1;
			}
		}
		return index;
	}

	private void OnSyncObjDisappear(int msgid, object protodata)
	{
		ulong agentUid = (protodata as SCObjDisappear).agentUid;
		if (TryGetRecord(agentUid, out var dt))
		{
			bool flag = IsServerItemRecord(dt);
			if (flag)
			{
				multipleAoiRecordDict.Remove(agentUid);
			}
			RefreshDisappear(dt);
			dt.OnReset();
			PoolManager.Instance.FastRecycle(dt);
			if (!flag)
			{
				multipleAoiRecordDict.Remove(agentUid);
			}
		}
	}

	private bool TryGetRecord(ulong agentUid, out MultipleAoiRecord dt)
	{
		if (!multipleAoiRecordDict.TryGetValue(agentUid, out dt))
		{
			return false;
		}
		return true;
	}

	private void RefreshDisappear(MultipleAoiRecord dt)
	{
		if (!RefreshDisappearObj(dt))
		{
			RefreshDisappearAgent(dt);
		}
	}

	private bool RefreshDisappearObj(MultipleAoiRecord dt)
	{
		if (dt == null)
		{
			return false;
		}
		switch (dt.objType)
		{
		case FightObjType.FOPuzzleObj:
			return RefreshPlayableItem(dt, appear: false);
		case FightObjType.FOMobMonster:
			AzurWorld.EnemyGroupMgr.ServerRemoveUnit(dt.agentUid);
			return true;
		case FightObjType.FOTaskMonster:
			AzurWorld.EnemyGroupMgr.GetEnemyGroupUnit(FightObjType.FOTaskMonster, (int)dt.objId)?.SetServerPresenceState(dt.agentUid, ESvrObjPresenceState.Disappear);
			return true;
		case FightObjType.FODungeonItem:
			AzurWorld.popperPartyMgr.OnObjDisappear(dt.agentUid);
			return true;
		case FightObjType.FOKiboDuelPet:
		case FightObjType.FOKiboDuelTower:
		case FightObjType.FOKiboDuelThisClam:
		{
			bool flag = false;
			if ((KiboDuelAPI.kiboDuelType != ClientKiboDuelType.KiboRing_PVP && KiboDuelAPI.kiboDuelType != ClientKiboDuelType.KiboRing_PVE) ? AzurWorld.NestCoopKiboDuelMgr.OnObjDisappear(dt) : AzurWorld.KiboDuelArenaMgr.OnObjDisappear(dt))
			{
				return true;
			}
			break;
		}
		}
		return false;
	}

	private void RefreshDisappearAgent(MultipleAoiRecord dt)
	{
		if (dt == null)
		{
			return;
		}
		switch ((AgentType)dt.agentType)
		{
		case AgentType.Summoner:
			AzurWorld.service.entity.RemoveSummon(dt.entityGuid);
			break;
		case AgentType.Player:
			if (AzurWorld.popperPartyMgr == null || !AzurWorld.popperPartyMgr.IsInPopperPary())
			{
				AzurWorld.playerMgr.PlayerDisappear(dt.playerId);
			}
			break;
		case AgentType.Hero:
			AzurWorld.playerMgr.PlayerDisappear(dt.playerId);
			break;
		default:
			map.SyncObjectDisappear((int)dt.objId, dt.agentUid);
			break;
		case AgentType.None:
			break;
		}
	}

	public void ClearMultipleData()
	{
		foreach (MultipleAoiRecord value in multipleAoiRecordDict.Values)
		{
			value.OnReset();
			PoolManager.Instance.FastRecycle(value);
		}
		multipleAoiRecordDict.Clear();
		ClearServerItemRequests();
	}

	public bool TryGetMultipleAoiRecord(ulong agentUid, out MultipleAoiRecord dt)
	{
		return multipleAoiRecordDict.TryGetValue(agentUid, out dt);
	}

	private void ClearServerItemRequests()
	{
		foreach (WorldItemServerInstanceComponent value in m_ServerItemOwners.Values)
		{
			value.OnServerSceneCleared();
		}
	}

	public void RegisterServerItem(ulong requestGuid, WorldItemServerInstanceComponent owner)
	{
		if (requestGuid != 0L)
		{
			m_ServerItemOwners.set_Item(requestGuid, owner);
		}
	}

	public void UnregisterServerItem(ulong requestGuid, WorldItemServerInstanceComponent owner)
	{
		if (m_ServerItemOwners.TryGetValue(requestGuid, out var value) && value == owner)
		{
			m_ServerItemOwners.Remove(requestGuid);
		}
	}

	public bool TryGetServerItemRecord(ulong entityGuid, FightObjType objType, out MultipleAoiRecord record)
	{
		if (entityGuid != 0L && multipleAoiRecordDict != null)
		{
			foreach (MultipleAoiRecord value in multipleAoiRecordDict.Values)
			{
				if (value.entityGuid == entityGuid && value.objType == objType && IsServerItemRecord(value))
				{
					record = value;
					return true;
				}
			}
		}
		record = null;
		return false;
	}

	private bool RefreshPlayableItem(MultipleAoiRecord record, bool appear)
	{
		if (record.objType != FightObjType.FOPuzzleObj || !IsServerItemRecord(record))
		{
			return false;
		}
		if (m_ServerItemOwners.TryGetValue(record.entityGuid, out var value))
		{
			if (appear)
			{
				value.OnServerAppear(record);
			}
			else
			{
				value.OnServerDisappear(record.agentUid);
			}
		}
		return true;
	}

	private static bool IsServerItemRecord(MultipleAoiRecord record)
	{
		if (record.entityGuid != 0L && record.agentType != 1 && record.agentType != 2)
		{
			if (record.objType != FightObjType.FOMapItem)
			{
				return record.objType == FightObjType.FOPuzzleObj;
			}
			return true;
		}
		return false;
	}

	internal static bool IsServerItemAppear(SCObjAppear data)
	{
		if (data.agentType == 1 || data.agentType == 2)
		{
			return false;
		}
		ObjAppearData obj = data.obj;
		if (obj != null && obj.objId != 0 && obj.objId <= int.MaxValue && obj.objDatas.Count == 1 && (obj.objType == FightObjType.FOMapItem || obj.objType == FightObjType.FOPuzzleObj))
		{
			return (obj.objDatas.get_Item(0)?.cliBattleData?.unitId).GetValueOrDefault() != 0;
		}
		return false;
	}

	internal static uint ResolveWorldItemObjId(SCObjAppear data)
	{
		ObjAppearData obj = data.obj;
		if (obj == null)
		{
			return 0u;
		}
		if (obj.objId != 0 || data.agentType != 8 || obj.objType != FightObjType.FOMapItem || obj.objDatas.Count != 1)
		{
			return obj.objId;
		}
		ulong valueOrDefault = (obj.objDatas.get_Item(0)?.cliBattleData?.unitId).GetValueOrDefault();
		FightObjType objType = FightObjType.FONone;
		int containerObjID = 0;
		int index = 0;
		EntityManager.ConvertUUID2WorldObjInfo(valueOrDefault, ref objType, ref containerObjID, ref index);
		if (objType != FightObjType.FOMapItem || containerObjID <= 0 || index != 0)
		{
			return obj.objId;
		}
		return (uint)containerObjID;
	}

	private void OnNormalWorldBatchObjAppearSync(int msgid, object protodata)
	{
		if (!(protodata is SCBatchObjAppear { objs: not null } sCBatchObjAppear))
		{
			return;
		}
		foreach (SCObjAppear obj in sCBatchObjAppear.objs)
		{
			if (obj.obj == null || obj.obj.objDatas == null)
			{
				continue;
			}
			foreach (ObjAppearIndexData objData in obj.obj.objDatas)
			{
				if (objData.cliBattleData.summonBaseData != null)
				{
					ServiceProxy.Instance.Get<SummonService>().SetControlData(objData.cliBattleData.unitId, isAdd: true);
					ServiceProxy.Instance.Get<SummonService>().ControlChangeSyncSummonLifeInfo(objData.cliBattleData.unitId, objData.cliBattleData.summonBaseData.aliveDurationTime);
					entity.SyncBattleEntitySyncInfo(objData.cliBattleData, isAppear: true, obj.lv);
				}
			}
		}
	}
}
