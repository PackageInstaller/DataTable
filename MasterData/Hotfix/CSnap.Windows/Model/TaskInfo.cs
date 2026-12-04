using System.Collections.Generic;
using ProtoObject;

namespace Model;

public class TaskInfo
{
	public int id;

	public TaskType type;

	public ACTIVITY_TASK_STATE state;

	public int progress;

	public List<int> taskProgress;
}
