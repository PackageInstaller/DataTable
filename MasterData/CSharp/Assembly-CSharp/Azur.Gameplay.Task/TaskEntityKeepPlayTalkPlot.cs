using System;

namespace Azur.Gameplay.Task;

public class TaskEntityKeepPlayTalkPlot : TaskEntityBase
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
		Complate();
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
