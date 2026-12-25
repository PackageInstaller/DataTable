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
		if (CheckActivityOpenBetweenStartAndRewardEnd(OperationalActivityType.OperationalActivityType_SpringFestival, p2: false))
		{
			return UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SpringFestival, p2: false);
		}
		return false;
	}

	public static ILBSpringFestivalOperationalBase GetFestivalInfo()
	{
		IEnumerable<ILBOperationalActivityBase> enumerable = GameStaticVar.gamePlayer._0024VZD(OperationalActivityType.OperationalActivityType_SpringFestival);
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

	public static bool CheckFestivalFunOpen(GameFunctionType p1, bool p2 = false)
	{
		if (!UIUtility.CheckFunctionOpen(p1, p2))
		{
			return false;
		}
		return p1 switch
		{
			GameFunctionType.GameFunctionType_SpringFestivalLionDance => CheckActivityOpenBetweenStartAndRewardEnd(OperationalActivityType.OperationalActivityType_SpringFestivalLionDance, p2), 
			GameFunctionType.GameFunctionType_WordsAuspicious => CheckActivityOpenBetweenStartAndRewardEnd(OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious, p2), 
			GameFunctionType.GameFunctionType_SpringFestivalMission => CheckActivityOpenBetweenStartAndRewardEnd(OperationalActivityType.OperationalActivityType_SpringFestival, p2), 
			GameFunctionType.GameFunctionType_SpringFestivallMakeMoney => CheckActivityOpenBetweenStartAndRewardEnd(OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney, p2), 
			GameFunctionType.GameFunctionType_SpringFestivallevel => CheckActivityOpenBetweenStartAndEnd(OperationalActivityType.OperationalActivityType_SpringFestivalLevel, p2), 
			GameFunctionType.GameFunctionType_Fish => CheckActivityOpenBetweenStartAndEnd(OperationalActivityType.OperationalActivityType_Fish, p2), 
			GameFunctionType.GameFunctionType_HotSpring => CheckActivityOpenBetweenStartAndEnd(OperationalActivityType.OperationalActivityType_HotSpring, p2), 
			_ => true, 
		};
	}

	public static void UpdateRedPoint()
	{
		Singleton<RedPointSystem>.Instance._0024dqb(RedPointSystem.E_UIList.E_MAIN_SPRINGFESTIVAL);
		int num = ((GameStaticVar.gamePlayer._0024QvD(out var p) && CheckActivityOpenBetweenStartAndRewardEnd(OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious, p2: false)) ? 1 : 0);
		bool flag = GameStaticVar.gamePlayer._0024PvD(out p);
		num += (flag ? 1 : 0);
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_SPRINGFESTIVAL_WORD, num);
		FestivalShiTangUITask.HaveRedPoint();
		flag = TianLuNaCaiHelper.IsNeedShowEntryRedPoint() && CheckActivityOpenBetweenStartAndRewardEnd(OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney, p2: false);
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_SPRINGFESTIVAL_TIANLUNACAI, flag ? 1 : 0);
		flag = false;
		foreach (ILBGamePlayerProcessingMissionBase item in GameStaticVar.gamePlayer._0024nyD(MissionType.MissionType_SpringFestivalPrayer))
		{
			if (item._0024ije())
			{
				flag = true;
				break;
			}
		}
		if (CanReceiveBoxReward())
		{
			flag = true;
		}
		bool flag2 = UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SpringFestivalMission, p2: false);
		if (flag2)
		{
			flag2 &= CheckActivityOpenBetweenStartAndRewardEnd(OperationalActivityType.OperationalActivityType_SpringFestival, p2: false);
		}
		if (flag2 && !flag)
		{
			ILBSpringFestivalOperationalBase festivalInfo = GetFestivalInfo();
			ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_SpringFestival);
			int num2 = festivalInfo?._0024kKe().Count() ?? 0;
			int p2 = 0;
			GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_SpringFestivalMission, iLBOperationalActivityBase._0024eke(), out p2);
			flag = flag || num2 > p2;
		}
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_SPRINGFESTIVAL_MISSION, (flag & flag2) ? 1 : 0);
		flag = FestivalLevelUITask.HasCanStartLevel((GetFestivalLevelInfo() != null) ? GetFestivalLevelInfo()._0024eke() : 0);
		bool flag3 = UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SpringFestivallevel, p2: false);
		if (flag3)
		{
			flag3 &= CheckActivityOpenBetweenStartAndEnd(OperationalActivityType.OperationalActivityType_SpringFestivalLevel, p2: false);
		}
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_SPRINGFESTIVAL_LEVEL, (flag & flag3) ? 1 : 0);
		flag = CrosswordUtil.UpdateRedPoint();
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_SPRINGFESTIVAL_CrossWord, (flag && CheckActivityOpenBetweenStartAndRewardEnd(OperationalActivityType.OperationalActivityType_Crossword, p2: false)) ? 1 : 0);
		int num3 = Singleton<RedPointSystem>.Instance._0024XPb(RedPointSystem.E_UIList.E_MAIN_SPRINGFESTIVAL);
		FishGameUtils.UpdateRedPoint();
		int num4 = Singleton<RedPointSystem>.Instance._0024XPb(RedPointSystem.E_UIList.E_MAIN_FishGame);
		int num5 = 0;
		flag = FestivalSpUtils.CanReceiveReward(out var _);
		num5 += (flag ? 1 : 0);
		HotSpringGameUtil.UpdateRedPoint();
		int num6 = Singleton<RedPointSystem>.Instance._0024XPb(RedPointSystem.E_UIList.E_MAIN_HotSpringGame);
		num3 += num3 + num5 + num6 + num4;
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_SPRINGFESTIVAL, num3);
	}

	public static void SpringFestivalMissionCount2Local()
	{
		bool flag = UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SpringFestivalMission, p2: false);
		if (flag)
		{
			flag &= CheckActivityOpenBetweenStartAndRewardEnd(OperationalActivityType.OperationalActivityType_SpringFestival, p2: false);
		}
		if (flag)
		{
			ILBSpringFestivalOperationalBase festivalInfo = GetFestivalInfo();
			ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_SpringFestival);
			int p = festivalInfo?._0024kKe().Count() ?? 0;
			GameStaticVar.gamePlayer._0024bAD(GameFunctionType.GameFunctionType_SpringFestivalMission, iLBOperationalActivityBase._0024eke());
			GameStaticVar.gamePlayer._0024AAD(GameFunctionType.GameFunctionType_SpringFestivalMission, iLBOperationalActivityBase._0024eke(), p);
		}
	}

	public static bool CanReceiveBoxReward()
	{
		bool result = false;
		if (GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_SpringFestival) is ILBSpringFestivalOperationalBase iLBSpringFestivalOperationalBase)
		{
			int count = iLBSpringFestivalOperationalBase._0024IKe().Count;
			int num = iLBSpringFestivalOperationalBase._0024jKe();
			if (!iLBSpringFestivalOperationalBase._0024HKe() && count == num)
			{
				result = true;
			}
		}
		return result;
	}

	public static bool CheckActivityOpenBetweenStartAndRewardEnd(OperationalActivityType p1, bool p2 = true)
	{
		IEnumerable<ILBOperationalActivityBase> enumerable = GameStaticVar.gamePlayer._0024VZD(p1);
		if (enumerable == null || !enumerable.Any())
		{
			if (p2)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = enumerable.First();
		if (iLBOperationalActivityBase._0024Jke(GameStaticVar.gamePlayer._0024PUd()) || !iLBOperationalActivityBase._0024Kke(GameStaticVar.gamePlayer._0024PUd()))
		{
			if (p2)
			{
				ShowActivityTimePopUp(iLBOperationalActivityBase);
			}
			return false;
		}
		return true;
	}

	public static bool CheckActivityOpenBetweenStartAndEnd(OperationalActivityType p1, bool p2 = true)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(p1);
		if (iLBOperationalActivityBase == null)
		{
			if (p2)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return false;
		}
		if (iLBOperationalActivityBase._0024jke(GameStaticVar.gamePlayer._0024PUd()) || !iLBOperationalActivityBase._0024Kke(GameStaticVar.gamePlayer._0024PUd()))
		{
			if (p2)
			{
				ShowActivityTimePopUp(iLBOperationalActivityBase);
			}
			return false;
		}
		return true;
	}

	private static void ShowActivityTimePopUp(ILBOperationalActivityBase p1)
	{
		DateTime dateTime = p1._0024Gke();
		TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SpringFestivalTip8), dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour));
	}

	public static bool CanReceiveReward(out int p1)
	{
		p1 = 0;
		ILBSpringFestivalOperationalBase festivalInfo = GetFestivalInfo();
		if (festivalInfo == null)
		{
			return false;
		}
		int num = festivalInfo._0024hKe();
		int maxLevel = ConfigDataFestiveValueInfo.GetMaxLevel(festivalInfo._0024gKe());
		if (num >= maxLevel)
		{
			return GameStaticVar.gamePlayer._0024iae(out p1);
		}
		return GameStaticVar.gamePlayer._0024hae(out p1);
	}

	public static int GetFestivalLevel()
	{
		return GetFestivalInfo()?._0024hKe() ?? 1;
	}

	public static void StartGetFriendNetTask(Action p1)
	{
		List<string> list = new List<string>();
		foreach (ReceiveWordInfo item in GameStaticVar.gamePlayer._0024TvD())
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
				p1();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(getUserSummaryNetTask2.Result);
			}
		};
		getUserSummaryNetTask.Start();
	}
}
