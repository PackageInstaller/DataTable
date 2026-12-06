using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using HttpProto;
using UnityEngine;

namespace GameLogic.Controller;

public class Ctrl_ActivityCharacterTaskSup : UIController<ActivityCharacterTaskSupModel>
{
	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Task_GetActDailyTaskReward>(CallBack_GetDailyTaskReward);
		Singleton<SignalManager>.Get().Subscribe<Signal_Task_GotActAchievementReward>(CallBack_GetAchievementReward);
		Singleton<SignalManager>.Get().Subscribe<Signal_ActivityCharacterSup_Task_SelectAchievementStage>(CallBack_SwitchAchievementStage);
		Singleton<SignalManager>.Get().Subscribe<Signal_ActivityCharacterSup_Task_GetDailyProgReward>(CallBack_GetDailyProgReward);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Task_GetActDailyTaskReward>(CallBack_GetDailyTaskReward);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Task_GotActAchievementReward>(CallBack_GetAchievementReward);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ActivityCharacterSup_Task_SelectAchievementStage>(CallBack_SwitchAchievementStage);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ActivityCharacterSup_Task_GetDailyProgReward>(CallBack_GetDailyProgReward);
	}

	public void RP_RequestData()
	{
		Model.Page = 1;
		Model.Stage = 1;
		Model.InitTaskData(() =>
		{
			FlushData_RefreshStageSelect();
			FlushData_RefreshDailyTaskList();
			FlushData_RefreshAchievementList();
			FlushData_RefreshOneKeyButton();
		});
		Proto_RequestDailyProgState(() =>
		{
			FlushData_RefreshDailyProg();
			FlushData_RefreshOneKeyButton();
		});
		Proto_RequestFinishRewardState(() =>
		{
			FlushData_RefreshFinishReward();
			FlushData_RefreshOneKeyButton();
		});
		FlushData_RefreshDailyTaskInfo();
		FlushData_RefreshAcievementInfo();
	}

	public void RP_BackRefreshUI()
	{
		FlushData_RefreshDailyTaskList();
		FlushData_RefreshAchievementList();
		FlushData_RefreshFinishReward();
		if (CheckAllFinish() && Model.GetCurrentFinishState() == 0)
		{
			Model.UpdateCurrentFinishState(1);
		}
		FlushData_RefreshOneKeyButton();
	}

	public void RP_GetFinishReward()
	{
		GameData_TaskActivity currentStageAct = Model.GetCurrentStageAct();
		if (currentStageAct == null)
		{
			return;
		}
		List<TaskData> currentStageTaskList = Model.GetCurrentStageTaskList(includeExtra: false);
		if (currentStageTaskList == null)
		{
			return;
		}
		int taskFinishProgress = Model.GetTaskFinishProgress();
		int count = currentStageTaskList.Count;
		if (taskFinishProgress < count)
		{
			return;
		}
		int actId = currentStageAct.ID;
		string url = Proto_Task_newPlayerStageReward.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Task_newPlayerStageReward proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(proto.DATA);
				CommonUI.ShowRewardList(proto.DATA);
				Model.UpdateFinishState(actId, 2);
				Singleton<RedManager>.Get().UpdateActivityCharacterAchievementRed();
				Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_ActivityCharacter>()?.Invoke();
				Singleton<SignalManager>.Get().Find<RedUpdate_ActivityCharacterSup_AchievementRed>()?.Invoke();
				FlushData_RefreshFinishReward();
				FlushData_RefreshOneKeyButton();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, currentStageAct.ID, 1);
	}

	public void RP_GetAllReward()
	{
		if (Model.Page == 1)
		{
			if (Model.DailyActivity == null)
			{
				return;
			}
			List<int> allUnclaimedTask = Model.GetAllUnclaimedTask();
			if (allUnclaimedTask != null && allUnclaimedTask.Count > 0)
			{
				Proto_GetTaskReward(allUnclaimedTask, EnumTaskType.ActivityDaily, Model.DailyActivity.csvData.ID);
				return;
			}
			List<int> list = new List<int>();
			int score = Model.Score;
			if (Model.TaskScoreList != null)
			{
				for (int i = 0; i < Model.TaskScoreList.Count; i++)
				{
					GameData_ActivityTaskScore gameData_ActivityTaskScore = Model.TaskScoreList.get_Item(i);
					if (gameData_ActivityTaskScore.value <= score && (Model.DailyGotList == null || !Model.DailyGotList.Contains(gameData_ActivityTaskScore.ID)))
					{
						list.Add(gameData_ActivityTaskScore.ID);
					}
				}
			}
			if (list.Count > 0)
			{
				Proto_GetDailyTaskReward(list, () =>
				{
					FlushData_RefreshDailyProg();
				}, null);
			}
		}
		else
		{
			List<int> allUnclaimedTask2 = Model.GetAllUnclaimedTask();
			if (allUnclaimedTask2 != null && allUnclaimedTask2.Count > 0)
			{
				Proto_GetTaskReward(allUnclaimedTask2, EnumTaskType.ActivityTask, 0);
			}
			else if (Model.GetCurrentFinishState() == 1)
			{
				RP_GetFinishReward();
			}
			else
			{
				CommonUI.ShowFloatText(Localization.Get("CS_AutoExportText206"));
			}
		}
	}

	public void RP_SwitchDailyTask()
	{
		Model.Page = 1;
		FlushData_RefreshOneKeyButton();
	}

	public void RP_SwitchAchievement()
	{
		Model.Page = 2;
		FlushData_RefreshOneKeyButton();
	}

	private void CallBack_GetDailyTaskReward(int stepId)
	{
		TaskData dailyTaskData = Model.GetDailyTaskData(stepId);
		if (dailyTaskData != null && Model.DailyActivity != null)
		{
			Proto_GetTaskReward(new List<int> { dailyTaskData.TaskId }, (EnumTaskType)dailyTaskData.taskType, Model.DailyActivity.csvData.ID);
		}
	}

	private void CallBack_GetAchievementReward(int stepId)
	{
		TaskData achievementData = Model.GetAchievementData(stepId);
		if (achievementData != null)
		{
			Proto_GetTaskReward(new List<int> { achievementData.TaskId }, (EnumTaskType)achievementData.taskType, 0);
		}
	}

	private void CallBack_SwitchAchievementStage(int stage)
	{
		if (Model.Stage != stage)
		{
			Model.Stage = stage;
			FlushData_RefreshStageSelect();
			FlushData_RefreshAcievementInfo();
			FlushData_RefreshAchievementList();
			FlushData_RefreshFinishReward();
			FlushData_RefreshOneKeyButton();
		}
	}

	private void CallBack_GetDailyProgReward(int scoreId, Action success)
	{
		Proto_GetDailyTaskReward(new List<int> { scoreId }, success, null);
	}

	public void Proto_RequestFinishRewardState(Action finish)
	{
		Singleton<TaskManager>.Get().Proto_task_GetSevenDaysInfo((ProtoData_ActivityInfoData proto) =>
		{
			if (proto != null)
			{
				ProtoData_ActivityInfoDataMainLineTask[] mainLineTasks = proto.mainLineTasks;
				List<GameData_TaskActivity> allStageAct = Model.GetAllStageAct();
				if (mainLineTasks != null && allStageAct != null)
				{
					for (int i = 0; i < mainLineTasks.Length; i++)
					{
						if (Model.Achievement != null && mainLineTasks[i].activity_id == Model.Achievement.csvData.ID)
						{
							if (mainLineTasks[i].rewards != null)
							{
								for (int j = 0; j < allStageAct.Count; j++)
								{
									if (mainLineTasks[i].rewards.ArrayContains(allStageAct.get_Item(j).ID))
									{
										Model.UpdateFinishState(allStageAct.get_Item(j).ID, 2);
									}
								}
							}
							break;
						}
					}
				}
				if (CheckAllFinish() && Model.GetCurrentFinishState() == 0)
				{
					Model.UpdateCurrentFinishState(1);
				}
			}
			finish?.Invoke();
		});
	}

	public void Proto_RequestDailyProgState(Action finish)
	{
		Singleton<TaskManager>.Get().Proto_task_GetSevenDaysInfo((ProtoData_ActivityInfoData proto) =>
		{
			if (proto != null)
			{
				ProtoData_Activity_TaskScore[] taskScoreList = proto.taskScoreList;
				if (taskScoreList != null && Model.DailyActivity != null)
				{
					foreach (ProtoData_Activity_TaskScore protoData_Activity_TaskScore in taskScoreList)
					{
						if (protoData_Activity_TaskScore.activity_id == Model.DailyActivity.csvData.ID)
						{
							Model.UpdateDailyGot(protoData_Activity_TaskScore.daily_rewards, protoData_Activity_TaskScore.daily_score);
							break;
						}
					}
				}
			}
			finish?.Invoke();
		});
	}

	public void Proto_GetDailyTaskReward(List<int> listTask, Action success, Action fail)
	{
		List<int> listProg = new List<int>();
		listProg.AddRange(listTask);
		string url = Proto_ActivityCharacter_DailyTask_GetReward.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_ActivityCharacter_DailyTask_GetReward proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				Model.AddDailyGot(listProg);
				if (proto.DATA == null || proto.DATA.Length == 0)
				{
					success?.Invoke();
				}
				else
				{
					List<ProtoData_Item> items = new List<ProtoData_Item>();
					int num = 0;
					for (int i = 0; i < proto.DATA.Length; i++)
					{
						if (proto.DATA[i] != null)
						{
							ProtoData_Item[] reward = proto.DATA[i].reward;
							if (reward != null)
							{
								for (int j = 0; j < reward.Length; j++)
								{
									items.Add(reward[j]);
								}
							}
							num = Mathf.Max(proto.DATA[i].playerExp, num);
						}
					}
					Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(items.ToArray());
					int addExp = num - Singleton<PlayerManager>.Get().Master.Exp;
					if (addExp > 0 && !DataMisc.CheckPlayerExpIsFull(Singleton<PlayerManager>.Get().Master))
					{
						Singleton<TaskManager>.Get().AddPlayerExp(addExp, () =>
						{
							items.Add(new ProtoData_Item(GlobalConfig.ITEM_CSV_ID_EXP, addExp));
							CommonUI.ShowRewardList(items);
							success?.Invoke();
						});
					}
					else
					{
						CommonUI.ShowRewardList(items);
						success?.Invoke();
					}
				}
				Singleton<RedManager>.Get().UpdateActivityCharacterDailyTaskRed();
				Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_ActivityCharacter>()?.Invoke();
				Singleton<SignalManager>.Get().Find<RedUpdate_ActivityCharacterSup_DailyTaskRed>()?.Invoke();
			}
			else
			{
				fail?.Invoke();
				Debug.LogError("Response error: " + errorOrText);
			}
		}, listProg);
	}

	private void Proto_GetTaskReward(List<int> listTask, EnumTaskType taskType, int actId)
	{
		Singleton<TaskManager>.Get().Proto_task_completeTask(listTask, taskType, (ProtoData_Item[] items) =>
		{
			CommonUI.ShowRewardList(new List<ProtoData_Item>(items));
			Model.RefreshTaskProtoData(() =>
			{
				if (CheckAllFinish() && Model.GetCurrentFinishState() == 0)
				{
					Model.UpdateCurrentFinishState(1);
				}
				Proto_RequestDailyProgState(() =>
				{
					FlushData_RefreshDailyProg();
					FlushData_RefreshOneKeyButton();
					Singleton<RedManager>.Get().UpdateActivityCharacterDailyTaskRed();
					Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_ActivityCharacter>()?.Invoke();
					Singleton<SignalManager>.Get().Find<RedUpdate_ActivityCharacterSup_DailyTaskRed>()?.Invoke();
				});
				Proto_RequestFinishRewardState(() =>
				{
					Singleton<RedManager>.Get().UpdateActivityCharacterAchievementRed();
					Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_ActivityCharacter>()?.Invoke();
					Singleton<SignalManager>.Get().Find<RedUpdate_ActivityCharacterSup_AchievementRed>()?.Invoke();
					FlushData_RefreshFinishReward();
					FlushData_RefreshOneKeyButton();
				});
				FlushData_RefreshDailyTaskList();
				FlushData_RefreshAchievementList();
			});
		}, actId);
	}

	private void FlushData_RefreshDailyTaskInfo()
	{
		if (Model.DailyActivity != null && Model.TaskScoreList != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityCharacterSup_Task_RefreshDailyInfo>()?.Invoke(Model.TaskScoreList, Model.DailyActivity);
		}
	}

	private void FlushData_RefreshAcievementInfo()
	{
		GameData_TaskActivity currentStageAct = Model.GetCurrentStageAct();
		if (currentStageAct != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityCharacterSup_Task_RefreshAchievementInfo>()?.Invoke(currentStageAct, Model.Achievement);
		}
		List<GameData_TaskActivity> allStageAct = Model.GetAllStageAct();
		if (allStageAct != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityCharacterSup_Task_InitAchievementStage>()?.Invoke(allStageAct);
		}
	}

	private void FlushData_RefreshStageSelect()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityCharacterSup_Task_RefreshAchievementStageSelect>()?.Invoke(Model.Stage);
	}

	private void FlushData_RefreshDailyTaskList()
	{
		if (Model.DailyTaskList != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityCharacterSup_Task_RefreshDailyList>()?.Invoke(Model.DailyTaskList);
		}
	}

	private void FlushData_RefreshAchievementList()
	{
		List<TaskData> currentStageTaskList = Model.GetCurrentStageTaskList(includeExtra: true);
		if (currentStageTaskList != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityCharacterSup_Task_RefreshAchievementList>()?.Invoke(currentStageTaskList);
		}
	}

	private void FlushData_RefreshDailyProg()
	{
		int score = Model.Score;
		int maxScore = Model.MaxScore;
		Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityCharacterSup_Task_RefreshDailyProg>()?.Invoke(score, maxScore, Model.DailyGotList);
	}

	private void FlushData_RefreshFinishReward()
	{
		List<TaskData> currentStageTaskList = Model.GetCurrentStageTaskList(includeExtra: false);
		if (currentStageTaskList != null)
		{
			int taskFinishProgress = Model.GetTaskFinishProgress();
			int count = currentStageTaskList.Count;
			Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityCharacterSup_Task_RefreshFinishReward>()?.Invoke(taskFinishProgress, count, Model.GetCurrentFinishState());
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
		else if (Model.Page == 1)
		{
			int score = Model.Score;
			if (Model.TaskScoreList != null)
			{
				for (int i = 0; i < Model.TaskScoreList.Count; i++)
				{
					GameData_ActivityTaskScore gameData_ActivityTaskScore = Model.TaskScoreList.get_Item(i);
					if (gameData_ActivityTaskScore.value <= score && (Model.DailyGotList == null || !Model.DailyGotList.Contains(gameData_ActivityTaskScore.ID)))
					{
						active = true;
						break;
					}
				}
			}
		}
		else if (Model.GetCurrentFinishState() == 1 && CheckAllFinish())
		{
			active = true;
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityCharacterSup_Task_RefreshOneKeyButton>()?.Invoke(active);
	}

	private bool CheckAllFinish()
	{
		List<TaskData> currentStageTaskList = Model.GetCurrentStageTaskList(includeExtra: false);
		if (currentStageTaskList != null)
		{
			if (Model.GetTaskFinishProgress() >= currentStageTaskList.Count)
			{
				return currentStageTaskList.Count > 0;
			}
			return false;
		}
		return false;
	}
}
