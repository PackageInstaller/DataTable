using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;

namespace GameLogic.Model;

public class ActivityCharacterTaskModel : IDataModel
{
	private GameData_TaskActivity _taskActivity;

	private CommonActivityData _activity;

	private List<TaskData> _listTaskData = new List<TaskData>();

	public int ActivityId { get; set; }

	public int FinishState { get; set; }

	public GameData_TaskActivity TaskActivity => _taskActivity;

	public CommonActivityData Activity => _activity;

	public List<TaskData> TaskList => _listTaskData;

	public void InitTaskData(Action finish)
	{
		_taskActivity = null;
		_activity = null;
		Singleton<DataHub>.Get().GetDataList(out List<GameData_TaskActivity> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			if (Singleton<ActivityCharacterManager>.Get().IsInActivity(ActivityId, dataList.get_Item(i).activity_id))
			{
				_taskActivity = dataList.get_Item(i);
				break;
			}
		}
		List<int> listTaskId = new List<int>();
		if (_taskActivity != null)
		{
			string[] array = _taskActivity.task_ids.Split("|");
			for (int j = 0; j < array.Length; j++)
			{
				int.TryParse(array[j], out var result);
				if (result > 0)
				{
					listTaskId.Add(result);
				}
			}
			_activity = Singleton<ActivityCharacterManager>.Get().GetCommonActivityData(_taskActivity.activity_id);
		}
		Singleton<TaskManager>.Get().RefreshTaskDataOfType(EnumTaskType.ActivityTask, () =>
		{
			_listTaskData.Clear();
			if (listTaskId != null && listTaskId.Count > 0)
			{
				for (int k = 0; k < listTaskId.Count; k++)
				{
					TaskData task = Singleton<TaskManager>.Get().GetTask(listTaskId.get_Item(k));
					if (task != null)
					{
						_listTaskData.Add(task);
					}
				}
			}
			finish?.Invoke();
		});
	}

	public void RefreshTaskProtoData(Action finish)
	{
		List<int> listTaskId = new List<int>();
		if (_taskActivity != null)
		{
			string[] array = _taskActivity.task_ids.Split("|");
			for (int i = 0; i < array.Length; i++)
			{
				int.TryParse(array[i], out var result);
				if (result > 0)
				{
					listTaskId.Add(result);
				}
			}
		}
		Singleton<TaskManager>.Get().RefreshTaskDataOfType(EnumTaskType.ActivityTask, () =>
		{
			_listTaskData.Clear();
			if (listTaskId != null && listTaskId.Count > 0)
			{
				for (int j = 0; j < listTaskId.Count; j++)
				{
					TaskData task = Singleton<TaskManager>.Get().GetTask(listTaskId.get_Item(j));
					if (task != null)
					{
						_listTaskData.Add(task);
					}
				}
			}
			finish?.Invoke();
		});
	}

	public int GetTaskFinishProgress()
	{
		int num = 0;
		if (_listTaskData != null && _listTaskData.Count > 0)
		{
			for (int i = 0; i < _listTaskData.Count; i++)
			{
				if (_listTaskData.get_Item(i).Status == 10 || _listTaskData.get_Item(i).Status == 30)
				{
					num++;
				}
			}
		}
		return num;
	}

	public TaskData GetTaskData(int stepId)
	{
		TaskData result = null;
		if (_listTaskData != null)
		{
			for (int i = 0; i < _listTaskData.Count; i++)
			{
				if (_listTaskData.get_Item(i).TaskId == stepId)
				{
					result = _listTaskData.get_Item(i);
					break;
				}
			}
		}
		return result;
	}

	public List<int> GetAllUnclaimedTask()
	{
		List<int> list = new List<int>();
		if (_listTaskData != null)
		{
			for (int i = 0; i < _listTaskData.Count; i++)
			{
				if (_listTaskData.get_Item(i).Status == 10)
				{
					list.Add(_listTaskData.get_Item(i).TaskId);
				}
			}
		}
		return list;
	}

	public void Reset()
	{
		_taskActivity = null;
		_activity = null;
		_listTaskData.Clear();
		FinishState = 0;
	}

	public void Dispose()
	{
		_taskActivity = null;
		_activity = null;
		_listTaskData.Clear();
		_listTaskData = null;
	}
}
