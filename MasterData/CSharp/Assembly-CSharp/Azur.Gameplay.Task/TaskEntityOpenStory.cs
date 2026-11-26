using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Story;
using Lens.Gameplay.UI.BlackMask;
using Runtime.Collision;
using Runtime.Geometry;
using Runtime.Geometry.Extension;
using UnityEngine;

namespace Azur.Gameplay.Task;

public class TaskEntityOpenStory : TaskEntityBase, ICollisionFieldTrigger, ICollisionTrigger, ICollisionField, ICollisionComponent, IHandles
{
	private TaskOpenStoryData m_CachedData;

	private bool m_StoryOverHandled;

	private TaskStoryBattleContext m_StoryBattleContext;

	private int m_executeSession;

	private bool m_StoryEndRecoveryPending;

	private TaskMapTriggerData m_TriggerData;

	private bool m_IsNpcCreatedCheckOk;

	private bool m_NeedCheckPlayerRange;

	private bool m_IsPlayerRangeCheckOk;

	private bool m_WaitReviveRangeRetry;

	private bool m_HasConditionStoryTrigger;

	private ITaskStoryRangeEntryValidator m_ConditionRangeValidator;

	private bool m_IsRegisterTrigger;

	public TaskObjectControlHandler m_npcHandle => m_taskCore.GetBaseHandle<TaskObjectControlHandler>();

	public bool m_Triggered { get; set; }

	public HashSet<ICollisionComponent> m_TriggerComparision { get; set; }

	public ECollisionMask kMask => ECollisionMask.Hero;

	public ISDF m_ShapeWS { get; set; }

	public GBox m_BoundsWS { get; set; }

	public GSphere m_SphereWS { get; set; }

	public HashSet<ICollisionProbe> m_TriggeredProbes { get; set; }

