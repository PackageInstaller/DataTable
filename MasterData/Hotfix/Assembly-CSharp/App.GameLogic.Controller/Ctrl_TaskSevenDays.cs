using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using HttpProto;

namespace App.GameLogic.Controller;

public class Ctrl_TaskSevenDays : UIController<TaskModel>
{
	protected override void SubscribeSignal()
	{
	}

	protected override void UnsubscribeSignal()
	{
	}

	public int GetTaskData(int mainId, int dayStart = -1)
	{
		List<TaskData> daysTaskData = GetBindModel().GetDaysTaskData(mainId);
		if (dayStart == -1)
		{
			int num = 0;
			for (int i = 0; i < daysTaskData.Count; i++)
			{
				if (Singleton<TaskManager>.Get().GetTaskDaysStartDay(daysTaskData.get_Item(i).TaskId) >= num)
				{
					num = Singleton<TaskManager>.Get().GetTaskDaysStartDay(daysTaskData.get_Item(i).TaskId);
				}
			}
			return num;
		}
		List<TaskData> list = new List<TaskData>();
		for (int j = 0; j < daysTaskData.Count; j++)
		{
			if (daysTaskData.get_Item(j) != null && Singleton<TaskManager>.Get().GetTaskDaysStartDay(daysTaskData.get_Item(j).TaskId) == dayStart)
			{
				list.Add(daysTaskData.get_Item(j));
			}
		}
		Singleton<TaskManager>.Get().Proto_task_GetSevenDaysInfo();
		Singleton<SignalManager>.Get().Find<Signal_DaysTask_InitPage>()?.Invoke(list);
		return -1;
	}

	public void RP_Complete(int taskID, Action<ProtoData_Item[]> action = null)
	{
		Singleton<TaskManager>.Get().Proto_task_completeActivityTask(taskID, action);
	}

	public void RP_GetRewards(int days, int mainId)
	{
		Singleton<TaskManager>.Get().Proto_task_GetSevenDaysReward(mainId, days, () =>
		{
			Singleton<TaskManager>.Get().Proto_task_GetSevenDaysInfo();
		});
	}

	public int GetCompleteDays(ProtoData_DaysInfoPost[] post, int mainId)
	{
		if (post == null || post.Length == 0)
		{
			return 0;
		}
		List<TaskData> daysTaskData = GetBindModel().GetDaysTaskData(mainId);
		Dictionary<int, List<TaskData>> dictionary = new Dictionary<int, List<TaskData>>();
		for (int i = 0; i < daysTaskData.Count; i++)
		{
			int taskDaysStartDay = Singleton<TaskManager>.Get().GetTaskDaysStartDay(daysTaskData.get_Item(i).TaskId);
			if (!dictionary.ContainsKey(taskDaysStartDay))
			{
				List<TaskData> list = new List<TaskData>();
				list.Add(daysTaskData.get_Item(i));
				dictionary.Add(taskDaysStartDay, list);
			}
			else
			{
				dictionary.get_Item(taskDaysStartDay).Add(daysTaskData.get_Item(i));
			}
		}
		int num = 0;
		foreach (KeyValuePair<int, List<TaskData>> item in dictionary)
		{
			bool flag = true;
			for (int j = 0; j < item.Value.Count; j++)
			{
				if (item.Value.get_Item(j).Status != 30)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				num++;
			}
		}
		return num;
	}
}
