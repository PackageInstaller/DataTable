using System.Collections.Generic;
using System.Linq;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;

namespace GameLogic.Controller;

public class Ctrl_Task : UIController<TaskModel>
{
	public class NewPlayerTaskData
	{
		public Dictionary<int, NewPlayerTaskStageData> stageDataDic;

		public NewPlayerTaskData()
		{
			Singleton<DataHub>.Get().GetDataList(out List<GameData_TaskNewPlayer> dataList);
			stageDataDic = new Dictionary<int, NewPlayerTaskStageData>();
			foreach (GameData_TaskNewPlayer item in dataList)
			{
				stageDataDic.Add(item.ID, new NewPlayerTaskStageData(item));
			}
		}

		public void UpdateComplete()
		{
			foreach (KeyValuePair<int, NewPlayerTaskStageData> item in stageDataDic)
			{
				if (!item.Value.Rewarded)
				{
					return;
				}
			}
			MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>().SetActivityCompled(EnumActivitySubType.Guide);
		}

		public void UpdateStageRewardInfo(int[] rewardedIds)
		{
			if (rewardedIds == null)
			{
				return;
			}
			for (int i = 0; i < rewardedIds.Length; i++)
			{
				if (stageDataDic.TryGetValue(rewardedIds[i], out var value))
				{
					value.Rewarded = true;
				}
				else
				{
					Debug.LogError("找不到服务器下发的阶段id:" + rewardedIds[i]);
				}
			}
			UpdateComplete();
			Singleton<RedManager>.Get().UpdateNewPlayerTaskRed();
		}

		public bool HasRewradCanGet()
		{
			int unlockStage = GetUnlockStage();
			return GetStageData(unlockStage).CanGetReward();
		}

