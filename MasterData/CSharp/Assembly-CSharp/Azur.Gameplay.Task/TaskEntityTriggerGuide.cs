using System;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Task;

public class TaskEntityTriggerGuide : TaskEntityBase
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
		base.RegisterLinstener(TriggerOver);
	}

	public void TriggerOver()
	{
		TaskTriggerGuideData contentData = GetContentData<TaskTriggerGuideData>();
		TriggerGuideEventArgs e = ClassManager.Get<TriggerGuideEventArgs>();
		e.guideId = contentData.guideId;
		ExternalManager.DispatchEvent(EExternalEventType.TriggerGuideById, e);
		ClassManager.Free(e);
		OnGuideOver();
	}

	public override void Complate()
	{
		base.Complate();
	}

	public override void Delete()
	{
		base.Delete();
	}

	public void OnGuideOver()
	{
		StepOver();
	}
}
