using System.Collections.Generic;

namespace Azur.Gameplay.Task;

public struct TaskStateMachineData
{
	public int taskId;

	public int nodeId;

	public TaskAnimType taskAnimType;

	public TaskAnimState taskAnimState;

	public TaskChangeStateType taskChangeStateType;

	public Dictionary<int, TaskTargetChangeType> index2TaskDetailState;

	public ITaskAnimationHandler cellTask;

	public bool isJustCompleteSingleTarget;
}
