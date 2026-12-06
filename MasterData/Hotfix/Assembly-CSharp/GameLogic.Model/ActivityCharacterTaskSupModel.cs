using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;

namespace GameLogic.Model;

public class ActivityCharacterTaskSupModel : IDataModel
{
	private Dictionary<int, int> _dictFinishState = new Dictionary<int, int>();

	private List<int> _listDailyGot = new List<int>();

	private Dictionary<int, List<GameData_TaskActivity>> _dictTaskActivity = new Dictionary<int, List<GameData_TaskActivity>>();

	private CommonActivityData _dailyActivity;

	private CommonActivityData _achievement;

	private List<TaskData> _listDailyTaskData = new List<TaskData>();

	private Dictionary<int, List<TaskData>> _dictAchievement = new Dictionary<int, List<TaskData>>();

	private Dictionary<int, List<TaskData>> _dictExtra = new Dictionary<int, List<TaskData>>();

	private List<GameData_ActivityTaskScore> _listTaskScore = new List<GameData_ActivityTaskScore>();

	public int ActivityId { get; set; }

	public int Score { get; private set; }

	public int MaxScore { get; private set; }

	public int Page { get; set; } = 1;

	public int Stage { get; set; } = 1;

	public List<int> DailyGotList => _listDailyGot;

	public Dictionary<int, List<GameData_TaskActivity>> DictTaskActivity => _dictTaskActivity;

	public CommonActivityData DailyActivity => _dailyActivity;

	public CommonActivityData Achievement => _achievement;

	public List<TaskData> DailyTaskList => _listDailyTaskData;

	public Dictionary<int, List<TaskData>> DictAchievement => _dictAchievement;

	public Dictionary<int, List<TaskData>> DictExtra => _dictExtra;

	public List<GameData_ActivityTaskScore> TaskScoreList => _listTaskScore;

	public void InitTaskData(Action finish)
	{
		_dictTaskActivity.Clear();
		_listTaskScore.Clear();
		_dailyActivity = null;
		_achievement = null;
		Singleton<DataHub>.Get().GetDataList(out List<GameData_TaskActivity> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			int activity_id = dataList.get_Item(i).activity_id;
			if (!Singleton<ActivityCharacterManager>.Get().IsInActivity(ActivityId, activity_id))
			{
				continue;
			}
			if (_dictTaskActivity.ContainsKey(activity_id))
			{
				if (_dictTaskActivity.get_Item(activity_id) != null)
				{
					_dictTaskActivity.get_Item(activity_id).Add(dataList.get_Item(i));
					continue;
				}
				_dictTaskActivity.set_Item(activity_id, new List<GameData_TaskActivity> { dataList.get_Item(i) });
			}
			else
			{
				_dictTaskActivity.Add(activity_id, new List<GameData_TaskActivity> { dataList.get_Item(i) });
			}
		}
		foreach (KeyValuePair<int, List<GameData_TaskActivity>> item in _dictTaskActivity)
		{
			CommonActivityData commonActivityData = Singleton<ActivityCharacterManager>.Get().GetCommonActivityData(item.Key);
			if (commonActivityData != null)
			{
				if (commonActivityData.csvData.type == 31)
				{
					_dailyActivity = commonActivityData;
				}
				else if (commonActivityData.csvData.type == 21)
				{
					_achievement = commonActivityData;
				}
			}
		}
		MaxScore = 0;
		if (_dailyActivity != null)
		{
			Singleton<DataHub>.Get().GetDataList(out List<GameData_ActivityTaskScore> dataList2);
			if (dataList2 != null)
			{
				for (int j = 0; j < dataList2.Count; j++)
				{
					if (dataList2.get_Item(j).activityId == _dailyActivity.csvData.ID)
					{
						_listTaskScore.Add(dataList2.get_Item(j));
						if (dataList2.get_Item(j).value > MaxScore)
						{
							MaxScore = dataList2.get_Item(j).value;
						}
					}
				}
			}
		}
		RefreshTaskProtoData(finish);
	}

