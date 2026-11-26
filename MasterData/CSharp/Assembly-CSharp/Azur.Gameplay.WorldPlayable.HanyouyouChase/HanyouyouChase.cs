using System;
using System.Collections.Generic;
using System.Linq;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.ScreenUI;
using Azur.Gameplay.WorldPlayable.FlightChase;
using Gameplay.Modules.BigWorld.Core.Enum;
using Gameplay.Tools.RailEditor;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;
using Lens.Gameplay.Story.OnLookTimeline;
using Protocal.Cs;
using Runtime.Collision;
using UnityEngine;
using YooAsset;

namespace Azur.Gameplay.WorldPlayable.HanyouyouChase;

public class HanyouyouChase : IPlayableModule, IClass
{
	public enum EState
	{
		None,
		WaitFlee,
		Chasing,
		Success,
		Fail,
		FailurePending,
		Skipped
	}

	private enum ENpcBevTreeState
	{
		None,
		NewPathWaypoint,
		NewPathWaypoint2
	}

	private enum ENpcRailFlightSource
	{
		None,
		Npc,
		Player
	}

	private PlayableUnit m_PlayableUnit;

	private HanyouyouChaseInitData m_InitData;

	private HanyouyouChaseConfig m_PreloadConfig;

	private EState m_State;

	private bool m_IsInRange;

	private PlayableObjectBase m_Npc;

	private EnemyGroupInstanceComponent m_NpcEnemyGroupComp;

	private bool m_NpcNeedsBornTransformReset;

	private PlayableObjectBase m_EndTrigger;

	private List<PlayableObjectBase> m_PathEventTriggers;

	private bool[] m_EventFired;

	private bool m_Performing;

	private bool m_InGrace;

	private float m_PendingGraceTime;

	private int m_FleeDelayVersion;

	private int m_GraceVersion;

	private bool m_RestartPending;

	private bool m_RestartTransferCompleted;

	private bool m_TriggerCallbacksRegistered;

	private Dictionary<WorldUnitInstanceComponent, Action<ICollisionProbe>> m_CollisionDelegateCache;

	private RailConfig m_RailConfig;

	private int m_RailGroupId;

	private AssetOperation m_RailConfigLoadOperation;

	private bool m_RailConfigLoading;

	private int m_RailConfigLoadVersion;

	private int m_RailUpdateTimerId;

	private bool m_RailFlying;

	private bool m_NpcRailPending;

	private int m_NpcRailFlownEventIndex = -1;

	private int m_PlayerRailIndex = 1;

	private int m_PlayerMountedRailId = 1;

	private EPlayerFlightMode m_ActiveFlightMode;

	private int m_PlayerRailUpdateTimerId;

	private bool m_PlayerRailFlying;

	private WaypointAirFlightHelper m_WaypointFlight;

	private bool m_HasRiddenLocalMount;

	private bool m_PlayerMountedRailStarting;

	private int m_PlayerMountedRailVersion;

	private bool m_DebugPlayerMountedRailPending;

	private bool m_PlayerMountedRailPending;

	private int m_PlayerFlightDelayTimerId;

	private float m_PlayerFlightDelay;

	private OnLookTimelineHandle m_OnLookHandle;

	private int m_OnLookCheckTimerId;

	private float m_OnLookCheckElapsed;

	private const float ONLOOK_CHECK_TIMEOUT = 60f;

	private int m_PendingOverridePathId;

	private int m_PendingOverridePathPosIndex;

	private ENpcRailFlightSource m_RailFlightSource;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public bool isUnique => true;

	PlayableUnit IPlayableModule.playableUnit
	{
		get
		{
			return m_PlayableUnit;
		}
		set
		{
			m_PlayableUnit = value;
		}
	}

	public bool initialized { get; private set; }

	private bool CanProcessChaseInput
	{
		get
		{
			if (initialized && !m_RestartPending)
			{
				if (m_State != EState.None && m_State != EState.WaitFlee)
				{
					return m_State == EState.Chasing;
				}
				return true;
			}
			return false;
		}
	}

	private event Action<IPlayableModule> m_OnStartEvent;

	private event Action<IPlayableModule, bool> m_OnStopEvent;

	public void OnReset()
	{
		m_RestartPending = false;
		m_RestartTransferCompleted = false;
		UnregisterCollisionTriggerCallbacks();
		ApplyNpcBevTreeState(ENpcBevTreeState.None);
		OperateNpcBevTree(GraphOwnerOperateData.OperateType.Pause);
		m_Npc?.UnregisterInstanceCreateCallback(OnNpcCreated);
		UnRegisterEvent();
		ResetChaseState();
		m_OnStartEvent = null;
		m_OnStopEvent = null;
		m_InitData = default;
		m_PreloadConfig = null;
		m_PlayableUnit = null;
		initialized = false;
		m_State = EState.None;
		m_Npc = null;
		m_NpcEnemyGroupComp = null;
		m_NpcNeedsBornTransformReset = false;
		m_EndTrigger = null;
		m_PathEventTriggers = null;
		m_EventFired = null;
		m_PlayerRailIndex = 1;
		m_PlayerMountedRailId = 1;
		m_ActiveFlightMode = EPlayerFlightMode.Rail;
		m_CollisionDelegateCache?.Clear();
		m_HasRiddenLocalMount = false;
	}

	public void OnCreate()
	{
	}

	private void StopTimer(ref int timerId)
	{
		if (timerId != 0)
		{
			TimerMgr.instance.Stop(timerId);
			timerId = 0;
		}
	}

	private void ResetChaseState(bool keepNpcRunning = false)
	{
		m_IsInRange = false;
		m_Performing = false;
		m_InGrace = false;
		m_PendingGraceTime = 0f;
		m_PendingOverridePathId = 0;
		m_PendingOverridePathPosIndex = 0;
		m_FleeDelayVersion++;
		m_GraceVersion++;
		if (m_EventFired != null)
		{
			Array.Clear(m_EventFired, 0, m_EventFired.Length);
		}
		CleanupRail(keepNpcRunning);
		CleanupOnLook();
		UnsubscribeNpcEnemyCreated();
	}

	public EState GetState()
	{
		return m_State;
	}

	public void Preload(HanyouyouChaseConfig config)
	{
		if (!initialized && config != null && m_PlayableUnit != null)
		{
			m_PreloadConfig = config;
			if (!string.IsNullOrEmpty(config.npcTag) && m_PlayableUnit.TryGetFirstPlayableObject(config.npcTag, out m_Npc) && m_Npc != null)
			{
				m_Npc.SetVisible(visible: false, EEntityHideSource.PlayableBusinessLogic);
				m_Npc.RegisterInstanceCreateCallback(OnNpcCreated, invokeCallbackIfCreated: true);
				m_Npc.CreateInstance();
			}
		}
	}

	public void Initialize(HanyouyouChaseInitData initData)
	{
		if (!initialized && m_State != EState.Skipped && initData.config != null)
		{
			m_InitData = initData;
			if (ResolveObjects())
			{
				initialized = true;
				m_NpcNeedsBornTransformReset = true;
				TryResetNpcToBornTransform();
				m_Npc.SetVisible(visible: true, EEntityHideSource.PlayableBusinessLogic);
				ShowNpcHeadTip();
				m_PreloadConfig = null;
				RegisterEvent();
				m_InitData.OnStartPlay?.Invoke();
				m_OnStartEvent?.Invoke(this);
				StartInternal();
			}
		}
	}

	private bool ResolveObjects()
	{
		HanyouyouChaseConfig config = m_InitData.config;
		if (!string.IsNullOrEmpty(config.npcTag))
		{
			m_PlayableUnit.TryGetFirstPlayableObject(config.npcTag, out m_Npc);
		}
		if (m_Npc == null)
		{
			return false;
		}
		if (!TryGetTriggerObject(config.endTriggerTag, out m_EndTrigger))
		{
			return false;
		}
		LogEndTriggerState("解析结束区域");
		if (config.pathEvents != null && config.pathEvents.Count > 0)
		{
			m_PathEventTriggers = new List<PlayableObjectBase>(config.pathEvents.Count);
			m_EventFired = new bool[config.pathEvents.Count];
			foreach (ChasePathEventConfig pathEvent in config.pathEvents)
			{
				PlayableObjectBase target = null;
				if (!string.IsNullOrEmpty(pathEvent.triggerTag))
				{
					m_PlayableUnit.TryGetFirstPlayableObject(pathEvent.triggerTag, out target);
				}
				if (target == null)
				{
					string.IsNullOrEmpty(pathEvent.triggerTag);
				}
				m_PathEventTriggers.Add(target);
			}
		}
		RegisterCollisionTriggerCallbacks();
		m_Npc.RegisterInstanceCreateCallback(OnNpcCreated, invokeCallbackIfCreated: true);
		return true;
	}

