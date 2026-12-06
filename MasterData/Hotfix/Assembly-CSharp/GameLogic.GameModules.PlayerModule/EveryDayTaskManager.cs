using System;
using System.Collections.Generic;
using System.Text;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.OnlineModule;
using GameLogic.UI;
using HttpProto;

namespace GameLogic.GameModules.PlayerModule;

public class EveryDayTaskManager : IDisposable
{
	private List<int> _7dayAllCompleteRewardInfo = new List<int>();

	private Dictionary<int, List<int>> _dictBusinessTaskCompleteRewardInfo = new Dictionary<int, List<int>>();

	private List<int> _activeScoreRewardInfo = new List<int>();

	private int _nowActiveScore;

	private int _nowWeekScore;

	private Dictionary<int, int> _dictBusinessNowDay = new Dictionary<int, int>();

	private List<int> _listOpenSeason = new List<int>();

	private bool _isBuyGrowthFund;

	public List<int> AllCompleteRewardInfo7day => _7dayAllCompleteRewardInfo;

	public List<int> ActiveScoreRewardInfo => _activeScoreRewardInfo;

	public int NowActiveScore => _nowActiveScore;

	public int NowWeekScore => _nowWeekScore;

	public List<int> ListOpenSeason => _listOpenSeason;

	public bool IsBuyGrowthFund
	{
		get
		{
			return _isBuyGrowthFund;
		}
		set
		{
			_isBuyGrowthFund = value;
		}
	}

	private EveryDayTaskManager()
	{
		_7dayAllCompleteRewardInfo = new List<int>();
		_activeScoreRewardInfo = new List<int>();
		_nowActiveScore = 0;
	}

	public void Dispose()
	{
	}

	public void RefreshNowActiveScore(int addScore, EnumTaskType taskType)
	{
		switch (taskType)
		{
		case EnumTaskType.DailyActive:
			_nowActiveScore += addScore;
			break;
		case EnumTaskType.WeeklyActive:
			_nowWeekScore += addScore;
			break;
		}
	}

	public void Proto_getLoginDays(bool in_fromLogin, Action in_action = null)
	{
		string url = Proto_User__loginDays.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_User__loginDays proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				if (proto.DATA != null)
				{
					if (proto.DATA.loginDays < 1)
					{
						Debug.LogError($"proto.DATA.loginDays is invalid:{proto.DATA.loginDays}");
						proto.DATA.loginDays = 1;
					}
					Singleton<PlayerManager>.Get().Master.LoginDays = proto.DATA.loginDays;
				}
				proto_everyDayTask__info(in_action);
			}
			else if (!in_fromLogin)
			{
				Debug.LogError("Response error: " + errorOrText);
			}
			else
			{
				Singleton<SignalManager>.Get().Find<Signal_Login__Fail>()?.Invoke(proto.RESULT, errorOrText);
			}
		});
	}

	private void proto_everyDayTask__info(Action in_action = null)
	{
		string url = Proto_EveryDayTask__info.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_EveryDayTask__info proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				if (proto.DATA != null)
				{
					if (proto.DATA._target_rewards != null)
					{
						_7dayAllCompleteRewardInfo = new List<int>(proto.DATA._target_rewards);
					}
					if (proto.DATA._daily_rewards != null)
					{
						_activeScoreRewardInfo = new List<int>(proto.DATA._daily_rewards);
					}
					Singleton<SignalManager>.Get().Find<Signal_Task__GetNewTaskAvtivePoint>()?.Invoke(_nowActiveScore, proto.DATA.daily_score);
					_nowActiveScore = proto.DATA.daily_score;
					_nowWeekScore = proto.DATA.weekly_score;
					Singleton<RedManager>.Get().UpdateTaskWeekStageRed();
					Singleton<RedManager>.Get().UpdateTaskDailyStageRed();
					Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_Task>()?.Invoke();
					Singleton<SignalManager>.Get().Find<RedUpdate_Task_RewardCanGet>()?.Invoke();
				}
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_TaskEveryDay__refresh>(Array.Empty<object>());
				Singleton<SignalManager>.Get().Find<Signal_Player__HintInstigateAll>()?.Invoke();
				Singleton<SignalManager>.Get().Find<Signal_Task_Refresh_AC>()?.Invoke();
				if (in_action != null)
				{
					in_action();
				}
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		});
	}

	public void GetActiveReward(int acNum, int type, Action<ProtoData_Item[]> action = null)
	{
		if (acNum > 100)
		{
			return;
		}
		MonoSingleton<UIMgr>.Get().RetainProhibit();
		string url = Proto_EveryDayTask__getActiveReward.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_EveryDayTask__getActiveReward proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				if (proto.DATA.reward != null)
				{
					Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(proto.DATA.reward);
				}
				if (proto.DATA.playerExp > 0)
				{
					Singleton<TaskManager>.Get().AddPlayerExp(proto.DATA.playerExp, null);
					List<ProtoData_Item> list = new List<ProtoData_Item>();
					if (proto.DATA.reward != null)
					{
						list.AddRange(proto.DATA.reward);
					}
					list.Add(new ProtoData_Item(GlobalConfig.ITEM_CSV_ID_EXP, proto.DATA.playerExp));
					if (action != null)
					{
						action(list.ToArray());
					}
				}
				else if (action != null)
				{
					action(proto.DATA.reward);
				}
			}
			else
			{
				action(null);
				Debug.LogError("Response error: " + errorOrText);
			}
			MonoSingleton<UIMgr>.Get().ReleaseProhibit();
		}, acNum, type);
	}

	public bool CheckDailyStageRewardGetted(int value)
	{
		return _activeScoreRewardInfo.Contains(value);
	}

	public bool CheckWeekStageRewardGetted(int value)
	{
		return _7dayAllCompleteRewardInfo.Contains(value);
	}

	private long tryParseSeasonCheckTime(string in_time)
	{
		string[] array = in_time.Split('-', ':', ' ', '/');
		if (array == null || array[0].Length == 0)
		{
			return 0L;
		}
		StringBuilder stringBuilder = new StringBuilder();
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (text.Length == 1)
			{
				stringBuilder.Append("0" + text);
			}
			else
			{
				stringBuilder.Append(text);
			}
		}
		return Convert.ToInt64(stringBuilder.ToString());
	}
}