	public void RefreshTaskProtoData(Action finish)
	{
		List<int> listDailyTaskId = new List<int>();
		Dictionary<int, List<int>> dictAchievement = new Dictionary<int, List<int>>();
		Dictionary<int, List<int>> dictExtra = new Dictionary<int, List<int>>();
		foreach (KeyValuePair<int, List<GameData_TaskActivity>> item in _dictTaskActivity)
		{
			if (_dailyActivity != null && _dailyActivity.csvData.ID == item.Key)
			{
				for (int i = 0; i < item.Value.Count; i++)
				{
					string[] array = item.Value.get_Item(i).task_ids.Split('|');
					for (int j = 0; j < array.Length; j++)
					{
						if (!string.IsNullOrEmpty(array[j]))
						{
							int.TryParse(array[j], out var result);
							if (result > 0 && !listDailyTaskId.Contains(result))
							{
								listDailyTaskId.Add(result);
							}
						}
					}
				}
			}
			else
			{
				if (_achievement == null || _achievement.csvData.ID != item.Key)
				{
					continue;
				}
				for (int k = 0; k < item.Value.Count; k++)
				{
					GameData_TaskActivity gameData_TaskActivity = item.Value.get_Item(k);
					if (gameData_TaskActivity == null)
					{
						continue;
					}
					GameData_TaskActivityEx data = Singleton<DataHub>.Get().GetData<GameData_TaskActivityEx>(gameData_TaskActivity.ID);
					if (data == null)
					{
						continue;
					}
					Dictionary<int, List<int>> dictionary = null;
					if (data.taskType == 1)
					{
						dictionary = dictAchievement;
					}
					else if (data.taskType == 2)
					{
						dictionary = dictExtra;
					}
					if (dictionary == null)
					{
						continue;
					}
					int stage = data.stage;
					if (!dictionary.ContainsKey(stage))
					{
						dictionary.Add(stage, new List<int>());
					}
					else if (dictionary.get_Item(stage) == null)
					{
						dictionary.set_Item(stage, new List<int>());
					}
					string[] array2 = gameData_TaskActivity.task_ids.Split('|');
					for (int l = 0; l < array2.Length; l++)
					{
						if (!string.IsNullOrEmpty(array2[l]))
						{
							int.TryParse(array2[l], out var result2);
							if (result2 > 0 && !dictionary.get_Item(stage).Contains(result2))
							{
								dictionary.get_Item(stage).Add(result2);
							}
						}
					}
				}
			}
		}
		Singleton<TaskManager>.Get().RefreshTaskDataOfType(EnumTaskType.ActivityDaily, () =>
		{
			_listDailyTaskData.Clear();
			if (listDailyTaskId != null && listDailyTaskId.Count > 0)
			{
				for (int m = 0; m < listDailyTaskId.Count; m++)
				{
					TaskData task = Singleton<TaskManager>.Get().GetTask(listDailyTaskId.get_Item(m));
					if (task != null)
					{
						_listDailyTaskData.Add(task);
					}
				}
			}
			Singleton<TaskManager>.Get().RefreshTaskDataOfType(EnumTaskType.ActivityTask, () =>
			{
				_dictAchievement.Clear();
				if (dictAchievement != null && dictAchievement.Count > 0)
				{
					foreach (KeyValuePair<int, List<int>> item2 in dictAchievement)
					{
						int key = item2.Key;
						List<int> value = item2.Value;
						if (_dictAchievement.ContainsKey(key))
						{
							if (_dictAchievement.get_Item(key) == null)
							{
								_dictAchievement.set_Item(key, new List<TaskData>());
							}
						}
						else
						{
							_dictAchievement.Add(key, new List<TaskData>());
						}
						for (int n = 0; n < value.Count; n++)
						{
							TaskData task2 = Singleton<TaskManager>.Get().GetTask(value.get_Item(n));
							if (task2 != null)
							{
								_dictAchievement.get_Item(key).Add(task2);
							}
						}
					}
				}
				_dictExtra.Clear();
				if (dictExtra != null && dictExtra.Count > 0)
				{
					foreach (KeyValuePair<int, List<int>> item3 in dictExtra)
					{
						int key2 = item3.Key;
						List<int> value2 = item3.Value;
						if (_dictExtra.ContainsKey(key2))
						{
							if (_dictExtra.get_Item(key2) == null)
							{
								_dictExtra.set_Item(key2, new List<TaskData>());
							}
						}
						else
						{
							_dictExtra.Add(key2, new List<TaskData>());
						}
						for (int num = 0; num < value2.Count; num++)
						{
							TaskData task3 = Singleton<TaskManager>.Get().GetTask(value2.get_Item(num));
							if (task3 != null)
							{
								_dictExtra.get_Item(key2).Add(task3);
							}
						}
					}
				}
				finish?.Invoke();
			});
		});
	}

