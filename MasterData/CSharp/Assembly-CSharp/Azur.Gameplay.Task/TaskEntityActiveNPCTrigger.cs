using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Flows;
using Azur.Gameplay.FunctionJump;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.Task.TaskEventRegisterData;
using Azur.Gameplay.UI;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Story;
using UnityEngine;

namespace Azur.Gameplay.Task;

public class TaskEntityActiveNPCTrigger : TaskEntityBase, ITaskStoryRangeEntryValidator
{
	private int m_InteractSId;

	private const float RangeCheckRetryInterval = 0.2f;

	private bool m_PlayingStory;

	private TaskStoryBattleContext m_StoryBattleContext;

	private bool m_IsPreparedStoryWaitingForUIQueue;

	private RegistEventData m_RegData;

	private int m_RangeCheckRetryTimerId;

	private bool m_HasInteractRegistered;

	private bool m_WaitReviveRangeRetry;

	private TaskCondActiveNPCTriggerData triggerData => GetContentData<TaskCondActiveNPCTriggerData>();

	public bool IsAutomaticRangeTrigger
	{
		get
		{
			if (triggerData != null)
			{
				return triggerData.isRangeCheck;
			}
			return false;
		}
	}

	public override void Creat()
	{
		base.Creat();
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskObjectReadyRefresh, OnTaskObjectReadyRefresh);
		EventAdapter<EWorldObjectEvent>.instance.RegisterEvent(EWorldObjectEvent.WorldUnitGameObjectChange, OnWorldUnitChange);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.TransferSceneEnd, OnTransferSceneEnd);
	}

	public override void Init(int taskId, int nodeId, TaskContentBaseData contentData, Action<bool> callBack)
	{
		base.Init(taskId, nodeId, contentData, callBack);
		m_PlayingStory = false;
		m_IsPreparedStoryWaitingForUIQueue = false;
		m_eventHandler = m_taskCore.GetBaseHandle<TaskNPCEventHandler>();
		if (GetCreateNpcTimeData(triggerData, out var _, out var _))
		{
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnTimeHourChange, OnTimeHourChange);
		}
	}

	public override void Update()
	{
		base.Update();
	}

	public override void Execute()
	{
		base.Execute();
		bool allowInBattle = CanAllowBattleStoryEntry(triggerData);
		base.RegisterLinstener(TryExecute, needPaused: true, allowInBattle);
		StepOver();
	}

	public void TryExecute()
	{
		SetTaskContent();
	}

	public override void Refresh()
	{
		base.Refresh();
		SetTaskContent();
	}

	public override bool IsComplate()
	{
		return base.IsComplate();
	}

	public override void Complate()
	{
		CancelPreparedStoryBattleContext();
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskObjectReadyRefresh, OnTaskObjectReadyRefresh);
		EventAdapter<EWorldObjectEvent>.instance.UnregisterEvent(EWorldObjectEvent.WorldUnitGameObjectChange, OnWorldUnitChange);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnTimeHourChange, OnTimeHourChange);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.UIQueueClean, OnUIQueueClean);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.TransferSceneEnd, OnTransferSceneEnd);
		m_WaitReviveRangeRetry = false;
		StopRangeCheckRetry();
		RemoveNpcEvent();
		base.Complate();
	}

	public override void Delete()
	{
		CancelPreparedStoryBattleContext();
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskObjectReadyRefresh, OnTaskObjectReadyRefresh);
		EventAdapter<EWorldObjectEvent>.instance.UnregisterEvent(EWorldObjectEvent.WorldUnitGameObjectChange, OnWorldUnitChange);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnTimeHourChange, OnTimeHourChange);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.UIQueueClean, OnUIQueueClean);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.TransferSceneEnd, OnTransferSceneEnd);
		StopRangeCheckRetry();
		m_WaitReviveRangeRetry = false;
		RemoveNpcEvent();
		base.Delete();
	}

	public override TaskInfoData GetProgress()
	{
		TaskInfoData progress = base.GetProgress();
		progress.hasTime = triggerData.hasTime;
		progress.startTime = triggerData.startTime;
		progress.endTime = triggerData.endTime;
		return progress;
	}

	private void SetTaskContent()
	{
		OnTimeHourChange(EWorldEvent.OnTimeHourChange, null);
	}

	private void OnTimeHourChange(EWorldEvent id, VarList _)
	{
		if (IsComplate())
		{
			RemoveNpcEvent();
		}
		else if (IsCanCreateNPC())
		{
			AddNpcEvent();
		}
		else
		{
			RemoveNpcEvent();
		}
	}

	private bool IsCanCreateNPC()
	{
		if (!GetCreateNpcTimeData(triggerData, out var startTime, out var endTime))
		{
			return true;
		}
		float nowTaskPassTime = m_taskCore.GetBaseHandle<TaskNodeParamHandler>().GetNowTaskPassTime();
		if (nowTaskPassTime >= (float)startTime)
		{
			return nowTaskPassTime < (float)endTime;
		}
		return false;
	}

	public void TriggerOver(bool isTrigger = true)
	{
		if (triggerData == null)
		{
			MJLog.LogError("[TaskExec][Condition][ActiveNPCTrigger] triggerData is null. taskID: {0}, nodeID: {1}, isComplate:{2}, index:{3}, m_RegData == null:{4},", m_taskId, m_nodeId, m_isComplate, index, m_RegData == null, ELogModule.Task);
		}
		else
		{
			if (IsRangeInteractTemporarilyDisabled())
			{
				return;
			}
			if (triggerData.isRangeCheck && HasPlayerControlStoryInCurrentNode(triggerData.storyId) && IsAllHeroDead())
			{
				m_WaitReviveRangeRetry = true;
			}
			else if (triggerData.storyId == 0)
			{
				SendServerMsgCompelete();
				StopRangeCheckRetry();
				RemoveNpcEvent();
			}
			else
			{
				if (m_PlayingStory)
				{
					return;
				}
				TDStory data = TDBaseTable<TDStoryTable, TDStory, int>.GetData(triggerData.storyId);
				bool flag = data.rowOffset > 0;
				if (!flag || !TaskStoryBattlePolicy.IsPlayerControlStoryType(data.storyType))
				{
					PlayOriginalStory();
				}
				else if (!triggerData.isRangeCheck)
				{
					PlayOriginalStory();
				}
				else if (m_StoryBattleContext == null && TaskStoryBattleCoordinator.EvaluateAndPrepare(m_taskId, triggerData.storyId, flag, TaskStoryTriggerSource.TaskEntityActiveNPCTrigger, out m_StoryBattleContext).Action != ETaskStoryBattleAction.Block)
				{
					TaskStoryBattleContext requestContext = m_StoryBattleContext;
					if (!TaskStoryBattleCoordinator.ExecuteOrDeferStory(requestContext, () =>
					{
						PlayPreparedStory(requestContext);
					}, () =>
					{
						OnDeferredStoryCancelled(requestContext);
					}))
					{
						CancelPreparedStoryBattleContext();
					}
				}
			}
		}
	}

	private void PlayPreparedStory(TaskStoryBattleContext requestContext)
	{
		m_PlayingStory = true;
		HideInteractForStory();
		if (!UIManager.priorityQueueMiddleware.IsQueueEmpty())
		{
			m_IsPreparedStoryWaitingForUIQueue = true;
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.UIQueueClean, OnUIQueueClean);
		}
		else
		{
			PlayPreparedStoryAfterUIQueueClean();
		}
	}

	private void OnUIQueueClean(EWorldEvent id, VarList args)
	{
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.UIQueueClean, OnUIQueueClean);
		bool isPreparedStoryWaitingForUIQueue = m_IsPreparedStoryWaitingForUIQueue;
		m_IsPreparedStoryWaitingForUIQueue = false;
		if (isPreparedStoryWaitingForUIQueue)
		{
			PlayPreparedStoryAfterUIQueueClean();
		}
		else
		{
			PlayOriginalStoryAfterUIQueueClean();
		}
	}

	private void PlayPreparedStoryAfterUIQueueClean()
	{
		TaskStoryBattleContext requestContext = m_StoryBattleContext;
		if (requestContext == null)
		{
			m_PlayingStory = false;
			RestoreInteractAfterStory();
			return;
		}
		WaitFlowPlayStoryHandler handler = AzurWorld.StoryMgr.GetHandler<WaitFlowPlayStoryHandler>();
		int callbackVersion = version;
		MJLog.LogImportant("[TaskExec][Condition][ActiveNPCTrigger] 请求播放剧情 task:{0} node:{1} story:{2}", m_taskId, m_nodeId, triggerData.storyId, ELogModule.Task);
		handler.PlayStory(triggerData.storyId.ToString(), triggerData.isContinuous, null, null, (StoryReturnParam param) =>
		{
			TaskStoryBattleCoordinator.ConfirmStoryEnded(requestContext);
			OnPlayStoryOver(callbackVersion, param);
		}, null, (bool started) =>
		{
			OnStoryStartResult(requestContext, started);
		}, () => IsCurrentStoryRequest(callbackVersion) && TaskStoryBattleCoordinator.CanStartStory(requestContext));
	}

	private void OnDeferredStoryCancelled(TaskStoryBattleContext requestContext)
	{
		if (m_StoryBattleContext == requestContext)
		{
			m_WaitReviveRangeRetry = requestContext.CancelReason == ETaskStoryBattleCancelReason.HeroAllDead;
			m_StoryBattleContext = null;
			CancelPreparedStoryUIQueueWait();
		}
	}

	private bool IsAllHeroDead()
	{
		if (AzurWorld.TaskMgr != null)
		{
			return AzurWorld.TaskMgr.IsAllHeroDead;
		}
		return false;
	}

	private bool CanAllowBattleStoryEntry(TaskCondActiveNPCTriggerData data)
	{
		bool hideInBattle = default;
		if ((data == null || !data.isRangeCheck || !TryGetTaskNpcHideInBattle(data, out hideInBattle)) | hideInBattle)
		{
			return false;
		}
		return HasPlayerControlStoryInCurrentNode(data.storyId);
	}

	private bool TryGetTaskNpcHideInBattle(TaskCondActiveNPCTriggerData data, out bool hideInBattle)
	{
		hideInBattle = false;
		if (data == null)
		{
			return false;
		}
		if (data.isNowCreate)
		{
			if (data.npcData == null)
			{
				return false;
			}
			hideInBattle = data.npcData.hideInBattle;
			return true;
		}
		TaskObjectControlHandler baseHandle = m_taskCore.GetBaseHandle<TaskObjectControlHandler>();
		if (baseHandle == null)
		{
			return false;
		}
		if (!(baseHandle.GetTaskWorldObject(m_taskId, data.createNpcId) is TaskNpcObject { taskNpcData: not null } taskNpcObject))
		{
			return false;
		}
		hideInBattle = taskNpcObject.taskNpcData.hideInBattle;
		return true;
	}

	private void OnTransferSceneEnd(EGameFlowEvent id, VarList args)
	{
		if (m_WaitReviveRangeRetry)
		{
			m_WaitReviveRangeRetry = false;
			TryTriggerIfPlayerAlreadyInRange();
		}
	}

	private void CancelPreparedStoryUIQueueWait()
	{
		if (m_IsPreparedStoryWaitingForUIQueue)
		{
			m_IsPreparedStoryWaitingForUIQueue = false;
			EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.UIQueueClean, OnUIQueueClean);
			m_PlayingStory = false;
			RestoreInteractAfterStory();
		}
	}

	private void OnStoryStartResult(TaskStoryBattleContext requestContext, bool started)
	{
		bool flag = m_StoryBattleContext == requestContext;
		TaskStoryBattleCoordinator.HandleStoryStartResult(requestContext, started);
		if (m_StoryBattleContext == requestContext)
		{
			m_StoryBattleContext = null;
		}
		if (!started && flag)
		{
			m_PlayingStory = false;
			RestoreInteractAfterStory();
		}
	}

	private void PlayOriginalStory()
	{
		m_PlayingStory = true;
		HideInteractForStory();
		WaitFlowPlayStoryHandler handler = AzurWorld.StoryMgr.GetHandler<WaitFlowPlayStoryHandler>();
		if (!UIManager.priorityQueueMiddleware.IsQueueEmpty())
		{
			m_IsPreparedStoryWaitingForUIQueue = false;
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.UIQueueClean, OnUIQueueClean);
			return;
		}
		int callbackVersion = version;
		MJLog.LogImportant("[TaskExec][Condition][ActiveNPCTrigger] 请求播放剧情 task:{0} node:{1} story:{2}", m_taskId, m_nodeId, triggerData.storyId, ELogModule.Task);
		handler.PlayStory(triggerData.storyId.ToString(), triggerData.isContinuous, null, null, (StoryReturnParam param) =>
		{
			OnPlayStoryOver(callbackVersion, param);
		}, null, null, () => IsCurrentStoryRequest(callbackVersion));
	}

	private void PlayOriginalStoryAfterUIQueueClean()
	{
		WaitFlowPlayStoryHandler handler = AzurWorld.StoryMgr.GetHandler<WaitFlowPlayStoryHandler>();
		int callbackVersion = version;
		MJLog.LogImportant("[TaskExec][Condition][ActiveNPCTrigger] 请求播放剧情 task:{0} node:{1} story:{2}", m_taskId, m_nodeId, triggerData.storyId, ELogModule.Task);
		handler.PlayStory(triggerData.storyId.ToString(), triggerData.isContinuous, null, null, (StoryReturnParam param) =>
		{
			OnPlayStoryOver(callbackVersion, param);
		}, null, null, () => IsCurrentStoryRequest(callbackVersion));
	}

	private bool IsCurrentStoryRequest(int callbackVersion)
	{
		if (version == callbackVersion && triggerData != null)
		{
			return !AzurWorld.TaskMgr.IsFullReconnectPending;
		}
		return false;
	}

	private void OnPlayStoryOver(int callbackVersion, StoryReturnParam param)
	{
		if (!IsCurrentStoryRequest(callbackVersion))
		{
			return;
		}
		m_PlayingStory = false;
		if (triggerData.storyTag <= 0 || triggerData.storyTag == param.EndTag)
		{
			if (m_RegData != null)
			{
				m_RegData.suspendInteractRegister = false;
			}
			SendServerMsgCompelete();
			StopRangeCheckRetry();
			RemoveNpcEvent();
		}
		else
		{
			RestoreInteractAfterStory();
		}
	}

	private void HideInteractForStory()
	{
		if (m_RegData != null)
		{
			m_RegData.suspendInteractRegister = true;
			if (m_eventHandler != null && m_eventHandler.HideTaskCreateNpcInteract(m_RegData))
			{
				m_HasInteractRegistered = false;
			}
		}
	}

	private void RestoreInteractAfterStory()
	{
		if (m_RegData != null)
		{
			m_RegData.suspendInteractRegister = false;
			m_eventHandler?.SetTaskCreateNpcEvent(m_RegData);
			StartRangeCheckRetryIfNeeded();
		}
	}

	private void CancelPreparedStoryBattleContext()
	{
		if (m_StoryBattleContext != null)
		{
			TaskStoryBattleCoordinator.Cancel(m_StoryBattleContext);
			m_StoryBattleContext = null;
		}
	}

	private void AddNpcEvent()
	{
		if (!IsComplate())
		{
			if (triggerData.isNowCreate)
			{
				TryCreateTaskNpc(triggerData.npcData);
				TaskNpcObject taskNpcObject = m_taskCore.GetBaseHandle<TaskObjectControlHandler>().GetTaskWorldObject(m_taskId, triggerData.npcData.createNpcId) as TaskNpcObject;
				MJLog.LogImportant(arg5: (taskNpcObject?.GetAliveEntity())?.IsValid() ?? false, format: "[TaskExec][Condition][ActiveNPCTrigger] NPC创建检查 task:{0} node:{1} npc:{2} unit:{3} entity:{4}", arg1: m_taskId, arg2: m_nodeId, arg3: triggerData.npcData.createNpcId, arg4: taskNpcObject?.GetTaskWorldUnit() != null, module: ELogModule.Task);
			}
			if (m_RegData == null)
			{
				m_RegData = GetEventData(triggerData);
			}
			m_eventHandler.SetTaskCreateNpcEvent(m_RegData);
			TryTriggerIfPlayerAlreadyInRange();
			StartRangeCheckRetryIfNeeded();
		}
	}

	private void StartRangeCheckRetryIfNeeded()
	{
		if (m_RangeCheckRetryTimerId <= 0 && triggerData != null && triggerData.isRangeCheck && !IsComplate())
		{
			ScheduleRangeCheckRetry();
		}
	}

	private void OnRangeCheckRetryTimer(float deltaTime)
	{
		m_RangeCheckRetryTimerId = 0;
		if (m_RegData != null && triggerData != null && triggerData.isRangeCheck && !IsComplate() && !m_PlayingStory)
		{
			if (!m_HasInteractRegistered && m_eventHandler != null)
			{
				m_eventHandler.SetTaskCreateNpcEvent(m_RegData);
			}
			if (m_HasInteractRegistered && !HasRegisteredRangeInteract())
			{
				m_eventHandler.SetTaskCreateNpcEvent(m_RegData);
			}
			TryTriggerIfPlayerAlreadyInRange();
			if (m_RegData != null && !IsComplate() && !m_PlayingStory)
			{
				ScheduleRangeCheckRetry();
			}
		}
	}

	private bool HasRegisteredRangeInteract()
	{
		if (m_RegData == null)
		{
			return false;
		}
		return ((m_taskCore.GetBaseHandle<TaskObjectControlHandler>()?.GetTaskWorldObject(m_taskId, m_RegData.npcId) as TaskNpcObject)?.GetTaskWorldUnit()?.GetComponent<InteractionComponent>())?.HasValidInteractData(m_RegData.registerSid) ?? false;
	}

	private void ScheduleRangeCheckRetry()
	{
		m_RangeCheckRetryTimerId = TimerMgr.instance.Once(OnRangeCheckRetryTimer, 0.2f, "TaskActiveNpcRangeCheckRetry");
	}

	private void StopRangeCheckRetry()
	{
		if (m_RangeCheckRetryTimerId > 0)
		{
			TimerMgr.instance.Stop(m_RangeCheckRetryTimerId);
			m_RangeCheckRetryTimerId = 0;
		}
	}

	private bool IsRangeInteractTemporarilyDisabled()
	{
		if (triggerData == null || !triggerData.isRangeCheck || m_RegData == null)
		{
			return false;
		}
		InteractionComponent interactionComponent = (m_taskCore.GetBaseHandle<TaskObjectControlHandler>().GetTaskWorldObject(m_taskId, m_RegData.npcId) as TaskNpcObject)?.GetTaskWorldUnit()?.GetComponent<InteractionComponent>();
		if (interactionComponent != null)
		{
			return !interactionComponent.IsInteractEnabled(m_RegData.registerSid);
		}
		return false;
	}

	private void TryTriggerIfPlayerAlreadyInRange()
	{
		if (!IsComplate() && !m_PlayingStory && IsPlayerInStoryTriggerRange())
		{
			TriggerOver();
		}
	}

	private void OnRangeInteractTrigger(bool _)
	{
		TryTriggerIfPlayerAlreadyInRange();
	}

	public bool IsPlayerInStoryTriggerRange()
	{
		if (triggerData == null || !triggerData.isRangeCheck)
		{
			return false;
		}
		int num = triggerData.mapData?.sceneId ?? 0;
		if (m_RegData != null)
		{
			num = m_RegData.sceneId;
		}
		else if (triggerData.isNowCreate && triggerData.npcData != null)
		{
			num = triggerData.npcData.sceneId;
		}
		if (num != 0 && num != AzurWorld.Instance.CurWorldId)
		{
			return false;
		}
		PlayerManager playerMgr = AzurWorld.playerMgr;
		if (playerMgr?.myPlayerData?.mapData == null)
		{
			return false;
		}
		if (FunctionJumpManager.Instance.IsForbid(30001))
		{
			MJLog.LogImportant("[TaskExec][Condition][ActiveNPCTrigger] FunctionJumpManager.Instance.IsForbid task:{0} node:{1} createNpcID:{2}", m_taskId, m_nodeId, triggerData.createNpcId, ELogModule.Task);
			return false;
		}
		TaskObjectControlHandler baseHandle = m_taskCore.GetBaseHandle<TaskObjectControlHandler>();
		if (baseHandle == null)
		{
			return false;
		}
		long creatNpcId = ((m_RegData != null) ? m_RegData.npcId : triggerData.createNpcId);
		TaskNpcObject taskNpcObject = baseHandle.GetTaskWorldObject(m_taskId, creatNpcId) as TaskNpcObject;
		WorldUnit worldUnit = taskNpcObject?.GetTaskWorldUnit();
		EntityHandle entityHandle = taskNpcObject?.GetAliveEntity();
		if (worldUnit == null || entityHandle == null || !entityHandle.IsValid())
		{
			return false;
		}
		if (num == 0)
		{
			num = taskNpcObject.taskNpcData?.sceneId ?? 0;
		}
		if (num <= 0 || num != AzurWorld.Instance.CurWorldId)
		{
			return false;
		}
		Vector3 currentPos = worldUnit.GetCurrentPos();
		Vector3 vector = playerMgr.myPlayerData.mapData.GetPlayerPosition();
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity != null && ((controllingEntity.entity != null) & (controllingEntity.entity.data != null)))
		{
			vector = controllingEntity.entity.data.GetPosition();
		}
		bool flag = WorldHelper.IsInRange(vector, currentPos, triggerData.rangeLength);
		if (flag)
		{
			new Vector3(triggerData.rangeLength, Vector3.Distance(vector, currentPos), Vector2.Distance(new Vector2(vector.x, vector.z), new Vector2(currentPos.x, currentPos.z)));
		}
		return flag;
	}

	private void OnWorldUnitChange(EWorldObjectEvent id, VarList args)
	{
		if (m_RegData != null && !IsComplate() && !m_PlayingStory && triggerData != null && triggerData.isRangeCheck && args.GetBool(2))
		{
			WorldUnit worldUnit = (m_taskCore.GetBaseHandle<TaskObjectControlHandler>().GetTaskWorldObject(m_taskId, m_RegData.npcId) as TaskNpcObject)?.GetTaskWorldUnit();
			if (worldUnit != null && worldUnit.id == args.GetUlong(0))
			{
				m_eventHandler.SetTaskCreateNpcEvent(m_RegData);
				TryTriggerIfPlayerAlreadyInRange();
			}
		}
	}

	private void RemoveNpcEvent()
	{
		StopRangeCheckRetry();
		m_eventHandler.RemoveLocalTaskNpcEvent(m_RegData);
		m_RegData = null;
		m_HasInteractRegistered = false;
		if (triggerData.isNowCreate)
		{
			m_taskCore.GetBaseHandle<TaskObjectControlHandler>().RemoveTaskNpc(triggerData.npcData, m_taskId);
		}
	}

	private void OnTaskObjectReadyRefresh(ETaskEvent id, VarList args)
	{
		if (!IsComplate() && !m_PlayingStory)
		{
			if (m_RegData != null)
			{
				m_eventHandler.SetTaskCreateNpcEvent(m_RegData);
				TryTriggerIfPlayerAlreadyInRange();
			}
			else
			{
				TryExecute();
			}
		}
	}

	private bool GetCreateNpcTimeData(TaskCondActiveNPCTriggerData triggerData, out int startTime, out int endTime)
	{
		startTime = (endTime = -1);
		if (triggerData == null)
		{
			return false;
		}
		if (!triggerData.hasTime)
		{
			return false;
		}
		startTime = triggerData.startTime;
		endTime = triggerData.endTime;
		return true;
	}

	private RegistEventData GetEventData(TaskCondActiveNPCTriggerData triggerData)
	{
		RegistEventData registerData = m_taskCore.GetBaseHandle<TaskNPCEventHandler>().GetRegisterData();
		registerData.npcId = (triggerData.isNowCreate ? triggerData.npcData.createNpcId : triggerData.createNpcId);
		registerData.sceneId = (triggerData.isNowCreate ? triggerData.npcData.sceneId : triggerData.mapData.sceneId);
		registerData.eventId = ((triggerData.interactID == 0) ? 13 : triggerData.interactID);
		registerData.taskId = m_taskId;
		registerData.nodeId = m_nodeId;
		registerData.index = index;
		registerData.rangeCheck = triggerData.isRangeCheck;
		registerData.rangeLength = triggerData.rangeLength;
		registerData.allowBattleInteract = CanAllowBattleStoryEntry(triggerData);
		registerData.btnText = TDTaskTargetTable.GetDataBtnText(triggerData.conditionInfoId);
		registerData.eventFunc = (triggerData.isRangeCheck ? new Action<bool>(OnRangeInteractTrigger) : new Action<bool>(TriggerOver));
		registerData.interactAddCb = OnInteractAdd;
		return registerData;
	}

	private void OnInteractAdd(int arg2)
	{
		if (m_RegData == null)
		{
			MJLog.LogError("[TaskExec][Condition][ActiveNPCTrigger] m_RegData is null. taskID: {0}, nodeID: {1}, isComplate:{2}, index:{3}", m_taskId, m_nodeId, m_isComplate, index, ELogModule.Task);
			return;
		}
		m_RegData.registerSid = arg2;
		m_HasInteractRegistered = true;
		TryTriggerIfPlayerAlreadyInRange();
	}

	private void SendServerMsgCompelete()
	{
		RegistEventData eventData = GetEventData(triggerData);
		int callbackVersion = version;
		int num = TaskDerivedIdUtility.ToServerId(eventData.npcId);
		MJLog.LogImportant("[TaskExec][Condition][ActiveNPCTrigger] 9904请求 task:{0} node:{1} index:{2} npc:{3}", m_taskId, m_nodeId, index, num, ELogModule.Task);
		m_taskStore.ReqDoTaskIndexStep(triggerData.conditionId, num, m_taskId, m_nodeId, index, (int errorcode, object msgdata) =>
		{
			if (version == callbackVersion)
			{
				MJLog.LogImportant("[TaskExec][Condition][ActiveNPCTrigger] 9904回调 task:{0} node:{1} index:{2} error:{3}", m_taskId, m_nodeId, index, errorcode, ELogModule.Task);
			}
			OnTaskCompelete(callbackVersion, errorcode, msgdata);
		});
	}

	private void OnTaskCompelete(int callbackVersion, int errorcode, object msgdata)
	{
		if (version == callbackVersion && triggerData != null && !AzurWorld.TaskMgr.IsFullReconnectPending && errorcode != 0)
		{
			m_RegData = GetEventData(triggerData);
			m_HasInteractRegistered = false;
			m_eventHandler.SetTaskCreateNpcEvent(m_RegData);
			StartRangeCheckRetryIfNeeded();
		}
	}
}