	private void RegisterEvent()
	{
		AzurWorld.PlayableUnitMgr.RegisterEvent(EPlayableEvent.OnFleeseChasingInRange, OnNpcInRange);
		AzurWorld.PlayableUnitMgr.RegisterEvent(EPlayableEvent.OnFleeseChasingOutRange, OnNpcOutRange);
		AzurWorld.PlayableUnitMgr.RegisterEvent(EPlayableEvent.OnFleeseChasingFaraway, OnNpcFaraway);
		AzurWorld.PlayableUnitMgr.RegisterEvent(EPlayableEvent.OnFleeseChasingOutHintRange, OnNpcOutHintRange);
	}

	private void UnRegisterEvent()
	{
		AzurWorld.PlayableUnitMgr.UnregisterEvent(EPlayableEvent.OnFleeseChasingInRange, OnNpcInRange);
		AzurWorld.PlayableUnitMgr.UnregisterEvent(EPlayableEvent.OnFleeseChasingOutRange, OnNpcOutRange);
		AzurWorld.PlayableUnitMgr.UnregisterEvent(EPlayableEvent.OnFleeseChasingFaraway, OnNpcFaraway);
		AzurWorld.PlayableUnitMgr.UnregisterEvent(EPlayableEvent.OnFleeseChasingOutHintRange, OnNpcOutHintRange);
	}

	private void StartInternal()
	{
		if (m_State != EState.None)
		{
			return;
		}
		SetState(EState.WaitFlee);
		if (m_NpcEnemyGroupComp != null && TryGetNpcEntityHandle(out var _))
		{
			SyncNpcBevTreeAfterCreated();
		}
		m_IsInRange = true;
		if (!(m_InitData.config.fleeDelay > 0f))
		{
			return;
		}
		int expectedVersion = ++m_FleeDelayVersion;
		AzurWorld.Instance.worldTimer.Once((float dt) =>
		{
			if (m_FleeDelayVersion == expectedVersion && m_State == EState.WaitFlee)
			{
				StartFleeInternal();
			}
		}, m_InitData.config.fleeDelay);
	}

	public void StartFlee()
	{
		StartFleeInternal();
	}

	private void StartFleeInternal()
	{
		if (m_State == EState.WaitFlee && !m_RestartPending)
		{
			m_NpcNeedsBornTransformReset = true;
			TryResetNpcToBornTransform();
			m_IsInRange = false;
			ApplyNpcBevTreeState(ENpcBevTreeState.NewPathWaypoint);
			OperateNpcBevTree(GraphOwnerOperateData.OperateType.Start);
			SetState(EState.Chasing);
		}
	}

	private void SetState(EState state)
	{
		if (m_State == state)
		{
			return;
		}
		_ = m_State;
		m_State = state;
		switch (state)
		{
		case EState.WaitFlee:
			if (m_RestartPending)
			{
				break;
			}
			m_Npc.CreateInstance();
			LogEndTriggerState("WaitFlee创建前");
			m_EndTrigger.CreateInstance();
			LogEndTriggerState("WaitFlee创建后");
			if (m_PathEventTriggers == null)
			{
				break;
			}
			{
				foreach (PlayableObjectBase pathEventTrigger in m_PathEventTriggers)
				{
					pathEventTrigger?.CreateInstance();
				}
				break;
			}
		case EState.Chasing:
			m_IsInRange = true;
			m_InitData.OnFleeStart?.Invoke();
			break;
		case EState.Success:
			m_InitData.OnSuccess?.Invoke();
			m_OnStopEvent?.Invoke(this, arg2: true);
			break;
		case EState.Fail:
			m_OnStopEvent?.Invoke(this, arg2: true);
			break;
		}
	}

	private void HandleFailure()
	{
		if (m_State == EState.Chasing && !m_RestartPending)
		{
			SetState(EState.FailurePending);
			UnregisterCollisionTriggerCallbacks();
			ResetChaseState(keepNpcRunning: true);
			AzurWorld.ChallengeMgr.ShowChallengeSettle(suc: false);
			m_InitData.OnFail?.Invoke();
		}
	}

	private void OnNpcInRange(EPlayableEvent id, VarList args)
	{
		if (m_State == EState.Chasing && !m_Performing)
		{
			m_IsInRange = true;
		}
	}

	private void OnNpcOutRange(EPlayableEvent id, VarList args)
	{
		if (m_State == EState.Chasing && !m_Performing)
		{
			m_IsInRange = false;
		}
	}

	private void OnNpcOutHintRange(EPlayableEvent id, VarList args)
	{
		if (m_State == EState.Chasing && !m_Performing)
		{
			WorldAdapter.ShowFlyMsg(m_InitData.config.hintText, isWordsKey: false, null, m_InitData.config.hintTime);
		}
	}

	private void OnNpcFaraway(EPlayableEvent id, VarList args)
	{
		if (m_State == EState.Chasing && !m_Performing && !m_InGrace && !m_PlayerRailFlying && m_PlayerFlightDelayTimerId == 0 && !m_PlayerMountedRailPending && !m_PlayerMountedRailStarting)
		{
			HandleFailure();
		}
	}

	private void HandlePathEvent(int eventIndex, ChasePathEventConfig pathEvent)
	{
		if ((pathEvent.oneShot && m_EventFired[eventIndex]) || (pathEvent.onlyWhenChasing && m_State != EState.Chasing))
		{
			return;
		}
		m_EventFired[eventIndex] = true;
		_ = pathEvent.npcFlight;
		ChasePlayerFlightConfig playerFlight = pathEvent.playerFlight;
		ChasePerformConfig perform = pathEvent.perform;
		ChaseNavOverrideConfig navOverride = pathEvent.navOverride;
		if (playerFlight != null)
		{
			m_PlayerRailIndex = playerFlight.playerRailIndex;
			m_PlayerMountedRailId = playerFlight.playerMountedRailId;
			m_ActiveFlightMode = playerFlight.playerFlightMode;
			m_PlayerFlightDelay = playerFlight.playerFlightDelay;
		}
		bool flag = navOverride != null && navOverride.overridePathId > 0;
		bool flag2 = perform?.pauseJudgeDuringPerform ?? false;
		if (flag2)
		{
			m_Performing = true;
			m_PendingGraceTime = perform.resumeGraceTime;
			if (flag)
			{
				_ = m_PendingOverridePathId;
				_ = 0;
				m_PendingOverridePathId = navOverride.overridePathId;
				m_PendingOverridePathPosIndex = navOverride.overridePathPosIndex;
			}
		}
		else if (flag)
		{
			ApplyNpcNavOverride(navOverride.overridePathId, navOverride.overridePathPosIndex);
		}
		if (perform != null && perform.performType == EChasePerformType.OnLookTimeline && perform.onLookTimelineId > 0)
		{
			OnLookTimelineHandle onLookTimelineHandle = AzurWorld.OnLookTimelineMgr.Play(perform.onLookTimelineId);
			if (flag2 && onLookTimelineHandle != null)
			{
				m_OnLookHandle = onLookTimelineHandle;
				m_OnLookCheckElapsed = 0f;
				StopTimer(ref m_OnLookCheckTimerId);
				m_OnLookCheckTimerId = TimerMgr.instance.Repeat(CheckOnLookFinished, 0f);
			}
			else if (flag2)
			{
				EndPerform();
			}
		}
		m_InitData.OnPathEvent?.Invoke(pathEvent.eventKey);
		if (pathEvent.destroyTriggersOnFire != null && pathEvent.destroyTriggersOnFire.Count > 0)
		{
			DestroyRelatedTriggers(pathEvent.destroyTriggersOnFire);
		}
	}

