using System;

namespace Azur.Gameplay.Task;

public class TaskEntityPetCheck : TaskEntityBase
{
	public override void Init(int taskId, int nodeId, TaskContentBaseData contentData, Action<bool> callBack)
	{
		base.Init(taskId, nodeId, contentData, callBack);
	}

	public override void Execute()
	{
		base.Execute();
		StepOver();
	}

	public override bool IsComplate()
	{
		return base.IsComplate();
	}

	public override void Complate()
	{
		base.Complate();
	}
}