		public void GetStageReward(int stage)
		{
			if (IsStageRewarded(stage))
			{
				return;
			}
			MonoSingleton<UIMgr>.Get().RetainProhibit();
			string url = Proto_Task_newPlayerStageReward.GetUrl();
			Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Task_newPlayerStageReward proto, string errorOrText) =>
			{
				if (proto != null && proto.RESULT == 1 && proto.DATA != null)
				{
					Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(proto.DATA);
					GetStageData(stage).Rewarded = true;
					UpdateComplete();
					CommonUI.ShowRewardList(proto.DATA.ToList(), null, null, () =>
					{
						MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Task>().RP_InitPage(TaskPageType.TaskNewPlayer);
					});
					Singleton<RedManager>.Get().UpdateNewPlayerTaskRed();
				}
				else
				{
					Debug.LogError("Response error: " + errorOrText);
				}
				MonoSingleton<UIMgr>.Get().ReleaseProhibit();
			}, stage, 0);
		}

		public bool IsStageRewarded(int stage)
		{
			if (stageDataDic.TryGetValue(stage, out var value))
			{
				return value.Rewarded;
			}
			return false;
		}

		public NewPlayerTaskStageData GetStageData(int stage)
		{
			if (stageDataDic.TryGetValue(stage, out var value))
			{
				return value;
			}
			Debug.LogError("not find stage id:" + stage);
			return stageDataDic.GetEnumerator().Current.Value;
		}

		public List<TaskData> GetTaskDatas(int stage)
		{
			if (stageDataDic.TryGetValue(stage, out var value))
			{
				return value.TaskDataList;
			}
			return new List<TaskData>();
		}

		public List<CommonReward> GetRewards(int stage)
		{
			if (stageDataDic.TryGetValue(stage, out var value))
			{
				return value.Rewards;
			}
			return new List<CommonReward>();
		}

		public bool IsLocked(int stage)
		{
			if (stageDataDic.TryGetValue(stage - 1, out var value))
			{
				return !value.Rewarded;
			}
			return false;
		}

		public bool IsLocked(TaskData taskData)
		{
			bool result = true;
			foreach (KeyValuePair<int, NewPlayerTaskStageData> item in stageDataDic)
			{
				if (item.Value.Contains(taskData))
				{
					result = item.Key != 1 && !IsStageRewarded(item.Key - 1);
					break;
				}
			}
			return result;
		}

		public int GetUnlockStage()
		{
			int count = stageDataDic.Count;
			for (int i = 1; i <= count; i++)
			{
				if (!IsStageRewarded(i))
				{
					return i;
				}
			}
			return count;
		}
	}

	public class NewPlayerTaskStageData
	{
		private List<CommonReward> _stageRewards;

		private GameData_TaskNewPlayer _csvData;

		private List<TaskData> _taskDataList;

		public bool Rewarded;

		public GameData_TaskNewPlayer CsvData => _csvData;

		public List<TaskData> TaskDataList
		{
			get
			{
				if (_taskDataList.Count == 0)
				{
					InitTaskDataList();
				}
				return _taskDataList;
			}
		}

		public List<CommonReward> Rewards => _stageRewards;

		public NewPlayerTaskStageData(GameData_TaskNewPlayer stageData)
		{
			_csvData = stageData;
			InitTaskDataList();
			_stageRewards = new List<CommonReward>();
			string[] array = CsvData.items.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				_stageRewards.Add(new CommonReward(array[i]));
			}
		}

		private void InitTaskDataList()
		{
			_taskDataList = new List<TaskData>();
			string[] array = CsvData.task_ids.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				if (int.TryParse(array[i], out var result))
				{
					TaskData task = Singleton<TaskManager>.Get().GetTask(result);
					if (task != null)
					{
						_taskDataList.Add(task);
					}
				}
			}
		}

		public bool CanGetReward()
		{
			if (IsAllCompleted())
			{
				return !Rewarded;
			}
			foreach (TaskData taskData in TaskDataList)
			{
				if (taskData.Status == 10)
				{
					return true;
				}
			}
			return false;
		}

		public bool IsAllCompleted()
		{
			foreach (TaskData taskData in TaskDataList)
			{
				if (taskData.Status != 30)
				{
					return false;
				}
			}
			return true;
		}

		public bool Contains(TaskData taskData)
		{
			return _taskDataList.Contains(taskData);
		}
	}

	public class MainLineTaskData
	{
		public Dictionary<int, MainLineTaskStageData> stageDataDic;

		public MainLineTaskData()
		{
			Singleton<DataHub>.Get().GetDataList(out List<GameData_TaskActivity> dataList);
			stageDataDic = new Dictionary<int, MainLineTaskStageData>();
			for (int i = 0; i < dataList.Count; i++)
			{
				GameData_TaskActivity gameData_TaskActivity = dataList.get_Item(i);
				if (gameData_TaskActivity.activity_id == 1007)
				{
					stageDataDic.Add(i + 1, new MainLineTaskStageData(gameData_TaskActivity));
				}
			}
		}

		public void UpdateComplete()
		{
			foreach (KeyValuePair<int, MainLineTaskStageData> item in stageDataDic)
			{
				if (!item.Value.Rewarded)
				{
					return;
				}
			}
			MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>().SetActivityCompled(EnumActivitySubType.MainLine);
		}

		public void UpdateStageRewardInfo(int[] rewardedIds)
		{
			if (rewardedIds == null)
			{
				return;
			}
			for (int i = 0; i < rewardedIds.Length; i++)
			{
				if (stageDataDic.TryGetValue(rewardedIds[i], out var value))
				{
					value.Rewarded = true;
				}
				else
				{
					Debug.LogError("找不到服务器下发的阶段id:" + rewardedIds[i]);
				}
			}
			UpdateComplete();
			Singleton<RedManager>.Get().UpdateMainLineTaskRed();
		}

		public bool HasRewradCanGet()
		{
			int unlockStage = GetUnlockStage();
			return GetStageData(unlockStage).CanGetReward();
		}

		public void GetStageReward(int stage)
		{
			if (IsStageRewarded(stage))
			{
				return;
			}
			MonoSingleton<UIMgr>.Get().RetainProhibit();
			string url = Proto_Task_newPlayerStageReward.GetUrl();
			Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Task_newPlayerStageReward proto, string errorOrText) =>
			{
				if (proto != null && proto.RESULT == 1 && proto.DATA != null)
				{
					Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(proto.DATA);
					GetStageData(stage).Rewarded = true;
					UpdateComplete();
					CommonUI.ShowRewardList(proto.DATA.ToList(), null, null, () =>
					{
						MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Task>().RP_InitPage(TaskPageType.TaskActivity);
					});
					Singleton<RedManager>.Get().UpdateMainLineTaskRed();
				}
				else
				{
					Debug.LogError("Response error: " + errorOrText);
				}
				MonoSingleton<UIMgr>.Get().ReleaseProhibit();
			}, stage, 1);
		}

		public bool IsStageRewarded(int stage)
		{
			if (stageDataDic.TryGetValue(stage, out var value))
			{
				return value.Rewarded;
			}
			return false;
		}

		public MainLineTaskStageData GetStageData(int stage)
		{
			if (stageDataDic.TryGetValue(stage, out var value))
			{
				return value;
			}
			Debug.LogError("not find stage id:" + stage);
			return stageDataDic.GetEnumerator().Current.Value;
		}

		public List<TaskData> GetTaskDatas(int stage)
		{
			if (stageDataDic.TryGetValue(stage, out var value))
			{
				return value.TaskDataList;
			}
			return new List<TaskData>();
		}

		public List<CommonReward> GetRewards(int stage)
		{
			if (stageDataDic.TryGetValue(stage, out var value))
			{
				return value.Rewards;
			}
			return new List<CommonReward>();
		}

		public bool IsLocked(int stage)
		{
			if (stageDataDic.TryGetValue(stage - 1, out var value))
			{
				return !value.IsAllCompleted();
			}
			return false;
		}

		public bool IsLocked(TaskData taskData)
		{
			bool result = true;
			foreach (KeyValuePair<int, MainLineTaskStageData> item in stageDataDic)
			{
				if (item.Value.Contains(taskData))
				{
					result = item.Key != 1 && !IsStageRewarded(item.Key - 1);
					break;
				}
			}
			return result;
		}

		public int GetUnlockStage()
		{
			int count = stageDataDic.Count;
			for (int i = 1; i <= count; i++)
			{
				if (!stageDataDic.get_Item(i).Rewarded)
				{
					return i;
				}
			}
			return count;
		}
	}

	public class MainLineTaskStageData
	{
		private List<CommonReward> _stageRewards;

		private GameData_TaskActivity _csvData;

		private List<TaskData> _taskDataList;

		public bool Rewarded;

		public GameData_TaskActivity CsvData => _csvData;

		public List<TaskData> TaskDataList
		{
			get
			{
				if (_taskDataList.Count == 0)
				{
					InitTaskDataList();
				}
				return _taskDataList;
			}
		}

		public List<CommonReward> Rewards => _stageRewards;

		public MainLineTaskStageData(GameData_TaskActivity stageData)
		{
			_csvData = stageData;
			InitTaskDataList();
			_stageRewards = new List<CommonReward>();
			string[] array = CsvData.items.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				_stageRewards.Add(new CommonReward(array[i]));
			}
		}

		private void InitTaskDataList()
		{
			_taskDataList = new List<TaskData>();
			string[] array = CsvData.task_ids.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				if (int.TryParse(array[i], out var result))
				{
					TaskData task = Singleton<TaskManager>.Get().GetTask(result);
					if (task != null)
					{
						_taskDataList.Add(task);
					}
				}
			}
		}

		public bool CanGetReward()
		{
			if (IsAllCompleted())
			{
				return !Rewarded;
			}
			foreach (TaskData taskData in TaskDataList)
			{
				if (taskData.Status == 10)
				{
					return true;
				}
			}
			return false;
		}

		public bool IsAllCompleted()
		{
			foreach (TaskData taskData in TaskDataList)
			{
				if (taskData.Status != 30)
				{
					return false;
				}
			}
			return true;
		}

		public bool Contains(TaskData taskData)
		{
			return _taskDataList.Contains(taskData);
		}
	}

	private TaskPageType _lastTaskPage = TaskPageType.None;

	private NewPlayerTaskData _newPlayerTaskData;

	private MainLineTaskData _mainLineTaskData;

	public NewPlayerTaskData NewPlayer
	{
		get
		{
			if (_newPlayerTaskData == null)
			{
				_newPlayerTaskData = new NewPlayerTaskData();
			}
			return _newPlayerTaskData;
		}
	}

	public MainLineTaskData MainLine
	{
		get
		{
			if (_mainLineTaskData == null)
			{
				_mainLineTaskData = new MainLineTaskData();
			}
			return _mainLineTaskData;
		}
	}

	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Task_GotoPage>(CallBack_SwitchPage);
		Singleton<SignalManager>.Get().Subscribe<Signal_Task__StatusChanged>(CallBack_RefreshNowPage);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Task_GotoPage>(CallBack_SwitchPage);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Task__StatusChanged>(CallBack_RefreshNowPage);
	}

	private void CallBack_RefreshNowPage(int id, int status)
	{
		if (_lastTaskPage != TaskPageType.None)
		{
			RP_InitPage(_lastTaskPage);
		}
	}

	private void CallBack_SwitchPage(TaskPageType taskPageType)
	{
		RP_InitPage(taskPageType);
	}

	public void RP_InitPage(TaskPageType taskPageType, bool needRefreshData = false)
	{
		_lastTaskPage = taskPageType;
		if (needRefreshData)
		{
			Singleton<TaskManager>.Get().RefreshTaskDataOfType(taskPageType switch
			{
				TaskPageType.TaskNewPlayer => EnumTaskType.NewPlayer, 
				TaskPageType.TaskDay => EnumTaskType.DailyActive, 
				TaskPageType.TaskWeek => EnumTaskType.WeeklyActive, 
				_ => EnumTaskType.ActivityTask, 
			}, RefreshTaskList);
		}
		else
		{
			RefreshTaskList();
		}
	}

	public void RP_RefreshFirstTask()
	{
		if (Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Task))
		{
			List<TaskData> taskDatasByType = Model.GetTaskDatasByType(EnumTaskType.NewPlayer);
			if (RefreshFirstReachedTask(TaskPageType.TaskNewPlayer, taskDatasByType, checkUnlock: true))
			{
				return;
			}
			taskDatasByType = GetMainLineTaskList();
			if (RefreshFirstReachedTask(TaskPageType.TaskActivity, taskDatasByType, checkUnlock: true))
			{
				return;
			}
			taskDatasByType = Model.GetTaskDatasByType(EnumTaskType.DailyActive);
			if (RefreshFirstReachedTask(TaskPageType.TaskDay, taskDatasByType, checkUnlock: false))
			{
				return;
			}
			taskDatasByType = Model.GetTaskDatasByType(EnumTaskType.WeeklyActive);
			if (RefreshFirstReachedTask(TaskPageType.TaskWeek, taskDatasByType, checkUnlock: false))
			{
				return;
			}
			taskDatasByType = Model.GetTaskDatasByType(EnumTaskType.NewPlayer);
			if (RefreshFirstUnreachedTask(TaskPageType.TaskNewPlayer, taskDatasByType, checkUnlock: true))
			{
				return;
			}
			taskDatasByType = GetMainLineTaskList();
			if (RefreshFirstUnreachedTask(TaskPageType.TaskActivity, taskDatasByType, checkUnlock: true))
			{
				return;
			}
			taskDatasByType = Model.GetTaskDatasByType(EnumTaskType.DailyActive);
			if (!RefreshFirstUnreachedTask(TaskPageType.TaskDay, taskDatasByType, checkUnlock: false))
			{
				taskDatasByType = Model.GetTaskDatasByType(EnumTaskType.WeeklyActive);
				if (!RefreshFirstUnreachedTask(TaskPageType.TaskWeek, taskDatasByType, checkUnlock: false))
				{
					Singleton<SignalManager>.Get().Find<Signal_Task_RefreshFirstTask>()?.Invoke(TaskPageType.None, null);
				}
			}
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Task_RefreshFirstTask>()?.Invoke(TaskPageType.None, null);
		}
	}

	private bool RefreshFirstReachedTask(TaskPageType pageType, List<TaskData> listTaskDatas, bool checkUnlock)
	{
		bool result = false;
		TaskData taskData = null;
		for (int i = 0; i < listTaskDatas.Count; i++)
		{
			TaskData taskData2 = listTaskDatas.get_Item(i);
			if (taskData2.Status == 10 && (!checkUnlock || (pageType == TaskPageType.TaskNewPlayer && !_newPlayerTaskData.IsLocked(taskData2)) || (pageType == TaskPageType.TaskActivity && !_mainLineTaskData.IsLocked(taskData2))))
			{
				taskData = taskData2;
				break;
			}
		}
		if (taskData != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Task_RefreshFirstTask>()?.Invoke(pageType, taskData);
			result = true;
		}
		return result;
	}

	private bool RefreshFirstUnreachedTask(TaskPageType pageType, List<TaskData> listTaskDatas, bool checkUnlock)
	{
		bool result = false;
		TaskData taskData = null;
		for (int i = 0; i < listTaskDatas.Count; i++)
		{
			TaskData taskData2 = listTaskDatas.get_Item(i);
			if (taskData2.Status == 0 && (!checkUnlock || (pageType == TaskPageType.TaskNewPlayer && !_newPlayerTaskData.IsLocked(taskData2)) || (pageType == TaskPageType.TaskActivity && !_mainLineTaskData.IsLocked(taskData2))))
			{
				taskData = taskData2;
				break;
			}
		}
		if (taskData != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Task_RefreshFirstTask>()?.Invoke(pageType, taskData);
			result = true;
		}
		return result;
	}

	private List<TaskData> GetMainLineTaskList()
	{
		List<TaskData> list = new List<TaskData>();
		foreach (MainLineTaskStageData value in _mainLineTaskData.stageDataDic.Values)
		{
			foreach (TaskData taskData in value.TaskDataList)
			{
				list.Add(taskData);
			}
		}
		return list;
	}

	private void RefreshTaskList()
	{
		if (_lastTaskPage == TaskPageType.TaskDay)
		{
			List<TaskData> taskDatasByType = Model.GetTaskDatasByType(EnumTaskType.DailyActive);
			Singleton<SignalManager>.Get().Find<Signal_Task_InitPageData>()?.Invoke(_lastTaskPage, taskDatasByType);
		}
		else if (_lastTaskPage == TaskPageType.TaskWeek)
		{
			List<TaskData> taskDatasByType = Model.GetTaskDatasByType(EnumTaskType.WeeklyActive);
			Singleton<SignalManager>.Get().Find<Signal_Task_InitPageData>()?.Invoke(_lastTaskPage, taskDatasByType);
		}
		else if (_lastTaskPage == TaskPageType.TaskNewPlayer)
		{
			List<TaskData> taskDatasByType = Model.GetTaskDatasByType(EnumTaskType.NewPlayer);
			Singleton<SignalManager>.Get().Find<Signal_Task_InitPageData>()?.Invoke(_lastTaskPage, taskDatasByType);
		}
		else if (_lastTaskPage == TaskPageType.TaskActivity)
		{
			List<TaskData> taskDatasByType = Singleton<TaskManager>.Get().GetTaskListOfActivitySubType(EnumActivitySubType.MainLine);
			Singleton<SignalManager>.Get().Find<Signal_Task_InitPageData>()?.Invoke(_lastTaskPage, taskDatasByType);
		}
	}

	public void RP_GotAcReward(int acNum, TaskPageType pageType)
	{
		int type = ((pageType == TaskPageType.TaskDay) ? 11 : 12);
		MonoSingleton<UIMgr>.Get().RetainProhibit();
		Singleton<EveryDayTaskManager>.Get().GetActiveReward(acNum, type, (ProtoData_Item[] protoDataItems) =>
		{
			if (protoDataItems != null && protoDataItems.Length != 0)
			{
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.ShowRewardListTip(protoDataItems);
			}
			Singleton<RedManager>.Get().UpdateTaskWeekStageRed();
			Singleton<RedManager>.Get().UpdateTaskDailyStageRed();
			Singleton<EveryDayTaskManager>.Get().Proto_getLoginDays(in_fromLogin: false);
			MonoSingleton<UIMgr>.Get().ReleaseProhibit();
		});
	}

	public void RP_Complete(List<int> taskIDList, TaskPageType taskPageType)
	{
		if (taskIDList == null || taskIDList.Count == 0)
		{
			return;
		}
		TaskData data = DataMisc.GetTaskData(taskIDList.get_Item(0));
		if (data == null)
		{
			return;
		}
		Singleton<TaskManager>.Get().Proto_task_completeTask(taskIDList, (EnumTaskType)data.taskType, (ProtoData_Item[] items) =>
		{
			if (data.taskType == 11 || data.taskType == 12)
			{
				CommonUI.ShowFloatText(GLMisc.StringText("Prefab_AutoExportText572", data.ext2.ToString()));
			}
			else
			{
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.ShowRewardListTip(items);
			}
			RP_InitPage(taskPageType);
		});
	}

	public void RP_CompleteInMain(int acquireId)
	{
		List<int> list = new List<int> { acquireId };
		TaskData data = DataMisc.GetTaskData(list.get_Item(0));
		if (data == null)
		{
			return;
		}
		Singleton<TaskManager>.Get().Proto_task_completeTask(list, (EnumTaskType)data.taskType, (ProtoData_Item[] items) =>
		{
			if (data.taskType == 11 || data.taskType == 12)
			{
				CommonUI.ShowFloatText(GLMisc.StringText("Prefab_AutoExportText572", data.ext2.ToString()));
			}
			else
			{
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.ShowRewardListTip(items);
			}
			RP_RefreshFirstTask();
		});
	}

	public bool IsNewPlayerOpen()
	{
		Singleton<DataHub>.Get().GetDataList(out List<GameData_TaskNewPlayer> dataList);
		int activity_id = dataList.get_Item(0).activity_id;
		return MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>().IsActivityOpen(activity_id);
	}

	public bool IsMainLineTaskOpen()
	{
		return MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>().IsActivitySubTypeOpen(EnumActivitySubType.MainLine);
	}
}
