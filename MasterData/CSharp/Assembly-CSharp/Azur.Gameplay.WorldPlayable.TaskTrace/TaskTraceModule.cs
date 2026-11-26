using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.FunctionJump;
using Azur.Gameplay.FunctionModuleForbid;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Story;
using Lens.Gameplay.UI.BlackMask;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.TaskTrace;

public class TaskTraceModule : IUpdatablePlayableModule, IPlayableModule, IClass
{
	public enum EState
	{
		[Tooltip("未初始化时的默认状态")]
		None,
		[Tooltip("已经初始化,还未开始的静止状态")]
		Idle,
		[Tooltip("重置跟踪,主要是开始前的环境准备")]
		Prepare,
		[Tooltip("玩法开始状态")]
		Start,
		[Tooltip("玩法完成状态")]
		Finish
	}

	private PlayableUnit m_PlayableUnit;

	private TaskTraceInitData m_InitData;

	private bool m_HasRequestedTraceBgm;

	private bool m_IsPlaying;

	private bool m_IsInReset;

	private bool m_IsOutStuck;

	private bool m_HasForbidInput;

	private bool m_IsPlayingStory;

	private bool m_IsFailed;

	private bool m_IsFailurePending;

	private int m_FailureTimerId;

	private int m_BlackMaskDelayTimerId;

	private int m_TraceTargetDestroyDelayTimerId;

	private bool m_WeakAlertBusy;

	private bool m_ArriveDestinationBusy;

	private bool m_IsTooFarDialogueBusy;

	private BlackMaskHandle m_BlackMaskHandle;

	private float? m_ResetTimer;

	private float? m_WeakAlertTimer;

	private float m_PlayableUpdateTimer;

	private PlayableObjectBase m_TraceTargetObj;

	private EntityHandle m_TraceTargetEntity;

	private PlayableNpcAlertComponent m_NpcAlertComp;

	private int m_RangeCheckId;

	private readonly int m_TraceTargetId = 1;

	private readonly int m_TraceStartPointId = 2;

	private readonly int m_TraceDestinationId = 3;

	private readonly float m_BlackMaskOpenDelay = 0.7f;

	private readonly float m_ResetMaxDuration = 40f;

	private readonly string m_DisableHudName = "disable";

	private readonly float m_StrongAlertDialogueDelay = 2f;

	private readonly float m_TraceFailedMsgDelay = 1f;

	private readonly List<EForbidModuleType> m_DontForbidModules = new List<EForbidModuleType> { EForbidModuleType.SwitchHero };

	private readonly string m_PageOptionName = "pageOption";

	private readonly string m_PageMainMenuName = "pageMainMenu";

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

	public void OnReset()
	{
		InternalReset();
		m_BlackMaskHandle?.Close("Trace reset");
		m_BlackMaskHandle = null;
		UnregisterForbidModule();
		SetForbidInput(isForbid: false);
		if (m_IsPlayingStory)
		{
			AzurWorld.StoryMgr.Stop();
		}
		m_IsPlayingStory = false;
		m_TraceTargetObj?.RemoveComponent<PlayableNpcAlertComponent>();
		m_NpcAlertComp = null;
		curState = EState.None;
		m_HasRequestedTraceBgm = false;
	}

	private void InternalReset()
	{
		RemoveRangeCheck();
		if (m_BlackMaskDelayTimerId != 0)
		{
			AzurWorld.Instance.worldTimer.Stop(m_BlackMaskDelayTimerId);
			m_BlackMaskDelayTimerId = 0;
		}
		if (m_TraceTargetDestroyDelayTimerId != 0)
		{
			AzurWorld.Instance.worldTimer.Stop(m_TraceTargetDestroyDelayTimerId);
			m_TraceTargetDestroyDelayTimerId = 0;
		}
		m_TraceTargetObj?.UnregisterInstanceDestroyCallback(OnTraceTargetDestroy);
		m_TraceTargetObj?.UnregisterInstanceCreateCallback(OnTraceTargetCreated);
		if (m_FailureTimerId != 0)
		{
			AzurWorld.Instance.worldTimer.Stop(m_FailureTimerId);
			m_FailureTimerId = 0;
		}
		m_IsFailurePending = false;
		m_IsPlaying = false;
		m_IsInReset = false;
		m_IsOutStuck = false;
		m_IsFailed = false;
		m_ResetTimer = null;
		m_WeakAlertTimer = null;
		m_WeakAlertBusy = false;
		m_ArriveDestinationBusy = false;
		m_IsTooFarDialogueBusy = false;
	}

