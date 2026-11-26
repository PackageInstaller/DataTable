using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.StatisticPoint;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using XLua;

namespace Azur.Gameplay.World.Proxy;

public class ProxyManager
{
	public SceneProxy curProxy;

	public int preWorldId;

	public double cutWorldStartTime;

	private Dictionary<EWorldType, SceneProxy> m_ProxyCachePool;

	private float m_LastUpdateTime;

	public int defaultSceneId;

	public bool hasLoginCampaign;

	private float NEAR_TRANSFER_RANGE = 32f;

	private int m_TaskCrossWorldTransferGuardStartWorldId;

	private int m_TaskCrossWorldTransferGuardTargetWorldId;

	private float m_PendingFadeIn;

	private float m_PendingFadeOut;

	private bool m_PendingIsContinuous;

	private bool m_PendingCloseKiboLoading;

	private bool m_HasPendingMaskParams;

	public int curWorldId
	{
		get
		{
			if (curProxy != null)
			{
				return curProxy.worldId;
			}
			return -1;
		}
	}

	public EWorldType curWorldType
	{
		get
		{
			if (curProxy != null)
			{
				return curProxy.proxyType;
			}
			return EWorldType.Invalid;
		}
	}

	public bool worldStarted
	{
		get
		{
			if (curProxy != null)
			{
				return curProxy.started;
			}
			return false;
		}
	}

	public void Create(VarList varList = null)
	{
		m_ProxyCachePool = new Dictionary<EWorldType, SceneProxy>();
		GameFlow.flowEvent.Listen(EGameFlowEvent.ScenePrepared, ScenePrepared);
		GameFlow.flowEvent.Listen(EGameFlowEvent.CutWorldComplete, OnCutWorld);
		m_LastUpdateTime = 0f;
	}

