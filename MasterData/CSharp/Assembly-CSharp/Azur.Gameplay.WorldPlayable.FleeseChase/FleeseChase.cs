using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Flows;
using Azur.Gameplay.Graph.BevTree;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Story.OnLookTimeline;
using Runtime.Collision;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.FleeseChase;

public class FleeseChase : IUpdatablePlayableModule, IPlayableModule, IClass
{
	public enum EState
	{
		None,
		Idle,
		Start,
		Restart,
		End,
		Success,
		Initialize,
		FailurePending
	}

	private PlayableUnit m_PlayableUnit;

	private bool m_IsInRange;

	private bool m_FinishTriggerHandled;

	private bool m_IsReachedFloor;

	private float m_Floor2NpcWaitRemaining;

	private const float Floor2NpcWaitTimeout = 2f;

	private FleeseChaseInitData m_InitData;

	private List<PlayableObjectBase> m_AccelerateSeedObjList;

	private PlayableObjectBase m_FirstNpc;

	private PlayableObjectBase m_SecondNpc;

	private Vector3 m_PlayerStartPosition;

	private Quaternion m_PlayerStartRotation;

	private bool m_HasPlayerStartTransform;

	private bool m_FromCutScene;

	private bool m_EventRegistered;

	private PlayableObjectBase m_JumpTrigger;

	private PlayableObjectBase m_Floor2Trigger;

	private PlayableObjectBase m_MeetLilyTrigger;

	private PlayableObjectBase m_OnLookPrePos;

	private PlayableObjectBase m_OnLookPos;

	private int m_OnLookNavigationVersion;

	private bool m_OnLookInputForbidden;

	private bool m_OnLookFinalNavigationPending;

	private int m_OnLookPreArrivalFrame;

	private int m_OnLookFinalNavigationRequestVersion;

	private int m_OnLookFinalNavigationAttemptCount;

	private const int OnLookMaxNavigationAttempts = 3;

	private const float OnLookArrivalDistance = 0.2f;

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

	public EState curState { get; private set; }

	private event Action<IPlayableModule> m_OnStartEvent;

	private event Action<IPlayableModule, bool> m_OnStopEvent;

	public void OnReset()
	{
		UnRegisterEvent();
		m_FirstNpc?.UnregisterInstanceCreateCallback(OnFirstNpcCreated);
		m_SecondNpc?.UnregisterInstanceCreateCallback(OnSecondNpcCreated);
		ReleaseOnLookInput(m_OnLookNavigationVersion);
		m_OnStartEvent = null;
		m_OnStopEvent = null;
		m_InitData = default;
		m_FirstNpc = null;
		m_SecondNpc = null;
		m_JumpTrigger = null;
		m_Floor2Trigger = null;
		m_MeetLilyTrigger = null;
		m_OnLookPrePos = null;
		m_OnLookPos = null;
		m_OnLookNavigationVersion++;
		m_OnLookFinalNavigationPending = false;
		m_OnLookPreArrivalFrame = 0;
		m_OnLookFinalNavigationRequestVersion = 0;
		m_OnLookFinalNavigationAttemptCount = 0;
		m_IsInRange = false;
		m_FinishTriggerHandled = false;
		m_IsReachedFloor = false;
		m_Floor2NpcWaitRemaining = 0f;
		m_PlayerStartPosition = default;
		m_PlayerStartRotation = default;
		m_HasPlayerStartTransform = false;
		m_PlayableUnit = null;
		m_FromCutScene = false;
		curState = EState.None;
	}

	public void OnCreate()
	{
	}