	public void OnCreate()
	{
	}

	public void OnPlayableStart()
	{
	}

	public void OnPlayableStop()
	{
	}

	public void RegisterOnStartEvent(Action<IPlayableModule> cb)
	{
	}

	public void UnregisterOnStartEvent(Action<IPlayableModule> cb)
	{
	}

	public void RegisterOnStopEvent(Action<IPlayableModule, bool> cb)
	{
	}

	public void UnregisterOnStopEvent(Action<IPlayableModule, bool> cb)
	{
	}

	public void OnUpdate(float deltaTime)
	{
	}

	public void OnWorldUpdate(float deltaTime)
	{
	}

	public void OnRenderUpdate(float deltaTime)
	{
		OnUpdatePlayable(deltaTime);
		OnUpdateResetOvertimeCheck(deltaTime);
		OnUpdateWeakAlertTimer(deltaTime);
	}

	public void Initialize(TaskTraceInitData initData)
	{
		if (curState != EState.None)
		{
			MJLog.LogError("跟踪玩法{0}已初始化,不能重复初始化", m_PlayableUnit?.id, ELogModule.Playable);
			return;
		}
		curState = EState.Idle;
		m_InitData = initData;
		m_HasRequestedTraceBgm = false;
		m_IsInReset = false;
		m_InitData.initializedAct?.Invoke();
	}

	public void RestartTrace()
	{
		if (curState != EState.None)
		{
			SetCurrentState(EState.Prepare);
		}
	}

	public void StartTrace()
	{
		if (curState != EState.Prepare)
		{
			MJLog.LogError("跟踪玩法{0}当前状态不是准备状态,不能开始", m_PlayableUnit?.id, ELogModule.Playable);
		}
		else
		{
			SetCurrentState(EState.Start);
		}
	}

	public void CheckpointStoryBegin()
	{
		m_IsPlaying = false;
		m_IsPlayingStory = true;
	}

	public void CheckpointStoryEnd()
	{
		m_IsPlaying = true;
		m_IsPlayingStory = false;
	}

	public void TooFarDialogueEnd()
	{
		if (curState == EState.Start && m_IsTooFarDialogueBusy)
		{
			if (m_IsPlaying)
			{
				m_IsPlayingStory = false;
			}
			m_IsTooFarDialogueBusy = false;
			m_IsFailed = true;
		}
	}

	private void SetCurrentState(EState state)
	{
		if (curState != state && !FunctionJumpManager.Instance.IsForbid(10007))
		{
			_ = curState;
			switch (state)
			{
			case EState.Prepare:
				OnPrepareState();
				break;
			case EState.Start:
				OnStartState();
				break;
			case EState.Finish:
				OnFinishState();
				break;
			}
			curState = state;
		}
	}

	private void OnPrepareState()
	{
		InternalReset();
		OnBeginResetOvertimeCheck();
		BlackMaskRequest blackMaskRequest = BlackMaskHelper.CreatePlayable(isWhite: false, 0.75f, 0f, 0f, blockInput: true);
		blackMaskRequest.Source = EBlackMaskSource.Playable;
		m_BlackMaskHandle = BlackMaskManager.Instance.Play(blackMaskRequest);
		m_BlackMaskDelayTimerId = AzurWorld.Instance.worldTimer.Once(OnBlackMaskDelayOver, m_BlackMaskOpenDelay);
	}

