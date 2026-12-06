using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using HttpProto;

namespace GameLogic.Model;

public class PassportModel : IDataModel
{
	private int _page;

	private int _taskPage;

	private int _level;

	private int _exp;

	private int _weekly_exp;

	private int _maxLevel;

	private int _advance;

	private List<GameData_PassportReward> _passportRewards = new List<GameData_PassportReward>();

	private GameData_PassportSeason _seasonData;

	private List<GameData_PassportTask> _allPassportTasks = new List<GameData_PassportTask>();

	private List<GameData_PassportTask> _showPassportTasks = new List<GameData_PassportTask>();

	private List<int> _reward_free_list = new List<int>();

	private List<int> _reward_pay_list = new List<int>();

	public int Page => _page;

	public int TaskPage => _taskPage;

	public int Level => _level;

	public int Exp => _exp;

	public int WeeklyExp => _weekly_exp;

	public int MaxLevel => _maxLevel;

	public int Advance => _advance;

	public List<GameData_PassportReward> PassportRewards => _passportRewards;

	public GameData_PassportSeason SeasonData => _seasonData;

	public List<GameData_PassportTask> AllPassportTasks => _allPassportTasks;

	public List<GameData_PassportTask> ShowPassportTasks => _showPassportTasks;

	public List<int> RewardFreeList => _reward_free_list;

	public List<int> RewardPayList => _reward_pay_list;

	public void Reset()
	{
		_reward_free_list = new List<int>();
		_reward_pay_list = new List<int>();
	}

	public void Dispose()
	{
	}

	public void SwitchPage(int page)
	{
		_page = page;
	}

	public void SwitchTaskPage(int page)
	{
		_taskPage = page;
	}

	public void InitSeasonData()
	{
		Singleton<DataHub>.Get().GetDataList(out List<GameData_PassportSeason> dataList);
		DateTime serverTime_dt = Misc.GetServerTime_dt();
		for (int i = 0; i < dataList.Count; i++)
		{
			GameData_PassportSeason gameData_PassportSeason = dataList.get_Item(i);
			DateTime value = GLMisc.ParseTimeFormStr(gameData_PassportSeason.SeasonEnd);
			DateTime value2 = GLMisc.ParseTimeFormStr(gameData_PassportSeason.SeasonStart);
			if (serverTime_dt.CompareTo(value2) >= 0 && serverTime_dt.CompareTo(value) < 0)
			{
				_seasonData = gameData_PassportSeason;
				break;
			}
		}
	}

	public void InitRewardData()
	{
		_passportRewards.Clear();
		_maxLevel = 0;
		if (_seasonData == null)
		{
			return;
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_PassportReward> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			if (_seasonData.ID == dataList.get_Item(i).Season)
			{
				if (dataList.get_Item(i).Level > _maxLevel)
				{
					_maxLevel = dataList.get_Item(i).Level;
				}
				_passportRewards.Add(dataList.get_Item(i));
			}
		}
	}

	public void InitTaskData()
	{
		_allPassportTasks.Clear();
		if (_seasonData == null)
		{
			return;
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_PassportTask> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			if (_seasonData.ID == dataList.get_Item(i).Season)
			{
				_allPassportTasks.Add(dataList.get_Item(i));
			}
		}
	}

	public bool CheckRewardIsGetted(int level, bool isAdvance)
	{
		if (isAdvance)
		{
			return _reward_pay_list.Contains(level);
		}
		return _reward_free_list.Contains(level);
	}

	public void UpdatePassPortTaskData()
	{
		_showPassportTasks.Clear();
		for (int i = 0; i < _allPassportTasks.Count; i++)
		{
			if (_allPassportTasks.get_Item(i).Type == _taskPage + 1)
			{
				TaskData task = Singleton<TaskManager>.Get().GetTask(_allPassportTasks.get_Item(i).TaskId);
				if (task != null)
				{
					DataMisc.PreDealData(task);
					_showPassportTasks.Add(_allPassportTasks.get_Item(i));
				}
			}
		}
		_showPassportTasks.Sort((GameData_PassportTask x, GameData_PassportTask y) =>
		{
			TaskData task2 = Singleton<TaskManager>.Get().GetTask(x.TaskId);
			TaskData task3 = Singleton<TaskManager>.Get().GetTask(y.TaskId);
			int num = ((task2.Status == 10) ? (-10) : task2.Status);
			int num2 = ((task3.Status == 10) ? (-10) : task3.Status);
			return (num == num2) ? (x.ID - y.ID) : (num - num2);
		});
	}