	public void TriggerPathEvent(string triggerTag)
	{
		if (!CanProcessChaseInput || string.IsNullOrEmpty(triggerTag))
		{
			return;
		}
		List<ChasePathEventConfig> pathEvents = m_InitData.config.pathEvents;
		if (pathEvents == null)
		{
			return;
		}
		for (int i = 0; i < pathEvents.Count; i++)
		{
			ChasePathEventConfig chasePathEventConfig = pathEvents.get_Item(i);
			if (chasePathEventConfig.triggerType == EChasePathEventTriggerType.External && !(chasePathEventConfig.triggerTag != triggerTag))
			{
				HandlePathEvent(i, chasePathEventConfig);
				ChaseNpcFlightConfig npcFlight = chasePathEventConfig.npcFlight;
				if (npcFlight != null && npcFlight.railGroupId > 0)
				{
					StartNpcRailFlight(i);
				}
				break;
			}
		}
	}

	public void EndPerform()
	{
		if (!CanProcessChaseInput || !m_Performing)
		{
			return;
		}
		m_Performing = false;
		if (m_PendingGraceTime > 0f)
		{
			m_InGrace = true;
			int expectedGrace = ++m_GraceVersion;
			AzurWorld.Instance.worldTimer.Once((float dt) =>
			{
				if (m_GraceVersion == expectedGrace)
				{
					m_InGrace = false;
				}
			}, m_PendingGraceTime);
		}
		if (m_PendingOverridePathId > 0)
		{
			ApplyNpcNavOverride(m_PendingOverridePathId, m_PendingOverridePathPosIndex);
			m_PendingOverridePathId = 0;
			m_PendingOverridePathPosIndex = 0;
		}
		StartNpcRailFlight();
	}

	private void CheckOnLookFinished(float deltaTime)
	{
		if (m_OnLookHandle == null)
		{
			StopOnLookCheck();
			return;
		}
		m_OnLookCheckElapsed += deltaTime;
		if (m_OnLookCheckElapsed > 60f)
		{
			StopOnLookCheck();
			OnOnLookFinished();
		}
		else if (m_OnLookHandle.State == EOnLookTimelineState.Released || m_OnLookHandle.State == EOnLookTimelineState.Stopped)
		{
			StopOnLookCheck();
			OnOnLookFinished();
		}
		else if (m_OnLookHandle.Director != null && m_OnLookHandle.Director.duration > 0.0 && m_OnLookHandle.Director.time >= m_OnLookHandle.Director.duration - 0.001)
		{
			StopOnLookCheck();
			OnOnLookFinished();
		}
	}

	private void StopOnLookCheck()
	{
		StopTimer(ref m_OnLookCheckTimerId);
		m_OnLookHandle = null;
		m_OnLookCheckElapsed = 0f;
	}

	private void OnOnLookFinished()
	{
		EndPerform();
	}

	private void ApplyNpcNavOverride(int pathId, int pathPosIndex)
	{
		if (TryGetNpcEntityHandle(out var entityHandle))
		{
			HeroEntity entity = entityHandle.GetEntity<HeroEntity>();
			if (entity != null)
			{
				OverrideParamsData overrideParamsData = ClassManager.Get<OverrideParamsData>();
				overrideParamsData.intOverrideParamDict.set_Item("pathPosIndex", pathPosIndex);
				overrideParamsData.intOverrideParamDict.set_Item("state", 1);
				entity.Transmit(ETransmitType.OverrideBevTreeParams, overrideParamsData);
				ClassManager.Free(overrideParamsData);
			}
		}
	}

	private void ApplyNpcBevTreeState(ENpcBevTreeState state)
	{
		if (TryGetNpcEntityHandle(out var entityHandle))
		{
			HeroEntity entity = entityHandle.GetEntity<HeroEntity>();
			if (entity != null)
			{
				OverrideParamsData overrideParamsData = ClassManager.Get<OverrideParamsData>();
				overrideParamsData.intOverrideParamDict.set_Item("state", (int)state);
				overrideParamsData.boolOverrideParamDict.set_Item("endPatrol", false);
				entity.Transmit(ETransmitType.OverrideBevTreeParams, overrideParamsData);
				ClassManager.Free(overrideParamsData);
			}
		}
	}

	private void CleanupOnLook()
	{
		OnLookTimelineHandle onLookHandle = m_OnLookHandle;
		StopOnLookCheck();
		if (onLookHandle != null)
		{
			AzurWorld.OnLookTimelineMgr.ReleaseOnLookTimeline(onLookHandle);
		}
	}

	private void StartNpcRailFlight(int eventIndex = -1)
	{
		if (!initialized || m_RailFlying || m_NpcRailPending)
		{
			return;
		}
		if (m_RailConfigLoading)
		{
			m_NpcRailPending = true;
			return;
		}
		ChaseNpcFlightConfig chaseNpcFlightConfig = FindNpcFlightConfig(eventIndex);
		if (chaseNpcFlightConfig != null && chaseNpcFlightConfig.railGroupId > 0)
		{
			m_NpcRailFlownEventIndex = eventIndex;
			ChasePlayerFlightConfig chasePlayerFlightConfig = FindPlayerFlightConfig(eventIndex);
			if (chasePlayerFlightConfig != null)
			{
				m_PlayerRailIndex = chasePlayerFlightConfig.playerRailIndex;
				m_PlayerMountedRailId = chasePlayerFlightConfig.playerMountedRailId;
				m_ActiveFlightMode = chasePlayerFlightConfig.playerFlightMode;
				m_PlayerFlightDelay = chasePlayerFlightConfig.playerFlightDelay;
			}
			if (m_RailConfig != null && m_RailGroupId == chaseNpcFlightConfig.railGroupId)
			{
				ApplyNpcBevTreeState(ENpcBevTreeState.None);
				m_RailFlying = true;
				TransmitTravelStartToNpcEntity();
			}
			else
			{
				StartRailFlight(chaseNpcFlightConfig.railGroupId);
			}
		}
	}

	private ChaseNpcFlightConfig FindNpcFlightConfig(int eventIndex)
	{
		if (m_InitData.config?.pathEvents == null)
		{
			return null;
		}
		if (eventIndex >= 0)
		{
			if (eventIndex >= m_InitData.config.pathEvents.Count)
			{
				return null;
			}
			return m_InitData.config.pathEvents.get_Item(eventIndex).npcFlight;
		}
		if (m_EventFired == null)
		{
			return null;
		}
		for (int num = m_InitData.config.pathEvents.Count - 1; num >= 0; num--)
		{
			if (m_EventFired[num] && num != m_NpcRailFlownEventIndex)
			{
				ChaseNpcFlightConfig npcFlight = m_InitData.config.pathEvents.get_Item(num).npcFlight;
				if (npcFlight != null && npcFlight.railGroupId > 0)
				{
					return npcFlight;
				}
			}
		}
		return null;
	}

	private ChasePlayerFlightConfig FindPlayerFlightConfig(int eventIndex)
	{
		if (m_InitData.config?.pathEvents == null)
		{
			return null;
		}
		if (eventIndex >= 0)
		{
			if (eventIndex >= m_InitData.config.pathEvents.Count)
			{
				return null;
			}
			return m_InitData.config.pathEvents.get_Item(eventIndex).playerFlight;
		}
		if (m_EventFired == null)
		{
			return null;
		}
		for (int num = m_InitData.config.pathEvents.Count - 1; num >= 0; num--)
		{
			if (m_EventFired[num] && m_InitData.config.pathEvents.get_Item(num).playerFlight != null)
			{
				return m_InitData.config.pathEvents.get_Item(num).playerFlight;
			}
		}
		return null;
	}

	private void StartRailFlight(int railGroupId = 180031, ENpcRailFlightSource source = ENpcRailFlightSource.Npc)
	{
		if (!m_RailFlying && TryGetNpcEntityHandle(out var entityHandle))
		{
			if (railGroupId == 0)
			{
				railGroupId = 180031;
			}
			m_RailFlightSource = source;
			if (source == ENpcRailFlightSource.Npc)
			{
				ApplyNpcBevTreeState(ENpcBevTreeState.None);
			}
			string railConfigAssetPath = RailRuntimeUtil.GetRailConfigAssetPath(railGroupId);
			m_RailGroupId = railGroupId;
			m_RailConfigLoading = true;
			int requestVersion = ++m_RailConfigLoadVersion;
			AssetOperation railConfigLoadOperation = AssetManager.Instance.LoadAssetAsync<RailConfig>(railConfigAssetPath, EAssetOperationModule.World, (AssetOperation op) =>
			{
				OnRailConfigLoaded(op, entityHandle, requestVersion);
			}, LoadPriority.High);
			if (m_RailConfigLoadOperation.IsValid)
			{
				m_RailConfigLoadOperation.Dispose();
			}
			m_RailConfigLoadOperation = railConfigLoadOperation;
		}
	}