	public void UpdateDailyGot(int[] got, int score)
	{
		Score = score;
		if (_listDailyGot == null)
		{
			return;
		}
		_listDailyGot.Clear();
		if (got == null)
		{
			return;
		}
		for (int i = 0; i < got.Length; i++)
		{
			for (int j = 0; j < _listTaskScore.Count; j++)
			{
				if (_listTaskScore.get_Item(j).value == got[i] && !_listDailyGot.Contains(_listTaskScore.get_Item(j).ID))
				{
					_listDailyGot.Add(_listTaskScore.get_Item(j).ID);
					break;
				}
			}
		}
	}

	public void AddDailyGot(List<int> listScoreId)
	{
		if (_listDailyGot == null || listScoreId == null)
		{
			return;
		}
		for (int i = 0; i < listScoreId.Count; i++)
		{
			for (int j = 0; j < _listTaskScore.Count; j++)
			{
				if (_listTaskScore.get_Item(j).ID == listScoreId.get_Item(i) && !_listDailyGot.Contains(_listTaskScore.get_Item(j).ID))
				{
					_listDailyGot.Add(_listTaskScore.get_Item(j).ID);
					break;
				}
			}
		}
	}

	public void UpdateFinishState(int taskActivityId, int state)
	{
		if (_dictFinishState.ContainsKey(taskActivityId))
		{
			_dictFinishState.set_Item(taskActivityId, state);
		}
		else
		{
			_dictFinishState.Add(taskActivityId, state);
		}
	}

	public int GetFinishState(int taskActivityId)
	{
		if (_dictFinishState.ContainsKey(taskActivityId))
		{
			return _dictFinishState.get_Item(taskActivityId);
		}
		return 0;
	}

	public void UpdateCurrentFinishState(int state)
	{
		GameData_TaskActivity currentStageAct = GetCurrentStageAct();
		if (currentStageAct != null)
		{
			UpdateFinishState(currentStageAct.ID, state);
		}
	}

	public int GetCurrentFinishState()
	{
		GameData_TaskActivity currentStageAct = GetCurrentStageAct();
		if (currentStageAct != null)
		{
			return GetFinishState(currentStageAct.ID);
		}
		return 0;
	}

	public int GetTaskFinishProgress()
	{
		int num = 0;
		if (_dictAchievement != null && _dictAchievement.ContainsKey(Stage))
		{
			List<TaskData> list = _dictAchievement.get_Item(Stage);
			for (int i = 0; i < list.Count; i++)
			{
				if (list.get_Item(i).Status == 10 || list.get_Item(i).Status == 30)
				{
					num++;
				}
			}
		}
		return num;
	}

	public GameData_TaskActivity GetCurrentStageAct()
	{
		GameData_TaskActivity result = null;
		if (_dictTaskActivity != null && _achievement != null && _dictTaskActivity.ContainsKey(_achievement.csvData.ID))
		{
			List<GameData_TaskActivity> list = _dictTaskActivity.get_Item(_achievement.csvData.ID);
			for (int i = 0; i < list.Count; i++)
			{
				if (list.get_Item(i) != null)
				{
					GameData_TaskActivityEx data = Singleton<DataHub>.Get().GetData<GameData_TaskActivityEx>(list.get_Item(i).ID);
					if (data != null && data.taskType == 1 && data.stage == Stage)
					{
						result = list.get_Item(i);
						break;
					}
				}
			}
		}
		return result;
	}

	public List<GameData_TaskActivity> GetAllStageAct()
	{
		List<GameData_TaskActivity> list = new List<GameData_TaskActivity>();
		if (_dictTaskActivity != null && _achievement != null && _dictTaskActivity.ContainsKey(_achievement.csvData.ID))
		{
			List<GameData_TaskActivity> list2 = _dictTaskActivity.get_Item(_achievement.csvData.ID);
			for (int i = 0; i < list2.Count; i++)
			{
				if (list2.get_Item(i) != null)
				{
					GameData_TaskActivityEx data = Singleton<DataHub>.Get().GetData<GameData_TaskActivityEx>(list2.get_Item(i).ID);
					if (data != null && data.taskType == 1)
					{
						list.Add(list2.get_Item(i));
					}
				}
			}
		}
		return list;
	}

