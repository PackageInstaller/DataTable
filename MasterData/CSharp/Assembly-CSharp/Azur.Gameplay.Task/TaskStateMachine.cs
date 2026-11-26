using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.Task;

public class TaskStateMachine
{
	private Queue<TaskStateMachineData> mainTaskStateDataQueue = new Queue<TaskStateMachineData>();

	private Queue<TaskStateMachineData> nomainTaskStateDataQueue = new Queue<TaskStateMachineData>();

	public TaskAnimationChainMachine mainTaskAnimMachine;

	public TaskAnimationChainMachine nomainTaskAnimMachine;

	public TaskStateMachine()
	{
		mainTaskAnimMachine = new TaskAnimationChainMachine();
		nomainTaskAnimMachine = new TaskAnimationChainMachine();
	}

	public void StopProcess()
	{
		mainTaskAnimMachine.StopHandle();
		nomainTaskAnimMachine.StopHandle();
		mainTaskStateDataQueue.Clear();
		nomainTaskStateDataQueue.Clear();
	}

	public void PushMainTaskHandleOrder(TaskAnimType taskAnimType, TaskAnimState taskAnimState, TaskChangeStateType taskChangeStateType, int taskId, int curNodeId, Dictionary<int, TaskTargetChangeType> index2TaskDetailState, ITaskAnimationHandler cellTask, bool isJustCompletetSingleTarget = false)
	{
		if (mainTaskAnimMachine == null)
		{
			mainTaskAnimMachine = new TaskAnimationChainMachine();
		}
		if (mainTaskAnimMachine.IsRunningExist)
		{
			TaskStateMachineData taskStateMachineData = new TaskStateMachineData
			{
				taskId = taskId,
				nodeId = curNodeId,
				taskAnimType = taskAnimType,
				taskAnimState = taskAnimState,
				taskChangeStateType = taskChangeStateType,
				index2TaskDetailState = index2TaskDetailState,
				cellTask = cellTask,
				isJustCompleteSingleTarget = isJustCompletetSingleTarget
			};
			Debug.LogError($"塞一个主线的新缓存 tempData.taskId {taskStateMachineData.taskId}  tempData.nodeId:{taskStateMachineData.nodeId}  taskAnimType:{taskAnimType.ToString()}  taskAnimState:{taskAnimState.ToString()}");
			mainTaskStateDataQueue.Enqueue(taskStateMachineData);
			ExecuteMainHandle(-2, -2);
		}
	}

	public void PushNonMainTaskHandleOrder(TaskAnimType taskAnimType, TaskAnimState taskAnimState, TaskChangeStateType taskChangeStateType, int taskId, int curNodeId, Dictionary<int, TaskTargetChangeType> index2TaskDetailState, ITaskAnimationHandler cellTask, bool isJustCompletetSingleTarget = false)
	{
		if (nomainTaskAnimMachine == null)
		{
			nomainTaskAnimMachine = new TaskAnimationChainMachine();
		}
		if (nomainTaskAnimMachine.IsRunningExist)
		{
			TaskStateMachineData taskStateMachineData = new TaskStateMachineData
			{
				taskId = taskId,
				nodeId = curNodeId,
				taskAnimType = taskAnimType,
				taskAnimState = taskAnimState,
				taskChangeStateType = taskChangeStateType,
				index2TaskDetailState = index2TaskDetailState,
				cellTask = cellTask,
				isJustCompleteSingleTarget = isJustCompletetSingleTarget
			};
			Debug.LogError($"塞一个支线的新缓存 tempData.taskId {taskStateMachineData.taskId}  tempData.nodeId:{taskStateMachineData.nodeId} taskAnimType:{taskAnimType.ToString()}  taskAnimState:{taskAnimState.ToString()}");
			nomainTaskStateDataQueue.Enqueue(taskStateMachineData);
			ExecuteNonMainHandle(-2, -2);
		}
	}

	private void ExecuteMainHandle(int lastTaskId, int lastNodeId, TaskAnimType LastTaskAnimType = TaskAnimType.None, TaskAnimState LastTaskAnimState = TaskAnimState.None, TaskChangeStateType taskChangeStateType = TaskChangeStateType.None)
	{
		if (mainTaskStateDataQueue.Count <= 0 || !mainTaskAnimMachine.IsRunningEnd)
		{
			return;
		}
		TaskStateMachineData data = mainTaskStateDataQueue.Dequeue();
		Debug.LogError($"tempData.taskId {data.taskId} tempData.nodeId:{data.nodeId} tempData.isJustCompleteSingleTarget：{data.isJustCompleteSingleTarget} ");
		if (data.taskId == lastTaskId && data.nodeId == lastNodeId && !data.isJustCompleteSingleTarget)
		{
			Debug.LogError($"tempData.taskId {data.taskId}  tempData.nodeId:{data.nodeId} 已经完成了 前面都不需要执行动效了");
			if (mainTaskStateDataQueue.Count > 0)
			{
				ExecuteMainHandle(data.taskId, data.nodeId);
			}
		}
		else
		{
			mainTaskAnimMachine.UpdateAnimState(data, LastTaskAnimType, LastTaskAnimState, ExecuteMainHandle);
			mainTaskAnimMachine.RequestExecute();
		}
	}

	private void ExecuteNonMainHandle(int lastTaskId, int lastNodeId, TaskAnimType LastTaskAnimType = TaskAnimType.None, TaskAnimState LastTaskAnimState = TaskAnimState.None, TaskChangeStateType taskChangeStateType = TaskChangeStateType.None)
	{
		if (nomainTaskStateDataQueue.Count <= 0 || !nomainTaskAnimMachine.IsRunningEnd)
		{
			return;
		}
		TaskStateMachineData data = nomainTaskStateDataQueue.Dequeue();
		if (data.taskId == lastTaskId && data.nodeId == lastNodeId && !data.isJustCompleteSingleTarget)
		{
			if (nomainTaskStateDataQueue.Count > 0)
			{
				ExecuteNonMainHandle(data.taskId, data.nodeId);
			}
		}
		else
		{
			nomainTaskAnimMachine.UpdateAnimState(data, LastTaskAnimType, LastTaskAnimState, ExecuteNonMainHandle);
			nomainTaskAnimMachine.RequestExecute();
		}
	}

	public bool NonMainTaskIsRunningEnd()
	{
		return nomainTaskAnimMachine.IsRunningEnd;
	}

	public bool MainTaskIsRunningEnd()
	{
		return mainTaskAnimMachine.IsRunningEnd;
	}
}
