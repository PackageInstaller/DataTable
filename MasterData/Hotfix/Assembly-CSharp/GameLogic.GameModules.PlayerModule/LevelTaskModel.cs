using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;

namespace GameLogic.GameModules.PlayerModule;

public class LevelTaskModel : IDataModel
{
	private bool _completed = true;

	private List<TaskData> _taskDataList;

	public bool IsAllCompleted => _completed;

	public List<TaskData> TaskDataList
	{
		get
		{
			if (_taskDataList == null)
			{
				_taskDataList = new List<TaskData>();
			}
			return _taskDataList;
		}
	}

	public void Dispose()
	{
	}

	public void Reset()
	{
	}

	public void UpdateTaskDataList()
	{
		_completed = true;
		_taskDataList = Singleton<TaskManager>.Get().GetTaskListOfActivitySubType(EnumActivitySubType.Level);
		if (_taskDataList.Count == 0)
		{
			_completed = false;
			return;
		}
		foreach (TaskData taskData in _taskDataList)
		{
			DataMisc.PreDealData(taskData);
			_completed &= taskData.Status == 30;
		}
		_taskDataList.Sort((TaskData a, TaskData b) =>
		{
			int num = int.Parse(a.goal.Split(';')[2]);
			int value = int.Parse(b.goal.Split(';')[2]);
			return num.CompareTo(value);
		});
		if (IsAllCompleted)
		{
			MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>().SetActivityCompled(EnumActivitySubType.Level);
		}
	}

	public void TaskStatusChanged(int taskId, int status)
	{
		foreach (TaskData taskData in TaskDataList)
		{
			if (taskData.TaskId == taskId)
			{
				taskData.Status = status;
				DataMisc.PreDealData(taskData);
				break;
			}
		}
	}
}
