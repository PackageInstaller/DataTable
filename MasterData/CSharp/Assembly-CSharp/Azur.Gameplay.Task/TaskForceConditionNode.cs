namespace Azur.Gameplay.Task;

public class TaskForceConditionNode : TaskNodeBase
{
	private TaskForceConditonNodeData nodeData => GetNodeData<TaskForceConditonNodeData>();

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

	public override void NodeRefresh()
	{
		base.NodeRefresh();
		SendTaskNodeOver();
	}

	public override void NodeCheck()
	{
		base.NodeCheck();
	}
}
