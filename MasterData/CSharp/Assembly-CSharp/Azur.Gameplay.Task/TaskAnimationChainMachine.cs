using System;
using Azur.Gameplay.Log;

namespace Azur.Gameplay.Task;

public class TaskAnimationChainMachine
{
	private bool isRunningExist = true;

	private bool isRunningEnd = true;

	private TaskAnimationState startAnimationState;

	private TaskAnimationState curAnimationState;

	private Action chainAnimationExist;

	private Action<int, int, TaskAnimType, TaskAnimState, TaskChangeStateType> chainAnimationEnd;

	private int taskId;

	private TaskAnimType taskAnimType;

	private TaskAnimState taskAnimState;

	private TaskAnimType lastTaskAnimType;

	private TaskAnimState lastTaskAnimState;

	public bool IsRunningExist => isRunningExist;

	public bool IsRunningEnd => isRunningEnd;

	public TaskAnimationChainMachine()
	{
		isRunningExist = true;
		isRunningEnd = true;
		startAnimationState = new TaskTitleOnlyShowAnim("anim_taskitem_in", 1.1f);
		startAnimationState.SetNext(new TaskTitleOnlyExitAnim("anim_taskitem_out", 0.07f)).SetNext(new TaskTitleOnlyEnterAnim("anim_taskitem_new_in", 1.2f)).SetNext(new TaskTitleExitThenEnterAnim("anim_taskitem_out", "anim_taskitem_new_in", 0.1f, 1.3f))
			.SetNext(new TaskTargetOnlyExitAnim("anim_taskitem_detail_complete", "anim_taskitem_detail_out", 1f, 0.6f))
			.SetNext(new TaskTargetOnlyEnterAnim("anim_taskitem_detail_new_in", 1.2f))
			.SetNext(new TaskTargetExitThenEnterAnim("anim_taskitem_detail_complete", "anim_taskitem_detail_out", "anim_taskitem_detail_new_in", 1f, 0.6f, 1.2f));
	}

	private bool CheckHandle(TaskAnimType taskAnimType, TaskAnimState taskAnimState)
	{
		if (curAnimationState != null && curAnimationState.GetTaskAnimState() == taskAnimState)
		{
			return curAnimationState.GetTaskAnimType() == taskAnimType;
		}
		return false;
	}

	private void ExecuteHandle(TaskAnimType taskAnimType, TaskAnimState taskAnimState, TaskAnimType LastTaskAnimType = TaskAnimType.None, TaskAnimState LastTaskAnimState = TaskAnimState.None)
	{
		if (curAnimationState == null)
		{
			MJLog.LogError("[TaskExec][AnimChainModule] 动画状态机为空 查找结束:", ELogModule.Task);
			EndHandleCallBack();
		}
		else if (CheckHandle(taskAnimType, taskAnimState))
		{
			curAnimationState.SetExistCallBack(ExistHandleCallBack);
			curAnimationState.SetEndCallBack(EndHandleCallBack);
			curAnimationState.OnExecute(LastTaskAnimType, LastTaskAnimState);
		}
		else
		{
			curAnimationState = curAnimationState.GetNextState();
			ExecuteHandle(taskAnimType, taskAnimState, LastTaskAnimType, LastTaskAnimState);
		}
	}

	private void ExistHandleCallBack()
	{
		isRunningExist = true;
		if (chainAnimationExist != null)
		{
			chainAnimationExist();
		}
	}

	private void EndHandleCallBack()
	{
		isRunningExist = true;
		isRunningEnd = true;
		if (curAnimationState != null)
		{
			curAnimationState.StopTaskState();
		}
		int arg = ((curAnimationState == null) ? (-1) : curAnimationState.taskId);
		int arg2 = ((curAnimationState == null) ? (-1) : curAnimationState.refreshNodeId);
		TaskAnimType arg3 = ((curAnimationState != null) ? curAnimationState.GetTaskAnimType() : TaskAnimType.None);
		TaskAnimState arg4 = ((curAnimationState != null) ? curAnimationState.GetTaskAnimState() : TaskAnimState.None);
		TaskChangeStateType arg5 = ((curAnimationState != null) ? curAnimationState.GetTaskTargetChangeType() : TaskChangeStateType.None);
		curAnimationState = null;
		if (chainAnimationEnd != null)
		{
			chainAnimationEnd(arg, arg2, arg3, arg4, arg5);
		}
	}

	public void UpdateAnimState(TaskStateMachineData data, TaskAnimType LastTaskAnimType, TaskAnimState LastTaskAnimState, Action<int, int, TaskAnimType, TaskAnimState, TaskChangeStateType> chainAnimationEnd = null)
	{
		taskId = data.taskId;
		this.chainAnimationEnd = chainAnimationEnd;
		taskAnimType = data.taskAnimType;
		taskAnimState = data.taskAnimState;
		lastTaskAnimType = LastTaskAnimType;
		lastTaskAnimState = LastTaskAnimState;
		startAnimationState.UpdateChainData(data.cellTask, data.index2TaskDetailState, data.taskChangeStateType, data.taskId, data.nodeId);
	}

	public void RequestExecute()
	{
		if (startAnimationState != null && taskAnimType != TaskAnimType.None && taskAnimState != TaskAnimState.None)
		{
			isRunningExist = false;
			isRunningEnd = false;
			curAnimationState = startAnimationState;
			ExecuteHandle(taskAnimType, taskAnimState, lastTaskAnimType, lastTaskAnimState);
		}
		else
		{
			MJLog.LogError("[TaskExec][AnimChainModule] 任务id：{0}的整个责任链控制的数据为空", taskId, ELogModule.Task);
			EndHandleCallBack();
		}
	}

	public void StopHandle()
	{
		if (curAnimationState != null)
		{
			curAnimationState.StopTaskState();
		}
		int arg = ((curAnimationState == null) ? (-1) : curAnimationState.taskId);
		int arg2 = ((curAnimationState == null) ? (-1) : curAnimationState.refreshNodeId);
		TaskAnimType arg3 = ((curAnimationState != null) ? curAnimationState.GetTaskAnimType() : TaskAnimType.None);
		TaskAnimState arg4 = ((curAnimationState != null) ? curAnimationState.GetTaskAnimState() : TaskAnimState.None);
		TaskChangeStateType arg5 = ((curAnimationState != null) ? curAnimationState.GetTaskTargetChangeType() : TaskChangeStateType.None);
		curAnimationState = null;
		isRunningExist = true;
		isRunningEnd = true;
		if (chainAnimationEnd != null)
		{
			chainAnimationEnd(arg, arg2, arg3, arg4, arg5);
		}
	}
}
