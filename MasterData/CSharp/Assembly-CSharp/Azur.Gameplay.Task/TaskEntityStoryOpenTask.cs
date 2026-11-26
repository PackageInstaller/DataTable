using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.Task.TaskEventRegisterData;
using Azur.Gameplay.Units.World;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Story;
using UnityEngine;

namespace Azur.Gameplay.Task;

public class TaskEntityStoryOpenTask : TaskEntityBase, ITaskStoryRangeEntryValidator
{
	private EntityHandle m_EntityHandle;

	private int m_InteractSId;

	private bool m_Inited;

	private new TaskNPCEventHandler m_eventHandler;

	private int m_startDay;

	private bool m_isPlayStory;

	private bool m_TaskTipRequestedShow;

	private bool m_TaskAcceptEnabled;

	private bool m_TaskNpcTimeVisible = true;

	private TaskStoryBattleContext m_StoryBattleContext;

	private bool m_WaitReviveRangeRetry;

	private RegistEventData m_RegData;

	private ulong m_UnitId;

	private bool m_UnitIdInit;

	public bool IsAutomaticRangeTrigger => GetContentData<TaskCondStoryOpenTaskData>()?.isRangeCheck ?? false;

	public override void Creat()
	{
		base.Creat();
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.TransferSceneEnd, OnTransferSceneEnd);
	}

	public override void Init(int taskId, int nodeId, TaskContentBaseData contentData, Action<bool> callBack)
	{
		base.Init(taskId, nodeId, contentData, callBack);
		m_eventHandler = m_taskCore.GetBaseHandle<TaskNPCEventHandler>();
		EventAdapter<EWorldObjectEvent>.instance.RegisterEvent(EWorldObjectEvent.WorldUnitGameObjectChange, OnWorldUnitChange);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.LateUpdateTaskServerData, OnTaskDataChanged);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskChangeTraceTask, OnTaskTraceChanged);
	}

	public override void Update()
	{
		base.Update();
	}

	public override void Execute()
	{
		base.Execute();
		TaskCondStoryOpenTaskData contentData = GetContentData<TaskCondStoryOpenTaskData>();
		base.RegisterLinstener(TryToExecute, needPaused: false, CanAllowBattleStoryEntry(contentData));
		InitSetData();
	}

	public override void Refresh()
	{
		base.Refresh();
		if (!GetState() || IsComplate() || IsStepOver())
		{
			return;
		}
		TaskCondStoryOpenTaskData contentData = GetContentData<TaskCondStoryOpenTaskData>();
		if (contentData != null)
		{
			if (contentData.isNowCreate && contentData.npcData != null)
			{
				TryCreateTaskNpc(contentData.npcData);
			}
			if (contentData.hasTime)
			{
				SetTimeHourListener(isListen: true);
				TaskNodeParamHandler baseHandle = m_taskCore.GetBaseHandle<TaskNodeParamHandler>();
				TimeCallBack(baseHandle.GetNowTaskTimeDay(), forceRefresh: true);
			}
			else
			{
				ChangeTaskNPCStartState(isSet: true, forceRefresh: true);
			}
		}
	}

	protected override void TryToExecute()
	{
		WorldAdapter.UnRegisterCallBack(m_taskId, m_nodeId, index);
		TaskCondStoryOpenTaskData contentData = GetContentData<TaskCondStoryOpenTaskData>();
		if (contentData.isNowCreate)
		{
			TryCreateTaskNpc(contentData.npcData);
		}
		if (contentData.hasTime)
		{
			TaskNodeParamHandler baseHandle = m_taskCore.GetBaseHandle<TaskNodeParamHandler>();
			m_startDay = baseHandle.GetNowTaskTimeDay();
			SetTimeHourListener(isListen: true);
			TimeCallBack(m_startDay, forceRefresh: false);
		}
		else
		{
			ChangeTaskNPCStartState(isSet: true);
		}
	}

	private void OnTimeHourChange(EWorldEvent id, VarList args)
	{
		if (m_taskCore == null || m_taskCore.IsDisposed)
		{
			SetTimeHourListener(isListen: false);
			return;
		}
		TaskNodeParamHandler baseHandle = m_taskCore.GetBaseHandle<TaskNodeParamHandler>();
		TimeCallBack(baseHandle.GetNowTaskTimeDay(), forceRefresh: false);
	}

	private void SetTimeHourListener(bool isListen)
	{
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnTimeHourChange, OnTimeHourChange);
		if (isListen)
		{
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnTimeHourChange, OnTimeHourChange);
		}
	}

	public void TriggerOver(bool isTrigger = true)
	{
		if (m_isPlayStory)
		{
			return;
		}
		TaskCondStoryOpenTaskData contentData = GetContentData<TaskCondStoryOpenTaskData>();
		if (contentData.isRangeCheck && HasPlayerControlStoryInCurrentNode(contentData.storyId) && IsAllHeroDead())
		{
			m_WaitReviveRangeRetry = true;
			return;
		}
		m_TaskTipRequestedShow = false;
		SetTaskTipShow(m_EntityHandle, isShow: false);
		if (contentData.storyId == 0)
		{
			Complate();
			StepOver();
			ChangeTaskNPCStartState(isSet: false);
			if (contentData.isNowCreate)
			{
				m_taskCore.GetBaseHandle<TaskObjectControlHandler>().RemoveTaskNpc(contentData.npcData, m_taskId);
			}
			return;
		}
		TDStory data = TDBaseTable<TDStoryTable, TDStory, int>.GetData(contentData.storyId);
		bool flag = data.rowOffset > 0;
		if (!flag || !TaskStoryBattlePolicy.IsPlayerControlStoryType(data.storyType))
		{
			PlayOriginalStory(contentData);
		}
		else if (!contentData.isRangeCheck)
		{
			PlayOriginalStory(contentData);
		}
		else
		{
			if (m_StoryBattleContext != null)
			{
				return;
			}
			if (TaskStoryBattleCoordinator.EvaluateAndPrepare(m_taskId, contentData.storyId, flag, TaskStoryTriggerSource.TaskEntityStoryOpenTask, out m_StoryBattleContext).Action == ETaskStoryBattleAction.Block)
			{
				SetTaskTipShow(m_EntityHandle, isShow: true);
				return;
			}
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

	public bool IsPreAcceptStoryPlaying()
	{
		return m_isPlayStory;
	}

	public void DisableTaskAccept()
	{
		TaskCondStoryOpenTaskData contentData = GetContentData<TaskCondStoryOpenTaskData>();
		if (contentData == null)
		{
			return;
		}
		SetTimeHourListener(isListen: false);
		m_TaskTipRequestedShow = false;
		SetTaskTipShow(m_EntityHandle, isShow: false);
		if (m_RegData != null)
		{
			ChangeTaskNPCStartState(isSet: false);
		}
		else
		{
			long npcId = contentData.npcId;
			if (contentData.isNowCreate && contentData.npcData != null)
			{
				npcId = contentData.npcData.createNpcId;
			}
			AzurWorld.TaskMgr.RemoveStartNpcIdList(m_taskId, npcId, contentData.isNowCreate);
		}
		if (!m_isPlayStory && contentData.isNowCreate && contentData.npcData != null)
		{
			m_taskCore.GetBaseHandle<TaskObjectControlHandler>().RemoveTaskNpc(contentData.npcData, m_taskId);
		}
	}

	private void PlayPreparedStory(TaskStoryBattleContext requestContext)
	{
		TaskCondStoryOpenTaskData contentData = GetContentData<TaskCondStoryOpenTaskData>();
		SetTaskTipShow(m_EntityHandle, isShow: false);
		m_isPlayStory = true;
		WaitFlowPlayStoryHandler handler = AzurWorld.StoryMgr.GetHandler<WaitFlowPlayStoryHandler>();
		StoryCallPlayParam playParam = new StoryCallPlayParam();
		int callbackVersion = version;
		handler.PlayStory(contentData.storyId.ToString(), isContinuous: false, null, null, (StoryReturnParam param) =>
		{
			TaskStoryBattleCoordinator.ConfirmStoryEnded(requestContext);
			PlayStoryOver(callbackVersion, param);
		}, playParam, (bool started) =>
		{
			OnStoryStartResult(requestContext, started);
		}, () => IsCurrentStoryRequest(callbackVersion) && TaskStoryBattleCoordinator.CanStartStory(requestContext));
	}

	private void PlayOriginalStory(TaskCondStoryOpenTaskData data)
	{
		SetTaskTipShow(m_EntityHandle, isShow: false);
		m_isPlayStory = true;
		WaitFlowPlayStoryHandler handler = AzurWorld.StoryMgr.GetHandler<WaitFlowPlayStoryHandler>();
		StoryCallPlayParam playParam = new StoryCallPlayParam();
		int callbackVersion = version;
		handler.PlayStory(data.storyId.ToString(), isContinuous: false, null, null, (StoryReturnParam param) =>
		{
			PlayStoryOver(callbackVersion, param);
		}, playParam, null, () => IsCurrentStoryRequest(callbackVersion));
	}

	private void OnDeferredStoryCancelled(TaskStoryBattleContext requestContext)
	{
		if (m_StoryBattleContext == requestContext)
		{
			TaskCondStoryOpenTaskData contentData = GetContentData<TaskCondStoryOpenTaskData>();
			m_WaitReviveRangeRetry = contentData != null && contentData.isRangeCheck && requestContext.CancelReason == ETaskStoryBattleCancelReason.HeroAllDead;
			m_StoryBattleContext = null;
			SetTaskTipShow(m_EntityHandle, isShow: true);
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

	private void OnTransferSceneEnd(EGameFlowEvent id, VarList args)
	{
		if (m_WaitReviveRangeRetry)
		{
			m_WaitReviveRangeRetry = false;
			TryTriggerIfPlayerAlreadyInRange();
		}
	}

	private void TryTriggerIfPlayerAlreadyInRange()
	{
		if (!IsComplate() && !m_isPlayStory && IsPlayerInStoryTriggerRange())
		{
			TriggerOver();
		}
	}

	public bool IsPlayerInStoryTriggerRange()
	{
		TaskCondStoryOpenTaskData contentData = GetContentData<TaskCondStoryOpenTaskData>();
		if (contentData == null || !contentData.isRangeCheck)
		{
			return false;
		}
		if (((m_RegData != null) ? m_RegData.sceneId : GetRegisterSceneId(contentData)) != AzurWorld.Instance.CurWorldId)
		{
			return false;
		}
		PlayerMapInfo playerMapInfo = AzurWorld.playerMgr?.myPlayerData?.mapData;
		if (playerMapInfo == null)
		{
			return false;
		}
		WorldUnit worldUnit = null;
		TaskObjectControlHandler baseHandle = m_taskCore.GetBaseHandle<TaskObjectControlHandler>();
		if (baseHandle == null)
		{
			return false;
		}
		long creatNpcId = ((contentData.isNowCreate && contentData.npcData != null) ? contentData.npcData.createNpcId : contentData.npcId);
		if (baseHandle.GetTaskWorldObject(m_taskId, creatNpcId) is TaskNpcObject taskNpcObject)
		{
			worldUnit = taskNpcObject.GetTaskWorldUnit();
		}
		else if (!contentData.isNowCreate)
		{
			worldUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit(contentData.npcId);
		}
		Vector3 tarPos;
		if (worldUnit != null)
		{
			tarPos = worldUnit.GetCurrentPos();
		}
		else if (contentData.isNowCreate && contentData.npcData != null)
		{
			tarPos = contentData.npcData.vecPos;
		}
		else
		{
			if (contentData.mapData?.targetPos == null)
			{
				return false;
			}
			tarPos = contentData.mapData.targetPos.ToVector3();
		}
		return WorldHelper.IsInRange(playerMapInfo.GetPlayerPosition(), tarPos, contentData.rangeLength);
	}

	private bool CanAllowBattleStoryEntry(TaskCondStoryOpenTaskData data)
	{
		if (data == null || !data.isRangeCheck || !HasPlayerControlStoryInCurrentNode(data.storyId))
		{
			return false;
		}
		if (data.isNowCreate)
		{
			if (data.npcData != null)
			{
				return !data.npcData.hideInBattle;
			}
			return false;
		}
		if (data.mapData == null || !data.mapData.isClientCreate)
		{
			return true;
		}
		TaskObjectControlHandler baseHandle = m_taskCore.GetBaseHandle<TaskObjectControlHandler>();
		if (baseHandle == null)
		{
			return false;
		}
		TaskNpcObject obj = baseHandle.GetTaskWorldObject(m_taskId, data.npcId) as TaskNpcObject;
		if (obj == null)
		{
			return true;
		}
		return obj.taskNpcData?.hideInBattle != true;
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
			m_isPlayStory = false;
			SetTaskTipShow(m_EntityHandle, isShow: true);
		}
	}

	private bool IsCurrentStoryRequest(int callbackVersion)
	{
		if (version == callbackVersion && GetContentData<TaskCondStoryOpenTaskData>() != null)
		{
			return !AzurWorld.TaskMgr.IsFullReconnectPending;
		}
		return false;
	}

	private void PlayStoryOver(int callbackVersion, StoryReturnParam param)
	{
		if (!IsCurrentStoryRequest(callbackVersion))
		{
			return;
		}
		m_isPlayStory = false;
		TaskCondStoryOpenTaskData contentData = GetContentData<TaskCondStoryOpenTaskData>();
		if (contentData.storyTag == param.EndTag || contentData.storyTag <= 0)
		{
			Complate();
			ChangeTaskNPCStartState(isSet: false);
			if (contentData.isNowCreate)
			{
				m_taskCore.GetBaseHandle<TaskObjectControlHandler>().RemoveTaskNpc(contentData.npcData, m_taskId);
			}
			StepOver();
		}
	}

	public override void Complate()
	{
		CancelPreparedStoryBattleContext();
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.TransferSceneEnd, OnTransferSceneEnd);
		m_WaitReviveRangeRetry = false;
		SetTimeHourListener(isListen: false);
		EventAdapter<EWorldObjectEvent>.instance.UnregisterEvent(EWorldObjectEvent.WorldUnitGameObjectChange, OnWorldUnitChange);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.LateUpdateTaskServerData, OnTaskDataChanged);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskChangeTraceTask, OnTaskTraceChanged);
		SetTaskNpcTimeVisible(isVisible: true, 0uL);
		base.Complate();
	}

	public override void Delete()
	{
		SetTaskNpcTimeVisible(isVisible: true, 0uL);
		m_TaskNpcTimeVisible = true;
		m_isPlayStory = false;
		CancelPreparedStoryBattleContext();
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.TransferSceneEnd, OnTransferSceneEnd);
		m_WaitReviveRangeRetry = false;
		SetTimeHourListener(isListen: false);
		EventAdapter<EWorldObjectEvent>.instance.UnregisterEvent(EWorldObjectEvent.WorldUnitGameObjectChange, OnWorldUnitChange);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.LateUpdateTaskServerData, OnTaskDataChanged);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskChangeTraceTask, OnTaskTraceChanged);
		m_EntityHandle = null;
		m_InteractSId = 0;
		m_startDay = 0;
		m_Inited = false;
		m_TaskTipRequestedShow = false;
		m_TaskAcceptEnabled = false;
		if (m_RegData != null)
		{
			TaskCondStoryOpenTaskData contentData = GetContentData<TaskCondStoryOpenTaskData>();
			if (contentData != null && contentData.isNowCreate)
			{
				m_eventHandler.RemoveLocalTaskNpcEvent(m_RegData);
			}
			else
			{
				m_eventHandler.RemoveTaskNpcEvent(m_RegData);
			}
			m_RegData = null;
		}
		m_UnitIdInit = false;
		m_UnitId = 0uL;
		base.Delete();
	}

	private void CancelPreparedStoryBattleContext()
	{
		if (m_StoryBattleContext != null)
		{
			TaskStoryBattleCoordinator.Cancel(m_StoryBattleContext);
			m_StoryBattleContext = null;
		}
	}

	public override TaskInfoData GetProgress()
	{
		TaskInfoData progress = base.GetProgress();
		TaskCondStoryOpenTaskData contentData = GetContentData<TaskCondStoryOpenTaskData>();
		progress.hasTime = contentData.hasTime;
		progress.startTime = contentData.startTime;
		progress.endTime = contentData.endTime;
		progress.isJumpDay = contentData.isJumpDay;
		return progress;
	}

	public override bool IsComplate()
	{
		return m_isComplate;
	}

	private RegistEventData GetEventData(TaskCondStoryOpenTaskData triggerData)
	{
		RegistEventData registerData = m_taskCore.GetBaseHandle<TaskNPCEventHandler>().GetRegisterData();
		registerData.npcId = (triggerData.isNowCreate ? triggerData.npcData.createNpcId : triggerData.npcId);
		registerData.sceneId = GetRegisterSceneId(triggerData);
		if (registerData.sceneId <= 0)
		{
			if (triggerData.mapData != null)
			{
				_ = triggerData.mapData.sceneId;
			}
			if (triggerData.npcData != null)
			{
				_ = triggerData.npcData.sceneId;
			}
			_ = registerData.sceneId;
			_ = 0;
		}
		registerData.eventId = 12;
		registerData.taskId = m_taskId;
		registerData.nodeId = m_nodeId;
		registerData.index = index;
		registerData.rangeCheck = triggerData.isRangeCheck;
		registerData.rangeLength = triggerData.rangeLength;
		registerData.allowBattleInteract = CanAllowBattleStoryEntry(triggerData);
		try
		{
			registerData.btnText = TDTaskTargetTable.GetDataBtnText(triggerData.conditionInfoId);
		}
		catch (Exception ex)
		{
			registerData.btnText = "Error Buttton Text";
			MJLog.LogError(ex.ToString());
		}
		registerData.eventFunc = TriggerOver;
		registerData.handlFunc = HandleFunc;
		registerData.interactAddCb = OnInteractAdd;
		return registerData;
	}

	private int GetRegisterSceneId(TaskCondStoryOpenTaskData triggerData)
	{
		int sceneId = triggerData.sceneId;
		if (triggerData.isNowCreate)
		{
			sceneId = triggerData.npcData.sceneId;
		}
		else if (sceneId == 0)
		{
			sceneId = triggerData.mapData.sceneId;
		}
		if (sceneId != 0)
		{
			return sceneId;
		}
		int curWorldId = AzurWorld.proxyCenter.curWorldId;
		if (curWorldId <= 0)
		{
			return 0;
		}
		return curWorldId;
	}

	private void OnInteractAdd(int arg2)
	{
		m_RegData.registerSid = arg2;
	}

	private bool IsCurrentTaskNpc(WorldUnit unit)
	{
		if (m_RegData == null || unit == null)
		{
			return false;
		}
		TaskCondStoryOpenTaskData contentData = GetContentData<TaskCondStoryOpenTaskData>();
		int num = m_RegData.sceneId;
		if (num <= 0 && contentData != null)
		{
			num = GetRegisterSceneId(contentData);
		}
		if (num <= 0 || num != AzurWorld.Instance.CurWorldId)
		{
			return false;
		}
		if (unit.Dynamic)
		{
			WorldUnit worldUnit = (m_taskCore.GetBaseHandle<TaskObjectControlHandler>().GetTaskWorldObject(m_taskId, m_RegData.npcId) as TaskNpcObject)?.GetTaskWorldUnit();
			if (worldUnit != null)
			{
				return worldUnit.id == unit.id;
			}
			return false;
		}
		int num2 = TaskDerivedIdUtility.ToLegacyIntId(m_RegData.npcId);
		return unit.WorldMapId == num2;
	}

	private void HandleFunc(WorldUnit unit, bool arg2)
	{
		if (IsCurrentTaskNpc(unit))
		{
			m_Inited = true;
			WorldEntity instance = unit.GetInstance<WorldEntity>();
			if (instance == null)
			{
				m_UnitId = unit.id;
				m_UnitIdInit = true;
			}
			else
			{
				SetTaskTipShow(instance.BindHandle, isShow: true);
			}
		}
	}

	private void OnTaskTraceChanged(ETaskEvent id, VarList args)
	{
		RefreshTaskTipShow();
	}

	private void OnTaskDataChanged(ETaskEvent id, VarList args)
	{
		RefreshTaskTipShow();
	}

	private void RefreshTaskTipShow()
	{
		if (m_EntityHandle != null && m_EntityHandle.IsValid())
		{
			SetTaskTipShow(m_EntityHandle, m_TaskTipRequestedShow);
		}
	}

	private bool HasValidTaskTipHandle()
	{
		if (m_EntityHandle != null && m_EntityHandle.IsValid())
		{
			return m_EntityHandle.entity != null;
		}
		return false;
	}

	private void TryRestoreTaskNpcRuntimeState(TaskCondStoryOpenTaskData data)
	{
		if (data == null || m_RegData == null || m_RegData.sceneId != AzurWorld.Instance.CurWorldId)
		{
			return;
		}
		WorldUnit worldUnit = null;
		if (data.isNowCreate)
		{
			if (m_taskCore.GetBaseHandle<TaskObjectControlHandler>().GetTaskWorldObject(m_taskId, data.npcData.createNpcId) is TaskNpcObject taskNpcObject && !taskNpcObject.TryRefreshAndGetRuntimeReadyWorldUnit(out worldUnit, requirePendingInteractEvent: true))
			{
				worldUnit = null;
			}
		}
		else
		{
			int objId = TaskDerivedIdUtility.ToLegacyIntId(m_RegData.npcId);
			worldUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit(objId);
		}
		if (worldUnit != null)
		{
			HandleFunc(worldUnit, arg2: true);
		}
	}

	private void OnWorldUnitChange(EWorldObjectEvent eventType, VarList args)
	{
		if (args.GetBool(2))
		{
			ulong num = args.GetUlong(0);
			SetTaskNpcTimeVisible(m_TaskNpcTimeVisible, num);
			if (m_UnitIdInit && m_UnitId == num && m_UnitIdInit)
			{
				WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(m_UnitId);
				HandleFunc(worldUnit, arg2: true);
			}
		}
	}

	private bool TimeCallBack(int nowDay, bool forceRefresh)
	{
		TaskCondStoryOpenTaskData contentData = GetContentData<TaskCondStoryOpenTaskData>();
		if (contentData.isJumpDay && contentData.jumpDay > 0 && nowDay - m_startDay < contentData.jumpDay)
		{
			m_TaskNpcTimeVisible = false;
			SetTaskNpcTimeVisible(isVisible: false, 0uL);
			ChangeTaskNPCStartState(isSet: false);
			return false;
		}
		float nowGameTime = m_taskCore.GetBaseHandle<TaskNodeParamHandler>().GetNowGameTime();
		bool flag = (m_TaskNpcTimeVisible = nowGameTime >= (float)contentData.startTime && nowGameTime < (float)contentData.endTime);
		SetTaskNpcTimeVisible(flag, 0uL);
		if (flag)
		{
			ChangeTaskNPCStartState(isSet: true, forceRefresh);
		}
		else
		{
			ChangeTaskNPCStartState(isSet: false);
		}
		return flag;
	}

	private void SetTaskNpcTimeVisible(bool isVisible, ulong worldUnitId = 0uL)
	{
		TaskCondStoryOpenTaskData contentData = GetContentData<TaskCondStoryOpenTaskData>();
		if (contentData != null && contentData.hasTime && contentData.isNowCreate && contentData.npcData != null && m_taskCore != null && !m_taskCore.IsDisposed)
		{
			TaskNpcObject taskNpcObject = m_taskCore.GetBaseHandle<TaskObjectControlHandler>()?.GetTaskWorldObject(m_taskId, contentData.npcData.createNpcId) as TaskNpcObject;
			WorldUnit worldUnit = taskNpcObject?.GetTaskWorldUnit();
			if (worldUnit != null && !worldUnit.IsDispose() && (worldUnitId == 0L || worldUnit.id == worldUnitId))
			{
				taskNpcObject.SetVisableObject(isVisible, EEntityHideSource.TaskNpcTime);
			}
		}
	}

	private void ChangeTaskNPCStartState(bool isSet, bool forceRefresh = false)
	{
		TaskCondStoryOpenTaskData contentData = GetContentData<TaskCondStoryOpenTaskData>();
		TaskManager taskMgr = AzurWorld.TaskMgr;
		if (m_RegData == null)
		{
			m_RegData = GetEventData(contentData);
		}
		else if (m_RegData.sceneId <= 0)
		{
			m_RegData.sceneId = GetRegisterSceneId(contentData);
		}
		if (isSet && m_RegData.sceneId <= 0)
		{
			return;
		}
		if (!contentData.isNowCreate)
		{
			_ = contentData.npcId;
		}
		else
		{
			_ = contentData.npcData.createNpcId;
		}
		_ = m_RegData.sceneId;
		bool flag = m_TaskAcceptEnabled != isSet;
		bool flag2 = HasValidTaskTipHandle();
		if ((flag | forceRefresh) || !isSet || m_Inited)
		{
		}
		if (contentData.isNowCreate)
		{
			if (isSet)
			{
				if (m_Inited && HasValidTaskTipHandle() && !forceRefresh)
				{
					return;
				}
				m_eventHandler.SetTaskCreateNpcEvent(m_RegData);
				TryRestoreTaskNpcRuntimeState(contentData);
				taskMgr.SetStartNpcIdList(m_taskId, contentData.npcData.createNpcId, contentData.isNowCreate, contentData.npcData.sceneId, contentData.npcData.vecPos);
			}
			else
			{
				m_InteractSId = 0;
				m_Inited = false;
				m_eventHandler.RemoveLocalTaskNpcEvent(m_RegData);
				m_RegData = null;
				taskMgr.RemoveStartNpcIdList(m_taskId, contentData.npcData.createNpcId, contentData.isNowCreate);
			}
		}
		else if (isSet)
		{
			if (m_Inited && HasValidTaskTipHandle() && !forceRefresh)
			{
				return;
			}
			m_eventHandler.SetTaskNpcEvent(m_RegData);
			TryRestoreTaskNpcRuntimeState(contentData);
			WorldUnit worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit(contentData.npcId);
			taskMgr.SetStartNpcIdList(m_taskId, contentData.npcId, contentData.isNowCreate, contentData.mapData.sceneId, worldMapUnit?.GetCurrentPos() ?? Vector3.zero);
		}
		else
		{
			m_InteractSId = 0;
			m_Inited = false;
			m_eventHandler.RemoveTaskNpcEvent(m_RegData);
			m_RegData = null;
			taskMgr.RemoveStartNpcIdList(m_taskId, contentData.npcId, contentData.isNowCreate);
		}
		m_TaskAcceptEnabled = isSet;
	}

	private void SetTaskTipShow(EntityHandle handle, bool isShow)
	{
		if (handle != null && handle.IsValid())
		{
			m_EntityHandle = handle;
			m_TaskTipRequestedShow = isShow;
			if (TDBaseTable<TDTaskTable, TDTask, int>.GetData(m_taskId).worldShow == 1)
			{
				TaskTipHUDArgs taskTipHUDArgs = ClassManager.Get<TaskTipHUDArgs>();
				AzurWorld.TaskMgr.GetIsTraceTask(m_taskId);
				AzurWorld.TaskMgr.HasExecuteTaskById(m_taskId);
				AzurWorld.TaskMgr.IsFinishTask(m_taskId);
				taskTipHUDArgs.IsShow = AzurWorld.TaskMgr.ShouldShowNpcStartTaskTip(m_taskId, isShow);
				taskTipHUDArgs.TaskId = m_taskId;
				handle.entity.Transmit(ETransmitType.TaskTipHUD, taskTipHUDArgs);
				taskTipHUDArgs.Free();
			}
		}
	}

	private void InitSetData()
	{
		TaskCondStoryOpenTaskData contentData = GetContentData<TaskCondStoryOpenTaskData>();
		if (contentData != null)
		{
			AzurWorld.TaskMgr.SetStartNpcIdList(m_taskId, contentData.npcData.createNpcId, contentData.isNowCreate, contentData.npcData.sceneId, contentData.npcData.vecPos);
		}
	}
}