	private void OnBlackMaskDelayOver(float deltaTime)
	{
		m_BlackMaskDelayTimerId = 0;
		m_NpcAlertComp?.SetActivate(isActivate: false);
		AzurWorld.StoryMgr.Stop();
		SetForbidInput(isForbid: true);
		RegisterForbidModule();
		if (m_PlayableUnit.TryGetPlayableObject(m_TraceStartPointId, out var target))
		{
			Vector3 pos = target.Pos;
			if (EntityManager.ControllingEntity != null && EntityManager.ControllingEntity.entity != null)
			{
				AliveEntity aliveEntity = EntityManager.ControllingEntity.entity as AliveEntity;
				if (aliveEntity is HeroEntity heroEntity)
				{
					SkillStopTransmitArgs skillStopTransmitArgs = ClassManager.Get<SkillStopTransmitArgs>();
					heroEntity.Transmit(ETransmitType.SkillStop, skillStopTransmitArgs);
					skillStopTransmitArgs.Free();
					aliveEntity.state.ForceChangeState(EFsmStateType.Idle);
				}
				aliveEntity.data.transform.position = pos;
			}
		}
		BattleManager.ForceOutBattle();
		if (!m_PlayableUnit.TryGetPlayableObject(m_TraceTargetId, out m_TraceTargetObj))
		{
			MJLog.LogError("跟踪玩法{0}, 跟踪目标不存在", m_PlayableUnit.id, ELogModule.Playable);
			return;
		}
		m_TraceTargetObj.RegisterInstanceDestroyCallback(OnTraceTargetDestroy);
		if (m_TraceTargetObj.TryGetWorldEntity(out m_TraceTargetEntity))
		{
			m_TraceTargetObj.DestroyInstance();
		}
		else
		{
			OnTraceTargetDestroy(null);
		}
	}

	private void OnTraceTargetDestroy(AzurUnitInstanceComponentBase instanceComp)
	{
		m_TraceTargetEntity = null;
		m_TraceTargetObj.UnregisterInstanceDestroyCallback(OnTraceTargetDestroy);
		m_TraceTargetDestroyDelayTimerId = AzurWorld.Instance.worldTimer.Once(OnTraceTargetDestroyDelayOver, 0f);
	}

	private void OnTraceTargetDestroyDelayOver(float deltaTime)
	{
		m_TraceTargetDestroyDelayTimerId = 0;
		m_TraceTargetObj.RegisterInstanceCreateCallback(OnTraceTargetCreated, invokeCallbackIfCreated: true);
		m_TraceTargetObj.CreateInstance();
	}

	private void OnTraceTargetCreated(AzurUnitInstanceComponentBase instanceComponentBase)
	{
		m_TraceTargetObj.UnregisterInstanceCreateCallback(OnTraceTargetCreated);
		if (!m_TraceTargetObj.TryGetWorldEntity(out m_TraceTargetEntity))
		{
			MJLog.LogError("跟踪玩法{0}, 跟踪目标Entity创建失败", m_PlayableUnit.id, ELogModule.Playable);
		}
		m_NpcAlertComp = m_TraceTargetObj.AddComponent<PlayableNpcAlertComponent>();
		m_NpcAlertComp.Initialize(m_InitData.npcAlertData, OnAlertTypeChange);
		m_NpcAlertComp.SetActivate(isActivate: false);
		DisableHudAoiHide(isDisable: false);
		OnCancelResetOvertimeCheck();
		m_BlackMaskHandle.Close("Trace close UI black mask", m_InitData.blackMaskFadeInTime);
		m_BlackMaskHandle = null;
		AudioManager.PlayBackground(m_InitData.audioName_TraceStart, 0L, m_InitData.forcePlayBgmOnReset && m_HasRequestedTraceBgm);
		m_HasRequestedTraceBgm = true;
		m_IsOutStuck = false;
		m_InitData.restartTraceAct?.Invoke();
	}

	private void OnBeginResetOvertimeCheck()
	{
		m_IsInReset = true;
		m_ResetTimer = m_ResetMaxDuration;
	}

	private void OnCancelResetOvertimeCheck()
	{
		m_IsInReset = false;
		m_ResetTimer = null;
	}

	private void OnUpdateResetOvertimeCheck(float deltaTime)
	{
		if (m_IsInReset && m_ResetTimer.HasValue)
		{
			m_ResetTimer -= deltaTime;
			if (m_ResetTimer <= 0f)
			{
				OnResetOvertimeCheckOver();
			}
		}
	}

	private void OnResetOvertimeCheckOver()
	{
		m_ResetTimer = null;
		if (m_IsInReset && !m_IsPlaying)
		{
			m_BlackMaskHandle?.Close("Trace close UI black mask");
			m_BlackMaskHandle = null;
			SetForbidInput(isForbid: false);
		}
	}