	public List<TaskData> GetCurrentStageTaskList(bool includeExtra)
	{
		List<TaskData> list = new List<TaskData>();
		if (_dictAchievement != null && _dictAchievement.ContainsKey(Stage))
		{
			List<TaskData> list2 = _dictAchievement.get_Item(Stage);
			for (int i = 0; i < list2.Count; i++)
			{
				list.Add(list2.get_Item(i));
			}
		}
		if (includeExtra && _dictExtra != null && _dictExtra.ContainsKey(Stage))
		{
			List<TaskData> list3 = _dictExtra.get_Item(Stage);
			for (int j = 0; j < list3.Count; j++)
			{
				list.Add(list3.get_Item(j));
			}
		}
		return list;
	}

	public TaskData GetDailyTaskData(int stepId)
	{
		TaskData result = null;
		if (_listDailyTaskData != null)
		{
			for (int i = 0; i < _listDailyTaskData.Count; i++)
			{
				if (_listDailyTaskData.get_Item(i).TaskId == stepId)
				{
					result = _listDailyTaskData.get_Item(i);
					break;
				}
			}
		}
		return result;
	}

	public TaskData GetAchievementData(int stepId)
	{
		TaskData taskData = null;
		if (_dictAchievement != null)
		{
			foreach (KeyValuePair<int, List<TaskData>> item in _dictAchievement)
			{
				for (int i = 0; i < item.Value.Count; i++)
				{
					if (item.Value.get_Item(i).TaskId == stepId)
					{
						taskData = item.Value.get_Item(i);
						break;
					}
				}
			}
		}
		if (taskData == null && _dictExtra != null)
		{
			foreach (KeyValuePair<int, List<TaskData>> item2 in _dictExtra)
			{
				for (int j = 0; j < item2.Value.Count; j++)
				{
					if (item2.Value.get_Item(j).TaskId == stepId)
					{
						taskData = item2.Value.get_Item(j);
						break;
					}
				}
			}
		}
		return taskData;
	}

	public List<int> GetAllUnclaimedTask()
	{
		List<int> list = new List<int>();
		if (Page == 1)
		{
			if (_listDailyTaskData != null)
			{
				for (int i = 0; i < _listDailyTaskData.Count; i++)
				{
					if (_listDailyTaskData.get_Item(i).Status == 10)
					{
						list.Add(_listDailyTaskData.get_Item(i).TaskId);
					}
				}
			}
		}
		else
		{
			if (_dictAchievement != null && _dictAchievement.ContainsKey(Stage))
			{
				for (int j = 0; j < _dictAchievement.get_Item(Stage).Count; j++)
				{
					if (_dictAchievement.get_Item(Stage).get_Item(j).Status == 10)
					{
						list.Add(_dictAchievement.get_Item(Stage).get_Item(j).TaskId);
					}
				}
			}
			if (_dictExtra != null && _dictExtra.ContainsKey(Stage))
			{
				for (int k = 0; k < _dictExtra.get_Item(Stage).Count; k++)
				{
					if (_dictExtra.get_Item(Stage).get_Item(k).Status == 10)
					{
						list.Add(_dictExtra.get_Item(Stage).get_Item(k).TaskId);
					}
				}
			}
		}
		return list;
	}

	public void Reset()
	{
		_dailyActivity = null;
		_achievement = null;
		_listDailyTaskData.Clear();
		_dictAchievement.Clear();
		_dictExtra.Clear();
		_dictTaskActivity.Clear();
		_listTaskScore.Clear();
		_dictFinishState.Clear();
		_listDailyGot.Clear();
		Stage = 1;
		Page = 1;
		Score = 0;
		MaxScore = 0;
	}

	public void Dispose()
	{
		_dailyActivity = null;
		_achievement = null;
		_listDailyTaskData.Clear();
		_listDailyTaskData = null;
		_dictAchievement.Clear();
		_dictAchievement = null;
		_dictExtra.Clear();
		_dictExtra = null;
		_dictTaskActivity.Clear();
		_dictTaskActivity = null;
		_listTaskScore.Clear();
		_listTaskScore = null;
		_dictFinishState.Clear();
		_dictFinishState = null;
		_listDailyGot.Clear();
		_listDailyGot = null;
	}
}
