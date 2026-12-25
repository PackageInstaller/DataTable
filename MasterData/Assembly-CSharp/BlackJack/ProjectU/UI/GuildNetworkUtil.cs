using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class GuildNetworkUtil
{
	private static List<UserSummary> m_userSummaryList;

	public static void GetUserSummaryList(IEnumerable<string> p1, Action<bool, List<UserSummary>> p2)
	{
		if (p1 == null || !p1.Any())
		{
			if (p2 != null)
			{
				p2(arg1: false, null);
			}
			return;
		}
		GetUserSummaryNetWork getUserSummaryNetWork = new GetUserSummaryNetWork(p1);
		getUserSummaryNetWork.EventOnStop += (Task task) =>
		{
			Action<bool, List<UserSummary>> action = p2;
			GetUserSummaryNetWork getUserSummaryNetWork2 = task as GetUserSummaryNetWork;
			if (getUserSummaryNetWork2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(getUserSummaryNetWork2.Result);
			}
			action?.Invoke(getUserSummaryNetWork2.Result == 0, getUserSummaryNetWork2.UserSummaryList);
		};
		getUserSummaryNetWork.Start();
	}

	public static void GetUserSummaryList(string p1, Action<bool, List<UserSummary>> p2)
	{
		if (string.IsNullOrEmpty(p1))
		{
			Debug.Log("GetUserSummaryList USERID=NULL");
			if (p2 != null)
			{
				p2(arg1: false, null);
			}
			return;
		}
		GetUserSummaryNetWork getUserSummaryNetWork = new GetUserSummaryNetWork(p1);
		getUserSummaryNetWork.EventOnStop += (Task task) =>
		{
			Action<bool, List<UserSummary>> action = p2;
			GetUserSummaryNetWork getUserSummaryNetWork2 = task as GetUserSummaryNetWork;
			if (getUserSummaryNetWork2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(getUserSummaryNetWork2.Result);
			}
			action?.Invoke(getUserSummaryNetWork2.Result == 0, getUserSummaryNetWork2.UserSummaryList);
		};
		getUserSummaryNetWork.Start();
	}

	public static void BuyFixStoreItem(int p1, FixedStoreItem p2, Action<bool, List<BagItem>> p3)
	{
		if (p2 == null)
		{
			if (p3 != null)
			{
				p3(arg1: false, null);
			}
			return;
		}
		BuyFixStoreItemNetWork buyFixStoreItemNetWork = new BuyFixStoreItemNetWork(p1, p2);
		buyFixStoreItemNetWork.EventOnStop += (Task task) =>
		{
			BuyFixStoreItemNetWork buyFixStoreItemNetWork2 = task as BuyFixStoreItemNetWork;
			if (buyFixStoreItemNetWork2 != null && buyFixStoreItemNetWork2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(buyFixStoreItemNetWork2.Result);
			}
			if (p3 != null)
			{
				p3(buyFixStoreItemNetWork2.Result == 0, buyFixStoreItemNetWork2.RewardList);
			}
		};
		buyFixStoreItemNetWork.Start();
	}

	public static bool IsSameIEnumerables<T1, T2>(IEnumerable<T1> p1, IEnumerable<T2> p2, Func<T1, bool> p3, Func<T2, bool> p4)
	{
		if (p1 == null || p2 == null)
		{
			return false;
		}
		bool num = p3 != null && p1.Any(p3);
		bool flag = p4 != null && p2.Any(p4);
		return !(num | flag);
	}

	public static IEnumerable<TResult> SelectFromIEnumerable<TSource, TResult>(IEnumerable<TSource> p1, Func<TSource, bool> p2, Func<TSource, TResult> p3)
	{
		if (p1 == null || p2 == null || p3 == null)
		{
			return null;
		}
		return p1.Where(p2).Select(p3);
	}

	public static void UpdateGuildInfo(GuildDataSectionId? p1, Action<bool> p2 = null)
	{
		GuildGetGuildInfoNetTask guildGetGuildInfoNetTask = new GuildGetGuildInfoNetTask(p1);
		guildGetGuildInfoNetTask.EventOnStop += (Task task) =>
		{
			GuildGetGuildInfoNetTask guildGetGuildInfoNetTask2 = task as GuildGetGuildInfoNetTask;
			if (guildGetGuildInfoNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(guildGetGuildInfoNetTask2.Result);
			}
			if (p2 != null)
			{
				p2(guildGetGuildInfoNetTask2.Result == 0);
			}
		};
		guildGetGuildInfoNetTask.Start();
	}
}
