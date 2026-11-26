using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Task;

public class TaskEntityCheckStatus : TaskEntityBase
{
	public override void Execute()
	{
		base.Execute();
		base.RegisterLinstener(TryToExecute);
	}

	public override void Delete()
	{
		WorldAdapter.UnRegisterCallBack(m_taskId, m_nodeId, index);
	}

	protected override void TryToExecute()
	{
		GetContentData<TaskCondEntityStatusData>();
		StepOver();
	}
}
