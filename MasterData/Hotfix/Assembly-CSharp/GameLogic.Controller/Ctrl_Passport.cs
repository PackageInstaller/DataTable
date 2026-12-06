using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;

namespace GameLogic.Controller;

public class Ctrl_Passport : UIController<PassportModel>
{
	private int _jumpPage = -1;

	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Shop__RefreshInfoAfterBuy>(CallBack_AfterBuy);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Passport_JumpToPage>(CallBack_JumpToPage);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Shop__RefreshInfoAfterBuy>(CallBack_AfterBuy);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Passport_JumpToPage>(CallBack_JumpToPage);
	}

	public void RequestData()
	{
		Model.SwitchPage(0);
		Model.SwitchTaskPage(0);
		Model.InitSeasonData();
		Model.InitRewardData();
		Model.InitTaskData();
		FlushData_RefreshEndTime();
		FlushDataTaskInfo();
	}

	public void FlushDataTaskInfo()
	{
		Model.protoData_Passport_getInfo(() =>
		{
			if (_jumpPage != -1)
			{
				Model.SwitchPage(_jumpPage);
				_jumpPage = -1;
			}
			FlushData_RefreshLevelInfo();
			FlushData_SwitchToogle();
			FlushData_RefreshPanel();
		});
	}

	public void FlushData_BackRefreshUI()
	{
		Model.protoData_Passport_getInfo(() =>
		{
			if (Model.Page == 1)
			{
				FlushData_RefreshTask();
			}
		});
	}

	public void SwitchPage(int page)
	{
		if (page < 0)
		{
			page = 0;
		}
		Model.SwitchPage(page);
		FlushData_RefreshPanel();
	}

	private void FlushData_RefreshPanel()
	{
		if (Model.Page == 0)
		{
			FlushData_RefreshReward();
			FlushData_RefreshBottom();
		}
		else
		{
			FlushData_RefreshTask();
		}
	}

	public void SwitchTaskPage(int page)
	{
		Model.SwitchTaskPage(page);
		FlushData_RefreshTask();
	}

	private void CallBack_JumpToPage(int page)
	{
		page--;
		_jumpPage = page;
	}

	private void FlushData_RefreshReward()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_Passport_RefreshReward>()?.Invoke(Model.PassportRewards, Model.RewardFreeList, Model.RewardPayList);
	}

	private void FlushData_RefreshTask()
	{
		Model.UpdatePassPortTaskData();
		Singleton<SignalManager>.Get().Find<Signal_Flush_Passport_RefreshTask>()?.Invoke(Model.ShowPassportTasks);
	}

	private void FlushData_SwitchToogle()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_Passport_SwitchToggle>()?.Invoke(Model.Page);
	}

	private void FlushData_RefreshLevelInfo()
	{
		if (Model.SeasonData != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Passport_RefreshLevel>()?.Invoke(Model.Level, Model.WeeklyExp, Model.Exp, Model.SeasonData.WeeklyExp);
		}
	}

	private void FlushData_RefreshEndTime()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_Passport_RefreshEndTime>()?.Invoke(Model.SeasonData);
	}

	private void FlushData_RefreshBottom()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_Passport_RefreshBottom>()?.Invoke(Model.Advance);
	}

	public List<GameData_PassportReward> GetPassportRewardData()
	{
		return Model.PassportRewards;
	}

	public int GetPassportLevel()
	{
		return Model.Level;
	}

	public int GetAdvance()
	{
		return Model.Advance;
	}

	public bool IsAdvance()
	{
		return Model.Advance > 0;
	}

	public GameData_PassportSeason GetPassportSeasonData()
	{
		return Model.SeasonData;
	}

	public int GetPassportSeason()
	{
		if (Model.SeasonData != null)
		{
			return Model.SeasonData.ID;
		}
		return 0;
	}

	public int GetMaxLevel()
	{
		return Model.MaxLevel;
	}

	public void RP_BuyPassportLv(int level)
	{
		Model.protoData_Passport_buyLevel(level, () =>
		{
			ShowPassportLvUpPanel(Model.Level);
			FlushData_RefreshLevelInfo();
			FlushData_RefreshPanel();
		});
	}

	public void ShowPassportLvUpPanel(int level)
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_PassportLvUp });
		Singleton<SignalManager>.Get().Find<Signal_Flush_PassportLvUp_RefreshPanel>()?.Invoke(level);
	}

	public void RP_OneKeyTask()
	{
		if (CheckIsTimeEnd())
		{
			return;
		}
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		bool flag = true;
		for (int i = 0; i < Model.ShowPassportTasks.Count; i++)
		{
			GameData_PassportTask gameData_PassportTask = Model.ShowPassportTasks.get_Item(i);
			TaskData task = Singleton<TaskManager>.Get().GetTask(gameData_PassportTask.TaskId);
			if (task != null)
			{
				if (task.Status != 30)
				{
					flag = false;
				}
				if (task != null && task.Status == 10)
				{
					list.Add(gameData_PassportTask.TaskId);
					list2.Add(gameData_PassportTask.ID);
				}
			}
		}
		if (flag)
		{
			CommonUI.ShowFloatText(GLMisc.StringText("UI_PassportText10"));
			return;
		}
		if (list.Count <= 0)
		{
			CommonUI.ShowFloatText(GLMisc.StringText("UI_PassportText11"));
			return;
		}
		int level = Model.Level;
		Model.protoData_Passport_completeTask(list2, list, () =>
		{
			if (level < Model.Level)
			{
				ShowPassportLvUpPanel(Model.Level);
			}
			FlushData_RefreshPanel();
			FlushData_RefreshLevelInfo();
		});
	}

	public void RP_CompleteTask(int passportId, int taskId)
	{
		if (CheckIsTimeEnd())
		{
			return;
		}
		int level = Model.Level;
		Model.protoData_Passport_completeTask(new List<int> { passportId }, new List<int> { taskId }, () =>
		{
			if (level < Model.Level)
			{
				ShowPassportLvUpPanel(Model.Level);
			}
			FlushData_RefreshPanel();
			FlushData_RefreshLevelInfo();
		});
	}

	public void RP_PassportGetReward(GameData_PassportReward rewardData)
	{
		if (Model.Level >= rewardData.Level)
		{
			List<int> list = new List<int>();
			List<int> list2 = new List<int>();
			if (!Model.CheckRewardIsGetted(rewardData.Level, isAdvance: false))
			{
				list.Add(rewardData.Level);
			}
			if (IsAdvance() && !Model.CheckRewardIsGetted(rewardData.Level, isAdvance: true))
			{
				list2.Add(rewardData.Level);
			}
			Model.protoData_Passport_getReward(list, list2, () =>
			{
				FlushData_RefreshPanel();
			});
		}
	}

	public void RP_OneKeyGetReward()
	{
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		for (int i = 0; i < Model.PassportRewards.Count; i++)
		{
			GameData_PassportReward gameData_PassportReward = Model.PassportRewards.get_Item(i);
			if (Model.Level < gameData_PassportReward.Level)
			{
				break;
			}
			if (!Model.CheckRewardIsGetted(gameData_PassportReward.Level, isAdvance: false))
			{
				list.Add(gameData_PassportReward.Level);
			}
			if (IsAdvance() && !Model.CheckRewardIsGetted(gameData_PassportReward.Level, isAdvance: true))
			{
				list2.Add(gameData_PassportReward.Level);
			}
		}
		if (list.Count <= 0 && list2.Count <= 0)
		{
			CommonUI.ShowFloatText(GLMisc.StringText("UI_PassportText12"));
			return;
		}
		Model.protoData_Passport_getReward(list, list2, () =>
		{
			FlushData_RefreshPanel();
		});
	}

	public void RP_BuyAdvance(int advance)
	{
		Model.PassportAdvance(advance, null);
	}

	public void CallBack_AfterBuy()
	{
		FlushData_RefreshPanel();
		FlushData_RefreshLevelInfo();
	}

	public bool CheckIsTimeEnd()
	{
		if (!Model.IsPassportOpen())
		{
			CommonUI.ShowConfirmTips(GLMisc.StringText("UI_PassportText13"), null);
			return true;
		}
		return false;
	}
}
