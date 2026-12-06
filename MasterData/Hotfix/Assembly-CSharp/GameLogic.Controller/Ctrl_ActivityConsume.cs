using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using HttpProto;

namespace GameLogic.Controller;

public class Ctrl_ActivityConsume : UIController<ActivityConsumeModel>
{
	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Task_GotTaskReward>(CallBack_GetTaskReward);
		Singleton<SignalManager>.Get().Subscribe<Signal_Task__StatusChanged>(CallBack_TaskStatusChanged);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Task_GotTaskReward>(CallBack_GetTaskReward);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Task__StatusChanged>(CallBack_TaskStatusChanged);
	}

	public void RP_RequestData()
	{
		CommonActivityData activatedData = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>().GetActivatedData(Model.ActivityId);
		Model.InitTaskData(activatedData, () =>
		{
			FlushData_RefreshTaskList();
			FlushData_RefreshOneKeyButton();
		});
		Proto_RequestFinishRewardState(() =>
		{
			FlushData_RefreshFinishReward();
			FlushData_RefreshOneKeyButton();
		});
		FlushData_RefreshTaskInfo();
	}

	public void RP_GetFinishReward()
	{
		if (Model.TaskActivity == null)
		{
			return;
		}
		int taskFinishProgress = Model.GetTaskFinishProgress();
		int count = Model.TaskList.Count;
		if (taskFinishProgress < count)
		{
			return;
		}
		string url = Proto_Task_newPlayerStageReward.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Task_newPlayerStageReward proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(proto.DATA);
				CommonUI.ShowRewardList(proto.DATA);
				Model.FinishState = 2;
				FlushData_RefreshFinishReward();
				FlushData_RefreshOneKeyButton();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, Model.TaskActivity.ID, 1);
	}

	public void RP_GetAllReward()
	{
		List<int> allUnclaimedTask = Model.GetAllUnclaimedTask();
		if (allUnclaimedTask != null && allUnclaimedTask.Count > 0)
		{
			TaskData taskData = Model.GetTaskData(allUnclaimedTask.get_Item(0));
			EnumTaskType taskType = EnumTaskType.ActivityTask;
			if (taskData != null)
			{
				taskType = (EnumTaskType)taskData.taskType;
			}
			Proto_GetTaskReward(allUnclaimedTask, taskType);
		}
		else if (Model.FinishState == 1)
		{
			RP_GetFinishReward();
		}
		else
		{
			CommonUI.ShowFloatText(Localization.Get("CS_AutoExportText206"));
		}
	}

	private void CallBack_GetTaskReward(int stepId)
	{
		TaskData taskData = Model.GetTaskData(stepId);
		if (taskData != null)
		{
			Proto_GetTaskReward(new List<int> { taskData.TaskId }, (EnumTaskType)taskData.taskType);
		}
	}

	private void CallBack_TaskStatusChanged(int stepId, int status)
	{
		TaskData taskData = Model.GetTaskData(stepId);
		if (taskData != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityConsume_Task_RefreshTaskData>()?.Invoke(taskData);
		}
	}

	private void Proto_RequestFinishRewardState(Action finish)
	{
		Singleton<TaskManager>.Get().Proto_task_GetSevenDaysInfo((ProtoData_ActivityInfoData proto) =>
		{
			if (proto != null)
			{
				ProtoData_ActivityInfoDataMainLineTask[] mainLineTasks = proto.mainLineTasks;
				if (Model.TaskActivity != null && mainLineTasks != null)
				{
					for (int i = 0; i < mainLineTasks.Length; i++)
					{
						if (mainLineTasks[i].activity_id == Model.TaskActivity.activity_id && mainLineTasks[i].rewards != null && mainLineTasks[i].rewards.ArrayContains(Model.TaskActivity.ID))
						{
							Model.FinishState = 2;
							break;
						}
					}
				}
				if (CheckAllFinish() && Model.FinishState == 0)
				{
					Model.FinishState = 1;
				}
			}
			finish?.Invoke();
		});
	}

	private void Proto_GetTaskReward(List<int> listTask, EnumTaskType taskType)
	{
		Singleton<TaskManager>.Get().Proto_task_completeTask(listTask, taskType, (ProtoData_Item[] items) =>
		{
			CommonUI.ShowRewardList(new List<ProtoData_Item>(items));
			Model.RefreshTaskProtoData(() =>
			{
				if (CheckAllFinish() && Model.FinishState == 0)
				{
					Model.FinishState = 1;
				}
				FlushData_RefreshTaskList();
				FlushData_RefreshFinishReward();
				FlushData_RefreshOneKeyButton();
			});
		});
	}

	private void FlushData_RefreshTaskInfo()
	{
		if (Model.TaskActivity != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityConsume_Task_RefreshTaskInfo>()?.Invoke(Model.TaskActivity, Model.Activity);
		}
	}

	private void FlushData_RefreshTaskList()
	{
		if (Model.TaskList != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityConsume_Task_RefreshTaskList>()?.Invoke(Model.TaskList);
		}
	}

	private void FlushData_RefreshFinishReward()
	{
		if (Model.TaskList != null)
		{
			int taskFinishProgress = Model.GetTaskFinishProgress();
			int count = Model.TaskList.Count;
			Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityConsume_Task_RefreshFinishReward>()?.Invoke(taskFinishProgress, count, Model.FinishState);
		}
	}

	private void FlushData_RefreshOneKeyButton()
	{
		bool active = false;
		List<int> allUnclaimedTask = Model.GetAllUnclaimedTask();
		if (allUnclaimedTask != null && allUnclaimedTask.Count > 0)
		{
			active = true;
		}
		else if (Model.TaskActivity != null && Model.FinishState == 1 && CheckAllFinish())
		{
			active = true;
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityConsume_Task_RefreshOneKeyButton>()?.Invoke(active);
	}

	private bool CheckAllFinish()
	{
		if (Model.GetTaskFinishProgress() >= Model.TaskList.Count)
		{
			return Model.TaskList.Count > 0;
		}
		return false;
	}
}
