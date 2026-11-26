using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Proxy;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Protocal.ProtoID;
using XLua;

namespace Azur.Gameplay.Dungeon;

public class DungeonManager : BasePlay, IDungeonManager
{
	private IDungeonPlayingManager m_currentDungeonPlayingManager;

	private DungeonTaskRuntime m_dungeonTaskRuntime;

	private LuaFunction m_serverInfoSyncLuaCallback;

	private ServerDungeonInfo m_serverDungeonInfo;

	private bool m_IsRevive;

	private bool m_IsPause;

	private bool m_InScene;

	private bool m_IsDungeonFinished;

	private bool m_PendingDungeonTaskHudStateRecovery;

	private CampaignInfo m_LastDungeonTaskCampaignInfo;

	private Rewards m_Reward;

	private Dictionary<int, InstanceInfo> m_ServerInstanceInfoDict = new Dictionary<int, InstanceInfo>();

	private bool m_IsLoadScene;

	private bool m_IsReqExitDungeon;

	private bool m_IsReqReEnterDungeon;

	public int DungeonID => m_serverDungeonInfo.dungeonId;

	public bool GetIsReqExitDungeon => m_IsReqExitDungeon;

	public bool GetIsReqReEnterDungeon => m_IsReqReEnterDungeon;

	public void SetReward(Rewards rewards)
	{
		m_Reward = rewards;
	}

	public Rewards GetReward()
	{
		return m_Reward;
	}

	private DungeonTaskRuntime GetDungeonTaskRuntime()
	{
		if (m_dungeonTaskRuntime == null)
		{
			m_dungeonTaskRuntime = new DungeonTaskRuntime();
		}
		return m_dungeonTaskRuntime;
	}

	public bool IsInDungeonTask()
	{
		if (m_dungeonTaskRuntime != null)
		{
			return m_dungeonTaskRuntime.IsRunning;
		}
		return false;
	}

	public bool IsInDungeonTaskInstance()
	{
		if (m_dungeonTaskRuntime != null)
		{
			return m_dungeonTaskRuntime.IsDungeonTaskInstance;
		}
		return false;
	}

	public bool IsInDungeonTaskHudFilterScene()
	{
		if (CheckIsDungeonScene() && m_dungeonTaskRuntime != null)
		{
			return m_dungeonTaskRuntime.HasTaskHudFilterContext;
		}
		return false;
	}

	public int GetCurrentDungeonTaskId()
	{
		if (m_dungeonTaskRuntime != null)
		{
			return m_dungeonTaskRuntime.GetCurrentTaskId();
		}
		return 0;
	}

	public void RequestDungeonTaskTraceRefresh()
	{
		m_dungeonTaskRuntime?.RequestTraceRefresh();
	}

	public IDungeonPlayingManager GetDungeonPlayingManager()
	{
		return m_currentDungeonPlayingManager;
	}

	public void EnsureEnemyGroupBattleWaveComponent(bool waveMode)
	{
		m_currentDungeonPlayingManager?.EnsureEnemyGroupBattleWaveComponent(waveMode);
	}

	public bool SetWorldVisibleByTag(List<int> tags, bool visible)
	{
		m_currentDungeonPlayingManager?.SetWorldVisibleByTag(tags, visible);
		return true;
	}

	public ServerDungeonInfo GetServerDungeonInfo()
	{
		return m_serverDungeonInfo;
	}

	public bool CreateWorldObject(int objId)
	{
		m_currentDungeonPlayingManager?.CreateWorldMapObject(objId);
		return true;
	}

	public bool CreateWorldObjects(List<int> objIds)
	{
		m_currentDungeonPlayingManager?.CreateWorldMapObjects(objIds);
		return true;
	}

	public void UpdateBlackboardValue(VarList blackboardValue)
	{
		m_currentDungeonPlayingManager?.UpdateBlackboardValue(blackboardValue);
	}

	protected override void OnCreate()
	{
		AddListener();
	}

