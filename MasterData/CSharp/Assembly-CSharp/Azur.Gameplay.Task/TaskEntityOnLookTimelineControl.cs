using System;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Task;

public class TaskEntityOnLookTimelineControl : TaskEntityBase
{
	private TaskOnLookTimelineData triggerData => GetContentData<TaskOnLookTimelineData>();

	public override void Creat()
	{
		base.Creat();
	}

	public override void Init(int taskId, int nodeId, TaskContentBaseData contentData, Action<bool> callBack)
	{
		base.Init(taskId, nodeId, contentData, callBack);
	}

	public override void Execute()
	{
		base.Execute();
		RegisterLinstener(TriggerOver);
	}

	private void TriggerOver()
	{
		if (triggerData == null)
		{
			MJLog.LogError("[TaskExec][Action][OnLookTimelineControl] triggerData is Null", ELogModule.Task);
			Complate();
			StepOver();
			return;
		}
		switch (triggerData.ctrlType)
		{
		case 1:
			if (triggerData.isAsync)
			{
				AzurWorld.OnLookTimelineMgr.PlayAsync(triggerData.timelineID);
			}
			else
			{
				AzurWorld.OnLookTimelineMgr.Play(triggerData.timelineID);
			}
			break;
		case 2:
			if (triggerData.hideOnStop)
			{
				AzurWorld.OnLookTimelineMgr.Hide(triggerData.timelineID);
			}
			AzurWorld.OnLookTimelineMgr.Stop(triggerData.timelineID);
			break;
		case 3:
			if (triggerData.isAsync)
			{
				AzurWorld.OnLookTimelineMgr.PreLoadAsync(triggerData.timelineID);
			}
			else
			{
				AzurWorld.OnLookTimelineMgr.PreLoad(triggerData.timelineID);
			}
			break;
		case 4:
			AzurWorld.OnLookTimelineMgr.ReleaseOnLookTimeline(triggerData.timelineID);
			break;
		}
		Complate();
		StepOver();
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
