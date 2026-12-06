using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.GameModules.MessageModule;

namespace GameLogic.GameModules.PlayerModule;

public class TaskModel : IDataModel
{
	private Dictionary<string, Dictionary<int, TaskData>> _dictTaskData = new Dictionary<string, Dictionary<int, TaskData>>();

	private List<TaskData> _listTaskDatas;

	public List<TaskData> ListTaskDatas => _listTaskDatas;

	public void Dispose()
	{
	}

	public void Reset()
	{
	}

	public T ConstructTaskData<T>(DataBase data) where T : TaskData
	{
		string name = typeof(T).Name;
		if (!_dictTaskData.ContainsKey(name))
		{
			_dictTaskData.Add(name, new Dictionary<int, TaskData>());
		}
		Dictionary<int, TaskData> dictionary = _dictTaskData.get_Item(name);
		T val = Singleton<DataModelManager>.Get().GenModelData<T>(new object[1] { data });
		if (dictionary.ContainsKey(val.TaskId))
		{
			dictionary.set_Item(val.TaskId, (TaskData)val);
		}
		else
		{
			dictionary.Add(val.TaskId, val);
		}
		return val;
	}

	public List<TaskData> GetTaskDatasByType(EnumTaskType enumTaskType)
	{
		List<TaskData> taskListOfTaskType = Singleton<TaskManager>.Get().GetTaskListOfTaskType(enumTaskType);
		_listTaskDatas = taskListOfTaskType;
		return _listTaskDatas;
	}

	public List<TaskData> GetDaysTaskData(int mainId)
	{
		List<TaskData> taskListOfActivitySubType = Singleton<TaskManager>.Get().GetTaskListOfActivitySubType(EnumActivitySubType.FiveDays);
		List<TaskData> list = new List<TaskData>();
		for (int i = 0; i < taskListOfActivitySubType.Count; i++)
		{
			if (Singleton<TaskManager>.Get().GetTaskDaysMainId(taskListOfActivitySubType.get_Item(i).TaskId) == mainId)
			{
				list.Add(taskListOfActivitySubType.get_Item(i));
			}
		}
		return list;
	}
}