	private void OnStartState()
	{
		m_IsPlayingStory = true;
		AzurWorld.StoryMgr.PlayStory(m_InitData.startDialogue, OnStartStoryEnd);
	}

	private void OnStartStoryEnd(bool isOver, StoryRealEndCallbackParam param)
	{
		m_NpcAlertComp.SetActivate(isActivate: true);
		DisableHudAoiHide(isDisable: true);
		ShowFlyMsg(m_InitData.traceStartMsgKey);
		RemoveRangeCheck();
		m_RangeCheckId = m_PlayableUnit.GetComponent<PlayableRangeCheckComponent>()?.AddRangeCheck(m_TraceTargetId, m_InitData.lostDistance, triggerOnInit: false, checkTransfer: false, OnRangeChanged) ?? 0;
		m_IsPlaying = true;
		SetForbidInput(isForbid: false);
	}

	private void OnFinishState()
	{
		m_IsPlaying = false;
		RemoveRangeCheck();
	}

	private void OnUpdatePlayable(float deltaTime)
	{
		if (m_IsPlaying)
		{
			m_PlayableUpdateTimer -= deltaTime;
			if (m_PlayableUpdateTimer <= 0f)
			{
				m_PlayableUpdateTimer = m_InitData.playableUpdateInterval;
				OnUpdateTaskTrace(deltaTime);
			}
		}
	}

	private void OnUpdateTaskTrace(float deltaTime)
	{
		if (m_IsFailed)
		{
			SetCurrentState(EState.Prepare);
		}
		else if (!m_IsFailurePending && !m_IsTooFarDialogueBusy && CheckArriveDestination())
		{
			OnArriveDestination();
		}
	}

	private bool CheckArriveDestination()
	{
		if (m_TraceTargetEntity == null || !m_TraceTargetEntity.IsValid())
		{
			return false;
		}
		if (!m_PlayableUnit.TryGetPlayableObject(m_TraceDestinationId, out var target))
		{
			return false;
		}
		if (!target.TryGetWorldEntity(out var entityHandle))
		{
			return false;
		}
		AliveEntity entity = m_TraceTargetEntity.GetEntity<AliveEntity>();
		AliveEntity entity2 = entityHandle.GetEntity<AliveEntity>();
		return entity.AbsDistanceWith(entity2) <= m_InitData.arriveDestDisThreshold;
	}

	private void OnArriveDestination()
	{
		if (m_IsPlaying && !m_ArriveDestinationBusy)
		{
			m_ArriveDestinationBusy = true;
			AzurWorld.Instance.worldTimer.Once(OnArriveDestinationDelay, m_InitData.arriveDestDelayTime);
		}
	}

	private void OnArriveDestinationDelay(float deltaTime)
	{
		AudioManager.Play(m_InitData.audioName_TraceSuccess);
		EndForbidModule(null);
		m_InitData.traceFinishAct?.Invoke();
	}

	private void OnStateSyncRsp(int _code, object _obj)
	{
		OnStateSyncFinish();
	}

	private void OnStateSyncFinish()
	{
		m_ArriveDestinationBusy = false;
		PlayableUnitHelper.SetPlayableUnitFinish(m_PlayableUnit);
		SetCurrentState(EState.Finish);
	}

	private void OnAlertTypeChange(EAlertType curAlertType, EAlertType prevAlertType)
	{
		if (!m_IsPlaying || m_IsFailurePending || m_IsTooFarDialogueBusy || m_IsFailed)
		{
			return;
		}
		switch (curAlertType)
		{
		case EAlertType.None:
			if (prevAlertType == EAlertType.Weak)
			{
				AudioManager.Play(m_InitData.audioName_AlertEnd);
			}
			break;
		case EAlertType.Weak:
			AudioManager.Play(m_InitData.audioName_AlertBegin);
			if (m_IsPlaying && !m_WeakAlertBusy)
			{
				m_WeakAlertBusy = true;
				m_IsPlayingStory = true;
				int index = UnityEngine.Random.Range(0, m_InitData.alertDialogueList.Count);
				AzurWorld.StoryMgr.PlayStory(m_InitData.alertDialogueList.get_Item(index), OnWeakAlertDialogueEnd);
			}
			break;
		case EAlertType.Strong:
			if (m_IsPlaying)
			{
				m_IsFailurePending = true;
				AudioManager.Play(m_InitData.audioName_TraceFailed);
				m_IsPlayingStory = true;
				AzurWorld.StoryMgr.PlayStory(m_InitData.foundDialogue, OnFoundDialogueEnd);
			}
			break;
		}
	}

