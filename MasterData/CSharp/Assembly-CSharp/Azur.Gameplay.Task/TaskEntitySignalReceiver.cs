using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Task;

public class TaskEntitySignalReceiver : TaskEntityBase
{
	private bool completed;

	public override void Init(int taskId, int nodeId, TaskContentBaseData contentData, Action<bool> callBack)
	{
		base.Init(taskId, nodeId, contentData, callBack);
		completed = false;
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.CommonConditionSignal, OnReceiveSignal);
	}

	public override void Delete()
	{
		base.Delete();
		completed = false;
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.CommonConditionSignal, OnReceiveSignal);
	}

	private void OnReceiveSignal(ETaskEvent id, VarList args)
	{
		TaskCondSignalReceiverData contentData = GetContentData<TaskCondSignalReceiverData>();
		if (contentData.signalType == args.GetInt(0))
		{
			int num = args.GetInt(1);
			if (num == -1 || m_taskId == num)
			{
				m_taskStore.ReqDoTaskIndexStep(contentData.conditionId, contentData.signalType, m_taskId, m_nodeId, index);
			}
		}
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
