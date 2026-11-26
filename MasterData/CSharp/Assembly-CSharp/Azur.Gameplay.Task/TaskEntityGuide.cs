using System;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Task;

public class TaskEntityGuide : TaskEntityBase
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
		base.RegisterLinstener(TryToExecute);
	}

	public void TriggerOver()
	{
		TaskCondGuideData contentData = GetContentData<TaskCondGuideData>();
		TriggerGuideEventArgs e = ClassManager.Get<TriggerGuideEventArgs>();
		e.guideId = contentData.guideId;
		int callbackVersion = version;
		e.callBack = () =>
		{
			OnGuideOver(callbackVersion);
		};
		ExternalManager.DispatchEvent(EExternalEventType.TriggerGuideById, e);
		ClassManager.Free(e);
	}

	public override bool IsComplate()
	{
		return base.IsComplate();
	}

	public override void Complate()
	{
		base.Complate();
	}

	public override void Delete()
	{
		base.Delete();
	}

	private void OnGuideOver(int callbackVersion)
	{
		if (version == callbackVersion)
		{
			StepOver();
		}
	}

	protected override void TryToExecute()
	{
		base.TryToExecute();
		base.RegisterLinstener(TriggerOver);
	}
}
