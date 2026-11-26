using System.Collections.Generic;

namespace Azur.Gameplay.Task;

public struct TraceTaskModuleChangeData
{
	public TaskChangeStateType type;

	public int taskId;

	public int nodeId;

	public List<TaskTargetChangeType> targetChangeType;

	public List<int> targetIndex;

	public bool playTaskUpdateAnim;

	public bool delayRequiredTargetChange;

	public bool hasTargetCompleted;
}