	private void OnWeakAlertDialogueEnd(bool isOver, StoryRealEndCallbackParam param)
	{
		m_IsPlayingStory = false;
		m_WeakAlertTimer = m_InitData.weakAlertDialogueCD;
	}

	private void OnUpdateWeakAlertTimer(float deltaTime)
	{
		if (m_WeakAlertBusy && m_WeakAlertTimer.HasValue)
		{
			m_WeakAlertTimer -= deltaTime;
			if (m_WeakAlertTimer <= 0f)
			{
				m_WeakAlertTimer = null;
				m_WeakAlertBusy = false;
			}
		}
	}

	private void OnFoundDialogueEnd(bool isOver, StoryRealEndCallbackParam param)
	{
		if (m_IsPlaying && m_IsFailurePending && m_FailureTimerId == 0 && !m_IsFailed)
		{
			m_IsPlayingStory = false;
			SetForbidInput(isForbid: true);
			m_FailureTimerId = AzurWorld.Instance.worldTimer.Once(OnFoundDialogueEndDelay, m_StrongAlertDialogueDelay);
		}
	}

	private void OnFoundDialogueEndDelay(float deltaTime)
	{
		m_FailureTimerId = 0;
		if (m_IsPlaying && m_IsFailurePending)
		{
			ShowFlyMsg(m_InitData.traceFailedMsgKey);
			m_FailureTimerId = AzurWorld.Instance.worldTimer.Once(OnTraceFailedMsgDelay, m_TraceFailedMsgDelay);
		}
	}

	private void OnTraceFailedMsgDelay(float deltaTime)
	{
		m_FailureTimerId = 0;
		if (m_IsPlaying && m_IsFailurePending)
		{
			m_IsFailed = true;
		}
	}

	private void RemoveRangeCheck()
	{
		m_PlayableUnit?.GetComponent<PlayableRangeCheckComponent>()?.RemoveRangeCheck(m_RangeCheckId);
		m_RangeCheckId = 0;
	}

	private void OnRangeChanged(bool isIn, int _)
	{
		if (!isIn && m_IsPlaying && !m_IsFailurePending && !m_IsFailed && !m_IsTooFarDialogueBusy)
		{
			m_IsTooFarDialogueBusy = true;
			m_IsPlayingStory = true;
			m_InitData.tooFarDialogueBeginAct?.Invoke();
		}
	}

	private void CheckAndRegisterBlueprintForbidReason()
	{
		if (!AzurWorld.FunctionModuleForbidMgr.TryGetForbidReason(isCustomReason: false, EForbidReasonType.Blueprint, null, out var _))
		{
			ForbidReasonBuilder reasonBuilder = AzurWorld.FunctionModuleForbidMgr.reasonBuilder;
			reasonBuilder.StartBuild(isCustomReason: false, EForbidReasonType.Blueprint, null);
			FunctionModuleForbidHelper.AddDefaultFlyMsgForbidActionsToBuildingReason();
			HideShowPetForbidAction action = ClassManager.Get<HideShowPetForbidAction>();
			reasonBuilder.AddForbidAction(EForbidModuleType.Pet, action);
			if (ForbidModuleContains(EForbidModuleType.MountFly))
			{
				HideShowMountFlyBtnAction action2 = ClassManager.Get<HideShowMountFlyBtnAction>();
				reasonBuilder.AddForbidAction(EForbidModuleType.MountFly, action2);
			}
			if (ForbidModuleContains(EForbidModuleType.Mount))
			{
				LeaveMountAction action3 = ClassManager.Get<LeaveMountAction>();
				reasonBuilder.AddForbidAction(EForbidModuleType.Mount, action3);
			}
			if (ForbidModuleContains(EForbidModuleType.PamiMailBox))
			{
				reasonBuilder.AddCloseUIPageAction(EForbidModuleType.PamiMailBox, "pagePamiMailbox");
			}
			ForbidReason forbidReason = reasonBuilder.FinishBuild();
			if (!AzurWorld.FunctionModuleForbidMgr.TryRegisterForbidReason(forbidReason))
			{
				ClassManager.Free(forbidReason);
			}
		}
	}