	private void OnRailConfigLoaded(AssetOperation operation, EntityHandle entityHandle, int requestVersion)
	{
		if (requestVersion != m_RailConfigLoadVersion)
		{
			return;
		}
		m_RailConfigLoading = false;
		if (!initialized)
		{
			m_DebugPlayerMountedRailPending = false;
			m_PlayerMountedRailPending = false;
			m_NpcRailPending = false;
			m_RailFlightSource = ENpcRailFlightSource.None;
			return;
		}
		if (operation.Success)
		{
			RailConfig asset = operation.GetAsset<RailConfig>();
			if ((object)asset != null)
			{
				m_RailConfig = asset;
				List<Rail> list = m_RailConfig.railGroups?.rails;
				if (list == null || list.Count == 0)
				{
					MJLog.LogError("【寒悠悠追逐】轨道配置中无轨道数据", ELogModule.Playable);
					m_RailGroupId = 0;
					m_RailFlightSource = ENpcRailFlightSource.None;
					m_DebugPlayerMountedRailPending = false;
					m_PlayerMountedRailPending = false;
					m_NpcRailPending = false;
					ApplyNpcBevTreeState(ENpcBevTreeState.NewPathWaypoint);
					return;
				}
				if (m_RailFlightSource == ENpcRailFlightSource.Npc)
				{
					m_NpcRailPending = false;
					m_RailFlying = true;
					TransmitTravelStartToNpcEntity();
				}
				else if (m_NpcRailPending)
				{
					m_NpcRailPending = false;
					m_RailFlying = true;
					TransmitTravelStartToNpcEntity();
				}
				else
				{
					RestoreNpcBevTreeAfterPlayerRailLoad();
				}
				m_RailFlightSource = ENpcRailFlightSource.None;
				if (m_PlayerMountedRailPending)
				{
					m_PlayerMountedRailPending = false;
					StartPlayerMountedRailFlight();
				}
				else if (m_DebugPlayerMountedRailPending)
				{
					m_DebugPlayerMountedRailPending = false;
					StartPlayerMountedRailFlight();
				}
				return;
			}
		}
		MJLog.LogError("【寒悠悠追逐】加载轨道配置失败", ELogModule.Playable);
		m_RailGroupId = 0;
		m_RailFlightSource = ENpcRailFlightSource.None;
		m_DebugPlayerMountedRailPending = false;
		m_PlayerMountedRailPending = false;
		m_NpcRailPending = false;
		ApplyNpcBevTreeState(ENpcBevTreeState.NewPathWaypoint);
	}

	private void RestoreNpcBevTreeAfterPlayerRailLoad()
	{
		if (m_State == EState.Chasing && !m_Performing && !m_RestartPending && !m_RailFlying)
		{
			ApplyNpcBevTreeState(ENpcBevTreeState.NewPathWaypoint);
			if (m_PendingOverridePathId > 0)
			{
				ApplyNpcNavOverride(m_PendingOverridePathId, m_PendingOverridePathPosIndex);
				m_PendingOverridePathId = 0;
				m_PendingOverridePathPosIndex = 0;
			}
		}
	}

	private void OnNpcRailCompleted(int railId)
	{
		if (m_RailFlying)
		{
			ApplyNpcBevTreeState(ENpcBevTreeState.NewPathWaypoint2);
			StopRailFlight();
		}
	}

	private void StopRailFlight()
	{
		if (m_RailFlying)
		{
			m_RailFlying = false;
			if (TryGetNpcEntityHandle(out var entityHandle))
			{
				entityHandle.entity.Transmit(ETransmitType.FleeseNpcChasingFinish, null);
			}
		}
	}

	private void CleanupRail(bool keepNpcRunning = false)
	{
		StopPlayerRailFlight(suppressCallback: true);
		StopTimer(ref m_PlayerFlightDelayTimerId);
		m_WaypointFlight?.Dispose();
		m_WaypointFlight = null;
		m_DebugPlayerMountedRailPending = false;
		m_PlayerMountedRailPending = false;
		m_PlayerRailIndex = 1;
		m_PlayerMountedRailId = 1;
		m_ActiveFlightMode = EPlayerFlightMode.Rail;
		m_PlayerFlightDelay = 0f;
		if (!keepNpcRunning)
		{
			m_RailConfigLoadVersion++;
			StopRailFlight();
			m_RailConfigLoading = false;
			m_NpcRailPending = false;
			m_NpcRailFlownEventIndex = -1;
			m_RailFlightSource = ENpcRailFlightSource.None;
			if (m_RailConfigLoadOperation.IsValid)
			{
				m_RailConfigLoadOperation.Dispose();
			}
			m_RailConfigLoadOperation = default;
			m_RailConfig = null;
			m_RailGroupId = 0;
		}
	}

	public void OnQteSuccess()
	{
		if (CanProcessChaseInput)
		{
			StartPlayerRailFlight();
		}
	}

	public void OnQteFail()
	{
		if (CanProcessChaseInput)
		{
			ResumeNpcRailFlight();
		}
	}

	private void ResumeNpcRailFlight()
	{
		if (m_RailFlying && m_RailUpdateTimerId == 0)
		{
			EnemyUnit enemyUnitByEnemyIndex = m_NpcEnemyGroupComp.enemyGroup.GetEnemyUnitByEnemyIndex(0);
			if (enemyUnitByEnemyIndex?.Entity != null)
			{
				ResumeRailMove(enemyUnitByEnemyIndex.Entity);
			}
		}
	}

	private void StartPlayerRailFlight()
	{
		if (m_PlayerFlightDelay > 0f)
		{
			float playerFlightDelay = m_PlayerFlightDelay;
			m_PlayerFlightDelay = 0f;
			StopTimer(ref m_PlayerFlightDelayTimerId);
			m_PlayerFlightDelayTimerId = TimerMgr.instance.Once((float _) =>
			{
				StartPlayerRailFlightInternal();
			}, playerFlightDelay);
		}
		else
		{
			StartPlayerRailFlightInternal();
		}
	}

	private void StartPlayerRailFlightInternal()
	{
		m_PlayerFlightDelayTimerId = 0;
		if (!CanProcessChaseInput)
		{
			return;
		}
		if (m_ActiveFlightMode == EPlayerFlightMode.Waypoint)
		{
			StartPlayerWaypointFlight();
			ResumeNpcRailFlight();
			return;
		}
		if (m_ActiveFlightMode == EPlayerFlightMode.MountedRail)
		{
			StartPlayerMountedRailFlight();
			return;
		}
		if (m_PlayerRailFlying || m_RailConfig == null)
		{
			ResumeNpcRailFlight();
			return;
		}
		List<Rail> list = m_RailConfig.railGroups?.rails;
		if (list == null || list.Count == 0)
		{
			MJLog.LogError("【寒悠悠追逐】玩家轨道飞行启动失败,无轨道数据", ELogModule.Playable);
			ResumeNpcRailFlight();
			return;
		}
		Mathf.Clamp(m_PlayerRailIndex, 0, list.Count - 1);
		_ = m_PlayerRailIndex;
		EntityHandle playerEntityHandle = GetPlayerEntityHandle();
		if (playerEntityHandle.entity == null || playerEntityHandle.entity.transform == null)
		{
			ResumeNpcRailFlight();
			return;
		}
		m_PlayerRailFlying = true;
		ResumeNpcRailFlight();
	}

	private void OnPlayerRailCompleted(int railId)
	{
		StopPlayerRailFlight();
	}

