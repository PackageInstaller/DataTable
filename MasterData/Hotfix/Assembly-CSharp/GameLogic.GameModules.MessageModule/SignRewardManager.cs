using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;

namespace GameLogic.GameModules.MessageModule;

public class SignRewardManager : IDisposable
{
	public static readonly int NEW_PLAYER_SIGN_DAYS = 7;

	public static readonly int CROSS_DAY_HOUR = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_ALL_DAY_REFRESH_TIME);

	public static readonly string SEVEN_DAY_SIGN_SHOW_CACHE = "SevenDaySignShowCache";

	private long _signAt;

	private long _extraSignAt;

	private long _monthlyCardUntil;

	private bool[] _prepare = new bool[4];

	private List<int> _signSevenDay = new List<int>();

	private List<int> _listExtraSignStageReward = new List<int>();

	private List<ProtoData_Item> _listReward = new List<ProtoData_Item>();

	private List<int> _listGachaSignReward = new List<int>();

	private int _itemId = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_SIGN_OVERLAP_DAYILY_REWARD_ID);

	private int _itemCount = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_SIGN_OVERLAP_DAYILY_REWARD_NUM);

	private int _total = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_SIGN_OVERLAP_MAX_DAY);

	public int GachaSignDays { get; private set; }

	public bool FirstOpenToday
	{
		get
		{
			if (_listReward != null)
			{
				return _listReward.Count > 0;
			}
			return false;
		}
	}

	public bool MonthlyCardActive => _monthlyCardUntil > Misc.GetServerTime_tsSec();

	public int MonthlyCardRestDay => Math.Max(TimeSpan.FromSeconds(_monthlyCardUntil - Misc.GetServerTime_tsSec()).Days, 0);

	public bool MonthlyRewardGot { get; private set; }

	public bool Show { get; set; }

	public bool Signed => CheckIsNextDay(_signAt);

	public bool ExtraSigned => CheckIsNextDay(_extraSignAt);

	public int SignCount { get; private set; }

	public int ExtraSignCount { get; private set; }

	public bool IsSurvey { get; private set; }

	public bool IsSupply { get; private set; }

	public long MonthlyCardUntil => _monthlyCardUntil;

	public List<int> ExtraSignStageReward => _listExtraSignStageReward;

	public int ItemId => _itemId;

	public int ItemCount => _itemCount;

	public int Total => _total;

	public void Init()
	{
		MonthlyRewardGot = false;
		SignCount = 0;
		ExtraSignCount = 0;
		IsSurvey = false;
		IsSupply = false;
		_signAt = 0L;
		_extraSignAt = 0L;
		_monthlyCardUntil = 0L;
		for (int i = 0; i < _prepare.Length; i++)
		{
			_prepare[i] = false;
		}
		_listReward.Clear();
		_signSevenDay.Clear();
		_listExtraSignStageReward.Clear();
	}

	public void Dispose()
	{
		_listReward.Clear();
		_listReward = null;
		_signSevenDay.Clear();
		_signSevenDay = null;
		_listGachaSignReward.Clear();
		_listGachaSignReward = null;
		_listExtraSignStageReward.Clear();
		_listExtraSignStageReward = null;
		_prepare = null;
	}

	public void ClearReward()
	{
		_listReward.Clear();
	}

	public List<ProtoData_Item> GetLatestReward()
	{
		return _listReward;
	}

	public bool IsSevenDaySignCompleted()
	{
		bool result = true;
		if (_signSevenDay != null)
		{
			for (int i = 0; i < NEW_PLAYER_SIGN_DAYS; i++)
			{
				bool flag = false;
				for (int j = 0; j < _signSevenDay.Count; j++)
				{
					if (_signSevenDay.get_Item(j) == i + 1)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					result = false;
					break;
				}
			}
		}
		return result;
	}

	public int GetSevenDaySignState(int day)
	{
		int result = 0;
		if (Singleton<PlayerManager>.Get().Master.LoginDays >= day)
		{
			bool flag = false;
			for (int i = 0; i < _signSevenDay.Count; i++)
			{
				if (_signSevenDay.get_Item(i) == day)
				{
					flag = true;
					break;
				}
			}
			result = ((!flag) ? 1 : 2);
		}
		return result;
	}

	public void Proto_GetMonthlyCardInfo(Action finish)
	{
		string url = Proto_Shop_getMonthCardInfo.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Shop_getMonthCardInfo proto, string errorOrText) =>
		{
			if (proto.RESULT == 1 && proto.DATA != null)
			{
				_monthlyCardUntil = proto.DATA.monthlyCardAt;
				MonthlyRewardGot = proto.DATA.isReward == 1;
				if (finish != null)
				{
					finish();
				}
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		});
	}

	public void Proto_GetSurveyInfo(Action finish = null)
	{
		finish?.Invoke();
	}

	public void Proto_GetSupplyInfo(Action finish = null)
	{
		finish?.Invoke();
	}

	public void UpdateMonthCardInfo(long monthlyCardAt)
	{
		if (monthlyCardAt > 0)
		{
			_monthlyCardUntil = monthlyCardAt;
		}
	}

	public void Proto_GetDailySignInfo(Action finish)
	{
		string url = Proto_Player_getDailySign.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Player_getDailySign proto, string errorOrText) =>
		{
			if (proto.RESULT == 1 && proto.DATA != null)
			{
				_signAt = proto.DATA.signAt;
				SignCount = proto.DATA.signCount;
				int[] signRewardNew = proto.DATA.signRewardNew;
				if (signRewardNew != null)
				{
					for (int i = 0; i < signRewardNew.Length; i++)
					{
						_signSevenDay.Add(signRewardNew[i]);
					}
				}
				_extraSignAt = proto.DATA.signExtraAt;
				ExtraSignCount = proto.DATA.signExtraDay;
				int[] signExtraExpSignedDays = proto.DATA.signExtraExpSignedDays;
				if (signExtraExpSignedDays != null)
				{
					for (int j = 0; j < signExtraExpSignedDays.Length; j++)
					{
						_listExtraSignStageReward.Add(signExtraExpSignedDays[j]);
					}
				}
				_listGachaSignReward.Clear();
				GachaSignDays = proto.DATA.signOverlapCurMaxDay;
				int[] signOverlapDayList = proto.DATA.signOverlapDayList;
				if (signOverlapDayList != null)
				{
					for (int k = 0; k < signOverlapDayList.Length; k++)
					{
						_listGachaSignReward.Add(signOverlapDayList[k]);
					}
				}
				if (IsSevenDaySignCompleted())
				{
					MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>().SetActivityCompled(EnumActivitySubType.SignIn);
				}
				if (finish != null)
				{
					finish();
				}
			}
			else
			{
				Singleton<SignalManager>.Get().Find<Signal_Login__Fail>()?.Invoke(proto.RESULT, errorOrText);
			}
		});
	}

	public void Proto_RequestDailySign(Action finish)
	{
		string url = Proto_Player_setDailySign.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Player_setDailySign proto, string errorOrText) =>
		{
			if (proto.RESULT == 1 && proto.DATA != null)
			{
				if (proto.DATA.monthlyCard != null || proto.DATA.signItems != null)
				{
					_signAt = Misc.GetServerTime_tsMs();
					Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(proto.DATA.monthlyCard);
					Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(proto.DATA.signItems);
				}
				_listReward.Clear();
				if (proto.DATA.monthlyCard != null)
				{
					for (int i = 0; i < proto.DATA.monthlyCard.Length; i++)
					{
						_listReward.Add(proto.DATA.monthlyCard[i]);
					}
				}
				if (proto.DATA.signItems != null)
				{
					for (int j = 0; j < proto.DATA.signItems.Length; j++)
					{
						_listReward.Add(proto.DATA.signItems[j]);
					}
				}
				if (finish != null)
				{
					finish();
				}
				Singleton<RedManager>.Get().UpdateSevenDaySignRed();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		});
	}

	public void Proto_RequestGachaSign(int day, Action<int> finish = null)
	{
		string url = Proto_Player_setGachaSign.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Player_setGachaSign proto, string errorOrText) =>
		{
			if (proto.RESULT == 1 && proto.DATA != null)
			{
				if (!_listGachaSignReward.Contains(day))
				{
					_listGachaSignReward.Add(day);
				}
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(proto.DATA.signItems);
				CommonUI.ShowRewardList(proto.DATA.signItems);
				Singleton<SignalManager>.Get().Find<Signal_Flush_GachaSign_RefreshRewardState>()?.Invoke(day);
				if (finish != null)
				{
					finish(day);
				}
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, day);
	}

	public void Proto_RequestCharacterSign(int day, Action<int> finish = null)
	{
		string url = Proto_Player_setDailySignExtra_normal.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Player_setDailySignExtra_normal proto, string errorOrText) =>
		{
			if (proto.RESULT == 1 && proto.DATA != null)
			{
				_extraSignAt = Misc.GetServerTime_tsMs();
				int extraSignCount = ExtraSignCount;
				ExtraSignCount = extraSignCount + 1;
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(proto.DATA.signItems);
				CommonUI.ShowRewardList(proto.DATA.signItems);
				Singleton<SignalManager>.Get().Find<Signal_Flush_CharacterSign_RefreshSignState>()?.Invoke(day);
				Singleton<SignalManager>.Get().Find<Signal_Flush_CharacterSign_RefreshStageState>()?.Invoke(ExtraSignCount, _listExtraSignStageReward);
				if (finish != null)
				{
					finish(day);
				}
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		});
	}

	public void Proto_RequestCharacterSignStage(int day, Action<int> finish = null)
	{
		string url = Proto_Player_setDailySignExtra_stage.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Player_setDailySignExtra_stage proto, string errorOrText) =>
		{
			if (proto.RESULT == 1 && proto.DATA != null)
			{
				_listExtraSignStageReward.Add(day);
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(proto.DATA.extraItems);
				CommonUI.ShowRewardList(proto.DATA.extraItems);
				Singleton<SignalManager>.Get().Find<Signal_Flush_CharacterSign_RefreshStageState>()?.Invoke(ExtraSignCount, _listExtraSignStageReward);
				if (finish != null)
				{
					finish(day);
				}
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, day);
	}

	public void Proto_RequestSevenDaySign(int day, Action<ProtoData_Item[]> finish)
	{
		List<int> days = new List<int> { day };
		string url = Proto_SignSevenDay_signIn.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_SignSevenDay_signIn proto, string errorOrText) =>
		{
			if (proto.RESULT == 1 && proto.DATA != null)
			{
				for (int i = 0; i < days.Count; i++)
				{
					_signSevenDay.Add(days.get_Item(i));
				}
				if (IsSevenDaySignCompleted())
				{
					MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>().SetActivityCompled(EnumActivitySubType.SignIn);
				}
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(proto.DATA);
				if (finish != null)
				{
					finish(proto.DATA);
				}
				Singleton<RedManager>.Get().UpdateSevenDaySignRed();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, days);
	}

	public void PlayDailySign(bool force)
	{
		if (!Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.DailySign) || _prepare[0])
		{
			return;
		}
		bool signed = Singleton<SignRewardManager>.Get().Signed;
		if (Singleton<SignRewardManager>.Get().FirstOpenToday | force)
		{
			_prepare[0] = true;
			if (signed)
			{
				MonoSingleton<UIMgr>.Get().RegisterWaitAction(WaitPipe.Main, Name_UI.UI_DailySign, WaitActionSort.DailySign, () =>
				{
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_DailySign });
					_prepare[0] = false;
				});
				return;
			}
			MonoSingleton<UIMgr>.Get().RegisterWaitAction(WaitPipe.Main, Name_UI.UI_DailySign, WaitActionSort.DailySign, () =>
			{
				Singleton<SignRewardManager>.Get().Proto_RequestDailySign(() =>
				{
					Singleton<SignRewardManager>.Get().Proto_GetDailySignInfo(() =>
					{
						MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_DailySign });
						_prepare[0] = false;
					});
				});
			});
		}
		else
		{
			if (signed)
			{
				return;
			}
			_prepare[0] = true;
			MonoSingleton<UIMgr>.Get().RegisterWaitAction(WaitPipe.Main, Name_UI.UI_DailySign, WaitActionSort.DailySign, () =>
			{
				Singleton<SignRewardManager>.Get().Proto_RequestDailySign(() =>
				{
					Singleton<SignRewardManager>.Get().Proto_GetDailySignInfo(() =>
					{
						MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_DailySign });
						_prepare[0] = false;
					});
				});
			});
		}
	}

	public void PlayGachaSign()
	{
		if (Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Play) && _listGachaSignReward.Count < GachaSignDays && !_prepare[2])
		{
			_prepare[2] = true;
			MonoSingleton<UIMgr>.Get().RegisterWaitAction(WaitPipe.Main, Name_UI.UI_GachaSign, WaitActionSort.GachaSign, () =>
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_GachaSign });
				_prepare[2] = false;
			});
		}
	}

	public void PlayCharacterSign()
	{
		if (!Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.DailySign))
		{
			return;
		}
		bool flag = false;
		Singleton<DataHub>.Get().GetDataList(out List<GameData_DailySignExtra> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i).isExtra == 1)
			{
				int iD = dataList.get_Item(i).ID;
				if (iD <= ExtraSignCount && !_listExtraSignStageReward.Contains(iD))
				{
					flag = true;
					break;
				}
			}
		}
		if (((!ExtraSigned && ExtraSignCount < dataList.Count) | flag) && !_prepare[3])
		{
			_prepare[3] = true;
			MonoSingleton<UIMgr>.Get().RegisterWaitAction(WaitPipe.Main, Name_UI.UI_CharacterSign, WaitActionSort.CharacterSign, () =>
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CharacterSign });
				_prepare[3] = false;
			});
		}
	}

	public bool PlaySevenDaySign()
	{
		if (Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.SevenDaySign) && !_prepare[1])
		{
			_prepare[1] = true;
			bool flag = IsSevenDaySignCompleted();
			bool flag2 = CanGetReward();
			bool show = Singleton<SignRewardManager>.Get().Show;
			if ((!flag & flag2) && !show)
			{
				Singleton<SignRewardManager>.Get().Show = true;
				MonoSingleton<UIMgr>.Get().RegisterWaitAction(WaitPipe.Main, Name_UI.UI_SignSevenDay, WaitActionSort.SevenDaySign, () =>
				{
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_SignSevenDay });
					_prepare[1] = false;
				});
				return true;
			}
		}
		return false;
	}

	private bool CheckIsNextDay(long time)
	{
		DateTime serverTime_dt = Misc.GetServerTime_dt();
		DateTime dateTime = Misc.LocalDateTime197011().AddMilliseconds(time);
		DateTime dateTime2 = serverTime_dt.Date.AddHours(CROSS_DAY_HOUR);
		if (serverTime_dt < dateTime2)
		{
			dateTime2 = dateTime2.AddDays(-1.0);
		}
		return dateTime >= dateTime2;
	}

	public bool CanGetReward()
	{
		int loginDays = Singleton<PlayerManager>.Get().Master.LoginDays;
		if (_signSevenDay != null)
		{
			return _signSevenDay.Count < loginDays;
		}
		return true;
	}

	public bool CheckIsGotGachaSignReward(int day)
	{
		return _listGachaSignReward.Contains(day);
	}
}
