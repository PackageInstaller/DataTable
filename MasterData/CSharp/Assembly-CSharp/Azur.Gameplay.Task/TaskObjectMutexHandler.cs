using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.Task;

public class TaskObjectMutexHandler : TaskBaseHandle
{
	private List<int> m_CurTraceTaskIds = new List<int>();

	private Dictionary<int, PropertySetter<int, long>> m_TaskItemMutexSetterDic = new Dictionary<int, PropertySetter<int, long>>();

	public override void OnCreate()
	{
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.CallRefreshTaskMutex, OnCallRefreshTaskMutex);
	}

	public override void OnDispose()
	{
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.CallRefreshTaskMutex, OnCallRefreshTaskMutex);
		ClearAllSetter();
		m_CurTraceTaskIds.Clear();
	}

	public override void OnUpdate(float deltaTime)
	{
	}

	private void ClearAllSetter()
	{
		foreach (KeyValuePair<int, PropertySetter<int, long>> item in m_TaskItemMutexSetterDic)
		{
			SetterStorage.ReleaseSetter(item.Value);
		}
		m_TaskItemMutexSetterDic.Clear();
	}

	public void RefreshAllData()
	{
		m_CurTraceTaskIds.Clear();
		m_taskStore.GetIsTraceTaskList(m_CurTraceTaskIds);
		ClearAllSetter();
		for (int i = 0; i < m_CurTraceTaskIds.Count; i++)
		{
			int taskId = m_CurTraceTaskIds.get_Item(i);
			Lens.Gameplay.UI.Task executeTaskById = m_taskStore.GetExecuteTaskById(taskId);
			if (executeTaskById == null || !IsMainTask(taskId))
			{
				continue;
			}
			foreach (int taskNodeId in executeTaskById.taskNodeIdList)
			{
				TDTaskStep data = TDBaseTable<TDTaskStepTable, TDTaskStep, long>.GetData(TDTaskStepTable.GetDataId(taskId, taskNodeId));
				if (data == null)
				{
					continue;
				}
				IReadOnlyList<int> mutexSpawnerIdListValue = data.mutexSpawnerIdListValue;
				if (mutexSpawnerIdListValue != null && mutexSpawnerIdListValue.Count > 0)
				{
					for (int j = 0; j < mutexSpawnerIdListValue.Count; j++)
					{
						ApplyTaskEntityMutex(mutexSpawnerIdListValue.get_Item(j), taskId, data.id);
					}
				}
			}
		}
	}

	private void ApplyTaskEntityMutex(int mutexKey, int taskId, long stepId, int priority = 0)
	{
		mutexKey = ToMutexKey(mutexKey);
		if (mutexKey != 0)
		{
			if (priority == 0)
			{
				priority = m_taskStore.GetTaskPriority(taskId);
			}
			if (!m_TaskItemMutexSetterDic.TryGetValue(mutexKey, out var value))
			{
				value = SetterStorage.GetPropertySetter<int, long>(taskId, 0);
				m_TaskItemMutexSetterDic.Add(mutexKey, value);
			}
			value.Cancel(stepId);
			value.TryApply(taskId, stepId, priority);
		}
	}

	public static int ToMutexKey(int spawnerId)
	{
		if (spawnerId <= 0)
		{
			return spawnerId;
		}
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(spawnerId);
		if (data == null)
		{
			return spawnerId;
		}
		int objectType = data.objectType;
		if (objectType != 1 && objectType != 2)
		{
			return spawnerId;
		}
		if (TDHeroTable.UnitIdToHeroIdDic.TryGetValue(data.resourceId, out var value))
		{
			return value;
		}
		return spawnerId;
	}

	public int GetTaskEntityMutex(int spawnerId)
	{
		int key = ToMutexKey(spawnerId);
		if (!m_TaskItemMutexSetterDic.TryGetValue(key, out var value))
		{
			return 0;
		}
		return value.value;
	}

	public bool CheckObjectIsOccupied(int spawnerId, int taskId)
	{
		int key = ToMutexKey(spawnerId);
		if (!m_TaskItemMutexSetterDic.TryGetValue(key, out var value))
		{
			return false;
		}
		int value2 = value.value;
		_ = value.layer;
		if (value2 != 0 && value2 != taskId)
		{
			if (!IsMainTask(value2))
			{
				return false;
			}
			if (IsCurrentDungeonTaskContext(taskId))
			{
				return false;
			}
			int taskPriority = m_taskStore.GetTaskPriority(value2);
			int taskPriority2 = m_taskStore.GetTaskPriority(taskId);
			if (taskPriority > taskPriority2)
			{
				return true;
			}
		}
		return false;
	}

	private bool IsMainTask(int taskId)
	{
		TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId);
		if (data != null)
		{
			return data.type == 1;
		}
		return false;
	}

	private bool IsCurrentDungeonTaskContext(int taskId)
	{
		if (taskId <= 0 || AzurWorld.DungeonMgr == null)
		{
			return false;
		}
		TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId);
		if (data == null || data.type != 11)
		{
			return false;
		}
		if (AzurWorld.DungeonMgr.CheckIsDungeonScene() && AzurWorld.DungeonMgr.IsInDungeonTaskInstance())
		{
			return AzurWorld.DungeonMgr.GetCurrentDungeonTaskId() == taskId;
		}
		return false;
	}

	public bool CheckTaskNodeMutexOccupiedByOther(int taskId)
	{
		Lens.Gameplay.UI.Task executeTaskById = m_taskStore.GetExecuteTaskById(taskId);
		if (executeTaskById == null)
		{
			return false;
		}
		foreach (int taskNodeId in executeTaskById.taskNodeIdList)
		{
			TDTaskStep data = TDBaseTable<TDTaskStepTable, TDTaskStep, long>.GetData(TDTaskStepTable.GetDataId(taskId, taskNodeId));
			if (data == null)
			{
				continue;
			}
			IReadOnlyList<int> mutexSpawnerIdListValue = data.mutexSpawnerIdListValue;
			if (mutexSpawnerIdListValue == null || mutexSpawnerIdListValue.Count == 0)
			{
				continue;
			}
			for (int i = 0; i < mutexSpawnerIdListValue.Count; i++)
			{
				if (CheckObjectIsOccupied(mutexSpawnerIdListValue.get_Item(i), taskId))
				{
					return true;
				}
			}
		}
		return false;
	}

	private void OnCallRefreshTaskMutex(ETaskEvent id, VarList args)
	{
		RefreshAllData();
	}
}
