namespace Azur.Gameplay.Task;

public interface ITaskNodeBase
{
	void NodeCreat();

	void NodeInit(int taskId, TaskBaseNodeData nodeData);

	void NodeCheck();

	void NodeExecute();

	void NodeRefresh();

	void NodeDelete();

	void TaskCoreSet(TaskCore core);
}
