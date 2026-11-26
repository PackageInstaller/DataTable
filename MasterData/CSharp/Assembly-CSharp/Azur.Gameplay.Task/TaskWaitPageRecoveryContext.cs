namespace Azur.Gameplay.Task;

internal sealed class TaskWaitPageRecoveryContext
{
	public TaskCondOpenPageData data { get; }

	public int taskId { get; }

	public int nodeId { get; }

	public int index { get; }

	public TaskDataHandler taskDataHandler { get; }

	public TaskWaitPageRecoveryContext(TaskCondOpenPageData data, int taskId, int nodeId, int index, TaskDataHandler taskDataHandler)
	{
		this.data = data;
		this.taskId = taskId;
		this.nodeId = nodeId;
		this.index = index;
		this.taskDataHandler = taskDataHandler;
	}
}