	private void StartPlayerMountedRailFlight()
	{
		if (m_PlayerRailFlying || m_PlayerMountedRailStarting || m_HasRiddenLocalMount)
		{
			ResumeNpcRailFlight();
			return;
		}
		ChasePlayerFlightConfig chasePlayerFlightConfig = GetActivePathEvent()?.playerFlight;
		if (m_RailConfig?.railGroups?.rails == null || chasePlayerFlightConfig == null || m_RailGroupId != chasePlayerFlightConfig.playerRailGroupId)
		{
			if (chasePlayerFlightConfig == null || chasePlayerFlightConfig.playerRailGroupId <= 0)
			{
				MJLog.LogError("【寒悠悠追逐】玩家坐骑轨道飞行启动失败,轨道配置未加载且路径事件无效", ELogModule.Playable);
				ResumeNpcRailFlight();
				return;
			}
			if (m_RailConfig?.railGroups?.rails != null)
			{
				_ = m_RailGroupId;
				_ = chasePlayerFlightConfig.playerRailGroupId;
			}
			m_PlayerMountedRailPending = true;
			if (!m_RailConfigLoading)
			{
				StartRailFlight(chasePlayerFlightConfig.playerRailGroupId, ENpcRailFlightSource.Player);
			}
			return;
		}
		if (chasePlayerFlightConfig == null)
		{
			MJLog.LogError("【寒悠悠追逐】玩家坐骑轨道飞行启动失败,路径事件无效", ELogModule.Playable);
			ResumeNpcRailFlight();
			return;
		}
		if (chasePlayerFlightConfig.playerMountId <= 0)
		{
			MJLog.LogError("【寒悠悠追逐】玩家坐骑轨道飞行启动失败,临时坐骑ID无效:{0}", chasePlayerFlightConfig.playerMountId, ELogModule.Playable);
			ResumeNpcRailFlight();
			return;
		}
		if (TDBaseTable<TDPetTable, TDPet, int>.GetData(chasePlayerFlightConfig.playerMountId) == null)
		{
			MJLog.LogError("【寒悠悠追逐】玩家坐骑轨道飞行启动失败,找不到坐骑配置:{0}", chasePlayerFlightConfig.playerMountId, ELogModule.Playable);
			ResumeNpcRailFlight();
			return;
		}
		if (!m_RailConfig.railGroups.rails.Any((Rail rail) => rail.ID == m_PlayerMountedRailId))
		{
			MJLog.LogError("【寒悠悠追逐】玩家坐骑轨道飞行启动失败,找不到轨道ID:{0}", m_PlayerMountedRailId, ELogModule.Playable);
			ResumeNpcRailFlight();
			return;
		}
		EMountRideState rideState = AzurWorld.playerMgr.myPlayerData.mountData.rideState;
		if (AzurWorld.mountMgr.IsLocalMount || (rideState != EMountRideState.Idle && rideState != EMountRideState.Riding))
		{
			ResumeNpcRailFlight();
			return;
		}
		m_PlayerMountedRailStarting = true;
		m_HasRiddenLocalMount = true;
		int expectedVersion = ++m_PlayerMountedRailVersion;
		AzurWorld.mountMgr.RideLocalMount(chasePlayerFlightConfig.playerMountId, isForce: true, () =>
		{
			OnPlayerMountedRailReady(expectedVersion);
		}, WorldMapPlayerMountStatusType.WmpmstFly, EPetCreateType.FlightChase);
	}

	private void OnPlayerMountedRailReady(int expectedVersion)
	{
		if (expectedVersion != m_PlayerMountedRailVersion)
		{
			return;
		}
		if (!CanProcessChaseInput || m_ActiveFlightMode != EPlayerFlightMode.MountedRail)
		{
			StopPlayerMountedRailFlight();
			return;
		}
		m_PlayerMountedRailStarting = false;
		if (!TryGetMountPetEntity(out var petEntity))
		{
			MJLog.LogError("【寒悠悠追逐】玩家坐骑轨道飞行启动失败,上坐骑后找不到主控坐骑实体", ELogModule.Playable);
			StopPlayerMountedRailFlight();
			ResumeNpcRailFlight();
			return;
		}
		petEntity.handler.railMoveCompletedHandler.Remove(OnPlayerMountedRailCompleted);
		petEntity.handler.railMoveCompletedHandler.Add(OnPlayerMountedRailCompleted);
		using FlightChaseTransmitArgs flightChaseTransmitArgs = ClassManager.Get<FlightChaseTransmitArgs>();
		flightChaseTransmitArgs.railConfig = m_RailConfig;
		flightChaseTransmitArgs.railId = m_PlayerMountedRailId;
		m_PlayerRailFlying = true;
		petEntity.Transmit(ETransmitType.FlightTravelStart, flightChaseTransmitArgs);
		ResumeNpcRailFlight();
	}

	private void OnPlayerMountedRailCompleted(int railId)
	{
		if (m_PlayerRailFlying)
		{
			StopPlayerMountedRailFlight();
		}
	}

	private void StopPlayerMountedRailFlight()
	{
		m_PlayerMountedRailVersion++;
		m_PlayerMountedRailStarting = false;
		if (TryGetMountPetEntity(out var petEntity))
		{
			petEntity.handler.railMoveCompletedHandler.Remove(OnPlayerMountedRailCompleted);
			if (m_PlayerRailFlying)
			{
				petEntity.Transmit(ETransmitType.FlightTravelFinish, null);
			}
		}
		m_PlayerRailFlying = false;
		if (m_HasRiddenLocalMount)
		{
			m_HasRiddenLocalMount = false;
			AzurWorld.mountMgr.LeaveLocalMount(null, isForce: true);
		}
	}

	private void StopPlayerRailFlight(bool suppressCallback = false)
	{
		if (m_PlayerMountedRailStarting || m_HasRiddenLocalMount)
		{
			StopPlayerMountedRailFlight();
		}
		else if (m_PlayerRailFlying)
		{
			if (suppressCallback)
			{
				m_WaypointFlight?.Dispose();
			}
			else
			{
				m_WaypointFlight?.Stop();
			}
			StopTimer(ref m_PlayerRailUpdateTimerId);
			m_PlayerRailFlying = false;
		}
	}

	private void StartPlayerWaypointFlight()
	{
		if (m_PlayerRailFlying)
		{
			return;
		}
		if (m_WaypointFlight != null && m_WaypointFlight.IsFlying)
		{
			m_WaypointFlight.Stop();
		}
		ChasePlayerFlightConfig chasePlayerFlightConfig = GetActivePathEvent()?.playerFlight;
		if (chasePlayerFlightConfig?.playerWaypoints == null || chasePlayerFlightConfig.playerWaypoints.Count == 0)
		{
			return;
		}
		EntityHandle playerEntityHandle = GetPlayerEntityHandle();
		if (playerEntityHandle.entity == null)
		{
			return;
		}
		List<PolyLinePoint> list = new List<PolyLinePoint>(chasePlayerFlightConfig.playerWaypoints.Count);
		foreach (Vector3 playerWaypoint in chasePlayerFlightConfig.playerWaypoints)
		{
			list.Add(new PolyLinePoint
			{
				LocalPosition = playerWaypoint,
				PointType = EPolyLinePoint.Air
			});
		}
		if (m_WaypointFlight == null)
		{
			m_WaypointFlight = new WaypointAirFlightHelper();
		}
		m_WaypointFlight.Start(playerEntityHandle, list, OnPlayerWaypointFlightDone, chasePlayerFlightConfig.playerFlightSpeed);
		m_PlayerRailFlying = true;
	}

	private void OnPlayerWaypointFlightDone(bool success)
	{
		m_PlayerRailFlying = false;
		m_InitData.OnPlayerWaypointFlightDone?.Invoke(success);
	}

	private ChasePathEventConfig GetActivePathEvent()
	{
		if (m_InitData.config?.pathEvents == null || m_EventFired == null)
		{
			return null;
		}
		for (int num = m_InitData.config.pathEvents.Count - 1; num >= 0; num--)
		{
			if (m_EventFired[num])
			{
				ChasePathEventConfig chasePathEventConfig = m_InitData.config.pathEvents.get_Item(num);
				if (chasePathEventConfig.playerFlight != null)
				{
					return chasePathEventConfig;
				}
			}
		}
		return null;
	}