	public void SetIsLoadScene(bool isLoadScene)
	{
		m_IsLoadScene = isLoadScene;
	}

	public void Start()
	{
		if (m_currentDungeonPlayingManager == null)
		{
			m_currentDungeonPlayingManager = ClassManager.Get<DungeonPlayingManager>();
			m_currentDungeonPlayingManager.Init();
		}
		m_currentDungeonPlayingManager.ServerInfoSync(m_serverDungeonInfo);
		m_currentDungeonPlayingManager.Start();
		if (m_serverDungeonInfo.state == CampaignStatusType.CstStart && m_serverDungeonInfo.dungeonId != 0)
		{
			DungeonTaskRuntime dungeonTaskRuntime = GetDungeonTaskRuntime();
			bool flag = dungeonTaskRuntime.Start(m_serverDungeonInfo.dungeonId, requestTraceRefresh: false);
			if (m_PendingDungeonTaskHudStateRecovery)
			{
				m_PendingDungeonTaskHudStateRecovery = false;
				if (flag && dungeonTaskRuntime.GetCurrentTaskId() > 0 && m_LastDungeonTaskCampaignInfo != null)
				{
					AzurWorld.TaskMgr?.NotifyDungeonTaskHudDungeonStateSync(m_LastDungeonTaskCampaignInfo, forceRequest: true);
				}
			}
		}
		else
		{
			m_PendingDungeonTaskHudStateRecovery = false;
		}
	}

	public void EnterScene()
	{
		m_InScene = true;
	}

	public void Stop()
	{
		Stop(0);
	}

