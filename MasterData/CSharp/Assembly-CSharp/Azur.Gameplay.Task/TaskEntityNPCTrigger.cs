using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.Task.TaskEventRegisterData;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Story;

namespace Azur.Gameplay.Task;

public class TaskEntityNPCTrigger : TaskEntityBase, ITaskStoryRangeEntryValidator
{
	private int m_InteractSId;

	private bool m_PlayingStory;

	private TaskStoryBattleContext m_StoryBattleContext;

	private bool m_WaitReviveRangeRetry;

	private RegistEventData m_RegData;

	private TaskCondNPCTriggerData triggerData => GetContentData<TaskCondNPCTriggerData>();

	public bool IsAutomaticRangeTrigger
	{
		get
		{
			if (triggerData != null)
			{
				return triggerData.rangeCheck;
			}
			return false;
		}
	}

	public override void Creat()
	{
		base.Creat();
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskObjectReadyRefresh, OnTaskObjectReadyRefresh);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.TransferSceneEnd, OnTransferSceneEnd);
	}

	public override void Init(int taskId, int nodeId, TaskContentBaseData contentData, Action<bool> callBack)
	{
		base.Init(taskId, nodeId, contentData, callBack);
		m_eventHandler = m_taskCore.GetBaseHandle<TaskNPCEventHandler>();
		if (GetTriggerTimeData(triggerData, out var _, out var _))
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
		OnTimeHourChange(EWorldEvent.OnTimeHourChange, null);
		StepOver();
	}

	public override void Refresh()
	{
		base.Refresh();
		if (!IsComplate())
		{
			OnTimeHourChange(EWorldEvent.OnTimeHourChange, null);
		}
	}

	private void OnInteractAdd(int arg2)
	{
		m_RegData.registerSid = arg2;
	}

	private void OnTimeHourChange(EWorldEvent id, VarList _)
	{
		if (IsComplate())
		{
			RemoveEvent();
		}
		else if (IsCanCreateTrigger())
		{
			AddEvent();
		}
		else
		{
			RemoveEvent();
		}
	}

	private bool IsCanCreateTrigger()
	{
		if (!GetTriggerTimeData(triggerData, out var startTime, out var endTime))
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
		if ((triggerData.rangeCheck && !m_taskStore.GetIsTraceTask(m_taskId)) || IsRangeInteractTemporarilyDisabled())
		{
			return;
		}
		if (triggerData.rangeCheck && HasPlayerControlStoryInCurrentNode(triggerData.storyId) && IsAllHeroDead())
		{
			m_WaitReviveRangeRetry = true;
		}
		else if (triggerData.storyId == 0)
		{
			SendServerMsgCompelete();
			OnTimeHourChange(EWorldEvent.OnTimeHourChange, null);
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
			else if (!triggerData.rangeCheck)
			{
				PlayOriginalStory();
			}
			else if (m_StoryBattleContext == null && TaskStoryBattleCoordinator.EvaluateAndPrepare(m_taskId, triggerData.storyId, flag, TaskStoryTriggerSource.TaskEntityNPCTrigger, out m_StoryBattleContext).Action != ETaskStoryBattleAction.Block)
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

	private void PlayPreparedStory(TaskStoryBattleContext requestContext)
	{
		m_PlayingStory = true;
		WaitFlowPlayStoryHandler handler = AzurWorld.StoryMgr.GetHandler<WaitFlowPlayStoryHandler>();
		int callbackVersion = version;
		handler.PlayStory(triggerData.storyId.ToString(), isContinuous: false, null, null, (StoryReturnParam param) =>
		{
			TaskStoryBattleCoordinator.ConfirmStoryEnded(requestContext);
			OnPlayStoryOver(callbackVersion, param);
		}, null, (bool started) =>
		{
			OnStoryStartResult(requestContext, started);
		}, () => IsCurrentStoryRequest(callbackVersion) && TaskStoryBattleCoordinator.CanStartStory(requestContext));
	}

	private void PlayOriginalStory()
	{
		m_PlayingStory = true;
		WaitFlowPlayStoryHandler handler = AzurWorld.StoryMgr.GetHandler<WaitFlowPlayStoryHandler>();
		int callbackVersion = version;
		handler.PlayStory(triggerData.storyId.ToString(), isContinuous: false, null, null, (StoryReturnParam param) =>
		{
			OnPlayStoryOver(callbackVersion, param);
		}, null, null, () => IsCurrentStoryRequest(callbackVersion));
	}

	private void OnDeferredStoryCancelled(TaskStoryBattleContext requestContext)
	{
		if (m_StoryBattleContext == requestContext)
		{
			m_WaitReviveRangeRetry = triggerData.rangeCheck && requestContext.CancelReason == ETaskStoryBattleCancelReason.HeroAllDead;
			m_StoryBattleContext = null;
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

	private bool IsRangeInteractTemporarilyDisabled()
	{
		if (triggerData == null || !triggerData.rangeCheck || m_RegData == null)
		{
			return false;
		}
		int objId = TaskDerivedIdUtility.ToLegacyIntId(m_RegData.npcId);
		InteractionComponent interactionComponent = AzurWorld.WorldMapMgr.GetWorldMapUnit(objId)?.GetComponent<InteractionComponent>();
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

	public bool IsPlayerInStoryTriggerRange()
	{
		if (triggerData == null || !triggerData.rangeCheck || !m_taskStore.GetIsTraceTask(m_taskId))
		{
			return false;
		}
		if (((m_RegData != null) ? m_RegData.sceneId : (triggerData.mapData?.sceneId ?? 0)) != AzurWorld.Instance.CurWorldId)
		{
			return false;
		}
		PlayerMapInfo playerMapInfo = AzurWorld.playerMgr?.myPlayerData?.mapData;
		if (playerMapInfo == null)
		{
			return false;
		}
		TaskObjectControlHandler baseHandle = m_taskCore.GetBaseHandle<TaskObjectControlHandler>();
		if (baseHandle == null)
		{
			return false;
		}
		WorldUnit worldUnit = (baseHandle.GetTaskWorldObject(m_taskId, triggerData.npcId) as TaskNpcObject)?.GetTaskWorldUnit() ?? AzurWorld.WorldMapMgr.GetWorldMapUnit(triggerData.npcId);
		if (worldUnit == null)
		{
			return false;
		}
		return WorldHelper.IsInRange(playerMapInfo.GetPlayerPosition(), worldUnit.GetCurrentPos(), triggerData.rangeLength);
	}

	private bool CanAllowBattleStoryEntry()
	{
		if (!triggerData.rangeCheck || !HasPlayerControlStoryInCurrentNode(triggerData.storyId))
		{
			return false;
		}
		if (triggerData.mapData == null || !triggerData.mapData.isClientCreate)
		{
			return true;
		}
		TaskObjectControlHandler baseHandle = m_taskCore.GetBaseHandle<TaskObjectControlHandler>();
		if (baseHandle == null)
		{
			return false;
		}
		TaskNpcObject obj = baseHandle.GetTaskWorldObject(m_taskId, triggerData.npcId) as TaskNpcObject;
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
		if (!started & flag)
		{
			m_PlayingStory = false;
		}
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
		if (IsCurrentStoryRequest(callbackVersion))
		{
			m_PlayingStory = false;
			if (triggerData.storyTag <= 0 || triggerData.storyTag == param.EndTag)
			{
				SendServerMsgCompelete();
				RemoveEvent();
			}
		}
	}

	public override bool IsComplate()
	{
		int entityComplateValue = m_taskStore.GetEntityComplateValue(m_taskId, m_nodeId, index);
		m_isComplate = triggerData.count <= entityComplateValue;
		return m_isComplate;
	}

	public override void Complate()
	{
		CancelPreparedStoryBattleContext();
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.TransferSceneEnd, OnTransferSceneEnd);
		m_WaitReviveRangeRetry = false;
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnTimeHourChange, OnTimeHourChange);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskObjectReadyRefresh, OnTaskObjectReadyRefresh);
		RemoveEvent();
		base.Complate();
	}

	public override void Delete()
	{
		CancelPreparedStoryBattleContext();
		m_PlayingStory = false;
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.TransferSceneEnd, OnTransferSceneEnd);
		m_WaitReviveRangeRetry = false;
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnTimeHourChange, OnTimeHourChange);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskObjectReadyRefresh, OnTaskObjectReadyRefresh);
		RemoveEvent();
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
		progress.hasTime = triggerData.hasTime;
		progress.startTime = triggerData.startTime;
		progress.endTime = triggerData.endTime;
		return progress;
	}

	private void AddEvent()
	{
		if (!IsComplate())
		{
			if (m_RegData == null)
			{
				m_RegData = GetRegisterData();
			}
			m_eventHandler.SetTaskNpcEvent(m_RegData);
		}
	}

	private void RemoveEvent()
	{
		m_eventHandler.RemoveTaskNpcEvent(m_RegData);
		m_RegData = null;
	}

	private void OnTaskObjectReadyRefresh(ETaskEvent id, VarList args)
	{
		if (!IsComplate())
		{
			RefreshNpcEvent();
			TryTriggerIfPlayerAlreadyInRange();
		}
	}

	private void RefreshNpcEvent()
	{
		if (m_RegData == null)
		{
			m_RegData = GetRegisterData();
		}
		if (m_RegData != null)
		{
			m_eventHandler.SetTaskNpcEvent(m_RegData);
		}
	}

	private void SendServerMsgCompelete()
	{
		int callbackVersion = version;
		m_taskStore.ReqDoTaskIndexStep(triggerData.conditionId, triggerData.npcId, m_taskId, m_nodeId, index, (int errorcode, object msgdata) =>
		{
			OnTaskCompelete(callbackVersion, errorcode, msgdata);
		});
	}

	private void OnTaskCompelete(int callbackVersion, int errorcode, object msgdata)
	{
		if (callbackVersion == version && triggerData != null && !AzurWorld.TaskMgr.IsFullReconnectPending && errorcode != 0)
		{
			OnTimeHourChange(EWorldEvent.OnTimeHourChange, null);
		}
	}

	private bool GetTriggerTimeData(TaskCondNPCTriggerData triggerData, out int startTime, out int endTime)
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

	private RegistEventData GetRegisterData()
	{
		RegistEventData registerData = m_taskCore.GetBaseHandle<TaskNPCEventHandler>().GetRegisterData();
		registerData.npcId = triggerData.npcId;
		registerData.sceneId = triggerData.mapData.sceneId;
		registerData.eventId = 13;
		registerData.taskId = m_taskId;
		registerData.nodeId = m_nodeId;
		registerData.index = index;
		registerData.rangeCheck = triggerData.rangeCheck;
		registerData.rangeLength = triggerData.rangeLength;
		registerData.allowBattleInteract = CanAllowBattleStoryEntry();
		registerData.btnText = TDTaskTargetTable.GetDataBtnText(triggerData.conditionInfoId);
		registerData.eventFunc = TriggerOver;
		registerData.interactAddCb = OnInteractAdd;
		return registerData;
	}
}