	private bool ForbidModuleContains(EForbidModuleType moduleType)
	{
		if (m_DontForbidModules != null)
		{
			return !m_DontForbidModules.Contains(moduleType);
		}
		return true;
	}

	private void RegisterForbidModule()
	{
		CheckAndRegisterBlueprintForbidReason();
		ForbidModule(m_DontForbidModules);
		EForbidModuleType moduleType = EForbidModuleType.PlayerToOutStuck;
		if (AzurWorld.FunctionModuleForbidMgr.TryGetForbidReason(isCustomReason: false, EForbidReasonType.Blueprint, null, out var reason))
		{
			if (!reason.TryGetForbidAction<BlueprintCustomAction>(moduleType, out var action))
			{
				action = ClassManager.Get<BlueprintCustomAction>();
				reason.AddForbidAction(moduleType, action);
			}
			BlueprintCustomAction blueprintCustomAction = action;
			blueprintCustomAction.onReqRefuseAction = (Action)Delegate.Remove(blueprintCustomAction.onReqRefuseAction, new Action(OnOutStuckCallback));
			BlueprintCustomAction blueprintCustomAction2 = action;
			blueprintCustomAction2.onReqRefuseAction = (Action)Delegate.Combine(blueprintCustomAction2.onReqRefuseAction, new Action(OnOutStuckCallback));
		}
	}

	private void UnregisterForbidModule()
	{
		EndForbidModule(m_DontForbidModules);
		EForbidModuleType moduleType = EForbidModuleType.PlayerToOutStuck;
		if (AzurWorld.FunctionModuleForbidMgr.TryGetForbidReason(isCustomReason: false, EForbidReasonType.Blueprint, null, out var reason) && reason.TryGetForbidAction<BlueprintCustomAction>(moduleType, out var action))
		{
			BlueprintCustomAction blueprintCustomAction = action;
			blueprintCustomAction.onReqRefuseAction = (Action)Delegate.Remove(blueprintCustomAction.onReqRefuseAction, new Action(OnOutStuckCallback));
		}
	}

	private void OnOutStuckCallback()
	{
		if (m_IsOutStuck && !m_IsPlaying)
		{
			return;
		}
		m_IsOutStuck = true;
		UIManager.Close(m_PageOptionName, null, () =>
		{
			UIManager.Close(m_PageMainMenuName, null, () =>
			{
				SetCurrentState(EState.Prepare);
			});
		});
	}

	private void SetForbidInput(bool isForbid)
	{
		InputManager.ForbidInput(isForbid, InputManager.EForbidInputReason.Playable);
		m_HasForbidInput = isForbid;
		if (!isForbid)
		{
			InputManager.SetInputmap(EInputMapType.MainInputMap, enableUI: true);
		}
	}

	private void ForbidModule(List<EForbidModuleType> dontForbidModules)
	{
		for (int i = 1; i < 25; i++)
		{
			EForbidModuleType eForbidModuleType = (EForbidModuleType)i;
			if (dontForbidModules == null || !dontForbidModules.Contains(eForbidModuleType))
			{
				AzurWorld.FunctionModuleForbidMgr.Forbid(eForbidModuleType, EForbidReasonType.Blueprint);
			}
		}
	}

	private void EndForbidModule(List<EForbidModuleType> dontForbidModules)
	{
		for (int i = 1; i < 25; i++)
		{
			EForbidModuleType eForbidModuleType = (EForbidModuleType)i;
			if (dontForbidModules == null || !dontForbidModules.Contains(eForbidModuleType))
			{
				AzurWorld.FunctionModuleForbidMgr.EndForbid(eForbidModuleType, EForbidReasonType.Blueprint);
			}
		}
	}

	private void DisableHudAoiHide(bool isDisable)
	{
		using CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
		commonArgs.SetValue(m_DisableHudName, value: true);
		m_TraceTargetEntity?.entity?.Transmit(ETransmitType.HandleHUDAOIHide, commonArgs);
	}

	private void ShowFlyMsg(string message, bool isWordsKey = true)
	{
		WorldAdapter.ShowFlyMsg(message, isWordsKey);
	}
}