	private EntityHandle GetPlayerEntityHandle()
	{
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity != null && controllingEntity.IsValid())
		{
			return controllingEntity;
		}
		if (EntityManager.ControllingHeroEntity != null)
		{
			return EntityManager.ControllingHeroEntity;
		}
		return null;
	}

	private bool TryGetMountPetEntity(out MountEntity petEntity)
	{
		petEntity = null;
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity != null)
		{
			MountEntity entity = controllingEntity.GetEntity<MountEntity>();
			if (entity != null && entity.IsValid() && entity.data.entityType == EEntityType.Mount)
			{
				petEntity = entity;
				return true;
			}
		}
		return false;
	}

	private bool TryGetNpcEntityHandle(out EntityHandle entityHandle)
	{
		entityHandle = null;
		if (m_Npc == null)
		{
			return false;
		}
		if (m_NpcEnemyGroupComp?.enemyGroup == null)
		{
			return false;
		}
		EnemyUnit enemyUnitByEnemyIndex = m_NpcEnemyGroupComp.enemyGroup.GetEnemyUnitByEnemyIndex(0);
		if (enemyUnitByEnemyIndex == null)
		{
			return false;
		}
		entityHandle = enemyUnitByEnemyIndex.Entity;
		return entityHandle != null;
	}

	private void TryResetNpcToBornTransform()
	{
		if (m_NpcNeedsBornTransformReset && TryGetNpcEntityHandle(out var entityHandle))
		{
			EnemyUnit enemyUnitByEnemyIndex = m_NpcEnemyGroupComp.enemyGroup.GetEnemyUnitByEnemyIndex(0);
			AliveEntity entity = entityHandle.GetEntity<AliveEntity>();
			if (enemyUnitByEnemyIndex != null && entity != null && entity.IsValid())
			{
				entity.SetPosition(enemyUnitByEnemyIndex.BornPosition, forceMovement: true);
				entity.SetRotation(enemyUnitByEnemyIndex.BornRotation);
				m_NpcNeedsBornTransformReset = false;
			}
		}
	}

	private bool ResetNpcForRestart(EntityHandle entityHandle)
	{
		BehaviourTreeOwner behaviourTreeOwner = entityHandle.GetEntity<AliveEntity>()?.ai;
		if (behaviourTreeOwner == null || !behaviourTreeOwner.initialized || behaviourTreeOwner.graph == null)
		{
			return false;
		}
		behaviourTreeOwner.StopBehaviour();
		behaviourTreeOwner.SetExposedParameterValue("state", 0);
		behaviourTreeOwner.SetExposedParameterValue("pathPosIndex", 0);
		behaviourTreeOwner.SetExposedParameterValue("endPatrol", value: false);
		behaviourTreeOwner.SetExposedParameterValue("endPatrol2", value: false);
		behaviourTreeOwner.SetExposedParameterValue("isInRange", value: false);
		behaviourTreeOwner.SetExposedParameterValue("isPlayMotion", value: false);
		m_NpcNeedsBornTransformReset = true;
		TryResetNpcToBornTransform();
		OperateNpcBevTree(GraphOwnerOperateData.OperateType.Pause);
		return true;
	}

	private bool TryGetTriggerObject(string tag, out PlayableObjectBase trigger)
	{
		trigger = null;
		if (string.IsNullOrEmpty(tag) || !m_PlayableUnit.TryGetFirstPlayableObject(tag, out trigger) || trigger == null)
		{
			return false;
		}
		return true;
	}

	private void DestroyRelatedTriggers(List<string> tagsToDestroy)
	{
		if (m_PathEventTriggers == null)
		{
			return;
		}
		for (int i = 0; i < m_PathEventTriggers.Count; i++)
		{
			PlayableObjectBase playableObjectBase = m_PathEventTriggers.get_Item(i);
			if (playableObjectBase == null)
			{
				continue;
			}
			for (int j = 0; j < tagsToDestroy.Count; j++)
			{
				if (playableObjectBase.tag == tagsToDestroy.get_Item(j))
				{
					playableObjectBase.DestroyInstance();
					break;
				}
			}
		}
	}

	private void OnNpcCreated(AzurUnitInstanceComponentBase instanceComp)
	{
		if (m_InitData.config == null)
		{
			_ = m_PreloadConfig;
		}
		m_NpcEnemyGroupComp = instanceComp as EnemyGroupInstanceComponent;
		if (m_NpcEnemyGroupComp != null)
		{
			if (TryGetNpcEntityHandle(out var _))
			{
				SyncNpcBevTreeAfterCreated();
				ShowNpcHeadTip();
				TryCompleteRestart();
			}
			else
			{
				m_NpcEnemyGroupComp.OnAllEnemyCreated -= OnNpcEnemyAllCreated;
				m_NpcEnemyGroupComp.OnAllEnemyCreated += OnNpcEnemyAllCreated;
			}
		}
	}

	private void OnNpcEnemyAllCreated(EnemyGroupInstanceComponent comp)
	{
		comp.OnAllEnemyCreated -= OnNpcEnemyAllCreated;
		SyncNpcBevTreeAfterCreated();
		ShowNpcHeadTip();
		TryCompleteRestart();
	}

	private void ShowNpcHeadTip()
	{
		if (initialized && m_State != EState.FailurePending && m_State != EState.Fail && m_State != EState.Success && m_State != EState.Skipped && TryGetNpcEntityHandle(out var entityHandle))
		{
			AzurWorld.ScreenUIMgr.CreateScreenUI(entityHandle, ScreenUIDefine.EHideType.Common, 9999999f, 10, null, null, ScreenUIDefine.ERefreshType.Add, ScreenUIDefine.EScreenUIType.HeadTip);
		}
	}

	private void SyncNpcBevTreeAfterCreated()
	{
		HanyouyouChaseConfig hanyouyouChaseConfig = m_InitData.config ?? m_PreloadConfig;
		if (m_State == EState.FailurePending || m_RestartPending)
		{
			return;
		}
		if (m_State == EState.Skipped)
		{
			ApplyNpcBevTreeState(ENpcBevTreeState.None);
			OperateNpcBevTree(GraphOwnerOperateData.OperateType.Pause);
		}
		else if (m_State == EState.None || m_State == EState.WaitFlee)
		{
			ApplyNpcBevTreeState(ENpcBevTreeState.None);
			if (hanyouyouChaseConfig != null && hanyouyouChaseConfig.pauseBevTreeOnCreated)
			{
				OperateNpcBevTree(GraphOwnerOperateData.OperateType.Pause);
			}
			if (initialized)
			{
				TryResetNpcToBornTransform();
			}
		}
		else if (m_State == EState.Chasing)
		{
			ApplyNpcBevTreeState(ENpcBevTreeState.NewPathWaypoint);
			OperateNpcBevTree(GraphOwnerOperateData.OperateType.Start);
		}
	}

	private void UnsubscribeNpcEnemyCreated()
	{
		if (m_NpcEnemyGroupComp != null)
		{
			m_NpcEnemyGroupComp.OnAllEnemyCreated -= OnNpcEnemyAllCreated;
		}
	}

	private void OperateNpcBevTree(GraphOwnerOperateData.OperateType operateType)
	{
		if (!TryGetNpcEntityHandle(out var entityHandle))
		{
			return;
		}
		AliveEntity entity = entityHandle.GetEntity<AliveEntity>();
		if (!(entity?.ai == null))
		{
			switch (operateType)
			{
			case GraphOwnerOperateData.OperateType.Pause:
				entity.PauseAI();
				break;
			case GraphOwnerOperateData.OperateType.Start:
				entity.ResumeAI();
				entity.ai.StartGraph();
				break;
			}
		}
	}

	private void LogEndTriggerState(string stage)
	{
		(m_EndTrigger as PlayableObjectSpawner)?.sealedUnit?.GetComponent<AzurUnitInstanceComponentBase>();
	}

	private void RegisterCollisionTriggerCallbacks()
	{
		m_TriggerCallbacksRegistered = true;
		LogEndTriggerState("注册创建监听前");
		m_EndTrigger?.RegisterInstanceCreateCallback(OnCollisionTriggerCreated, invokeCallbackIfCreated: true);
		LogEndTriggerState("注册创建监听后");
		if (m_PathEventTriggers == null)
		{
			return;
		}
		foreach (PlayableObjectBase pathEventTrigger in m_PathEventTriggers)
		{
			pathEventTrigger?.RegisterInstanceCreateCallback(OnCollisionTriggerCreated, invokeCallbackIfCreated: true);
		}
	}

	private void UnregisterCollisionTriggerCallbacks()
	{
		m_TriggerCallbacksRegistered = false;
		LogEndTriggerState("注销创建和进入监听");
		m_EndTrigger?.UnregisterInstanceCreateCallback(OnCollisionTriggerCreated);
		if (m_PathEventTriggers != null)
		{
			foreach (PlayableObjectBase pathEventTrigger in m_PathEventTriggers)
			{
				pathEventTrigger?.UnregisterInstanceCreateCallback(OnCollisionTriggerCreated);
			}
		}
		if (m_CollisionDelegateCache == null)
		{
			return;
		}
		foreach (KeyValuePair<WorldUnitInstanceComponent, Action<ICollisionProbe>> item in m_CollisionDelegateCache)
		{
			if (!(item.Key.entity?.model is ItemModelControl itemModelControl))
			{
				continue;
			}
			foreach (TriggerCallback triggerCallback in itemModelControl.triggerCallbacks)
			{
				triggerCallback?.RemoveCollisionProbeEnter(ECollisionMask.Hero, item.Value);
			}
		}
		m_CollisionDelegateCache.Clear();
	}

	private void OnCollisionTriggerCreated(AzurUnitComponentBase graphComp)
	{
		if (!m_TriggerCallbacksRegistered || m_RestartPending)
		{
			return;
		}
		WorldUnitInstanceComponent worldUnitComp = graphComp as WorldUnitInstanceComponent;
		if (worldUnitComp == null || worldUnitComp.entity == null || !worldUnitComp.entity.IsValid())
		{
			return;
		}
		if (m_CollisionDelegateCache != null && m_CollisionDelegateCache.TryGetValue(worldUnitComp, out var value))
		{
			if (worldUnitComp.entity.model is ItemModelControl itemModelControl)
			{
				foreach (TriggerCallback triggerCallback in itemModelControl.triggerCallbacks)
				{
					triggerCallback?.RemoveCollisionProbeEnter(ECollisionMask.Hero, value);
				}
			}
			m_CollisionDelegateCache.Remove(worldUnitComp);
		}
		Action<ICollisionProbe> handler = null;
		handler = (ICollisionProbe probe) =>
		{
			if (initialized && !m_RestartPending && m_TriggerCallbacksRegistered && m_CollisionDelegateCache.TryGetValue(worldUnitComp, out var value2) && (object)value2 == handler)
			{
				InternalOnTriggerEnter(probe, worldUnitComp);
			}
		};
		if (m_CollisionDelegateCache == null)
		{
			m_CollisionDelegateCache = new Dictionary<WorldUnitInstanceComponent, Action<ICollisionProbe>>();
		}
		m_CollisionDelegateCache.set_Item(worldUnitComp, handler);
		if (!(worldUnitComp.entity.model is ItemModelControl itemModelControl2))
		{
			return;
		}
		int num = 0;
		foreach (TriggerCallback triggerCallback2 in itemModelControl2.triggerCallbacks)
		{
			if (!(triggerCallback2 == null))
			{
				_ = triggerCallback2.collider;
				triggerCallback2.AddCollisionProbeEnter(ECollisionMask.Hero, isTrigger: true, handler);
				num++;
			}
		}
	}

	private void InternalOnTriggerEnter(ICollisionProbe probe, AzurUnitInstanceComponentBase graphComp)
	{
		if (!CanProcessChaseInput || graphComp == null || graphComp.belongObject == null)
		{
			return;
		}
		string tag = graphComp.belongObject.tag;
		if (m_State == EState.None)
		{
			return;
		}
		if (tag == m_InitData.config.endTriggerTag)
		{
			if (m_State == EState.Chasing && !m_Performing)
			{
				_ = m_IsInRange;
				SetState(EState.Success);
			}
		}
		else
		{
			if (m_InitData.config.pathEvents == null || m_Performing)
			{
				return;
			}
			for (int i = 0; i < m_InitData.config.pathEvents.Count; i++)
			{
				ChasePathEventConfig chasePathEventConfig = m_InitData.config.pathEvents.get_Item(i);
				if (!(chasePathEventConfig.triggerTag != tag) && chasePathEventConfig.triggerType == EChasePathEventTriggerType.EnterTrigger)
				{
					HandlePathEvent(i, chasePathEventConfig);
				}
			}
		}
	}

	private void TransmitTravelStartToNpcEntity(int railId = 0)
	{
		FlightChaseTransmitArgs flightChaseTransmitArgs = ClassManager.Get<FlightChaseTransmitArgs>();
		flightChaseTransmitArgs.railConfig = m_RailConfig;
		EnemyUnit enemyUnitByEnemyIndex = m_NpcEnemyGroupComp.enemyGroup.GetEnemyUnitByEnemyIndex(0);
		flightChaseTransmitArgs.railId = railId;
		if (enemyUnitByEnemyIndex?.Entity != null)
		{
			enemyUnitByEnemyIndex.Entity.GetEntity<AliveEntity>()?.handler.railMoveCompletedHandler.Remove(OnNpcRailCompleted);
			enemyUnitByEnemyIndex.Entity.GetEntity<AliveEntity>()?.handler.railMoveCompletedHandler.Add(OnNpcRailCompleted);
			enemyUnitByEnemyIndex.Entity.GetEntity<AliveEntity>()?.Transmit(ETransmitType.FleeseNpcChasingStart, flightChaseTransmitArgs);
		}
		flightChaseTransmitArgs.Free();
	}

	private void PauseRailMove(EntityHandle entityHandle)
	{
		entityHandle?.GetEntity<AliveEntity>()?.Transmit(ETransmitType.PauseRailMove, null);
	}

	private void ResumeRailMove(EntityHandle entityHandle)
	{
		entityHandle?.GetEntity<AliveEntity>()?.Transmit(ETransmitType.ResumeRailMove, null);
	}

	public void DebugForceChasing()
	{
		if (initialized)
		{
			if (m_State == EState.None)
			{
				SetState(EState.WaitFlee);
			}
			if (m_State == EState.WaitFlee)
			{
				StartFleeInternal();
			}
		}
	}

	public void DebugTriggerPathEvent(int eventIndex)
	{
		if (initialized && m_InitData.config.pathEvents != null && eventIndex >= 0 && eventIndex < m_InitData.config.pathEvents.Count)
		{
			if (m_State != EState.Chasing)
			{
				DebugForceChasing();
			}
			HandlePathEvent(eventIndex, m_InitData.config.pathEvents.get_Item(eventIndex));
		}
	}

	public void DebugStartRailFlight(int eventIndex)
	{
		if (!initialized || m_InitData.config.pathEvents == null || eventIndex < 0 || eventIndex >= m_InitData.config.pathEvents.Count)
		{
			return;
		}
		ChasePathEventConfig chasePathEventConfig = m_InitData.config.pathEvents.get_Item(eventIndex);
		ChaseNpcFlightConfig npcFlight = chasePathEventConfig.npcFlight;
		if (npcFlight != null && npcFlight.railGroupId > 0)
		{
			m_EventFired[eventIndex] = true;
			ChasePlayerFlightConfig playerFlight = chasePathEventConfig.playerFlight;
			if (playerFlight != null)
			{
				m_PlayerRailIndex = playerFlight.playerRailIndex;
				m_PlayerMountedRailId = playerFlight.playerMountedRailId;
				m_ActiveFlightMode = playerFlight.playerFlightMode;
			}
			StartRailFlight(npcFlight.railGroupId);
		}
	}

	public void DebugSetInRange(bool inRange)
	{
		m_IsInRange = inRange;
	}

	public void DebugStartPlayerWaypointFlight(int eventIndex)
	{
		if (!initialized || m_InitData.config.pathEvents == null)
		{
			return;
		}
		if (eventIndex < 0)
		{
			for (int i = 0; i < m_InitData.config.pathEvents.Count; i++)
			{
				ChasePathEventConfig chasePathEventConfig = m_InitData.config.pathEvents.get_Item(i);
				if (chasePathEventConfig.playerFlight != null && chasePathEventConfig.playerFlight.playerFlightMode == EPlayerFlightMode.Waypoint && chasePathEventConfig.playerFlight.playerWaypoints != null && chasePathEventConfig.playerFlight.playerWaypoints.Count > 0)
				{
					eventIndex = i;
					break;
				}
			}
			if (eventIndex < 0)
			{
				return;
			}
		}
		if (eventIndex < m_InitData.config.pathEvents.Count)
		{
			ChasePathEventConfig chasePathEventConfig2 = m_InitData.config.pathEvents.get_Item(eventIndex);
			if (chasePathEventConfig2.playerFlight?.playerWaypoints != null && chasePathEventConfig2.playerFlight.playerWaypoints.Count != 0)
			{
				m_EventFired[eventIndex] = true;
				m_ActiveFlightMode = EPlayerFlightMode.Waypoint;
				m_PlayerRailFlying = false;
				StartPlayerWaypointFlight();
			}
		}
	}

	public void DebugStartPlayerMountedRailFlight(int eventIndex)
	{
		if (!initialized || m_InitData.config.pathEvents == null)
		{
			return;
		}
		if (eventIndex < 0)
		{
			for (int i = 0; i < m_InitData.config.pathEvents.Count; i++)
			{
				ChasePlayerFlightConfig playerFlight = m_InitData.config.pathEvents.get_Item(i).playerFlight;
				if (playerFlight != null && playerFlight.playerFlightMode == EPlayerFlightMode.MountedRail && playerFlight.playerRailGroupId > 0 && playerFlight.playerMountId > 0)
				{
					eventIndex = i;
					break;
				}
			}
		}
		if (eventIndex < 0 || eventIndex >= m_InitData.config.pathEvents.Count)
		{
			return;
		}
		ChasePlayerFlightConfig playerFlight2 = m_InitData.config.pathEvents.get_Item(eventIndex).playerFlight;
		if (playerFlight2 == null || playerFlight2.playerFlightMode != EPlayerFlightMode.MountedRail || playerFlight2.playerRailGroupId <= 0 || playerFlight2.playerMountId <= 0 || m_PlayerRailFlying || m_PlayerMountedRailStarting || m_HasRiddenLocalMount)
		{
			return;
		}
		bool flag = m_RailConfig != null && m_RailGroupId == playerFlight2.playerRailGroupId;
		if ((!flag && (m_RailConfig != null || m_RailFlying)) || (m_RailConfigLoading && m_RailGroupId != playerFlight2.playerRailGroupId))
		{
			return;
		}
		m_EventFired[eventIndex] = true;
		m_PlayerMountedRailId = playerFlight2.playerMountedRailId;
		m_ActiveFlightMode = EPlayerFlightMode.MountedRail;
		if (flag)
		{
			StartPlayerMountedRailFlight();
			return;
		}
		if (m_RailConfigLoading)
		{
			m_DebugPlayerMountedRailPending = true;
			return;
		}
		string railConfigAssetPath = RailRuntimeUtil.GetRailConfigAssetPath(playerFlight2.playerRailGroupId);
		m_RailGroupId = playerFlight2.playerRailGroupId;
		m_DebugPlayerMountedRailPending = true;
		m_RailConfigLoading = true;
		int requestVersion = ++m_RailConfigLoadVersion;
		AssetOperation railConfigLoadOperation = AssetManager.Instance.LoadAssetAsync<RailConfig>(railConfigAssetPath, EAssetOperationModule.World, (AssetOperation op) =>
		{
			OnDebugPlayerMountedRailConfigLoaded(op, requestVersion);
		}, LoadPriority.High);
		if (m_RailConfigLoadOperation.IsValid)
		{
			m_RailConfigLoadOperation.Dispose();
		}
		m_RailConfigLoadOperation = railConfigLoadOperation;
	}

	private void OnDebugPlayerMountedRailConfigLoaded(AssetOperation operation, int requestVersion)
	{
		if (requestVersion != m_RailConfigLoadVersion)
		{
			return;
		}
		m_RailConfigLoading = false;
		m_RailFlightSource = ENpcRailFlightSource.None;
		m_NpcRailPending = false;
		m_PlayerMountedRailPending = false;
		if (!initialized || !m_DebugPlayerMountedRailPending)
		{
			return;
		}
		m_DebugPlayerMountedRailPending = false;
		if (operation.Success)
		{
			RailConfig asset = operation.GetAsset<RailConfig>();
			if ((object)asset != null)
			{
				m_RailConfig = asset;
				StartPlayerMountedRailFlight();
				return;
			}
		}
		m_RailGroupId = 0;
		MJLog.LogError("【寒悠悠追逐】测试：玩家坐骑轨道飞行配置加载失败", ELogModule.Playable);
	}

	public void OnPlayableStart()
	{
	}

	public void OnPlayableStop()
	{
		m_RestartPending = false;
		m_RestartTransferCompleted = false;
		UnregisterCollisionTriggerCallbacks();
		ApplyNpcBevTreeState(ENpcBevTreeState.None);
		OperateNpcBevTree(GraphOwnerOperateData.OperateType.Pause);
		UnRegisterEvent();
		ResetChaseState();
		if (m_InitData.config?.pathEvents != null)
		{
			foreach (ChasePathEventConfig pathEvent in m_InitData.config.pathEvents)
			{
				if (pathEvent?.perform != null && pathEvent.perform.performType == EChasePerformType.OnLookTimeline && pathEvent.perform.onLookTimelineId > 0)
				{
					AzurWorld.OnLookTimelineMgr.ReleaseOnLookTimeline(pathEvent.perform.onLookTimelineId);
				}
			}
		}
		if (!string.IsNullOrEmpty(m_InitData.config?.stopBGMEventName))
		{
			AudioManager.Play(m_InitData.config.stopBGMEventName);
		}
	}

	public void RegisterOnStartEvent(Action<IPlayableModule> cb)
	{
		m_OnStartEvent += cb;
	}

	public void UnregisterOnStartEvent(Action<IPlayableModule> cb)
	{
		m_OnStartEvent -= cb;
	}

	public void RegisterOnStopEvent(Action<IPlayableModule, bool> cb)
	{
		m_OnStopEvent += cb;
	}

	public void UnregisterOnStopEvent(Action<IPlayableModule, bool> cb)
	{
		m_OnStopEvent -= cb;
	}

	public void End()
	{
		if (!m_RestartPending && (m_State == EState.WaitFlee || m_State == EState.Chasing))
		{
			SetState(EState.Success);
		}
	}

	public void ReStart()
	{
		if (initialized && m_State != EState.None && m_State != EState.Skipped && !m_RestartPending)
		{
			m_RestartPending = true;
			m_RestartTransferCompleted = false;
			UnregisterCollisionTriggerCallbacks();
			ResetChaseState(keepNpcRunning: true);
			SetState(EState.WaitFlee);
			m_InitData.OnRestart?.Invoke();
		}
	}

	public void Skip()
	{
		if (m_State != EState.Skipped)
		{
			SetState(EState.Skipped);
			OnPlayableStop();
		}
	}

	public void CompleteRestart()
	{
		if (initialized && m_RestartPending && m_State == EState.WaitFlee)
		{
			m_RestartTransferCompleted = true;
			TryCompleteRestart();
		}
	}

	private void TryCompleteRestart()
	{
		if (!initialized || !m_RestartPending || !m_RestartTransferCompleted || m_State != EState.WaitFlee)
		{
			return;
		}
		EnemyGroupInstanceComponent npcEnemyGroupComp = m_NpcEnemyGroupComp;
		if (npcEnemyGroupComp == null || npcEnemyGroupComp.createState != EPlayableObjInstanceCreateState.Created || !TryGetNpcEntityHandle(out var entityHandle) || !entityHandle.IsValid())
		{
			return;
		}
		ResetChaseState();
		if (!ResetNpcForRestart(entityHandle))
		{
			return;
		}
		m_RestartPending = false;
		m_RestartTransferCompleted = false;
		RegisterCollisionTriggerCallbacks();
		LogEndTriggerState("CompleteRestart创建前");
		m_EndTrigger?.CreateInstance();
		LogEndTriggerState("CompleteRestart创建后");
		if (m_PathEventTriggers == null)
		{
			return;
		}
		foreach (PlayableObjectBase pathEventTrigger in m_PathEventTriggers)
		{
			pathEventTrigger?.CreateInstance();
		}
	}
}
