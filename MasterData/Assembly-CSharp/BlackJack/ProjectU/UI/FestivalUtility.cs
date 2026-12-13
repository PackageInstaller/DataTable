using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class FestivalUtility
{
	public static bool IsOpen()
	{
		if (CheckActivityOpenBetweenStartAndRewardEnd(OperationalActivityType.OperationalActivityType_SpringFestival, _1: false))
		{
			return UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SpringFestival, _1: false);
		}
		return false;
	}

	public static ILBSpringFestivalOperationalBase GetFestivalInfo()
	{
		IEnumerable<ILBOperationalActivityBase> enumerable = GameStaticVar.gamePlayer._0024TYD(OperationalActivityType.OperationalActivityType_SpringFestival);
		if (enumerable == null || !enumerable.Any())
		{
			return null;
		}
		if (!(enumerable.First() is ILBSpringFestivalOperationalBase result))
		{
			Debug.LogError("================ GetFestivalInfo GetFestivalInfo, info is null ~~~ ");
			return null;
		}
		return result;
	}

	public static ILBOperationalActivityBase GetFestivalLevelInfo()
	{
		return OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_SpringFestivalLevel);
	}

	public static bool CheckFestivalFunOpen(GameFunctionType _1, bool _1 = false)
	{
		if (!UIUtility.CheckFunctionOpen(_1, _1))
		{
			return false;
		}
		return _1 switch
		{
			GameFunctionType.GameFunctionType_SpringFestivalLionDance => CheckActivityOpenBetweenStartAndRewardEnd(OperationalActivityType.OperationalActivityType_SpringFestivalLionDance, _1), 
			GameFunctionType.GameFunctionType_WordsAuspicious => CheckActivityOpenBetweenStartAndRewardEnd(OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious, _1), 
			GameFunctionType.GameFunctionType_SpringFestivalMission => CheckActivityOpenBetweenStartAndRewardEnd(OperationalActivityType.OperationalActivityType_SpringFestival, _1), 
			GameFunctionType.GameFunctionType_SpringFestivallMakeMoney => CheckActivityOpenBetweenStartAndRewardEnd(OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney, _1), 
			GameFunctionType.GameFunctionType_SpringFestivallevel => CheckActivityOpenBetweenStartAndEnd(OperationalActivityType.OperationalActivityType_SpringFestivalLevel, _1), 
			GameFunctionType.GameFunctionType_Fish => CheckActivityOpenBetweenStartAndEnd(OperationalActivityType.OperationalActivityType_Fish, _1), 
			GameFunctionType.GameFunctionType_HotSpring => CheckActivityOpenBetweenStartAndEnd(OperationalActivityType.OperationalActivityType_HotSpring, _1), 
			_ => true, 
		};
	}

	public static void UpdateRedPoint()
	{
		Singleton<RedPointSystem>.Instance._0024Vpb(RedPointSystem.E_UIList.E_MAIN_SPRINGFESTIVAL);
		int num = ((GameStaticVar.gamePlayer._0024OuD(out var ) && CheckActivityOpenBetweenStartAndRewardEnd(OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious, _1: false)) ? 1 : 0);
		bool flag = GameStaticVar.gamePlayer._0024NuD(out );
		num += (flag ? 1 : 0);
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_SPRINGFESTIVAL_WORD, num);
		FestivalShiTangUITask.HaveRedPoint();
		flag = TianLuNaCaiHelper.IsNeedShowEntryRedPoint() && CheckActivityOpenBetweenStartAndRewardEnd(OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney, _1: false);
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_SPRINGFESTIVAL_TIANLUNACAI, flag ? 1 : 0);
		flag = false;
		foreach (ILBGamePlayerProcessingMissionBase item in GameStaticVar.gamePlayer._0024lxD(MissionType.MissionType_SpringFestivalPrayer))
		{
			if (item._0024tHe())
			{
				flag = true;
				break;
			}
		}
		if (CanReceiveBoxReward())
		{
			flag = true;
		}
		bool flag2 = UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SpringFestivalMission, _1: false);
		if (flag2)
		{
			flag2 &= CheckActivityOpenBetweenStartAndRewardEnd(OperationalActivityType.OperationalActivityType_SpringFestival, _1: false);
		}
		if (flag2 && !flag)
		{
			ILBSpringFestivalOperationalBase festivalInfo = GetFestivalInfo();
			ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024xYD(OperationalActivityType.OperationalActivityType_SpringFestival);
			int num2 = festivalInfo?._0024vje().Count() ?? 0;
			int _2 = 0;
			GameStaticVar.gamePlayer._0024Zzd(GameFunctionType.GameFunctionType_SpringFestivalMission, iLBOperationalActivityBase._0024pIe(), out _2);
			flag = flag || num2 > _2;
		}
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_SPRINGFESTIVAL_MISSION, (flag & flag2) ? 1 : 0);
		flag = FestivalLevelUITask.HasCanStartLevel((GetFestivalLevelInfo() != null) ? GetFestivalLevelInfo()._0024pIe() : 0);
		bool flag3 = UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SpringFestivallevel, _1: false);
		if (flag3)
		{
			flag3 &= CheckActivityOpenBetweenStartAndEnd(OperationalActivityType.OperationalActivityType_SpringFestivalLevel, _1: false);
		}
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_SPRINGFESTIVAL_LEVEL, (flag & flag3) ? 1 : 0);
		flag = CrosswordUtil.UpdateRedPoint();
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_SPRINGFESTIVAL_CrossWord, (flag && CheckActivityOpenBetweenStartAndRewardEnd(OperationalActivityType.OperationalActivityType_Crossword, _1: false)) ? 1 : 0);
		int num3 = Singleton<RedPointSystem>.Instance._0024qpb(RedPointSystem.E_UIList.E_MAIN_SPRINGFESTIVAL);
		FishGameUtils.UpdateRedPoint();
		int num4 = Singleton<RedPointSystem>.Instance._0024qpb(RedPointSystem.E_UIList.E_MAIN_FishGame);
		int num5 = 0;
		flag = FestivalSpUtils.CanReceiveReward(out var _);
		num5 += (flag ? 1 : 0);
		HotSpringGameUtil.UpdateRedPoint();
		int num6 = Singleton<RedPointSystem>.Instance._0024qpb(RedPointSystem.E_UIList.E_MAIN_HotSpringGame);
		num3 += num3 + num5 + num6 + num4;
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_SPRINGFESTIVAL, num3);
	}

	public static void SpringFestivalMissionCount2Local()
	{
		bool flag = UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SpringFestivalMission, _1: false);
		if (flag)
		{
			flag &= CheckActivityOpenBetweenStartAndRewardEnd(OperationalActivityType.OperationalActivityType_SpringFestival, _1: false);
		}
		if (flag)
		{
			ILBSpringFestivalOperationalBase festivalInfo = GetFestivalInfo();
			ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024xYD(OperationalActivityType.OperationalActivityType_SpringFestival);
			int num = festivalInfo?._0024vje().Count() ?? 0;
			GameStaticVar.gamePlayer._0024zzd(GameFunctionType.GameFunctionType_SpringFestivalMission, iLBOperationalActivityBase._0024pIe());
			GameStaticVar.gamePlayer._0024Yzd(GameFunctionType.GameFunctionType_SpringFestivalMission, iLBOperationalActivityBase._0024pIe(), num);
		}
	}

	public static bool CanReceiveBoxReward()
	{
		bool result = false;
		if (GameStaticVar.gamePlayer._0024xYD(OperationalActivityType.OperationalActivityType_SpringFestival) is ILBSpringFestivalOperationalBase iLBSpringFestivalOperationalBase)
		{
			int count = iLBSpringFestivalOperationalBase._0024Tje().Count;
			int num = iLBSpringFestivalOperationalBase._0024uje();
			if (!iLBSpringFestivalOperationalBase._0024Sje() && count == num)
			{
				result = true;
			}
		}
		return result;
	}

	public static bool CheckActivityOpenBetweenStartAndRewardEnd(OperationalActivityType _1, bool _1 = true)
	{
		IEnumerable<ILBOperationalActivityBase> enumerable = GameStaticVar.gamePlayer._0024TYD(_1);
		if (enumerable == null || !enumerable.Any())
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = enumerable.First();
		if (iLBOperationalActivityBase._0024UIe(GameStaticVar.gamePlayer._0024NTd()) || !iLBOperationalActivityBase._0024VIe(GameStaticVar.gamePlayer._0024NTd()))
		{
			if (_1)
			{
				ShowActivityTimePopUp(iLBOperationalActivityBase);
			}
			return false;
		}
		return true;
	}

	public static bool CheckActivityOpenBetweenStartAndEnd(OperationalActivityType _1, bool _1 = true)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024xYD(_1);
		if (iLBOperationalActivityBase == null)
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return false;
		}
		if (iLBOperationalActivityBase._0024uIe(GameStaticVar.gamePlayer._0024NTd()) || !iLBOperationalActivityBase._0024VIe(GameStaticVar.gamePlayer._0024NTd()))
		{
			if (_1)
			{
				ShowActivityTimePopUp(iLBOperationalActivityBase);
			}
			return false;
		}
		return true;
	}

	private static void ShowActivityTimePopUp(ILBOperationalActivityBase _1)
	{
		DateTime dateTime = _1._0024RIe();
		TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SpringFestivalTip8), dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour));
	}

	public static bool CanReceiveReward(out int _1)
	{
		_1 = 0;
		ILBSpringFestivalOperationalBase festivalInfo = GetFestivalInfo();
		if (festivalInfo == null)
		{
			return false;
		}
		int num = festivalInfo._0024sje();
		int maxLevel = ConfigDataFestiveValueInfo.GetMaxLevel(festivalInfo._0024rje());
		if (num >= maxLevel)
		{
			return GameStaticVar.gamePlayer._0024gzD(out _1);
		}
		return GameStaticVar.gamePlayer._0024fzD(out _1);
	}

	public static int GetFestivalLevel()
	{
		return GetFestivalInfo()?._0024sje() ?? 1;
	}

	public static void StartGetFriendNetTask(Action _1)
	{
		List<string> list = new List<string>();
		foreach (ReceiveWordInfo item in GameStaticVar.gamePlayer._0024RuD())
		{
			if (item.m_source == ReceiveWordSource.Friend)
			{
				list.Add(item.m_friendUserId);
			}
		}
		GetUserSummaryNetTask getUserSummaryNetTask = new GetUserSummaryNetTask(list);
		getUserSummaryNetTask.EventOnStop += (Task task) =>
		{
			GetUserSummaryNetTask getUserSummaryNetTask2 = task as GetUserSummaryNetTask;
			if (getUserSummaryNetTask2.Result == 0)
			{
				FestivalStaticVar.AddReceiveWordUsers(getUserSummaryNetTask2.m_summaries);
				_1();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(getUserSummaryNetTask2.Result);
			}
		};
		getUserSummaryNetTask.Start();
	}
}