	public void Initialize(FleeseChaseInitData initData)
	{
		if (curState != EState.None)
		{
			return;
		}
		if (!string.IsNullOrEmpty(initData.npcTag))
		{
			m_PlayableUnit.TryGetFirstPlayableObject(initData.npcTag, out m_FirstNpc);
		}
		if (m_FirstNpc != null)
		{
			if (!string.IsNullOrEmpty(initData.npcLilyTag))
			{
				m_PlayableUnit.TryGetFirstPlayableObject(initData.npcLilyTag, out m_SecondNpc);
			}
			if (m_SecondNpc != null && TryGetTriggerObject(initData.jumpTriggerTag, out m_JumpTrigger) && TryGetTriggerObject(initData.floor2TriggerTag, out m_Floor2Trigger) && TryGetTriggerObject(initData.meetLilyTriggerTag, out m_MeetLilyTrigger))
			{
				m_JumpTrigger.AddInstanceCreatedCallback(OnCollisionTriggerCreated);
				m_Floor2Trigger.AddInstanceCreatedCallback(OnCollisionTriggerCreated);
				m_MeetLilyTrigger.AddInstanceCreatedCallback(OnCollisionTriggerCreated);
				m_SecondNpc.RegisterInstanceCreateCallback(OnSecondNpcCreated, invokeCallbackIfCreated: true);
				m_FirstNpc.RegisterInstanceCreateCallback(OnFirstNpcCreated, invokeCallbackIfCreated: true);
				m_InitData = initData;
				CapturePlayerStartTransform();
				SetCurrentState(EState.Initialize);
				RegisterEvent();
			}
		}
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

	private void PlayerNavToOnLookPosition(EntityHandle entity, Vector3 targetPos, Action arriveCallback, Action failCallback)
	{
		if (entity == null || !entity.IsValid())
		{
			failCallback?.Invoke();
			return;
		}
		AliveData aliveData = entity.entity.data as AliveData;
		if (aliveData.characterControlProperty.navmeshAgent.InPathing)
		{
			entity.entity.Transmit(ETransmitType.CastInput, null);
		}
		using SkillStopTransmitArgs skillStopTransmitArgs = ClassManager.Get<SkillStopTransmitArgs>();
		skillStopTransmitArgs.stopNormalAttack = true;
		entity.entity.Transmit(ETransmitType.SkillStop, skillStopTransmitArgs);
		aliveData.controlProperty.SetMovementDirectionType(EMovementDirectionType.NavAgent);
		using SetAIDestinationArgs setAIDestinationArgs = ClassManager.Get<SetAIDestinationArgs>();
		setAIDestinationArgs.destination = targetPos;
		setAIDestinationArgs.arriveCallback = arriveCallback;
		setAIDestinationArgs.failCallback = failCallback;
		entity.entity.Transmit(ETransmitType.SetAIDestination, setAIDestinationArgs);
	}

	private void OnOnLookPrePositionArrival(int requestVersion)
	{
		if (requestVersion == m_OnLookNavigationVersion)
		{
			m_OnLookFinalNavigationPending = true;
			m_OnLookPreArrivalFrame = Time.frameCount;
			m_OnLookFinalNavigationRequestVersion = requestVersion;
		}
	}

	public void OnUpdate(float deltaTime)
	{
		if (!m_OnLookFinalNavigationPending || Time.frameCount <= m_OnLookPreArrivalFrame)
		{
			return;
		}
		m_OnLookFinalNavigationPending = false;
		int requestVersion = m_OnLookFinalNavigationRequestVersion;
		if (requestVersion != m_OnLookNavigationVersion)
		{
			return;
		}
		if (curState != EState.Start || m_OnLookPos == null)
		{
			ReleaseOnLookInput(requestVersion);
			return;
		}
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity == null || !controllingHeroEntity.IsValid())
		{
			OnOnLookPositionFailed(requestVersion);
			return;
		}
		if (m_OnLookFinalNavigationAttemptCount >= 3)
		{
			OnOnLookPositionArrival(requestVersion);
			return;
		}
		m_OnLookFinalNavigationAttemptCount++;
		PlayerNavToOnLookPosition(controllingHeroEntity, m_OnLookPos.Pos, () =>
		{
			OnOnLookPositionArrival(requestVersion);
		}, () =>
		{
			OnOnLookPositionFailed(requestVersion);
		});
	}

