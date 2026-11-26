using System.Collections.Generic;
using Azur.Gameplay.Task;

namespace Lens.Gameplay.UI;

public class CellTaskItemData
{
	public int taskId = -1;

	public int nodeId;

	public bool isEndTask;

	public TaskChangeStateType taskChangeReason;

	public TaskAnimType taskTraceChangeType;

	public TaskAnimState taskTraceChangeState;

	public Dictionary<int, TaskTargetChangeType> index2Details = new Dictionary<int, TaskTargetChangeType>();
}
