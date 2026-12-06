using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using HttpProto;

namespace GameLogic.Controller;

public class Ctrl_LevelTask : UIController<LevelTaskModel>
{
	public bool IsAllComplete => Model.IsAllCompleted;

	public void RP_Init()
	{
		Singleton<TaskManager>.Get().RefreshTaskDataOfType(EnumTaskType.ActivityTask, UpdateTaskList);
	}

	public void RP_RefreshTaskList()
	{
		Singleton<TaskManager>.Get().RefreshTaskDataOfType(EnumTaskType.ActivityTask, UpdateTaskList);
	}

	public void RP_CompleteTask(int taskId)
	{
		Singleton<TaskManager>.Get().Proto_task_completeActivityTask(taskId, (ProtoData_Item[] items) =>
		{
			MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_LevelTask>().RP_RefreshTaskList();
		});
	}

	public List<TaskData> GetTaskDataList()
	{
		return Model.TaskDataList;
	}

	private void UpdateTaskList()
	{
		Model.UpdateTaskDataList();
		Singleton<SignalManager>.Get().Find<Signal_LevelTask_TaskDataChanged>()?.Invoke();
	}

	private void TaskStatusChanged(int taskId, int status)
	{
		if (Model.TaskDataList.Count == 0)
		{
			Model.UpdateTaskDataList();
		}
		else
		{
			Model.TaskStatusChanged(taskId, status);
		}
		Singleton<SignalManager>.Get().Find<Signal_LevelTask_TaskDataChanged>()?.Invoke();
	}

	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Task__StatusChanged>(TaskStatusChanged);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Task__StatusChanged>(TaskStatusChanged);
	}
}
