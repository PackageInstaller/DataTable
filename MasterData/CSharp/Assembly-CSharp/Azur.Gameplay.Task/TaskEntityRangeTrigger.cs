using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Flows;
using Azur.Gameplay.FunctionJump;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.Task;

public class TaskEntityRangeTrigger : TaskEntityBase
{
	private uint m_AreaUid;

	private bool m_HasEntered;

	private bool m_Triggered;

	private bool m_RequestPending;

	private bool m_ExpectedComplete;

	private bool m_WaitSceneReady;

	private bool m_NeedTrigger;

	private TaskCondRangeTriggerData triggerData => GetContentData<TaskCondRangeTriggerData>();

	private bool IsSoftLockController
	{
		get
		{
			if (triggerData != null)
			{
				return triggerData.softLockNotify != 0;
			}
			return false;
		}
	}

	private string DebugTag => $"[TaskExec][Condition][RangeTrigger] taskId:{m_taskId} nodeId:{m_nodeId} index:{index}";

	public override void Creat()
	{
		base.Creat();
		m_AreaUid = 0u;
		m_HasEntered = false;
		m_Triggered = false;
		m_RequestPending = false;
		m_ExpectedComplete = false;
		m_WaitSceneReady = false;
		m_NeedTrigger = false;
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskObjectReadyRefresh, OnTaskObjectReadyRefresh);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskChangeTraceTask, OnTaskTraceChanged);
	}

	public override void Execute()
	{
		base.Execute();
		TryRegisterTrigger();
		StepOver();
	}

	public override bool IsComplate()
	{
		if (IsSoftLockController)
		{
			return false;
		}
		if (triggerData == null)
		{
			return false;
		}
		int entityComplateValue = m_taskStore.GetEntityComplateValue(m_taskId, m_nodeId, index);
		m_isComplate = entityComplateValue >= Mathf.Max(1, triggerData.count);
		return m_isComplate;
	}

	public override void Complate()
	{
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskObjectReadyRefresh, OnTaskObjectReadyRefresh);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskChangeTraceTask, OnTaskTraceChanged);
		UnregisterSceneReadyEvents();
		RemoveTrigger();
		base.Complate();
	}

	public override void Delete()
	{
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskObjectReadyRefresh, OnTaskObjectReadyRefresh);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskChangeTraceTask, OnTaskTraceChanged);
		UnregisterSceneReadyEvents();
		RemoveTrigger();
		base.Delete();
	}

	private void OnTaskTraceChanged(ETaskEvent id, VarList args)
	{
		if (!AzurWorld.TaskMgr.GetIsTraceTask(m_taskId))
		{
			UnregisterSceneReadyEvents();
			RemoveTrigger();
		}
	}

	private void OnTaskObjectReadyRefresh(ETaskEvent id, VarList args)
	{
		if (AzurWorld.TaskMgr.GetIsTraceTask(m_taskId) && !IsComplate())
		{
			if (m_NeedTrigger && !FunctionJumpManager.Instance.IsForbid(30001))
			{
				SendServerMsgComplete();
			}
			else
			{
				EnsureTriggerOnObjectReady();
			}
		}
	}

	private void EnsureTriggerOnObjectReady()
	{
		if (m_AreaUid == 0 && !m_ExpectedComplete)
		{
			m_Triggered = false;
			m_HasEntered = false;
			TryRegisterTrigger();
		}
	}

	private void TryRegisterTrigger()
	{
		if (AzurWorld.TaskMgr.GetIsTraceTask(m_taskId) && m_AreaUid == 0 && triggerData != null && !IsComplate())
		{
			if (GameFlow.inLoading || !WorldSceneManager.IsLoadingComplete(null))
			{
				RegisterSceneReadyEvents();
				return;
			}
			UnregisterSceneReadyEvents();
			RegisterTrigger();
		}
	}

	private void RegisterSceneReadyEvents()
	{
		if (!m_WaitSceneReady)
		{
			m_WaitSceneReady = true;
			GameFlow.flowEvent.Listen(EGameFlowEvent.ScenePrepared, OnScenePrepared);
			GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldEnd, OnScenePrepared);
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnSceneLoaded, OnSceneLoaded);
		}
	}

	private void UnregisterSceneReadyEvents()
	{
		if (m_WaitSceneReady)
		{
			m_WaitSceneReady = false;
			GameFlow.flowEvent.Cancel(EGameFlowEvent.ScenePrepared, OnScenePrepared);
			GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldEnd, OnScenePrepared);
			EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnSceneLoaded, OnSceneLoaded);
		}
	}

	private void OnScenePrepared(EGameFlowEvent id, VarList args)
	{
		TryRegisterTrigger();
	}

	private void OnSceneLoaded(EWorldEvent id, VarList args)
	{
		TryRegisterTrigger();
	}

	private void RegisterTrigger()
	{
		if (m_AreaUid == 0 && triggerData != null && !IsComplate())
		{
			if (!IsSoftLockController && !HasValidTriggerMode())
			{
				MJLog.LogError("{0} listenOnlyOnceIN and listenOnlyOnceOut must have exactly one true", DebugTag, ELogModule.Task);
				return;
			}
			_ = triggerData.shapeType;
			TaskRangeAreaUtility.TryAddAreaCheck(triggerData.shapeType, triggerData.areaId, triggerData.position, triggerData.scale, out m_AreaUid, OnAreaIn, OnAreaOut);
		}
	}

	private void RemoveTrigger()
	{
		if (m_AreaUid != 0)
		{
			AzurWorld.areaManager.RemoveAreaCheck(m_AreaUid);
			m_AreaUid = 0u;
		}
	}

	private bool IsListenObject(IAreaUint unit, string callbackName)
	{
		TaskCondRangeTriggerData taskCondRangeTriggerData = triggerData;
		if (taskCondRangeTriggerData == null)
		{
			return false;
		}
		if (taskCondRangeTriggerData.listenObject == -1)
		{
			return TaskRangeAreaUtility.IsControllingHeroUnit(unit);
		}
		if (!(unit is WorldNpc worldNpc))
		{
			return false;
		}
		return (AzurWorld.TaskMgr.GetTaskCreateNpc(m_taskId, taskCondRangeTriggerData.listenObject) as TaskNpcObject)?.GetTaskWorldUnit() == worldNpc;
	}

	private void OnAreaIn(IAreaUint unit, bool isPlayerChange)
	{
		if (AzurWorld.TaskMgr.GetIsTraceTask(m_taskId))
		{
			if (triggerData == null)
			{
				RemoveTrigger();
			}
			else if (IsSoftLockController)
			{
				HandleSoftLockNotifyArea(unit, isEnter: true);
			}
			else if (IsListenObject(unit, "OnAreaIn"))
			{
				OnEnterInternal();
			}
		}
	}

	private void OnAreaOut(IAreaUint unit, bool isPlayerChange)
	{
		if (AzurWorld.TaskMgr.GetIsTraceTask(m_taskId))
		{
			if (triggerData == null)
			{
				RemoveTrigger();
			}
			else if (IsSoftLockController)
			{
				HandleSoftLockNotifyArea(unit, isEnter: false);
			}
			else if (IsListenObject(unit, "OnAreaOut"))
			{
				OnExitInternal();
			}
		}
	}

	private void HandleSoftLockNotifyArea(IAreaUint unit, bool isEnter)
	{
		if (TaskRangeAreaUtility.IsControllingHeroUnit(unit))
		{
			ESoftLockRangeAction eSoftLockRangeAction = (isEnter ? ESoftLockRangeAction.Enter : ESoftLockRangeAction.Exit);
			if (((uint)triggerData.softLockNotify & (uint)eSoftLockRangeAction) != 0)
			{
				SoftLockRangeEvent.Dispatch(eSoftLockRangeAction, m_taskId, m_nodeId, index);
			}
		}
	}

	private void OnEnterInternal()
	{
		if (m_Triggered || m_RequestPending || IsComplate())
		{
			return;
		}
		if (triggerData.listenOnlyOnceOut)
		{
			m_HasEntered = true;
		}
		else if (!FunctionJumpManager.Instance.IsForbid(30001))
		{
			m_Triggered = true;
			m_HasEntered = true;
			if (triggerData.notifyBlueprint)
			{
				DispatchRangeTriggerEvent(ETaskEvent.TaskRangeTriggerEnter);
			}
			SendServerMsgComplete();
		}
	}

	private void OnExitInternal()
	{
		if (!m_HasEntered || IsComplate() || FunctionJumpManager.Instance.IsForbid(30001))
		{
			return;
		}
		TaskCondRangeTriggerData taskCondRangeTriggerData = triggerData;
		if (taskCondRangeTriggerData == null)
		{
			m_HasEntered = false;
			RemoveTrigger();
			return;
		}
		m_HasEntered = false;
		if (!taskCondRangeTriggerData.listenOnlyOnceOut)
		{
			RemoveTrigger();
			if (!m_RequestPending && !m_ExpectedComplete && !IsComplate())
			{
				m_Triggered = false;
				TryRegisterTrigger();
			}
		}
		else if (!m_Triggered && !m_RequestPending)
		{
			m_Triggered = true;
			if (taskCondRangeTriggerData.notifyBlueprint)
			{
				DispatchRangeTriggerEvent(ETaskEvent.TaskRangeTriggerExit);
			}
			RemoveTrigger();
			SendServerMsgComplete();
		}
	}

	private bool HasValidTriggerMode()
	{
		return triggerData.listenOnlyOnceIN != triggerData.listenOnlyOnceOut;
	}

	private void SendServerMsgComplete()
	{
		if (AzurWorld.TaskMgr.GetIsTraceTask(m_taskId))
		{
			int entityComplateValue = m_taskStore.GetEntityComplateValue(m_taskId, m_nodeId, index);
			m_ExpectedComplete = entityComplateValue + 1 >= Mathf.Max(1, triggerData.count);
			m_RequestPending = true;
			m_NeedTrigger = false;
			int callbackVersion = version;
			m_taskStore.ReqDoTaskIndexStep(triggerData.conditionId, triggerData.createNpcId, m_taskId, m_nodeId, index, (int errorcode, object msgdata) =>
			{
				OnTaskComplete(callbackVersion, errorcode, msgdata);
			});
		}
	}

	private void DispatchRangeTriggerEvent(ETaskEvent eventId)
	{
		AzurWorld.TaskMgr.Dispatch(eventId, VarList.Get() < m_taskId < m_nodeId < index);
	}

	private void OnTaskComplete(int callbackVersion, int errorcode, object msgdata)
	{
		if (callbackVersion == version && triggerData != null && !AzurWorld.TaskMgr.IsFullReconnectPending)
		{
			m_RequestPending = false;
			if (errorcode != 0)
			{
				m_NeedTrigger = true;
				m_ExpectedComplete = false;
				m_Triggered = false;
				m_HasEntered = false;
				TryRegisterTrigger();
			}
			else if (!m_ExpectedComplete && m_AreaUid == 0 && !IsComplate())
			{
				m_Triggered = false;
				TryRegisterTrigger();
			}
		}
	}
}