	public void OnWorldUpdate(float deltaTime)
	{
		if (curState == EState.Start && m_IsReachedFloor && !m_FinishTriggerHandled && !(m_Floor2NpcWaitRemaining <= 0f))
		{
			m_Floor2NpcWaitRemaining -= deltaTime;
			if (m_Floor2NpcWaitRemaining <= 0f)
			{
				m_FinishTriggerHandled = true;
				SetCurrentState(EState.Success);
			}
		}
	}

	public void OnRenderUpdate(float deltaTime)
	{
	}

	private void OnOnLookPositionArrival(int requestVersion)
	{
		if (requestVersion != m_OnLookNavigationVersion)
		{
			return;
		}
		if (curState != EState.Start || m_OnLookPos == null)
		{
			ReleaseOnLookInput(requestVersion);
			return;
		}
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity == null || !controllingHeroEntity.IsValid())
		{
			ReleaseOnLookInput(requestVersion);
			return;
		}
		AliveEntity entity = controllingHeroEntity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			ReleaseOnLookInput(requestVersion);
			return;
		}
		Vector3 pos = m_OnLookPos.Pos;
		if ((entity.LogicPosition - pos).sqrMagnitude > 0.040000003f)
		{
			if (m_OnLookFinalNavigationAttemptCount < 3)
			{
				OnOnLookPositionFailed(requestVersion);
				return;
			}
			if (entity.data.characterControlProperty.navmeshAgent.InPathing)
			{
				controllingHeroEntity.entity.Transmit(ETransmitType.CastInput, null);
			}
			entity.SetPosition(pos);
		}
		long onLookTimelineId = GetOnLookTimelineId();
		if (onLookTimelineId > 0)
		{
			if ((EntityManager.ControllingHeroEntity.entity.data as AliveData).characterControlProperty.navmeshAgent.InPathing)
			{
				EntityManager.ControllingHeroEntity.entity.Transmit(ETransmitType.CastInput, null);
			}
			LockPlayerFacingToOnLookPosition();
			AzurWorld.OnLookTimelineMgr.Play(onLookTimelineId, (OnLookTimelineHandle obj) =>
			{
				OnOnLookTimeLineComplete(obj, requestVersion);
			});
		}
		else
		{
			ReleaseOnLookInput(requestVersion);
		}
	}

	private void LockPlayerFacingToOnLookPosition()
	{
		if (m_OnLookPos == null)
		{
			return;
		}
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity != null && controllingHeroEntity.IsValid())
		{
			AliveEntity entity = controllingHeroEntity.GetEntity<AliveEntity>();
			if (entity != null)
			{
				Quaternion worldRotation = m_OnLookPos.GetWorldRotation();
				entity.SetRotation(worldRotation);
				entity.LogicRotation = worldRotation;
			}
		}
	}

	private string GetOnLookPosTag()
	{
		if (AzurWorld.playerMgr.myPlayerData.baseInfoData.sex == EPlayerSexType.Male && !string.IsNullOrEmpty(m_InitData.maleOnLookPosTag))
		{
			return m_InitData.maleOnLookPosTag;
		}
		return m_InitData.onLookPosTag;
	}

	private long GetOnLookTimelineId()
	{
		if (AzurWorld.playerMgr.myPlayerData.baseInfoData.sex == EPlayerSexType.Male && m_InitData.maleOnLookTimelineId > 0)
		{
			return m_InitData.maleOnLookTimelineId;
		}
		return m_InitData.onLookTimelineId;
	}

	private void OnOnLookTimeLineComplete(OnLookTimelineHandle obj, int requestVersion)
	{
		ReleaseOnLookInput(requestVersion);
	}

	private void OnOnLookPositionFailed(int requestVersion)
	{
		if (requestVersion == m_OnLookNavigationVersion)
		{
			EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
			if (curState != EState.Start || m_OnLookPos == null || controllingHeroEntity == null || !controllingHeroEntity.IsValid())
			{
				ReleaseOnLookInput(requestVersion);
				return;
			}
			m_OnLookFinalNavigationPending = true;
			m_OnLookPreArrivalFrame = Time.frameCount;
			m_OnLookFinalNavigationRequestVersion = requestVersion;
		}
	}

	private void ReleaseOnLookInput(int requestVersion)
	{
		if (requestVersion == m_OnLookNavigationVersion && m_OnLookInputForbidden)
		{
			m_OnLookInputForbidden = false;
			InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.Playable);
		}
	}

	private void RegisterEvent()
	{
		if (!m_EventRegistered)
		{
			m_EventRegistered = true;
			AzurWorld.PlayableUnitMgr.RegisterEvent(EPlayableEvent.OnFleeseChasingInRange, OnNpcInRange);
			AzurWorld.PlayableUnitMgr.RegisterEvent(EPlayableEvent.OnFleeseChasingOutRange, OnNpcOutRange);
			AzurWorld.PlayableUnitMgr.RegisterEvent(EPlayableEvent.OnFleeseChasingFaraway, OnNpcFaraway);
			AzurWorld.PlayableUnitMgr.RegisterEvent(EPlayableEvent.OnFleeseChasingReachPathPoint, OnNpcReached);
			GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldComplete, OnCutSceneComplete);
			GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.TransferSceneComplete, OnCutSceneComplete);
		}
	}

	private void OnCutSceneComplete(EGameFlowEvent id, VarList args = null)
	{
		if (curState == EState.Initialize || curState == EState.Restart)
		{
			m_FromCutScene = true;
			Start();
		}
	}

	public void Start()
	{
		if ((curState == EState.Initialize || curState == EState.Restart) && (!GameFlow.inLoading || m_FromCutScene))
		{
			m_FromCutScene = false;
			if (curState == EState.Restart)
			{
				ResetNpcForRestart(m_FirstNpc);
				ResetNpcForRestart(m_SecondNpc);
			}
			SetCurrentState(EState.Start);
			m_InitData.OnStartPlay?.Invoke();
			m_OnStartEvent?.Invoke(this);
		}
	}

	private void UnRegisterEvent()
	{
		if (m_EventRegistered)
		{
			m_EventRegistered = false;
			AzurWorld.PlayableUnitMgr.UnregisterEvent(EPlayableEvent.OnFleeseChasingInRange, OnNpcInRange);
			AzurWorld.PlayableUnitMgr.UnregisterEvent(EPlayableEvent.OnFleeseChasingOutRange, OnNpcOutRange);
			AzurWorld.PlayableUnitMgr.UnregisterEvent(EPlayableEvent.OnFleeseChasingFaraway, OnNpcFaraway);
			AzurWorld.PlayableUnitMgr.UnregisterEvent(EPlayableEvent.OnFleeseChasingReachPathPoint, OnNpcReached);
			GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldComplete, OnCutSceneComplete);
			GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.TransferSceneComplete, OnCutSceneComplete);
		}
	}

	private void OnNpcInRange(EPlayableEvent id, VarList args)
	{
		if (curState == EState.Start)
		{
			m_IsInRange = true;
		}
	}

	private void OnNpcOutRange(EPlayableEvent id, VarList args)
	{
		if (curState == EState.Start)
		{
			WorldAdapter.ShowFlyMsg(m_InitData.hintText, isWordsKey: false, null, m_InitData.time);
			m_IsInRange = false;
		}
	}

	private void OnNpcFaraway(EPlayableEvent id, VarList args)
	{
		if (curState == EState.Start && !m_FinishTriggerHandled)
		{
			HandleFailure();
		}
	}

	private void OnNpcReached(EPlayableEvent id, VarList args)
	{
		if (curState == EState.Start && !m_FinishTriggerHandled)
		{
			m_FinishTriggerHandled = true;
			m_Floor2NpcWaitRemaining = 0f;
			if (m_IsReachedFloor)
			{
				SetCurrentState(EState.Success);
			}
			else
			{
				HandleFailure();
			}
		}
	}

	private void HandleFailure()
	{
		if (curState == EState.Start)
		{
			m_FinishTriggerHandled = true;
			SetCurrentState(EState.FailurePending);
			OnPlayableStop();
			AzurWorld.ChallengeMgr.ShowChallengeSettle(suc: false);
			m_InitData.OnFail?.Invoke();
		}
	}

	private void OnFirstNpcCreated(AzurUnitComponentBase obj)
	{
		if (curState != EState.Start)
		{
			OperateNpcBevTree(m_FirstNpc, GraphOwnerOperateData.OperateType.Pause);
		}
	}

	private void OnSecondNpcCreated(AzurUnitComponentBase obj)
	{
		if (obj is WorldUnitInstanceComponent { entity: var entity } worldUnitInstanceComponent && entity?.worldData != null)
		{
			worldUnitInstanceComponent.entity.worldData.SetDisableGraphAutoStart(_disableGraphAutoStart: true);
		}
		OperateNpcBevTree(m_SecondNpc, GraphOwnerOperateData.OperateType.Pause);
	}

	private void OperateNpcBevTree(PlayableObjectBase npc, GraphOwnerOperateData.OperateType operateType)
	{
		if (npc == null || !npc.TryGetWorldEntity(out var entityHandle))
		{
			return;
		}
		WorldEntity entity = entityHandle.GetEntity<WorldEntity>();
		if (entity != null)
		{
			if (operateType == GraphOwnerOperateData.OperateType.Pause && entity.worldData != null)
			{
				entity.worldData.SetDisableGraphAutoStart(_disableGraphAutoStart: true);
			}
			GraphOwnerOperateData graphOwnerOperateData = ClassManager.Get<GraphOwnerOperateData>();
			graphOwnerOperateData.operateType = operateType;
			graphOwnerOperateData.graphOwnerType = GraphOwnerOperateData.GraphOwnerType.behaviourTree;
			entity.Transmit(ETransmitType.GraphOwnerOperate, graphOwnerOperateData);
		}
	}

	private void OnCollisionTriggerCreated(AzurUnitComponentBase graphComp)
	{
		WorldUnitInstanceComponent worldUnitComp = graphComp as WorldUnitInstanceComponent;
		if (worldUnitComp == null || worldUnitComp.entity == null || !worldUnitComp.entity.IsValid() || !(worldUnitComp.entity.model is ItemModelControl itemModelControl))
		{
			return;
		}
		foreach (TriggerCallback triggerCallback in itemModelControl.triggerCallbacks)
		{
			if (!(triggerCallback == null))
			{
				triggerCallback.RemoveCollisionProbeEnter(ECollisionMask.Hero, OnCollisionProbeEnter);
				triggerCallback.AddCollisionProbeEnter(ECollisionMask.Hero, isTrigger: true, OnCollisionProbeEnter);
			}
		}
		void OnCollisionProbeEnter(ICollisionProbe probe)
		{
			InternalOnEntranceEnter(probe, worldUnitComp);
		}
	}

	private void InternalOnEntranceEnter(ICollisionProbe probe, AzurUnitInstanceComponentBase graphComp)
	{
		if (graphComp == null || graphComp.belongObject == null || curState != EState.Start)
		{
			return;
		}
		if (graphComp.belongObject.tag == m_InitData.jumpTriggerTag)
		{
			int requestVersion = ++m_OnLookNavigationVersion;
			m_OnLookFinalNavigationPending = false;
			m_OnLookPreArrivalFrame = 0;
			m_OnLookFinalNavigationRequestVersion = requestVersion;
			m_OnLookFinalNavigationAttemptCount = 0;
			m_PlayableUnit.TryGetFirstPlayableObject(GetOnLookPosTag(), out m_OnLookPos);
			m_PlayableUnit.TryGetFirstPlayableObject(m_InitData.onLookPrePosTag, out m_OnLookPrePos);
			InputManager.ForbidInput(fobid: true, InputManager.EForbidInputReason.Playable);
			m_OnLookInputForbidden = true;
			if (m_OnLookPos != null)
			{
				Action arriveCallback;
				if (m_OnLookPrePos == null)
				{
					m_OnLookFinalNavigationAttemptCount = 1;
					arriveCallback = () =>
					{
						OnOnLookPositionArrival(requestVersion);
					};
				}
				else
				{
					arriveCallback = () =>
					{
						OnOnLookPrePositionArrival(requestVersion);
					};
				}
				PlayerNavToOnLookPosition(EntityManager.ControllingHeroEntity, m_OnLookPrePos?.Pos ?? m_OnLookPos.Pos, arriveCallback, () =>
				{
					OnOnLookPositionFailed(requestVersion);
				});
			}
			else
			{
				ReleaseOnLookInput(requestVersion);
			}
		}
		else if (graphComp.belongObject.tag == m_InitData.floor2TriggerTag)
		{
			if (curState == EState.Start && !m_FinishTriggerHandled && !m_IsReachedFloor)
			{
				m_IsReachedFloor = true;
				m_Floor2NpcWaitRemaining = 2f;
			}
		}
		else if (graphComp.belongObject.tag == m_InitData.meetLilyTriggerTag)
		{
			OperateNpcBevTree(m_SecondNpc, GraphOwnerOperateData.OperateType.Start);
		}
	}

	private void CapturePlayerStartTransform()
	{
		AliveEntity aliveEntity = EntityManager.ControllingEntity?.GetEntity<AliveEntity>();
		if (aliveEntity != null && aliveEntity.IsValid())
		{
			m_PlayerStartPosition = aliveEntity.transform.position;
			m_PlayerStartRotation = aliveEntity.transform.rotation;
			m_HasPlayerStartTransform = true;
		}
	}

	private void ResetPlayerToStartTransform()
	{
		if (m_HasPlayerStartTransform)
		{
			AliveEntity aliveEntity = EntityManager.ControllingEntity?.GetEntity<AliveEntity>();
			if (aliveEntity != null && aliveEntity.IsValid())
			{
				aliveEntity.SafeSetPosition(m_PlayerStartPosition, forceMovement: true);
				aliveEntity.SetRotation(m_PlayerStartRotation);
			}
		}
	}

	private void SetCurrentState(EState state)
	{
		if (curState != state)
		{
			_ = curState;
			curState = state;
			switch (state)
			{
			case EState.Start:
				m_FirstNpc.CreateInstance();
				m_SecondNpc.CreateInstance();
				OperateNpcBevTree(m_FirstNpc, GraphOwnerOperateData.OperateType.Start);
				OperateNpcBevTree(m_SecondNpc, GraphOwnerOperateData.OperateType.Pause);
				m_JumpTrigger.CreateInstance();
				m_Floor2Trigger.CreateInstance();
				m_MeetLilyTrigger.CreateInstance();
				m_IsInRange = true;
				break;
			case EState.Success:
				UnRegisterEvent();
				m_InitData.OnSuccess?.Invoke();
				m_FirstNpc.Dispose();
				m_SecondNpc.Dispose();
				break;
			case EState.End:
				UnRegisterEvent();
				m_InitData.OnRestart?.Invoke();
				m_OnStopEvent?.Invoke(this, arg2: true);
				break;
			case EState.Restart:
			case EState.Initialize:
				break;
			}
		}
	}

	private void RecordSuccessArchive()
	{
		if (!((m_PlayableUnit?.GetComponent<PlayableArchiveController>())?.GetUniqueArchiveContributor(EArchiveInfoType.PlayableBoolean) is BooleanArchiveContributor booleanArchiveContributor))
		{
			MJLog.LogError("[FleeseChase] Record success archive failed: exactly one PlayableBoolean archive is required", ELogModule.Playable);
			return;
		}
		booleanArchiveContributor.GetBoolValueFunc = () => true;
		booleanArchiveContributor.RecordArchive();
	}

	public void OnPlayableStart()
	{
	}

	public void OnPlayableStop()
	{
		m_Floor2NpcWaitRemaining = 0f;
		ReleaseOnLookInput(m_OnLookNavigationVersion);
		m_OnLookNavigationVersion++;
		m_OnLookFinalNavigationPending = false;
		m_OnLookPreArrivalFrame = 0;
		m_OnLookFinalNavigationRequestVersion = 0;
		m_OnLookFinalNavigationAttemptCount = 0;
		UnRegisterEvent();
		long onLookTimelineId = GetOnLookTimelineId();
		if (onLookTimelineId > 0)
		{
			AzurWorld.OnLookTimelineMgr.ReleaseOnLookTimeline(onLookTimelineId);
		}
		if (m_InitData.stopBGMEventName != null)
		{
			AudioManager.Play(m_InitData.stopBGMEventName);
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
		if (curState == EState.Start)
		{
			m_FinishTriggerHandled = true;
			curState = EState.End;
			UnRegisterEvent();
			RecordSuccessArchive();
			m_InitData.OnSuccess?.Invoke();
			m_OnStopEvent?.Invoke(this, arg2: true);
		}
	}

	public void ReStart()
	{
		if (curState == EState.Start || curState == EState.FailurePending)
		{
			RegisterEvent();
			ReleaseOnLookInput(m_OnLookNavigationVersion);
			m_OnLookNavigationVersion++;
			m_OnLookFinalNavigationPending = false;
			m_OnLookPreArrivalFrame = 0;
			m_OnLookFinalNavigationRequestVersion = 0;
			m_OnLookFinalNavigationAttemptCount = 0;
			m_FinishTriggerHandled = false;
			m_IsReachedFloor = false;
			m_Floor2NpcWaitRemaining = 0f;
			m_IsInRange = false;
			m_FromCutScene = false;
			SetCurrentState(EState.Restart);
			m_InitData.OnRestart?.Invoke();
		}
	}

	public void Skip()
	{
		if (curState != EState.None && curState != EState.End)
		{
			curState = EState.End;
			OnPlayableStop();
			OperateNpcBevTree(m_FirstNpc, GraphOwnerOperateData.OperateType.Pause);
			OperateNpcBevTree(m_SecondNpc, GraphOwnerOperateData.OperateType.Pause);
		}
	}

	private void ResetNpcForRestart(PlayableObjectBase npc)
	{
		if (npc == null || !npc.TryGetWorldEntity(out var entityHandle))
		{
			return;
		}
		WorldEntity entity = entityHandle.GetEntity<WorldEntity>();
		if (entity == null || !entity.IsValid())
		{
			return;
		}
		Transform rootTrans = npc.belongUnit.node.RootTrans;
		Vector3 vector = rootTrans.TransformPoint(npc.Cfg.bornPos);
		if (AzurWorld.GraphOwnerMgr.GetAzurGraphOwner(entity.worldData.CurrentBevTreeRID, out var azurGraphOwner))
		{
			GraphOwner graphOwner = azurGraphOwner.GetGraphOwner();
			if ((object)graphOwner != null)
			{
				graphOwner.StopBehaviour();
				IBlackboard blackboard = graphOwner.graph.blackboard;
				blackboard.SetVariableValue("pathPosIndex", 0);
				blackboard.SetVariableValue("endPatrol", false);
				blackboard.SetVariableValue("isInRange", false);
				blackboard.SetVariableValue("isPlayMotion", false);
				blackboard.SetVariableValue("patrolPosition", vector);
				if (npc == m_FirstNpc)
				{
					blackboard.SetVariableValue("pathCoverage", 0f);
				}
				foreach (PatrolNextPathIndex item in graphOwner.graph.GetAllTasksOfType<PatrolNextPathIndex>())
				{
					item.pathPosNo.value = 0;
					item.isLoopPong.value = false;
				}
			}
		}
		entity.SetPosition(vector, forceMovement: true);
		entity.SetRotation(rootTrans.rotation * npc.Cfg.bornRot);
		OperateNpcBevTree(npc, GraphOwnerOperateData.OperateType.Pause);
	}
}
