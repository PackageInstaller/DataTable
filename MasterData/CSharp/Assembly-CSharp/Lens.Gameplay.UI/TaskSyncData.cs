using System.Collections.Generic;

namespace Lens.Gameplay.UI;

public class TaskSyncData
{
	public List<Task> tasks { get; private set; }

	public List<int> delTasks { get; private set; }

	public List<TaskRecord> taskRecords { get; private set; }

	public int traceId { get; private set; }

	public List<TaskItem> taskItems { get; private set; }

	public List<int> delTaskItems { get; private set; }
}
