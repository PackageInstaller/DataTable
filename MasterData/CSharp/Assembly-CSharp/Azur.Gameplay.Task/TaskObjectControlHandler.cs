using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Task;

public class TaskObjectControlHandler : TaskBaseHandle
{
	private TaskObjControlBox m_taskObjBox = new TaskObjControlBox();

	private OnTimer m_taskObjectReadyRefreshCallback;

	private int m_taskObjectReadyRefreshTimerId;

	private const float TaskObjectReadyRefreshDelay = 0.2f;

	private HashSet<long> m_ObjectHashSet = new HashSet<long>();

	public override void OnCreate()
	{
		m_taskObjectReadyRefreshCallback = OnTaskObjectReadyRefreshTimer;
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskServerTaskDeleteSync, OnTaskServerTaskDeleteSync);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskServerDataSync, OnTaskObjectRefreshEvent);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskChangeTraceTask, OnTaskObjectRefreshEvent);
		GameFlow.flowEvent.Listen(EGameFlowEvent.CutWorldStart, OnCutWorldStartClearTaskRuntime);
		GameFlow.flowEvent.Listen(EGameFlowEvent.CutWorldEnd, OnTaskObjectSceneFlowEnd);
		GameFlow.flowEvent.Listen(EGameFlowEvent.TransferSceneEnd, OnTaskObjectSceneFlowEnd);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnSceneLoaded, OnTaskObjectSceneLoaded);
	}

	public override void OnDispose()
	{
		m_taskObjectReadyRefreshCallback = null;
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskServerTaskDeleteSync, OnTaskServerTaskDeleteSync);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskServerDataSync, OnTaskObjectRefreshEvent);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskChangeTraceTask, OnTaskObjectRefreshEvent);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.CutWorldStart, OnCutWorldStartClearTaskRuntime);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.CutWorldEnd, OnTaskObjectSceneFlowEnd);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.TransferSceneEnd, OnTaskObjectSceneFlowEnd);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnSceneLoaded, OnTaskObjectSceneLoaded);
		StopTaskObjectReadyRefresh();
		m_taskObjBox.OnDispose();
	}

	public void BeginFullReconnect()
	{
		StopTaskObjectReadyRefresh();
		ClearTaskRuntimeForFullReconnect();
	}

	public void RequestReconnectTaskObjectReadyRefresh()
	{
		RequestTaskObjectReadyRefresh();
	}

	private void OnTaskObjectRefreshEvent(ETaskEvent id, VarList args)
	{
		RequestTaskObjectReadyRefresh();
	}

	public void NotifyApplicationPause(bool paused)
	{
		if (!paused)
		{
			RequestTaskObjectReadyRefresh();
		}
	}

	private void OnCutWorldStartClearTaskRuntime(EGameFlowEvent id, VarList args)
	{
		ClearAllTaskRuntimeForWorldTeardown();
	}

	private void ClearAllTaskRuntimeForWorldTeardown()
	{
		List<TaskBaseObject> list = new List<TaskBaseObject>(m_taskObjBox.GetAllTaskObjects());
		for (int i = 0; i < list.Count; i++)
		{
			list.get_Item(i)?.ClearRuntimeForWorldTeardown();
		}
	}

	private void OnTaskObjectSceneFlowEnd(EGameFlowEvent id, VarList args)
	{
		RequestTaskObjectReadyRefresh();
	}

	private void OnTaskObjectSceneLoaded(EWorldEvent id, VarList args)
	{
		RequestTaskObjectReadyRefresh();
	}

	private void RequestTaskObjectReadyRefresh()
	{
		if (m_taskCore != null && !m_taskCore.IsDisposed && !AzurWorld.TaskMgr.HasFullReconnectFailed && m_taskObjectReadyRefreshTimerId == 0)
		{
			ScheduleTaskObjectReadyRefresh(0.2f);
		}
	}

	private void ScheduleTaskObjectReadyRefresh(float delay)
	{
		m_taskObjectReadyRefreshTimerId = TimerMgr.instance.Repeat(m_taskObjectReadyRefreshCallback, delay, -1, "TaskObjectReadyRefresh");
	}

	private void OnTaskObjectReadyRefreshTimer(float deltaTime)
	{
		if (m_taskCore == null || m_taskCore.IsDisposed)
		{
			StopTaskObjectReadyRefresh();
			return;
		}
		TaskManager taskMgr = AzurWorld.TaskMgr;
		if (taskMgr.HasFullReconnectFailed)
		{
			StopTaskObjectReadyRefresh();
			return;
		}
		bool isFullReconnectPending = taskMgr.IsFullReconnectPending;
		bool flag = (isFullReconnectPending ? taskMgr.CanResumeFullReconnect : (NetManager.GameConnectStatus == EGameConnectStatus.InGame && taskMgr.IsTaskRecoveryReady));
		if (!AzurWorld.Instance.inGame || !flag)
		{
			return;
		}
		int taskObjectReadyRefreshTimerId = m_taskObjectReadyRefreshTimerId;
		try
		{
			if (isFullReconnectPending)
			{
				taskMgr.ResumeFullReconnect();
			}
			else
			{
				taskMgr.ForceTaskObjectReadyRefreshCheck(refreshUi: true);
			}
			if (!m_taskCore.IsDisposed && !taskMgr.IsFullReconnectPending)
			{
				RefreshTaskObjectAfterWorldReady(isFullReconnectPending);
			}
		}
		finally
		{
			if (m_taskObjectReadyRefreshTimerId == taskObjectReadyRefreshTimerId)
			{
				StopTaskObjectReadyRefresh();
			}
		}
	}

	private void StopTaskObjectReadyRefresh()
	{
		if (m_taskObjectReadyRefreshTimerId > 0)
		{
			TimerMgr.instance.Stop(m_taskObjectReadyRefreshTimerId);
			m_taskObjectReadyRefreshTimerId = 0;
		}
	}

	private void RefreshTaskObjectAfterWorldReady(bool isReconnectRefresh)
	{
		List<TaskBaseObject> list = new List<TaskBaseObject>(m_taskObjBox.GetTaskObjects());
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) is TaskNpcObject taskNpcObject && (isReconnectRefresh || taskNpcObject.IsWaitingFullReconnectRecreate()))
			{
				taskNpcObject.RefreshAfterFullReconnectReady();
			}
			else
			{
				list.get_Item(i)?.RefreshAfterWorldReady();
			}
		}
	}

	private void ClearTaskRuntimeForFullReconnect()
	{
		List<TaskBaseObject> list = new List<TaskBaseObject>(m_taskObjBox.GetAllTaskObjects());
		for (int i = 0; i < list.Count; i++)
		{
			list.get_Item(i)?.ClearRuntimeForFullReconnect();
		}
	}

	public void SetTaskCreateTargetID(long id)
	{
		if (!m_ObjectHashSet.Contains(id))
		{
			m_ObjectHashSet.Add(id);
		}
	}

	public bool GetIsTaskCreateTargetID(long id)
	{
		return m_ObjectHashSet.Contains(id);
	}

	public void SetTaskNpcCreatList(TaskContainerGroup group)
	{
		if (group == null || group.metadata == null || m_taskStore.IsFinishTask(group.taskId))
		{
			return;
		}
		List<TaskBaseOverrideData> createNpcData = group.metadata.createNpcData;
		if (createNpcData == null)
		{
			return;
		}
		for (int i = 0; i < createNpcData.Count; i++)
		{
			TaskBaseOverrideData taskBaseOverrideData = createNpcData.get_Item(i);
			if (m_taskObjBox.ContainsKeyValue(group.taskId, taskBaseOverrideData.sceneId, taskBaseOverrideData.spawnerId, taskBaseOverrideData.createNpcId))
			{
				TryRefreshDuplicateTaskNpcIfMissingEntity(group.taskId, taskBaseOverrideData);
				continue;
			}
			SetTaskCreateTargetID(taskBaseOverrideData.createNpcId);
			TaskBaseObject taskBaseObject = ClassManager.Get(TaskDefine.taskEnumOverriedDic.get_Item((int)taskBaseOverrideData.dataType)) as TaskBaseObject;
			taskBaseObject.CreateObject();
			taskBaseObject.InitTaskObjectInfor(taskBaseOverrideData, group.taskId, m_taskCore);
			m_taskObjBox[group.taskId, taskBaseOverrideData.sceneId, taskBaseOverrideData.spawnerId, taskBaseOverrideData.createNpcId] = taskBaseObject;
		}
	}

	public void CreateTaskPlayable(TaskBaseOverrideData tempData, int taskId)
	{
		if (!m_taskObjBox.ContainsKeyValue(taskId, tempData.sceneId, tempData.spawnerId, tempData.createNpcId))
		{
			SetTaskCreateTargetID(tempData.createNpcId);
			TaskBaseObject taskBaseObject = ClassManager.Get(TaskDefine.taskEnumOverriedDic.get_Item((int)tempData.dataType)) as TaskBaseObject;
			taskBaseObject.CreateObject();
			taskBaseObject.InitTaskObjectInfor(tempData, taskId, m_taskCore);
			m_taskObjBox[taskId, tempData.sceneId, tempData.spawnerId, tempData.createNpcId] = taskBaseObject;
		}
	}

	public void RemoveTaskPlayable(TaskBaseOverrideData tempData, int taskId)
	{
		if (m_taskObjBox.ContainsKeyValue(taskId, tempData.sceneId, tempData.spawnerId, tempData.createNpcId))
		{
			m_taskObjBox.TryDeleteTaskNPC(taskId, tempData.sceneId, tempData.spawnerId, tempData.createNpcId);
		}
	}

	public void CreateTaskNpc(TaskBaseOverrideData tempData, int taskId)
	{
		if (m_taskObjBox.ContainsKeyValue(taskId, tempData.sceneId, tempData.spawnerId, tempData.createNpcId))
		{
			TryRefreshDuplicateTaskNpcIfMissingEntity(taskId, tempData);
			return;
		}
		SetTaskCreateTargetID(tempData.createNpcId);
		TaskBaseObject taskBaseObject = ClassManager.Get(TaskDefine.taskEnumOverriedDic.get_Item((int)tempData.dataType)) as TaskBaseObject;
		taskBaseObject.CreateObject();
		m_taskObjBox[taskId, tempData.sceneId, tempData.spawnerId, tempData.createNpcId] = taskBaseObject;
		taskBaseObject.InitTaskObjectInfor(tempData, taskId, m_taskCore);
	}

	public void RemoveTaskNpc(TaskBaseOverrideData tempData, int taskId)
	{
		if (m_taskObjBox.ContainsKeyValue(taskId, tempData.sceneId, tempData.spawnerId, tempData.createNpcId))
		{
			m_taskObjBox.TryDeleteTaskNPC(taskId, tempData.sceneId, tempData.spawnerId, tempData.createNpcId);
		}
	}

	private void TryRefreshDuplicateTaskNpcIfMissingEntity(int taskId, TaskBaseOverrideData tempData)
	{
		if (m_taskObjBox[taskId, tempData.sceneId, tempData.spawnerId, tempData.createNpcId] is TaskNpcObject taskNpcObject && !taskNpcObject.IsTaskNpcRuntimeReady())
		{
			if (taskNpcObject.IsWaitingFullReconnectRecreate())
			{
				RequestTaskObjectReadyRefresh();
			}
			else
			{
				taskNpcObject.RefreshAfterWorldReady();
			}
		}
	}

	public TaskBaseObject GetTaskWorldObject(int taskId, long creatNpcId)
	{
		TaskBaseObject taskObjectForTaskNpcId = m_taskObjBox.GetTaskObjectForTaskNpcId(taskId, creatNpcId);
		if (taskObjectForTaskNpcId == null)
		{
			return null;
		}
		return taskObjectForTaskNpcId;
	}

	public List<TaskBaseObject> GetTaskObjects()
	{
		return m_taskObjBox.GetAllTaskObjects();
	}

	public List<TaskBaseObject> GetAllTracingTasksDynamicObjects()
	{
		List<TaskBaseObject> taskObjectsForTaskIds = m_taskObjBox.GetTaskObjectsForTaskIds(m_taskStore.traceTaskList);
		for (int num = taskObjectsForTaskIds.Count - 1; num >= 0; num--)
		{
			if (!(taskObjectsForTaskIds.get_Item(num) is TaskNpcObject taskNpcObject) || !taskNpcObject.IsTaskNpcRuntimeReady())
			{
				taskObjectsForTaskIds.RemoveAt(num);
			}
		}
		return taskObjectsForTaskIds;
	}

	public TaskBaseObject GetTaskWorldObject(ulong worldUnitKey)
	{
		List<TaskBaseObject> taskObjects = m_taskObjBox.GetTaskObjects();
		for (int i = 0; i < taskObjects.Count; i++)
		{
			TaskBaseObject taskBaseObject = taskObjects.get_Item(i);
			if (taskBaseObject.GetCreateOnlyKey() == worldUnitKey)
			{
				return taskBaseObject;
			}
		}
		return null;
	}

	public T GetTaskObjectByTemplate<T>(int taskId, long creatNpcId) where T : TaskBaseObject
	{
		if (!(m_taskObjBox.GetTaskObjectForTaskNpcId<T>(taskId, creatNpcId) is T result))
		{
			return null;
		}
		return result;
	}

	public bool SetVisableTaskObject(int taskId, long creatNpcId, bool isShow, EEntityHideSource source = EEntityHideSource.TaskCreateNpc)
	{
		TaskBaseObject taskObjectForTaskNpcId = m_taskObjBox.GetTaskObjectForTaskNpcId(taskId, creatNpcId);
		if (taskObjectForTaskNpcId == null)
		{
			return false;
		}
		taskObjectForTaskNpcId.SetVisableObject(isShow, source);
		return true;
	}

	public void RefreshAllTaskObject()
	{
		RefreshTaskNpc();
	}

	public void DeleteAllTaskEntity()
	{
		DeleteTaskEntity();
	}

	public void DeleteAllTaskObject()
	{
	}

	public void RefreshTaskNpc()
	{
		List<TaskBaseObject> taskObjects = m_taskObjBox.GetTaskObjects();
		for (int i = 0; i < taskObjects.Count; i++)
		{
			taskObjects.get_Item(i).RefreshObject();
		}
	}

	public override void OnUpdate(float detaleTime = 0f)
	{
		RefreshAllTaskObject();
		m_taskObjBox.Update();
	}

	public void DeleteTaskEntity()
	{
		List<TaskBaseObject> list = new List<TaskBaseObject>(m_taskObjBox.GetTaskObjects());
		for (int i = 0; i < list.Count; i++)
		{
			TaskBaseObject taskBaseObject = list.get_Item(i);
			taskBaseObject.DestroyObject(forceDelete: true);
			m_taskObjBox.TryDeleteTaskNPC(taskBaseObject);
		}
	}

	public void DeleteTaskEntity(int taskId, bool forceDelete = false)
	{
		List<TaskBaseObject> list = new List<TaskBaseObject>(m_taskObjBox.GetTaskObjects(taskId, 0, 0, exactMath: false, checkZero: false));
		for (int i = 0; i < list.Count; i++)
		{
			TaskBaseObject taskBaseObject = list.get_Item(i);
			taskBaseObject.DestroyObject(forceDelete);
			m_taskObjBox.TryDeleteTaskNPC(taskBaseObject);
		}
	}

	private void OnTaskServerTaskDeleteSync(ETaskEvent id, VarList args)
	{
		object obj = args.GetObject(0);
		if (obj != null && obj is List<int> list)
		{
			for (int i = 0; i < list.Count; i++)
			{
				int taskId = list.SafeGetData(i);
				DeleteTaskEntity(taskId);
			}
		}
	}
}
