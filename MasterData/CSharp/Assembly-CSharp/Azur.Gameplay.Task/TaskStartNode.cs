namespace Azur.Gameplay.Task;

public class TaskStartNode : TaskNodeBase
{
	public override void NodeCreat()
	{
		base.NodeCreat();
	}

	public override void NodeInit(int taskId, TaskBaseNodeData nodeData)
	{
		base.NodeInit(taskId, nodeData);
	}

	public override void NodeDelete()
	{
		base.NodeDelete();
	}

	public override void NodeExecute()
	{
		base.NodeExecute();
		SendTaskNodeOver();
	}

	public override void NodeCheck()
	{
		base.NodeCheck();
	}

	public override void OnReset()
	{
		base.OnReset();
	}
}