	public void Dispose(VarList varList = null)
	{
		GameFlow.flowEvent.Cancel(EGameFlowEvent.ScenePrepared, ScenePrepared);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.CutWorldComplete, OnCutWorld);
		m_ProxyCachePool.Clear();
		m_ProxyCachePool = null;
	}

	private void ScenePrepared(EGameFlowEvent id, VarList args = null)
	{
		curProxy.ScenePrepared(args);
	}

	[BlackList]
	public void Update()
	{
		float deltaTime = Time.time - m_LastUpdateTime;
		if (m_LastUpdateTime == 0f)
		{
			deltaTime = Time.deltaTime;
		}
		SceneProxy sceneProxy = curProxy;
		if (sceneProxy != null && sceneProxy.started)
		{
			curProxy?.Update(deltaTime);
		}
	}

	private bool CanCutWorld()
	{
		if (curProxy == null)
		{
			return true;
		}
		return curProxy.CanSwitch();
	}

	private bool TransferProxy(EWorldType nextType, int worldId)
	{
		if (curProxy != null)
		{
			DisposeCurProxy(worldId);
		}
		if (!m_ProxyCachePool.TryGetValue(nextType, out var value))
		{
			if (!ProxyDefine.proxyTypeDict.TryGetValue(nextType, out var value2))
			{
				value2 = typeof(SceneProxy);
			}
			value = Activator.CreateInstance(value2) as SceneProxy;
			m_ProxyCachePool.Add(nextType, value);
		}
		int num = curProxy?.worldId ?? 0;
		EWorldType eWorldType = curProxy?.proxyType ?? EWorldType.Invalid;
		curProxy = value;
		value?.Create(VarList.Get() < worldId < (int)nextType);
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnCutSceneProxy, VarList.Get() < num < (int)eWorldType < value.worldId < (int)value.proxyType);
		return true;
	}

	public void DisposeCurProxy(int nextCityId = 0)
	{
		if (curProxy != null)
		{
			curProxy.Dispose(VarList.Get() < nextCityId);
			curProxy = null;
		}
	}

	public void RequestTransfer(int nextWorldId, int pointId = 0, ETranslateLoadingType showType = ETranslateLoadingType.Default, bool isStuck = false, bool isKeepPlayable = false, int taskId = 0, int nodeId = 0, OnNetMsgCallback callback = null)
	{
		int num = nextWorldId;
		if (pointId > 0)
		{
			TDWorldBorthpos data = TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetData(pointId, showErrorTips: false);
			if (data.rowOffset != 0)
			{
				num = data.cityId;
			}
		}
		if (CheckTransferTargetSystemUnlock(num))
		{
			EntityManager.MainPlayer?.entity?.Transmit(ETransmitType.ResetPreInputCache, null);
			GameFlow.flowEvent.Dispatch(EGameFlowEvent.StartScnensOperation);
			if (num == curWorldId)
			{
				CSWorldMapPointTransport cSWorldMapPointTransport = ProtoFactory.Get<CSWorldMapPointTransport>();
				cSWorldMapPointTransport.pointId = (uint)pointId;
				cSWorldMapPointTransport.clientTransData = (uint)showType;
				cSWorldMapPointTransport.isStuck = isStuck;
				cSWorldMapPointTransport.isKeepPlayable = isKeepPlayable;
				NetManager.SendMessage(CSProtoIDType.CSProtoWorldPoint, cSWorldMapPointTransport, callback);
			}
			else
			{
				AzurWorld.service.RequestEnterScene(num, pointId, showType, isReconnect: false, 0, 0, callback, 0u, taskId, nodeId);
			}
		}
	}

	private static bool CheckTransferTargetSystemUnlock(int targetWorldId)
	{
		TDWorldCity data = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(targetWorldId);
		if (data == null)
		{
			return true;
		}
		int transferTargetSystemUnlockId = GetTransferTargetSystemUnlockId(data.WorldType);
		if (transferTargetSystemUnlockId <= 0)
		{
			return true;
		}
		return AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(transferTargetSystemUnlockId);
	}

	private static int GetTransferTargetSystemUnlockId(EWorldType worldType)
	{
		switch (worldType)
		{
		case EWorldType.Home:
		case EWorldType.HomeBase:
			return 7;
		case EWorldType.HomeDorm:
			return 53;
		case EWorldType.Rogue:
			return 1401;
		case EWorldType.Photo:
			return 20;
		case EWorldType.Abyss:
			return 1700;
		case EWorldType.KiboDuel:
			return 1011;
		case EWorldType.KiboDuelArena:
			return 1015;
		default:
			return 0;
		}
	}

	public void CutWorld(int nextWorldId, ETranslateLoadingType loadingType = ETranslateLoadingType.Default, bool isReloadScene = false)
	{
		if ((nextWorldId == curWorldId && !isReloadScene) || (isReloadScene && GameFlow.CurRunningFlow == EFlowType.CutWorld))
		{
			if (isReloadScene && GameFlow.CurRunningFlow == EFlowType.CutWorld)
			{
				ClientReadyTask.TryResendPlayerLoaded();
			}
			return;
		}
		TDWorldCity data = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(nextWorldId);
		if (data == null)
		{
			MJLog.LogError("不存在id为{0}的WorldCity配置，无法加载，请检查配置表！", nextWorldId);
		}
		else if (CanCutWorld())
		{
			preWorldId = curWorldId;
			cutWorldStartTime = TimeUtility.NowServer;
			TDWorldmapTable.ChangeLoadedWorldMapTable(nextWorldId);
			SmartGC.Instance?.SetLoadingCloseScenePlayModule(data.playModule);
			bool isDungeonFinished = TryGetDungeonId(out var dungeonId) && curProxy.proxyType == EWorldType.Dungeon && AzurWorld.DungeonMgr.IsDungeonFinished();
			TransferProxy(data.WorldType, nextWorldId);
			BaseFlowArgs baseFlowArgs = GameFlow.pool.FetchFlowArgs<BaseFlowArgs>();
			LoadSceneTaskArgs loadSceneTaskArgs = GameFlow.pool.FetchTaskArgs<LoadSceneTaskArgs>();
			loadSceneTaskArgs.worldId = nextWorldId;
			baseFlowArgs.AddTaskArgs(loadSceneTaskArgs);
			LoadingTypeArgs loadingTypeArgs = GameFlow.pool.FetchTaskArgs<LoadingTypeArgs>();
			loadingTypeArgs.loadingType = GetTransferLoadingType(isDungeonFinished, dungeonId, loadingType);
			if (m_HasPendingMaskParams)
			{
				loadingTypeArgs.transferFadeIn = m_PendingFadeIn;
				loadingTypeArgs.transferFadeOut = m_PendingFadeOut;
				loadingTypeArgs.transferIsContinuous = m_PendingIsContinuous;
				loadingTypeArgs.transferCloseKiboLoading = m_PendingCloseKiboLoading;
				m_HasPendingMaskParams = false;
			}
			baseFlowArgs.AddTaskArgs(loadingTypeArgs);
			EFlowType eFlowType = (isReloadScene ? EFlowType.ReloadWorld : EFlowType.CutWorld);
			if (GameFlow.CurRunningFlow == eFlowType)
			{
				GameFlow.InterruptCurrentFlow();
			}
			eFlowType = GetCutWorldFlowType(eFlowType);
			GameFlow.StartFlow(eFlowType, baseFlowArgs);
		}
	}

	private void OnCutWorld(EGameFlowEvent id, VarList args = null)
	{
		AzurWorld.buffMgr.Dispatch(EPlayerEvent.OnCutWorldEnd);
		AzurWorld.StatisticPointMgr.Dispatch(EStatisticPointEvent.ESceneLoading, VarList.Get() < preWorldId < curWorldId < (int)(TimeUtility.NowServer - cutWorldStartTime));
		curProxy.Start();
	}

	public void UpdateOnlineMode(SceneMode mode)
	{
		curProxy.SetOnlineMode(mode);
	}

	public bool TryGetDungeonId(out int dungeonId)
	{
		dungeonId = 0;
		if (curProxy is IDungeonProxy dungeonProxy)
		{
			dungeonId = dungeonProxy.GetDungeonId();
		}
		return dungeonId != 0;
	}

	public void UpdateDungeonBlackboardValue(VarList data)
	{
		if (curProxy is IDungeonProxy dungeonProxy)
		{
			dungeonProxy.UpdateBlackboardValue(data);
		}
	}

	private ETranslateLoadingType GetTransferLoadingType(bool isDungeonFinished, int lastDungeonId, ETranslateLoadingType defaultLoadingType)
	{
		if (TryGetDungeonId(out var dungeonId))
		{
			TDDungeon data = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(dungeonId);
			if (data != null && data.loadingType != 0)
			{
				return (ETranslateLoadingType)data.loadingType;
			}
		}
		if (isDungeonFinished)
		{
			TDDungeon data2 = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(lastDungeonId);
			if (data2 != null && data2.loadingType != 0)
			{
				return (ETranslateLoadingType)data2.loadingType;
			}
		}
		return defaultLoadingType;
	}

	public void ToSimulate(int nextWorldId, ESimulateType simulateType)
	{
		if (nextWorldId == curWorldId)
		{
			return;
		}
		if (TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(nextWorldId) == null)
		{
			MJLog.LogError("不存在id为{0}的WorldCity配置，无法加载，请检查配置表！", nextWorldId);
			return;
		}
		TDWorldmapTable.ChangeLoadedWorldMapTable(nextWorldId);
		if (TransferSimulateProxy(simulateType, nextWorldId))
		{
			BaseFlowArgs baseFlowArgs = GameFlow.pool.FetchFlowArgs<BaseFlowArgs>();
			LoadSceneTaskArgs loadSceneTaskArgs = GameFlow.pool.FetchTaskArgs<LoadSceneTaskArgs>();
			loadSceneTaskArgs.worldId = nextWorldId;
			baseFlowArgs.AddTaskArgs(loadSceneTaskArgs);
			GameFlow.StartFlow(ProxyDefine.simulateFlowDict.get_Item(simulateType), baseFlowArgs);
		}
	}

	public void ToSimulateWhiteBox(List<string> sceneNames, ESimulateType simulateType)
	{
		if (sceneNames == null || sceneNames.Count == 0)
		{
			MJLog.LogError("[关卡模拟器加载白盒场景] [ProxyManager.ToSimulateWhiteBox] 白盒场景列表为空，无法进入");
		}
		else if (TransferSimulateProxy(simulateType, -999999))
		{
			BaseFlowArgs baseFlowArgs = GameFlow.pool.FetchFlowArgs<BaseFlowArgs>();
			LoadSceneTaskArgs loadSceneTaskArgs = GameFlow.pool.FetchTaskArgs<LoadSceneTaskArgs>();
			loadSceneTaskArgs.whiteBoxSceneNames = sceneNames;
			baseFlowArgs.AddTaskArgs(loadSceneTaskArgs);
			GameFlow.StartFlow(ProxyDefine.simulateFlowDict.get_Item(simulateType), baseFlowArgs);
		}
		else
		{
			MJLog.LogError("[关卡模拟器加载白盒场景] [ProxyManager.ToSimulateWhiteBox] TransferSimulateProxy 失败，无法加载白盒场景");
		}
	}

	private bool TransferSimulateProxy(ESimulateType nextType, int worldId)
	{
		if (curProxy != null)
		{
			if (!curProxy.CanSwitch())
			{
				return false;
			}
			DisposeCurProxy();
		}
		if (!ProxyDefine.simulateTypeDict.TryGetValue(nextType, out var value))
		{
			value = typeof(SceneProxy);
		}
		(curProxy = Activator.CreateInstance(value) as SceneProxy)?.Create(VarList.Get() < worldId < (int)ProxyDefine.simulateStringDict.get_Item(nextType));
		return true;
	}

	internal void SetPendingNearTransferMaskParams(float fadeIn, float fadeOut, bool isContinuous, bool closeKiboLoading)
	{
		m_PendingFadeIn = fadeIn;
		m_PendingFadeOut = fadeOut;
		m_PendingIsContinuous = isContinuous;
		m_PendingCloseKiboLoading = closeKiboLoading;
		m_HasPendingMaskParams = true;
	}

	public void ClientTransferPlayer(Vector3 pos, Vector3 rot, ETranslateLoadingType loadingType)
	{
		BaseFlowArgs baseFlowArgs = GameFlow.pool.FetchFlowArgs<BaseFlowArgs>();
		LoadingTypeArgs loadingTypeArgs = GameFlow.pool.FetchTaskArgs<LoadingTypeArgs>();
		loadingTypeArgs.loadingType = loadingType;
		TransferTaskArgs transferTaskArgs = GameFlow.pool.FetchTaskArgs<TransferTaskArgs>();
		transferTaskArgs.transPos = pos;
		transferTaskArgs.transRot = rot;
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity != null && controllingEntity.IsValid())
		{
			transferTaskArgs.controlEntityId = controllingEntity.entity.data.entityId;
		}
		baseFlowArgs.AddTaskArgs(transferTaskArgs);
		baseFlowArgs.AddTaskArgs(loadingTypeArgs);
		GameFlow.StartFlow(EFlowType.SameSceneTransfer, baseFlowArgs, forceRestart: true);
	}

	public void TransferPlayer(WorldMapNotify data)
	{
		TransferPlayer(data, AzurWorld.playerMgr.myPlayerData.mainControlPosition);
	}

	internal void TransferPlayer(WorldMapNotify data, Vector3 playerPos)
	{
		if (data.mapInfo == null || data.mapInfo.players == null || data.mapInfo.players.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < data.mapInfo.players.Count; i++)
		{
			WorldMapPlayer worldMapPlayer = data.mapInfo.players.get_Item(i);
			long num = AzurWorld.playerMgr.myPlayerId;
			if (worldMapPlayer.playerId == num)
			{
				SyncPlayerMap(worldMapPlayer, playerPos, (ETranslateLoadingType)data.clientTransData);
			}
		}
	}

	private void SyncPlayerMap(WorldMapPlayer playerData, Vector3 playerPos, ETranslateLoadingType loadingType = ETranslateLoadingType.Default)
	{
		if (playerData.moves == null || playerData.moves.Count <= 0)
		{
			return;
		}
		MoveInfo moveInfo = playerData.moves.SafeGetDataSlient(playerData.moves.Count - 1);
		if (moveInfo.moveStatus == 1)
		{
			if (moveInfo.pos == null)
			{
				MJLog.LogError("服务器给的Pos不存在, 需要检查服务器数据! ".AppendTag("[Transfer Scene]"));
			}
			Vector3 serverPos = ((moveInfo.pos == null) ? Vector3.zero : moveInfo.pos.ToClientPos());
			Vector3 serverRot = moveInfo.angle.ToClientRot();
			InnerStartTransferFlow(serverPos, serverRot, playerPos, loadingType);
		}
	}

	private void InnerStartTransferFlow(Vector3 serverPos, Vector3 serverRot, Vector3 playerPos, ETranslateLoadingType loadingType = ETranslateLoadingType.Default)
	{
		BaseFlowArgs baseFlowArgs = GameFlow.pool.FetchFlowArgs<BaseFlowArgs>();
		LoadingTypeArgs loadingTypeArgs = GameFlow.pool.FetchTaskArgs<LoadingTypeArgs>();
		loadingTypeArgs.loadingType = loadingType;
		if (m_HasPendingMaskParams)
		{
			loadingTypeArgs.transferFadeIn = m_PendingFadeIn;
			loadingTypeArgs.transferFadeOut = m_PendingFadeOut;
			loadingTypeArgs.transferIsContinuous = m_PendingIsContinuous;
			loadingTypeArgs.transferCloseKiboLoading = m_PendingCloseKiboLoading;
			m_HasPendingMaskParams = false;
		}
		TransferTaskArgs transferTaskArgs = GameFlow.pool.FetchTaskArgs<TransferTaskArgs>();
		transferTaskArgs.transPos = serverPos;
		transferTaskArgs.transRot = serverRot;
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity != null && controllingEntity.IsValid())
		{
			transferTaskArgs.controlEntityId = controllingEntity.GetEntity<AliveEntity>().data.entityId;
		}
		baseFlowArgs.AddTaskArgs(transferTaskArgs);
		baseFlowArgs.AddTaskArgs(loadingTypeArgs);
		GameFlow.StartFlow(GetTransferFlowType(serverPos, playerPos), baseFlowArgs, forceRestart: true);
	}

	private EFlowType GetTransferFlowType(Vector3 serverPos, Vector3 playerPos)
	{
		if (KiboDuelAPI.IsPrepareToKiboDuel())
		{
			return EFlowType.SameSceneTransfer_KiboDuel;
		}
		if (playerPos != Vector3.zero && (playerPos - serverPos).sqrMagnitude < NEAR_TRANSFER_RANGE * NEAR_TRANSFER_RANGE)
		{
			return EFlowType.SameSceneTransfer_Near;
		}
		return EFlowType.SameSceneTransfer;
	}

	internal void BeginTaskCrossWorldTransferGuard(int startWorldId, int targetWorldId)
	{
		m_TaskCrossWorldTransferGuardStartWorldId = startWorldId;
		m_TaskCrossWorldTransferGuardTargetWorldId = targetWorldId;
	}

	internal bool ConsumeTaskCrossWorldTransferGuard()
	{
		bool result = m_TaskCrossWorldTransferGuardStartWorldId > 0 && m_TaskCrossWorldTransferGuardTargetWorldId > 0 && m_TaskCrossWorldTransferGuardStartWorldId != m_TaskCrossWorldTransferGuardTargetWorldId;
		ClearTaskCrossWorldTransferGuard();
		return result;
	}

	internal void ClearTaskCrossWorldTransferGuard()
	{
		m_TaskCrossWorldTransferGuardStartWorldId = 0;
		m_TaskCrossWorldTransferGuardTargetWorldId = 0;
	}

	internal void ClearTaskCrossWorldTransferGuard(int startWorldId, int targetWorldId)
	{
		if (m_TaskCrossWorldTransferGuardStartWorldId == startWorldId && m_TaskCrossWorldTransferGuardTargetWorldId == targetWorldId)
		{
			ClearTaskCrossWorldTransferGuard();
		}
	}

	private EFlowType GetCutWorldFlowType(EFlowType flowType)
	{
		if (KiboDuelAPI.IsPrepareToKiboDuel())
		{
			return EFlowType.CutWorld_KiboDuel;
		}
		return flowType;
	}
}