	public override void Creat()
	{
		base.Creat();
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.TransferSceneEnd, OnTransferSceneEnd);
	}

	public override void Init(int taskId, int nodeId, TaskContentBaseData contentData, Action<bool> callBack)
	{
		base.Init(taskId, nodeId, contentData, callBack);
		m_HasConditionStoryTrigger = false;
		m_ConditionRangeValidator = null;
	}

	public void SetConditionStoryTrigger(ITaskStoryRangeEntryValidator rangeValidator)
	{
		m_HasConditionStoryTrigger = true;
		m_ConditionRangeValidator = rangeValidator;
	}

	public override void Update()
	{
		base.Update();
	}

	public override void Execute()
	{
		base.Execute();
		m_IsNpcCreatedCheckOk = NpcCreatedCheck();
		if (!m_IsNpcCreatedCheckOk)
		{
			EventAdapter<EWorldObjectEvent>.instance.RegisterEvent(EWorldObjectEvent.WorldUnitGameObjectChange, OnWorldObjChange);
		}
		if (GameFlow.inLoading)
		{
			TriggerOver();
		}
		else
		{
			base.RegisterLinstener(TriggerOver, needPaused: false, CanUseBattleCoordinator());
		}
	}

	private bool CanUseBattleCoordinator()
	{
		TaskOpenStoryData contentData = GetContentData<TaskOpenStoryData>();
		if (contentData == null)
		{
			return false;
		}
		TDStory data = TDBaseTable<TDStoryTable, TDStory, int>.GetData((int)contentData.storyId);
		return CanUseBattleCoordinator(contentData, data);
	}

	private bool CanUseBattleCoordinator(TaskOpenStoryData data, TDStory storyConfig)
	{
		if (data == null || storyConfig.rowOffset <= 0 || !TaskStoryBattlePolicy.IsPlayerControlStoryType(storyConfig.storyType))
		{
			return false;
		}
		if (m_HasConditionStoryTrigger)
		{
			if (m_ConditionRangeValidator == null)
			{
				return IsEnemyGroupNodeAfterStory(data);
			}
			return true;
		}
		if (!HasValidStoryRange(data, storyConfig))
		{
			return HasCreateBattleUnitBeforeStory(data);
		}
		return true;
	}

	private bool IsEnemyGroupNodeAfterStory(TaskOpenStoryData data)
	{
		TaskConditionNodeData taskConditionNodeData = m_taskCore.GetBaseHandle<TaskDataHandler>().GetTaskLoadData(m_taskId, isCreat: false)?.GetTaskNodeMetaData(m_nodeId) as TaskConditionNodeData;
		if (taskConditionNodeData?.conditionList != null && taskConditionNodeData.conditionList.Count == 1 && taskConditionNodeData.conditionList.get_Item(0) is TaskCondEnemiesGroupData && taskConditionNodeData.afterActionList != null)
		{
			return taskConditionNodeData.afterActionList.Contains(data);
		}
		return false;
	}

	private bool HasValidStoryRange(TaskOpenStoryData data, TDStory storyConfig)
	{
		if (data != null && storyConfig.rowOffset > 0 && storyConfig.storyType != 2 && data.storySceneId > 0 && data.storyRange > 0f && data.storyPosition != null)
		{
			return data.storyPosition.ToVector3() != Vector3.zero;
		}
		return false;
	}

	private bool HasCreateBattleUnitBeforeStory(TaskOpenStoryData data)
	{
		List<TaskContentBaseData> list = (m_taskCore.GetBaseHandle<TaskDataHandler>().GetTaskLoadData(m_taskId, isCreat: false)?.GetTaskNodeMetaData(m_nodeId) as TaskConditionNodeData)?.beforActionList;
		if (list == null)
		{
			return false;
		}
		int num = list.IndexOf(data);
		for (int i = 0; i < num; i++)
		{
			if (list.get_Item(i) is TaskCreateBattleUnitData)
			{
				return true;
			}
		}
		return false;
	}

	private void OnWorldObjChange(EWorldObjectEvent id, VarList args)
	{
		TriggerOver();
	}

	private void TriggerOver()
	{
		TaskOpenStoryData contentData = GetContentData<TaskOpenStoryData>();
		if (m_CachedData == null)
		{
			m_CachedData = contentData;
		}
		TDStory storyConfig = ((contentData == null) ? default(TDStory) : TDBaseTable<TDStoryTable, TDStory, int>.GetData((int)contentData.storyId));
		bool flag = storyConfig.rowOffset > 0;
		bool flag2 = flag && TaskStoryBattlePolicy.IsPlayerControlStoryType(storyConfig.storyType);
		bool flag3 = CanUseBattleCoordinator(contentData, storyConfig);
		m_NeedCheckPlayerRange = HasValidStoryRange(contentData, storyConfig);
		if (m_NeedCheckPlayerRange)
		{
			Vector3 vector = contentData.storyPosition.ToVector3();
			this.UpdateField(new GCylinder(new Vector3(vector.x, vector.y - 10f, vector.z), Vector3.up, 20f, contentData.storyRange));
		}
		if (m_NeedCheckPlayerRange && m_TriggerData == null)
		{
			AddTraceTrigger();
		}
		if (flag3 && IsAllHeroDead())
		{
			m_WaitReviveRangeRetry = m_NeedCheckPlayerRange || m_ConditionRangeValidator != null || IsEnemyGroupNodeAfterStory(contentData);
			if (m_NeedCheckPlayerRange && !m_IsRegisterTrigger)
			{
				this.Register();
				m_IsRegisterTrigger = true;
			}
		}
		else if (!CheckCanPlayStory())
		{
			if (!m_IsRegisterTrigger)
			{
				this.Register();
				m_IsRegisterTrigger = true;
			}
		}
		else if (!flag2)
		{
			PlayOriginalStory(contentData);
		}
		else if (!flag3)
		{
			PlayOriginalStory(contentData);
		}
		else
		{
			if (m_StoryBattleContext != null)
			{
				return;
			}
			if (TaskStoryBattleCoordinator.EvaluateAndPrepare(m_taskId, (int)contentData.storyId, flag, TaskStoryTriggerSource.TaskEntityOpenStory, out m_StoryBattleContext).Action == ETaskStoryBattleAction.Block)
			{
				if (!m_IsRegisterTrigger)
				{
					this.Register();
					m_IsRegisterTrigger = true;
				}
			}
			else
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
		TaskOpenStoryData data = m_CachedData;
		if (data == null)
		{
			OnStoryStartResult(requestContext, started: false);
			return;
		}
		int executeSession = ++m_executeSession;
		ClearEvents();
		BlackMaskManager.Instance.Close(EBlackMaskSource.TaskBlack, "TaskEntityOpenStory");
		WaitFlowPlayStoryHandler handler = AzurWorld.StoryMgr.GetHandler<WaitFlowPlayStoryHandler>();
		StoryCallPlayParam playParam = new StoryCallPlayParam
		{
			isTaskStory = true,
			isStartMaskFadeIn = !data.isSkipFadeIn
		};
		Action<bool> storyStartCallback = null;
		Func<bool> canStartCallback = null;
		if (requestContext != null)
		{
			storyStartCallback = (bool started) =>
			{
				if (IsCurrentStorySession(executeSession))
				{
					OnStoryStartResult(requestContext, started);
				}
			};
			canStartCallback = () => IsCurrentStorySession(executeSession) && TaskStoryBattleCoordinator.CanStartStory(requestContext);
		}
		Action<StoryReturnParam> playEndCallback = (StoryReturnParam param) =>
		{
			if (IsCurrentStoryCallback(executeSession))
			{
				TaskStoryBattleCoordinator.ConfirmStoryEnded(requestContext);
				if (!data.isPlayEndCb)
				{
					PlayStoryOver(executeSession, param);
				}
			}
		};
		if (data.isPlayEndCb)
		{
			handler.PlayStory(data.storyId.ToString(), data.isContinuous, null, (StoryReturnParam param) =>
			{
				PlayStoryOver(executeSession, param);
			}, playEndCallback, playParam, storyStartCallback, canStartCallback);
		}
		else
		{
			handler.PlayStory(data.storyId.ToString(), data.isContinuous, null, null, playEndCallback, playParam, storyStartCallback, canStartCallback);
		}
	}

	private void PlayOriginalStory(TaskOpenStoryData data)
	{
		if (data == null)
		{
			return;
		}
		int executeSession = ++m_executeSession;
		ClearEvents();
		BlackMaskManager.Instance.Close(EBlackMaskSource.TaskBlack, "TaskEntityOpenStory");
		WaitFlowPlayStoryHandler handler = AzurWorld.StoryMgr.GetHandler<WaitFlowPlayStoryHandler>();
		StoryCallPlayParam playParam = new StoryCallPlayParam
		{
			isTaskStory = true,
			isStartMaskFadeIn = !data.isSkipFadeIn
		};
		Func<bool> canStartCallback = () => IsCurrentStorySession(executeSession);
		MJLog.LogImportant("[TaskExec][Action][OpenStory] 请求播放剧情 task:{0} node:{1} story:{2} beginCallback:{3}", m_taskId, m_nodeId, data.storyId, data.isPlayEndCb, ELogModule.Task);
		if (data.isPlayEndCb)
		{
			handler.PlayStory(data.storyId.ToString(), data.isContinuous, null, (StoryReturnParam param) =>
			{
				PlayStoryOver(executeSession, param);
			}, null, playParam, null, canStartCallback);
		}
		else
		{
			handler.PlayStory(data.storyId.ToString(), data.isContinuous, null, null, (StoryReturnParam param) =>
			{
				PlayStoryOver(executeSession, param);
			}, playParam, null, canStartCallback);
		}
	}

	private void OnDeferredStoryCancelled(TaskStoryBattleContext requestContext)
	{
		if (m_StoryBattleContext == requestContext)
		{
			m_StoryBattleContext = null;
			m_WaitReviveRangeRetry = requestContext.CancelReason == ETaskStoryBattleCancelReason.HeroAllDead && (m_NeedCheckPlayerRange || m_ConditionRangeValidator != null || IsEnemyGroupNodeAfterStory(m_CachedData));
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
		if (!m_WaitReviveRangeRetry)
		{
			return;
		}
		m_WaitReviveRangeRetry = false;
		if (m_NeedCheckPlayerRange)
		{
			m_IsPlayerRangeCheckOk = IsPlayerInOwnStoryRange();
		}
		bool num;
		if (m_ConditionRangeValidator == null)
		{
			if (m_IsPlayerRangeCheckOk)
			{
				goto IL_0052;
			}
			num = IsEnemyGroupNodeAfterStory(m_CachedData);
		}
		else
		{
			num = m_ConditionRangeValidator.IsPlayerInStoryTriggerRange();
		}
		if (!num)
		{
			return;
		}
		goto IL_0052;
		IL_0052:
		TriggerOver();
	}

	private bool IsPlayerInOwnStoryRange()
	{
		TaskOpenStoryData taskOpenStoryData = GetContentData<TaskOpenStoryData>() ?? m_CachedData;
		TDStory storyConfig = ((taskOpenStoryData == null) ? default(TDStory) : TDBaseTable<TDStoryTable, TDStory, int>.GetData((int)taskOpenStoryData.storyId));
		if (!HasValidStoryRange(taskOpenStoryData, storyConfig) || taskOpenStoryData.storySceneId != AzurWorld.Instance.CurWorldId)
		{
			return false;
		}
		PlayerMapInfo playerMapInfo = AzurWorld.playerMgr?.myPlayerData?.mapData;
		if (playerMapInfo != null)
		{
			return WorldHelper.IsInRange(playerMapInfo.GetPlayerPosition(), taskOpenStoryData.storyPosition.ToVector3(), taskOpenStoryData.storyRange);
		}
		return false;
	}

	private void OnStoryStartResult(TaskStoryBattleContext requestContext, bool started)
	{
		_ = m_StoryBattleContext;
		TaskStoryBattleCoordinator.HandleStoryStartResult(requestContext, started);
		if (m_StoryBattleContext == requestContext)
		{
			m_StoryBattleContext = null;
		}
	}

	private bool IsCurrentStorySession(int executeSession)
	{
		if (executeSession == m_executeSession)
		{
			return GetState();
		}
		return false;
	}

	private bool IsCurrentStoryCallback(int executeSession)
	{
		if (IsCurrentStorySession(executeSession) && !IsComplate())
		{
			return !IsStepOver();
		}
		return false;
	}

	private void PlayStoryOver(int executeSession, StoryReturnParam param)
	{
		if (IsCurrentStoryCallback(executeSession))
		{
			TaskOpenStoryData taskOpenStoryData = GetContentData<TaskOpenStoryData>() ?? m_CachedData;
			if (taskOpenStoryData != null)
			{
				TaskHelper.FlushPendingTaskItemObtainFlymsgsAfterTaskStory((int)taskOpenStoryData.storyId);
				m_StoryOverHandled = true;
				MJLog.LogImportant("[TaskExec][Action][OpenStory] 任务播放剧情已正常结束 task:{0} node:{1},story:{2}", m_taskId, m_nodeId, taskOpenStoryData.storyId, ELogModule.Task);
				m_taskCore.GetBaseHandle<TaskNodeParamHandler>().CheckTaskNodeParamTag(m_taskId, m_nodeId, param.EndTag);
				_ = 0;
				StepOver();
				Complate();
			}
		}
	}

	public override void Complate()
	{
		m_StoryEndRecoveryPending = false;
		m_executeSession++;
		CancelPreparedStoryBattleContext();
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.TransferSceneEnd, OnTransferSceneEnd);
		m_WaitReviveRangeRetry = false;
		ClearEvents();
		base.Complate();
	}

	public override void Delete()
	{
		m_StoryEndRecoveryPending = false;
		m_executeSession++;
		CancelPreparedStoryBattleContext();
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.TransferSceneEnd, OnTransferSceneEnd);
		m_WaitReviveRangeRetry = false;
		ClearEvents();
		m_IsNpcCreatedCheckOk = false;
		m_NeedCheckPlayerRange = false;
		m_IsPlayerRangeCheckOk = false;
		m_Triggered = false;
		m_TriggeredProbes?.Clear();
		m_CachedData = null;
		m_StoryOverHandled = false;
		m_HasConditionStoryTrigger = false;
		m_ConditionRangeValidator = null;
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

	private void ClearEvents()
	{
		if (m_IsRegisterTrigger)
		{
			this.UnRegister();
			m_IsRegisterTrigger = false;
		}
		EventAdapter<EWorldObjectEvent>.instance.UnregisterEvent(EWorldObjectEvent.WorldUnitGameObjectChange, OnWorldObjChange);
		RemoveTraceTrigger();
	}

	private void RemoveTraceTrigger()
	{
		if (m_TriggerData != null)
		{
			AzurWorld.TaskMgr?.RemoveCustomTriggerData(m_taskId, m_nodeId, m_TriggerData);
			m_TriggerData = null;
		}
	}

	private void AddTraceTrigger()
	{
		if (m_TriggerData == null)
		{
			m_TriggerData = new TaskMapTriggerData();
			m_TriggerData.sceneId = m_CachedData.storySceneId;
			m_TriggerData.targetPos = m_CachedData.storyPosition;
			m_TriggerData.triggerRange = m_CachedData.storyRange;
			m_TriggerData.triggerType = 1;
			m_TriggerData.birthId = m_CachedData.storyBirthId;
			AzurWorld.TaskMgr.AddCustomTriggerData(m_taskId, m_nodeId, m_TriggerData, this);
			AzurWorld.TaskMgr.RefreshTaskTraceUI(forceStopAnim: true);
		}
	}

	private bool NpcCreatedCheck()
	{
		TaskOpenStoryData contentData = GetContentData<TaskOpenStoryData>();
		int num = 0;
		int num2 = 0;
		if (contentData != null && contentData.taskNpcList != null && contentData.taskNpcList.Count != 0)
		{
			num += contentData.taskNpcList.Count;
			for (int i = 0; i < contentData.taskNpcList.Count; i++)
			{
				long creatNpcId = contentData.taskNpcList.get_Item(i);
				EntityHandle entityHandle = (m_npcHandle.GetTaskWorldObject(m_taskId, creatNpcId) as TaskNpcObject)?.GetAliveEntity();
				if (entityHandle != null && entityHandle.IsValid())
				{
					num2++;
				}
			}
		}
		if (num > 0 && num2 < num)
		{
			return false;
		}
		return true;
	}

	private bool CheckCanPlayStory()
	{
		if (!m_IsNpcCreatedCheckOk)
		{
			m_IsNpcCreatedCheckOk = NpcCreatedCheck();
		}
		if (!m_IsNpcCreatedCheckOk)
		{
			return false;
		}
		if (m_NeedCheckPlayerRange && !m_IsPlayerRangeCheckOk)
		{
			return false;
		}
		return true;
	}

	public void OnCollisionProbeEnter(ICollisionProbe _probe)
	{
		m_IsPlayerRangeCheckOk = true;
		if (CheckCanPlayStory())
		{
			TriggerOver();
		}
	}

	public void OnCollisionProbeExit(ICollisionProbe _probe)
	{
		m_IsPlayerRangeCheckOk = false;
	}

	public void DrawHandles()
	{
	}

	public override void Refresh()
	{
		base.Refresh();
		if (m_StoryEndRecoveryPending)
		{
			m_StoryEndRecoveryPending = false;
			PlayStoryOver(m_executeSession, new StoryReturnParam());
		}
	}

	public bool TryRequestStoryEndRecovery(int storyId)
	{
		TaskOpenStoryData taskOpenStoryData = GetContentData<TaskOpenStoryData>() ?? m_CachedData;
		if (taskOpenStoryData == null || taskOpenStoryData.storyId != storyId || !GetState() || IsComplate() || IsStepOver())
		{
			return false;
		}
		m_StoryEndRecoveryPending = true;
		return true;
	}
}
