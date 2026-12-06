using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.OnlineModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class TaskManager : IDisposable
{
	private Dictionary<int, int> _dictTaskPre = new Dictionary<int, int>();

	private List<int> _listWaitCompleteId = new List<int>();

	public List<int> ListTaskNotOkComplete = new List<int>();

	private Dictionary<int, TaskData> _dictTask { get; } = new Dictionary<int, TaskData>();

	private TaskManager()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Task__CheckAutoComplete>(callback_tryAutoComplete);
	}

	public void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Task__CheckAutoComplete>(callback_tryAutoComplete);
	}

	public void UpdateMe()
	{
		if (_listWaitCompleteId.Count > 0)
		{
			if (!IsTaskCanComplete(_listWaitCompleteId.get_Item(0)))
			{
				_listWaitCompleteId.RemoveAt(0);
				return;
			}
			int taskId = _listWaitCompleteId.get_Item(0);
			_listWaitCompleteId.RemoveAt(0);
			TaskMidComplete(taskId);
		}
	}

	public List<TaskData> GetAllTaskData()
	{
		List<TaskData> list = new List<TaskData>();
		foreach (KeyValuePair<int, TaskData> item in _dictTask)
		{
			list.Add(item.Value);
		}
		return list;
	}

	public List<TaskData> GetTaskListOfTaskType(EnumTaskType taskType)
	{
		List<TaskData> list = new List<TaskData>();
		foreach (KeyValuePair<int, TaskData> item in _dictTask)
		{
			TaskData value = item.Value;
			if (value != null && taskType == (EnumTaskType)value.taskType)
			{
				list.Add(value);
			}
		}
		list.Sort((TaskData a, TaskData b) => a.TaskId - b.TaskId);
		return list;
	}

	public List<TaskData> GetTaskListOfActivitySubType(EnumActivitySubType activitySubType)
	{
		List<TaskData> list = new List<TaskData>();
		List<int> list2 = new List<int>();
		Singleton<DataHub>.Get().GetDataList(out List<GameData_Activity> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i) != null && dataList.get_Item(i).subType == (int)activitySubType && MonoSingleton<UIControllerMgr>.Valid() && MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>() != null && MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>().IsActivityOpen(dataList.get_Item(i).ID))
			{
				list2.Add(dataList.get_Item(i).ID);
			}
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_TaskDaysDetail> dataList2);
		for (int j = 0; j < dataList2.Count; j++)
		{
			if (dataList2.get_Item(j) == null || !list2.Contains(dataList2.get_Item(j).activity_id))
			{
				continue;
			}
			TaskData task = GetTask(dataList2.get_Item(j).ID);
			if (task != null)
			{
				int num = 0;
				for (int k = 0; k < list.Count && list.get_Item(k).TaskId <= task.TaskId; k++)
				{
					num++;
				}
				list.Insert(num, task);
			}
		}
		return list;
	}

	public void ClearWaitCompleteList()
	{
		_listWaitCompleteId.Clear();
	}

	public TaskData GetTask(int in_taskId)
	{
		if (_dictTask.ContainsKey(in_taskId))
		{
			return _dictTask.get_Item(in_taskId);
		}
		return null;
	}

	public int GetTaskStatus(int in_taskId)
	{
		if (_dictTask.ContainsKey(in_taskId))
		{
			return _dictTask.get_Item(in_taskId).Status;
		}
		return -1;
	}

	public bool IsTaskConditionComplete(int in_taskId, int in_conditionIndex)
	{
		if (in_taskId == 0)
		{
			return false;
		}
		if (GetTaskStatus(in_taskId) == 30)
		{
			return true;
		}
		List<TaskProgress> progresses_careNull = Singleton<TaskProgressManager>.Get().GetProgresses_careNull(in_taskId);
		if (progresses_careNull == null)
		{
			return false;
		}
		if (0 <= in_conditionIndex && in_conditionIndex < progresses_careNull.Count)
		{
			return progresses_careNull.get_Item(in_conditionIndex).IsComplete(in_taskId);
		}
		return false;
	}

	public bool IsTaskCanComplete(int in_taskId)
	{
		if (in_taskId == 0 || ListTaskNotOkComplete.Contains(in_taskId))
		{
			return false;
		}
		if (GetTaskStatus(in_taskId) != 0)
		{
			return false;
		}
		List<TaskProgress> progresses_careNull = Singleton<TaskProgressManager>.Get().GetProgresses_careNull(in_taskId);
		if (progresses_careNull == null)
		{
			return false;
		}
		for (int i = 0; i < progresses_careNull.Count; i++)
		{
			if (!progresses_careNull.get_Item(i).IsComplete(in_taskId))
			{
				return false;
			}
		}
		return true;
	}

	public void Proto_task_completeTask(List<int> taskIdList, EnumTaskType taskType, Action<ProtoData_Item[]> action = null, int actId = 0)
	{
		if (taskIdList == null || taskIdList.Count == 0)
		{
			return;
		}
		List<ProtoData_Item> protoDataItems = new List<ProtoData_Item>();
		if (taskType == EnumTaskType.DailyActive || taskType == EnumTaskType.WeeklyActive || taskType == EnumTaskType.ActivityDaily)
		{
			MonoSingleton<UIMgr>.Get().RetainProhibit();
			string url = Proto_Task_completeTaskDaily.GetUrl();
			Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Task_completeTaskDaily proto, string errorOrText) =>
			{
				if (proto != null && proto.RESULT == 1 && proto.DATA != null)
				{
					int num = 0;
					for (int i = 0; i < proto.DATA.Length; i++)
					{
						ProtoData_Task_compList protoData_Task_compList = proto.DATA[i];
						if (protoData_Task_compList != null)
						{
							num += protoData_Task_compList.playerExp;
							TaskCompleteProcess(protoData_Task_compList.taskId, protoData_Task_compList._reward, null, 0);
							TaskData task = GetTask(protoData_Task_compList.taskId);
							if (task != null)
							{
								task.Status = 30;
							}
							protoDataItems.AddRange(protoData_Task_compList._reward);
							Singleton<EveryDayTaskManager>.Get().RefreshNowActiveScore(protoData_Task_compList.score, taskType);
						}
					}
					Singleton<RedManager>.Get().DelayUpdateCompleteTaskRed();
					Singleton<RedManager>.Get().UpdateTaskWeekStageRed();
					Singleton<RedManager>.Get().UpdateTaskDailyStageRed();
					if (num > 0)
					{
						protoDataItems.Add(new ProtoData_Item(GlobalConfig.ITEM_CSV_ID_EXP, num));
					}
					AddPlayerExp(num, () =>
					{
						action?.Invoke(protoDataItems.ToArray());
					});
					MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Task>().RP_RefreshFirstTask();
					SSReport.task_reward(taskType, taskIdList, protoDataItems);
				}
				else
				{
					Debug.LogError("Response error: " + errorOrText);
				}
				MonoSingleton<UIMgr>.Get().ReleaseProhibit();
			}, taskIdList, actId);
			return;
		}
		MonoSingleton<UIMgr>.Get().RetainProhibit();
		string url2 = Proto_Task_completeTaskAchieve.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url2, (Proto_Task_completeTaskAchieve proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				int num = 0;
				for (int i = 0; i < proto.DATA.Length; i++)
				{
					ProtoData_Task_achievePost protoData_Task_achievePost = proto.DATA[i];
					if (protoData_Task_achievePost != null)
					{
						num += protoData_Task_achievePost.playerExp;
						TaskData task = GetTask(protoData_Task_achievePost.taskId);
						if (task != null)
						{
							task.Status = 30;
						}
						protoDataItems.AddRange(protoData_Task_achievePost._reward);
						Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(protoData_Task_achievePost._reward);
					}
				}
				Singleton<RedManager>.Get().DelayUpdateCompleteTaskRed();
				if (num > 0)
				{
					protoDataItems.Add(new ProtoData_Item(GlobalConfig.ITEM_CSV_ID_EXP, num));
				}
				AddPlayerExp(num, () =>
				{
					action?.Invoke(protoDataItems.ToArray());
				});
				MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Task>().RP_RefreshFirstTask();
				SSReport.task_reward(taskType, taskIdList, protoDataItems);
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
			MonoSingleton<UIMgr>.Get().ReleaseProhibit();
		}, taskIdList);
	}

	public void Proto_task_completeActivityTask(int in_taskId, Action<ProtoData_Item[]> action = null)
	{
		TaskData taskData = DataMisc.GetTaskData(in_taskId);
		if (taskData == null || taskData.taskType != 31)
		{
			return;
		}
		string url = Proto_Task_completeActivity.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Task_completeActivity proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				TaskCompleteProcess(in_taskId, proto.DATA, null, 0);
				TaskData task = GetTask(in_taskId);
				if (task != null)
				{
					task.Status = 30;
				}
				Singleton<RedManager>.Get().DelayUpdateCompleteTaskRed();
				AddPlayerExp(task.playerExp, () =>
				{
					action?.Invoke(proto.DATA);
					Singleton<PlayerManager>.Get().Master.PackageSubSystem.ShowRewardListTip(proto.DATA);
				});
			}
			else
			{
				VecInt2 taskProgressNumber = GetTaskProgressNumber(in_taskId);
				Debug.LogError("Response error: " + errorOrText + "|" + taskProgressNumber.x + "_" + taskProgressNumber.y);
			}
		}, in_taskId);
	}

	public void ProtoPhrase_TaskList(ProtoData_Task_getList[] in_arrTask, int[] history = null, Action action = null)
	{
		if (in_arrTask == null)
		{
			return;
		}
		_dictTask.Clear();
		foreach (ProtoData_Task_getList protoData_Task_getList in in_arrTask)
		{
			if (protoData_Task_getList == null)
			{
				continue;
			}
			TaskData taskData = DataMisc.GetTaskData(protoData_Task_getList.task_id);
			if (taskData != null)
			{
				taskData.SetStatus(protoData_Task_getList.status);
				if (!_dictTask.ContainsKey(taskData.TaskId))
				{
					_dictTask.Add(taskData.TaskId, taskData);
				}
				if (taskData.autoNextTaskId != 0 && !_dictTaskPre.ContainsKey(taskData.autoNextTaskId))
				{
					_dictTaskPre.Add(taskData.autoNextTaskId, taskData.TaskId);
				}
				if (protoData_Task_getList.status == 0)
				{
					createProcessingTaskProgress(taskData, protoData_Task_getList._cond_list);
				}
				else if (protoData_Task_getList.status == 30)
				{
					Singleton<TaskProgressManager>.Get().ClearCompletedTaskProgress(taskData.TaskId);
				}
			}
		}
		if (history != null && history.Length != 0)
		{
			for (int j = 0; j < history.Length; j++)
			{
				TaskData taskData2 = DataMisc.GetTaskData(history[j]);
				if (taskData2 != null)
				{
					taskData2.SetStatus(30);
					if (!_dictTask.ContainsKey(taskData2.TaskId))
					{
						_dictTask.Add(taskData2.TaskId, taskData2);
					}
					else
					{
						_dictTask.get_Item(taskData2.TaskId).SetStatus(30);
					}
					if (!_dictTaskPre.ContainsKey(taskData2.autoNextTaskId) && taskData2.autoNextTaskId != 0)
					{
						_dictTaskPre.Add(taskData2.autoNextTaskId, taskData2.TaskId);
					}
					Singleton<TaskProgressManager>.Get().ClearCompletedTaskProgress(taskData2.TaskId);
				}
			}
		}
		DealUnreachedTasks();
		AfterUpdateProcessingTaskList(action);
	}

	private void ProtoPhrase_TaskListOfType(EnumTaskType in_taskType, ProtoData_Task_getList[] in_arrTask, int[] history = null, Action action = null)
	{
		if (in_arrTask == null)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, TaskData> item in _dictTask)
		{
			if (item.Value.taskType == (int)in_taskType)
			{
				list.Add(item.Key);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			_dictTask.Remove(list.get_Item(i));
		}
		foreach (ProtoData_Task_getList protoData_Task_getList in in_arrTask)
		{
			if (protoData_Task_getList == null)
			{
				continue;
			}
			TaskData taskData = DataMisc.GetTaskData(protoData_Task_getList.task_id);
			if (taskData != null)
			{
				taskData.SetStatus(protoData_Task_getList.status);
				if (!_dictTask.ContainsKey(taskData.TaskId))
				{
					_dictTask.Add(taskData.TaskId, taskData);
				}
				if (taskData.autoNextTaskId != 0 && !_dictTaskPre.ContainsKey(taskData.autoNextTaskId))
				{
					_dictTaskPre.Add(taskData.autoNextTaskId, taskData.TaskId);
				}
				if (protoData_Task_getList.status == 0)
				{
					createProcessingTaskProgress(taskData, protoData_Task_getList._cond_list);
				}
				else if (protoData_Task_getList.status == 30)
				{
					Singleton<TaskProgressManager>.Get().ClearCompletedTaskProgress(taskData.TaskId);
				}
			}
		}
		if (history != null && history.Length != 0)
		{
			for (int k = 0; k < history.Length; k++)
			{
				TaskData taskData2 = DataMisc.GetTaskData(history[k]);
				if (taskData2 != null)
				{
					taskData2.SetStatus(30);
					if (!_dictTask.ContainsKey(taskData2.TaskId))
					{
						_dictTask.Add(taskData2.TaskId, taskData2);
					}
					else
					{
						_dictTask.get_Item(taskData2.TaskId).SetStatus(30);
					}
					if (!_dictTaskPre.ContainsKey(taskData2.autoNextTaskId) && taskData2.autoNextTaskId != 0)
					{
						_dictTaskPre.Add(taskData2.autoNextTaskId, taskData2.TaskId);
					}
					Singleton<TaskProgressManager>.Get().ClearCompletedTaskProgress(taskData2.TaskId);
				}
			}
		}
		DealUnreachedTasks();
		AfterUpdateProcessingTaskList(action);
	}

	public void AddMidComplete(int taskId)
	{
		if (IsTaskCanComplete(taskId) && !_listWaitCompleteId.Contains(taskId))
		{
			_listWaitCompleteId.Add(taskId);
		}
	}

	public int GetTaskDaysStartDay(int taskId)
	{
		return Singleton<DataHub>.Get().GetData<GameData_TaskDaysDetail>(taskId)?.startDay ?? (-1);
	}

	public int GetTaskDaysMainId(int taskId)
	{
		return Singleton<DataHub>.Get().GetData<GameData_TaskDaysDetail>(taskId)?.activity_id ?? (-1);
	}

	public string GetTaskDaysItemRewards(int mainId, int dayCount)
	{
		List<GameData_TaskDaysMain> dataList = new List<GameData_TaskDaysMain>();
		Singleton<DataHub>.Get().GetDataList(out dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i).activity_id == mainId && dataList.get_Item(i).dayCount == dayCount)
			{
				return dataList.get_Item(i).rewardShow;
			}
		}
		return null;
	}

	public void Proto_task_GetSevenDaysInfo(Action<ProtoData_ActivityInfoData> finish = null)
	{
		string url = Proto_ActivityInfo.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_ActivityInfo proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				if (proto.DATA != null)
				{
					finish?.Invoke(proto.DATA);
				}
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		});
	}

	public void Proto_task_GetSevenDaysReward(int id, int days, Action action = null)
	{
		string url = Proto_DaysReward.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_DaysReward proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				if (proto.DATA != null)
				{
					Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(proto.DATA);
					Singleton<PlayerManager>.Get().Master.PackageSubSystem.ShowRewardListTip(proto.DATA);
					action?.Invoke();
				}
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, id, days);
	}

	private void createProcessingTaskProgress(TaskData in_task, ProtoData_Task_condData[] in_progressStr)
	{
		if (in_task != null)
		{
			Singleton<TaskProgressManager>.Get().CreateTaskProgress(in_task, in_progressStr);
		}
	}

	private void DealUnreachedTasks()
	{
		List<int> achieveUnreachedTasks = DataMisc.GetAchieveUnreachedTasks();
		for (int i = 0; i < achieveUnreachedTasks.Count; i++)
		{
			TaskData taskData = DataMisc.GetTaskData(achieveUnreachedTasks.get_Item(i));
			if (taskData != null && taskData.Status != 30 && _dictTaskPre.ContainsKey(taskData.TaskId) && !DataMisc.IsAchieveShow(_dictTaskPre.get_Item(taskData.TaskId)))
			{
				taskData.SetStatus(-1);
			}
		}
	}

	private void AfterUpdateProcessingTaskList(Action action = null)
	{
		bool flag = false;
		_listWaitCompleteId.Clear();
		foreach (KeyValuePair<int, TaskData> item in _dictTask)
		{
			TaskData value = item.Value;
			if (value == null || GetTaskStatus(value.TaskId) != 0)
			{
				continue;
			}
			int taskId = value.TaskId;
			if (IsTaskCanComplete(taskId))
			{
				flag = true;
				if (!_listWaitCompleteId.Contains(taskId))
				{
					_listWaitCompleteId.Add(taskId);
				}
			}
		}
		if (flag)
		{
			Singleton<SignalManager>.Get().Find<Signal_Task_RefreshNowPage>()?.Invoke();
		}
		else
		{
			action?.Invoke();
		}
	}

	private void callback_tryAutoComplete()
	{
		Singleton<RedManager>.Get().DelayUpdateCompleteTaskRed();
		Singleton<RedManager>.Get().DelayUpdateAchieveRed();
	}

	private VecInt2 GetTaskProgressNumber(int in_acquireId)
	{
		List<TaskProgress> progresses_careNull = Singleton<TaskProgressManager>.Get().GetProgresses_careNull(in_acquireId);
		if (progresses_careNull == null)
		{
			return VecInt2.minusOne;
		}
		for (int i = 0; i < progresses_careNull.Count; i++)
		{
			if (progresses_careNull.get_Item(i) != null)
			{
				VecInt2 numberProgress = progresses_careNull.get_Item(i).GetNumberProgress(in_acquireId);
				if (numberProgress.y > 0)
				{
					numberProgress.x = Mathf.Min(numberProgress.x, numberProgress.y);
					return numberProgress;
				}
			}
		}
		return VecInt2.minusOne;
	}

	private void TaskCompleteProcess(int in_tasID, ProtoData_Item[] in_reward, ProtoData_UseItem[] in_usedItem, int in_mail)
	{
		TaskData taskData = DataMisc.GetTaskData(in_tasID);
		Singleton<TaskProgressManager>.Get().ClearCompletedTaskProgress(in_tasID);
		if (in_reward != null && in_reward.Length != 0)
		{
			Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(in_reward);
		}
		if (in_usedItem != null && in_usedItem.Length != 0)
		{
			Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numDecrease(in_usedItem);
		}
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_Task__TaskComplete>(new object[1] { in_tasID });
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_TaskEveryDay__refresh>(Array.Empty<object>());
		if (in_mail == 1 && Singleton<MailManager>.Valid())
		{
			Singleton<MailManager>.Get().Refresh(null);
		}
		if (taskData != null)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_Task__RefreshList>(Array.Empty<object>());
			Singleton<SignalManager>.Get().Find<Signal_Player__HintInstigateAll>()?.Invoke();
		}
	}

	public void AddPlayerExp(int addExp, Action finish)
	{
		if (addExp == 0)
		{
			finish?.Invoke();
			return;
		}
		Singleton<PlayerManager>.Get().Master.UpdatePlayerExp(Singleton<PlayerManager>.Get().Master.Exp, addExp);
		finish?.Invoke();
	}

	private void TaskMidComplete(int taskId)
	{
		string url = Proto_Task_midCompleteStep.GetUrl(taskId);
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Task_midCompleteStep proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				if (_dictTask.ContainsKey(taskId))
				{
					int status = 10;
					_dictTask.get_Item(taskId).SetStatus(status);
					Singleton<SignalManager>.Get().Find<Signal_Task__StatusChanged>()?.Invoke(taskId, status);
					if (_dictTask.get_Item(taskId).taskType == 21 && !GLMisc.CheckTagNotValid("TaskTargetGet" + taskId))
					{
						GLMisc.SetTagNotValid("TaskTargetGet" + taskId);
						Singleton<AchieveManager>.Get().ShowTaskTargetGetPanel(taskId);
					}
				}
				callback_tryAutoComplete();
				MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Task>().RP_RefreshFirstTask();
			}
			else
			{
				ListTaskNotOkComplete.Add(taskId);
				Debug.LogError("Response error: " + errorOrText);
			}
		});
	}

	public void RefreshTaskData(Action action = null)
	{
		string url = Proto_Task_getList.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Task_getList proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				Singleton<TaskManager>.Get().ProtoPhrase_TaskList(proto.DATA._task, proto.DATA.history, action);
				action?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		});
	}

	public void RefreshTaskDataOfType(EnumTaskType in_taskType, Action action = null)
	{
		string url = Proto_Task_getTypeList.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Task_getTypeList proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				Singleton<TaskManager>.Get().ProtoPhrase_TaskListOfType(in_taskType, proto.DATA._task, proto.DATA.history);
				action?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, (int)in_taskType);
	}
}