	public void Stop(int worldId)
	{
		int dungeonID = DungeonID;
		m_PendingDungeonTaskHudStateRecovery = IsDungeonTaskSameSceneReload(worldId);
		m_InScene = false;
		m_IsRevive = false;
		m_IsDungeonFinished = false;
		m_dungeonTaskRuntime?.Stop(EDungeonTaskStopReason.DungeonStop);
		AzurWorld.TaskMgr?.ResetDungeonTaskHudRefreshState();
		AzurWorld.TaskMgr?.GetTaskUIModule()?.CompleteDungeonTaskHudPresentation(force: true);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.TransferSceneEnd, OnTransferSceneEnd);
		m_Reward = null;
		if (m_currentDungeonPlayingManager != null)
		{
			ClassManager.Free(m_currentDungeonPlayingManager);
			m_currentDungeonPlayingManager = null;
		}
		if (m_serverDungeonInfo.curSceneId != worldId)
		{
			m_serverDungeonInfo = default;
			m_LastDungeonTaskCampaignInfo = null;
		}
		if (dungeonID > 0)
		{
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnDungeonExit, VarList.Get() < dungeonID);
		}
		m_IsReqExitDungeon = false;
		m_IsReqReEnterDungeon = false;
	}

	private bool IsDungeonTaskSameSceneReload(int worldId)
	{
		if (m_IsReqExitDungeon || m_IsReqReEnterDungeon || worldId == 0 || m_serverDungeonInfo.curSceneId != worldId || m_serverDungeonInfo.state != CampaignStatusType.CstStart || m_serverDungeonInfo.dungeonId == 0)
		{
			return false;
		}
		TDDungeonTask dungeonTask;
		return TDDungeonTaskTable.TryGetDungeonTask(m_serverDungeonInfo.dungeonId, out dungeonTask);
	}

	protected override void OnDispose()
	{
		Stop(0);
		RemoveListener();
		DungeonQuit();
		m_IsReqExitDungeon = false;
		m_IsReqReEnterDungeon = false;
	}

	protected override void OnUpdate(float deltaTime)
	{
		m_currentDungeonPlayingManager?.Update(m_IsPause ? 0f : deltaTime);
	}

	public void SetServerInfoSyncLuaCallback(LuaFunction callback)
	{
		m_serverInfoSyncLuaCallback = callback;
	}

	public void RefreshInstanceInfo(InstanceInfo info)
	{
		m_ServerInstanceInfoDict.set_Item((int)info.insId, info);
	}

	public bool ServerInfoSync(CampaignInfo info)
	{
		if (info == null || info.curSceneId == 0)
		{
			return false;
		}
		_ = info.status;
		_ = 2;
		TDDungeonScene data = TDBaseTable<TDDungeonSceneTable, TDDungeonScene, int>.GetData((int)info.curSceneId);
		if (data == null)
		{
			return false;
		}
		TDWorldCity data2 = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(data.mapId);
		if (data2 == null)
		{
			return false;
		}
		if (data2.WorldType != EWorldType.Dungeon)
		{
			return false;
		}
		ServerDungeonInfo serverDungeonInfo = m_serverDungeonInfo;
		if (info.curSceneId != m_serverDungeonInfo.curSceneId)
		{
			m_serverDungeonInfo = default;
		}
		if (m_currentDungeonPlayingManager == null || m_currentDungeonPlayingManager.currentPlayingStatus != info.status)
		{
			if (info.status == CampaignStatusType.CstStart)
			{
				DungeonStart();
				if (m_IsLoadScene)
				{
					if (GameFlow.CurRunningFlow == EFlowType.SameSceneTransfer)
					{
						GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.TransferSceneEnd, OnTransferSceneEnd);
					}
					else
					{
						Start();
					}
				}
			}
			if (info.status == CampaignStatusType.CstLose)
			{
				LeaveBattle();
			}
			if (info.status == CampaignStatusType.CstQuit)
			{
				m_PendingDungeonTaskHudStateRecovery = false;
				m_LastDungeonTaskCampaignInfo = null;
				int num = DungeonID;
				if (num == 0)
				{
					num = (int)info.dungeonId;
				}
				if (num == 0)
				{
					num = serverDungeonInfo.dungeonId;
				}
				GetDungeonTaskRuntime().OnDungeonServerInfoSync(serverDungeonInfo, info);
				AzurWorld.TaskMgr?.ResetDungeonTaskHudRefreshState();
				AzurWorld.TaskMgr?.GetTaskUIModule()?.CompleteDungeonTaskHudPresentation(force: true);
				DungeonQuit();
				if (num > 0)
				{
					EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnDungeonExit, VarList.Get() < num);
				}
				if (data != null)
				{
					AzurWorld.service.map.ResetWorldMapData();
				}
				return true;
			}
			if (info.status == CampaignStatusType.CstWin)
			{
				foreach (EntityHandle allEntity in EntityManager.GetAllEntities())
				{
					if (allEntity != null && allEntity.entity != null)
					{
						EEntityType entityType = allEntity.entity.data.entityType;
						if (entityType == EEntityType.Hero || entityType == EEntityType.Pet || entityType == EEntityType.Mount)
						{
							allEntity.entity.GetSystem<AliveElementSystem>().ClearElement(isForceRemove: true);
							allEntity.entity.GetSystem<AliveElementSystem>().OnTransmit(ETransmitType.SyncWorldBuffElement, null);
						}
					}
				}
			}
		}
		m_serverDungeonInfo.RefreshData(info);
		if (info.status == CampaignStatusType.CstStart && TDDungeonTaskTable.TryGetDungeonTask((int)info.dungeonId, out var dungeonTask))
		{
			m_LastDungeonTaskCampaignInfo = info;
		}
		else
		{
			m_LastDungeonTaskCampaignInfo = null;
		}
		if (m_ServerInstanceInfoDict.TryGetValue((int)info.dungeonId, out var value))
		{
			m_serverDungeonInfo.lastInstanceStart = (int)value.insStar;
		}
		bool flag = IsInDungeonTask();
		bool flag2 = IsInDungeonTaskInstance();
		m_currentDungeonPlayingManager?.ServerInfoSync(m_serverDungeonInfo);
		GetDungeonTaskRuntime().OnDungeonServerInfoSync(serverDungeonInfo, info);
		bool flag3 = flag != IsInDungeonTask() || flag2 != IsInDungeonTaskInstance();
		AzurWorld.TaskMgr?.NotifyDungeonTaskHudDungeonStateSync(info, flag3);
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnDungeonStoreSyncCurDungeon);
		if (flag3 && (info.status != CampaignStatusType.CstStart || !TDDungeonTaskTable.TryGetDungeonTask((int)info.dungeonId, out dungeonTask)))
		{
			AzurWorld.TaskMgr?.GetTaskUIModule()?.RefreshModuleTask();
			AzurWorld.TaskMgr?.Dispatch(ETaskEvent.ForceUpdateTaskDetailForceStopAnim);
		}
		m_serverInfoSyncLuaCallback?.Action();
		GameTime.RefreshSceneTime();
		return true;
	}

	private void DungeonStart()
	{
		if (m_currentDungeonPlayingManager == null)
		{
			m_currentDungeonPlayingManager = ClassManager.Get<DungeonPlayingManager>();
			m_currentDungeonPlayingManager.Init();
		}
	}

	private void DungeonQuit()
	{
		if (m_currentDungeonPlayingManager != null)
		{
			ClassManager.Free(m_currentDungeonPlayingManager);
			m_currentDungeonPlayingManager = null;
		}
		m_Reward = null;
	}

	public bool FilterWorldObjectToTag(List<int> tag, ref List<int> objIds)
	{
		if (m_currentDungeonPlayingManager == null)
		{
			return false;
		}
		return m_currentDungeonPlayingManager.FilterWorldObjectToTag(tag, ref objIds);
	}

	public bool GetAllWorldObjectIds(ref List<int> objIds)
	{
		if (m_currentDungeonPlayingManager == null)
		{
			return false;
		}
		return m_currentDungeonPlayingManager.GetAllWorldObjectIds(ref objIds);
	}

	public CampaignSceneStatusType GetCurrentDungeonPlayingStatus()
	{
		if (m_currentDungeonPlayingManager == null)
		{
			return CampaignSceneStatusType.CsstNormal;
		}
		return m_currentDungeonPlayingManager.GetCurrentDungeonPlayingStatus();
	}

	public CampaignStatusType GetCurrentDungeonStatus()
	{
		return m_serverDungeonInfo.state;
	}

	public bool CreateWorldMapByTag(List<int> tags)
	{
		if (m_currentDungeonPlayingManager == null)
		{
			return false;
		}
		return m_currentDungeonPlayingManager.CreateWorldMapByTag(tags);
	}

	public bool RefreshWorldObjectStatus(int objId)
	{
		return false;
	}

	public bool CheckIsLastPlaying()
	{
		if (m_currentDungeonPlayingManager == null)
		{
			return false;
		}
		return m_currentDungeonPlayingManager.CheckIsLastPlaying();
	}

	public int GetMaxPlayingCount()
	{
		if (m_currentDungeonPlayingManager == null)
		{
			return 0;
		}
		return m_currentDungeonPlayingManager.GetMaxPlayingCount();
	}

	public int GetCurrentPlayingIndex()
	{
		if (m_currentDungeonPlayingManager == null)
		{
			return 0;
		}
		return m_currentDungeonPlayingManager.GetCurrentPlayingIndex();
	}

	public int GetDungeonInstanceId()
	{
		return m_serverDungeonInfo.dungeonInstanceId;
	}

	private void AddListener()
	{
		ListenNetMsg(CSProtoIDType.CSProtoWorldMapSync, OnWorldMapSync);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.EPauseWorld, OnPauseWorld);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.EResumeWorld, OnResumeWorld);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.EntityAliveStateChange, OnEntityAliveStateChange);
	}

	private void RemoveListener()
	{
		CancelNetMsg(CSProtoIDType.CSProtoWorldMapSync, OnWorldMapSync);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.EPauseWorld, OnPauseWorld);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.EResumeWorld, OnResumeWorld);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.EntityAliveStateChange, OnEntityAliveStateChange);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.TransferSceneEnd, OnTransferSceneEnd);
	}

	private void OnPauseWorld(EWorldEvent id, VarList args)
	{
		if (m_InScene)
		{
			m_IsPause = true;
			m_currentDungeonPlayingManager?.Pause();
		}
	}

	private void OnResumeWorld(EWorldEvent id, VarList args)
	{
		if (m_InScene)
		{
			m_IsPause = false;
			m_currentDungeonPlayingManager?.Resume();
		}
	}

	private void OnEntityAliveStateChange(EWorldEvent ev, VarList data)
	{
		ulong uUId = data.GetUlong(0);
		AliveStateType aliveStateType = (AliveStateType)data.GetInt(1);
		EntityHandle monsterByUUID = EntityManager.GetMonsterByUUID(uUId);
		if (monsterByUUID != null)
		{
			Entity entity = monsterByUUID.entity;
			if (entity != null && aliveStateType == AliveStateType.ASTDead)
			{
				m_currentDungeonPlayingManager?.SyncServer(VarList.Get() < 0 < entity.data.entityId);
			}
		}
	}

	private void OnWorldMapSync(int code, object obj)
	{
	}

	private void OnTransferSceneEnd(EGameFlowEvent id, VarList args)
	{
		if (id == EGameFlowEvent.TransferSceneEnd)
		{
			GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.TransferSceneEnd, OnTransferSceneEnd);
			SceneProxy curProxy = AzurWorld.proxyCenter.curProxy;
			if (curProxy != null && curProxy.proxyType == EWorldType.Dungeon)
			{
				Start();
			}
		}
	}

	public void OnRefreshReconnect()
	{
		m_currentDungeonPlayingManager?.RefreshWorldMapEntity();
	}

	public InstanceInfo GetDungeonInstanceInfo(int dungeonId)
	{
		return m_ServerInstanceInfoDict.GetValueOrDefault(dungeonId, null);
	}

	public bool IsDungeonFinished()
	{
		return m_IsDungeonFinished;
	}

	public void RecordDungeonFinish()
	{
		m_IsDungeonFinished = true;
	}

	public bool CheckIsInTeaching()
	{
		if (DungeonID == 0)
		{
			return false;
		}
		if (GetCurrentDungeonStatus() == CampaignStatusType.CstNone || GetCurrentDungeonStatus() == CampaignStatusType.CstQuit)
		{
			return false;
		}
		TDDungeon data = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(DungeonID);
		if (data == null)
		{
			return false;
		}
		return data.dungeonType == 100;
	}

	public bool CheckIsDungeonScene()
	{
		ProxyManager proxyCenter = AzurWorld.proxyCenter;
		if (proxyCenter != null)
		{
			if (proxyCenter.curWorldType != EWorldType.Dungeon)
			{
				return proxyCenter.curWorldType == EWorldType.MultiDungeon;
			}
			return true;
		}
		return false;
	}

	public bool CheckIsStaminaChestReceive()
	{
		int idToType = TDStaminaChestDropTable.GetIdToType(1, DungeonID);
		if (idToType == 0)
		{
			return false;
		}
		return AzurWorld.StaminaChestMgr.GetStaminaChestData((uint)idToType)?.GetIsShow() ?? false;
	}

	public bool CheckIsReward()
	{
		if (m_Reward == null || m_Reward.rewards == null)
		{
			return false;
		}
		return m_Reward.rewards.Count > 0;
	}

	public void ExitDungeon(bool isProactive)
	{
		if (isProactive)
		{
			TDTaskDungeonText data = TDBaseTable<TDTaskDungeonTextTable, TDTaskDungeonText, int>.GetData(DungeonID, showErrorTips: false);
			if (data != null)
			{
				PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
				pageCommonTipParams.txtContent = data.uiText.value;
				pageCommonTipParams.confirmCallback = ConfirmCallback;
				GameUtil.ShowCommonTip(pageCommonTipParams);
			}
			else if (CheckIsStaminaChestReceive())
			{
				PageCommonTipParams pageCommonTipParams2 = PoolManager.Instance.FastGet<PageCommonTipParams>();
				pageCommonTipParams2.txtContent = TDWordsTable.GetValue("notice_exit_dungeon");
				pageCommonTipParams2.confirmCallback = ConfirmCallback;
				GameUtil.ShowCommonTip(pageCommonTipParams2);
			}
			else
			{
				PageCommonTipParams pageCommonTipParams3 = PoolManager.Instance.FastGet<PageCommonTipParams>();
				pageCommonTipParams3.txtContent = TDWordsTable.GetValue("residual_code_dungeonmanager_02");
				pageCommonTipParams3.confirmCallback = ConfirmCallback;
				GameUtil.ShowCommonTip(pageCommonTipParams3);
			}
		}
		else
		{
			ReqExitDungeon();
		}
	}

	public void EscExitDungeon()
	{
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.EEscPauseWorld);
		TDTaskDungeonText data = TDBaseTable<TDTaskDungeonTextTable, TDTaskDungeonText, int>.GetData(DungeonID, showErrorTips: false);
		if (data != null)
		{
			PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
			pageCommonTipParams.txtContent = data.uiText.value;
			pageCommonTipParams.confirmCallback = ConfirmCallback;
			pageCommonTipParams.pageClosedCallback = OnEscTipClosed;
			GameUtil.ShowCommonTip(pageCommonTipParams);
		}
		else if (CheckIsStaminaChestReceive())
		{
			PageCommonTipParams pageCommonTipParams2 = PoolManager.Instance.FastGet<PageCommonTipParams>();
			pageCommonTipParams2.txtContent = TDWordsTable.GetValue("notice_exit_dungeon");
			pageCommonTipParams2.confirmCallback = ConfirmCallback;
			pageCommonTipParams2.pageClosedCallback = OnEscTipClosed;
			GameUtil.ShowCommonTip(pageCommonTipParams2);
		}
		else
		{
			PageCommonTipParams pageCommonTipParams3 = PoolManager.Instance.FastGet<PageCommonTipParams>();
			pageCommonTipParams3.txtContent = TDWordsTable.GetValue("residual_code_dungeonmanager_02");
			pageCommonTipParams3.confirmCallback = ConfirmCallback;
			pageCommonTipParams3.pageClosedCallback = OnEscTipClosed;
			GameUtil.ShowCommonTip(pageCommonTipParams3);
		}
	}

	private void OnEscTipClosed()
	{
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.EEscResumeWorld);
	}

	private void RewardCloseCallback()
	{
		ConfirmCallback();
	}

	private void ConfirmCallback()
	{
		if (!AzurWorld.playerMgr.myPlayerData.GetIsReviveStatus())
		{
			ReqExitDungeon();
		}
	}

	public void ReqExitDungeon(Action callback = null)
	{
		if (!m_IsReqExitDungeon && !m_IsReqReEnterDungeon)
		{
			m_IsDungeonFinished = true;
			m_IsReqExitDungeon = true;
			NetManager.SendMessage(CSProtoIDType.CSProtoCampaignQuit, null, (int errorCode, object msgData) =>
			{
				m_IsReqExitDungeon = false;
				AzurWorld.DungeonEntrustManager?.store?.ClearCurChallenge();
				callback?.Invoke();
			});
		}
	}

	public void ReqMultiCampaignRestart()
	{
		if (!m_IsReqExitDungeon && !m_IsReqReEnterDungeon)
		{
			m_IsReqReEnterDungeon = true;
			NetManager.SendMessage(CSProtoIDType.CSProtoMultiCampaignRestart, null, (int errorCode, object data) =>
			{
				m_IsReqReEnterDungeon = false;
			});
		}
	}

	public void ReqReEnterEntrust(int entrustId)
	{
		if (!m_IsReqExitDungeon && !m_IsReqReEnterDungeon)
		{
			m_IsReqReEnterDungeon = true;
			CSEnterEntrust cSEnterEntrust = ProtoFactory.Get<CSEnterEntrust>();
			cSEnterEntrust.entrustId = (uint)entrustId;
			NetManager.SendMessage(CSProtoIDType.CSProtoReEnterEntrust, cSEnterEntrust, (int errorCode, object msgData) =>
			{
				m_IsReqReEnterDungeon = false;
			});
		}
	}

	public void ReqRepeatEventReEnterLevel(int levelId)
	{
		if (!m_IsReqExitDungeon && !m_IsReqReEnterDungeon)
		{
			m_IsReqReEnterDungeon = true;
			GameActReDungeonStore store = StoreManager.GetStore<GameActReDungeonStore>();
			CSRepeatEventEnterLevelReq cSRepeatEventEnterLevelReq = ProtoFactory.Get<CSRepeatEventEnterLevelReq>();
			cSRepeatEventEnterLevelReq.activity = (uint)store.GetEventId();
			cSRepeatEventEnterLevelReq.chapter = (uint)store.GetChapterByLevelId(levelId);
			cSRepeatEventEnterLevelReq.level = (uint)levelId;
			cSRepeatEventEnterLevelReq.mode = (uint)store.GetLevelModel(levelId);
			NetManager.SendMessage(CSProtoIDType.CSProtoRepeatEventReEnterLevelReq, cSRepeatEventEnterLevelReq, (int errorCode, object msgData) =>
			{
				m_IsReqReEnterDungeon = false;
			});
		}
	}

	public void ReqEnterEntrust(int entrustId)
	{
		if (!m_IsReqExitDungeon && !m_IsReqReEnterDungeon)
		{
			m_IsReqReEnterDungeon = true;
			CSEnterEntrust cSEnterEntrust = ProtoFactory.Get<CSEnterEntrust>();
			cSEnterEntrust.entrustId = (uint)entrustId;
			NetManager.SendMessage(CSProtoIDType.CSProtoEnterEntrust, cSEnterEntrust, (int errorCode, object msgData) =>
			{
				m_IsReqReEnterDungeon = false;
			});
		}
	}

	public void ReqEnterLevelDungeon(int levelId)
	{
		if (!m_IsReqExitDungeon && !m_IsReqReEnterDungeon)
		{
			m_IsReqReEnterDungeon = true;
			GameActReDungeonStore store = StoreManager.GetStore<GameActReDungeonStore>();
			store.SetCurChallenge(levelId);
			CSRepeatEventEnterLevelReq cSRepeatEventEnterLevelReq = ProtoFactory.Get<CSRepeatEventEnterLevelReq>();
			cSRepeatEventEnterLevelReq.activity = (uint)store.GetEventId();
			cSRepeatEventEnterLevelReq.chapter = (uint)store.GetChapterByLevelId(levelId);
			cSRepeatEventEnterLevelReq.level = (uint)levelId;
			cSRepeatEventEnterLevelReq.mode = (uint)store.GetLevelModel(levelId);
			NetManager.SendMessage(CSProtoIDType.CSProtoRepeatEventEnterLevelReq, cSRepeatEventEnterLevelReq, (int errorCode, object msgData) =>
			{
				m_IsReqReEnterDungeon = false;
			});
		}
	}

	public void CreateDungeon(int groupId, int difficulty, Action callback = null)
	{
		CSCampaignStart cSCampaignStart = ProtoFactory.Get<CSCampaignStart>();
		cSCampaignStart.groupId = (uint)groupId;
		cSCampaignStart.difficulty = (uint)difficulty;
		NetManager.SendMessage(CSProtoIDType.CSProtoCampaignCreate, cSCampaignStart, (int code, object data) =>
		{
			if (code == 0)
			{
				callback?.Invoke();
			}
		});
	}

	public void LeaveBattle()
	{
		m_currentDungeonPlayingManager?.GetDungeonPlaying()?.LeaveBattle();
		BattleManager.relationGraph.ClearRelationGraph();
		BattleManager.relationGraph.MarkDirtyIsInBattleRelation();
	}
}
