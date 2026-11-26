using System;

namespace Azur.Gameplay.Task;

public class TaskEntityActionBase : TaskEntityBase
{
	public override void Creat()
	{
		base.Creat();
	}

	public override void Init(int taskId, int nodeId, TaskContentBaseData contentData, Action<bool> callBack)
	{
		base.Init(taskId, nodeId, contentData, callBack);
	}

	public override void Update()
	{
		base.Update();
	}

	public override void Execute()
	{
		base.Execute();
		StepOver();
	}

	public override void StepOver(bool isOver = true)
	{
		base.StepOver();
		m_isComplate = true;
	}

	public override void Complate()
	{
		base.Complate();
	}

	public override void Delete()
	{
		base.Delete();
	}
}