	public void protoData_Passport_getInfo(Action action)
	{
		string url = Proto_Passport_getInfo.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Passport_getInfo proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				_level = proto.DATA.level;
				_exp = proto.DATA.exp;
				_weekly_exp = proto.DATA.weekly_exp;
				_reward_free_list = new List<int>(proto.DATA.reward_free_list);
				_reward_pay_list = new List<int>(proto.DATA.reward_pay_list);
				_advance = proto.DATA.pay;
				Singleton<TaskManager>.Get().RefreshTaskDataOfType(EnumTaskType.PassportTask, action);
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		});
	}

	public void protoData_Passport_completeTask(List<int> passport_id_list, List<int> task_id_list, Action action)
	{
		string url = Proto_Passport_completeTask.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Passport_completeTask proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				_exp = proto.DATA.exp;
				_level = proto.DATA.level;
				_weekly_exp = proto.DATA.weekly_exp;
				for (int i = 0; i < task_id_list.Count; i++)
				{
					TaskData task = Singleton<TaskManager>.Get().GetTask(task_id_list.get_Item(i));
					if (task != null)
					{
						task.Status = 30;
					}
				}
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(proto.DATA.item_list);
				if (_level == _maxLevel)
				{
					CommonUI.ShowFloatText(GLMisc.StringText("UI_PassportText14"));
				}
				else if (_weekly_exp == SeasonData.WeeklyExp)
				{
					CommonUI.ShowFloatText(GLMisc.StringText("UI_PassportText15"));
				}
				action?.Invoke();
				Singleton<RedManager>.Get().UpdateBattlePassTaskRed();
				Singleton<RedManager>.Get().UpdateBattlePassRewardRed();
				Singleton<RedManager>.Get().UpdateActivityBattlePassRed();
				Singleton<SignalManager>.Get().Find<RedUpdate_Passport_RewardRed>()?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, passport_id_list);
	}

	public void protoData_Passport_getReward(List<int> free_list, List<int> pay_list, Action action)
	{
		string url = Proto_Passport_getReward.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Passport_getReward proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				_reward_free_list.AddRange(free_list);
				_reward_pay_list.AddRange(pay_list);
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(proto.DATA);
				CommonUI.ShowRewardList(new List<ProtoData_Item>(proto.DATA));
				action?.Invoke();
				Singleton<RedManager>.Get().UpdateBattlePassRewardRed();
				Singleton<RedManager>.Get().UpdateBattlePassTaskRed();
				Singleton<RedManager>.Get().UpdateActivityBattlePassRed();
				Singleton<SignalManager>.Get().Find<RedUpdate_Passport_RewardRed>()?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, free_list, pay_list);
	}

	public void protoData_Passport_buyLevel(int level, Action action)
	{
		string url = Proto_Passport_buyLevel.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Passport_buyLevel proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				_level = proto.DATA.level;
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numDecrease(proto.DATA.used_item_list);
				action?.Invoke();
				Singleton<RedManager>.Get().UpdateBattlePassRewardRed();
				Singleton<RedManager>.Get().UpdateBattlePassTaskRed();
				Singleton<RedManager>.Get().UpdateActivityBattlePassRed();
				Singleton<SignalManager>.Get().Find<RedUpdate_Passport_RewardRed>()?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, level);
	}

	public void PassportAdvance(int advance, Action action)
	{
		if (_seasonData == null)
		{
			return;
		}
		int iD = _seasonData.ID;
		if (Advance == 1 && advance == 2)
		{
			GameData_PassportAdvance passportDiffAdvance = DataMisc.GetPassportDiffAdvance(iD, advance);
			if (passportDiffAdvance != null)
			{
				Singleton<PayManager>.Get().CreatePayOrder(passportDiffAdvance.ShopPayId);
			}
		}
		else
		{
			GameData_PassportAdvance passportAdvance = DataMisc.GetPassportAdvance(iD, advance);
			if (passportAdvance != null)
			{
				Singleton<PayManager>.Get().CreatePayOrder(passportAdvance.ShopPayId);
			}
		}
	}

	public void UpdatePassportAdvanceData(ProtoData_vrPay_Passport pay_Passport)
	{
		if (pay_Passport != null)
		{
			_advance = pay_Passport.pay;
			_level = pay_Passport.level;
			Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(pay_Passport.add_item_list);
			Singleton<RedManager>.Get().UpdateBattlePassRewardRed();
			Singleton<RedManager>.Get().UpdateBattlePassTaskRed();
			Singleton<RedManager>.Get().UpdateActivityBattlePassRed();
			Singleton<SignalManager>.Get().Find<RedUpdate_Passport_RewardRed>()?.Invoke();
		}
	}

	public bool IsPassportOpen()
	{
		if (!Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Passport))
		{
			return false;
		}
		if (_seasonData != null)
		{
			DateTime serverTime_dt = Misc.GetServerTime_dt();
			DateTime dateTime = GLMisc.ParseTimeFormStr(_seasonData.SeasonStart);
			DateTime dateTime2 = GLMisc.ParseTimeFormStr(_seasonData.SeasonEnd);
			if (dateTime < serverTime_dt)
			{
				return serverTime_dt < dateTime2;
			}
			return false;
		}
		return false;
	}

	public TimeSpan GetPassportRemainTime()
	{
		if (_seasonData != null)
		{
			DateTime serverTime_dt = Misc.GetServerTime_dt();
			return GLMisc.ParseTimeFormStr(_seasonData.SeasonEnd) - serverTime_dt;
		}
		return TimeSpan.Zero;
	}

	public bool IsMaxLevel()
	{
		return _level >= _maxLevel;
	}
}
