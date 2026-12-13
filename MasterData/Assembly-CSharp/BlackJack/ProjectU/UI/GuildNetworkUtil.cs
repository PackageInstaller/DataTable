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

	public static void GetUserSummaryList(IEnumerable<string> _1, Action<bool, List<UserSummary>> _1)
	{
		if (_1 == null || !_1.Any())
		{
			if (_1 != null)
			{
				_1(arg1: false, null);
			}
			return;
		}
		GetUserSummaryNetWork getUserSummaryNetWork = new GetUserSummaryNetWork(_1);
		getUserSummaryNetWork.EventOnStop += (Task task) =>
		{
			Action<bool, List<UserSummary>> action = _1;
			GetUserSummaryNetWork getUserSummaryNetWork2 = task as GetUserSummaryNetWork;
			if (getUserSummaryNetWork2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(getUserSummaryNetWork2.Result);
			}
			action?.Invoke(getUserSummaryNetWork2.Result == 0, getUserSummaryNetWork2.UserSummaryList);
		};
		getUserSummaryNetWork.Start();
	}

	public static void GetUserSummaryList(string _1, Action<bool, List<UserSummary>> _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			Debug.Log("GetUserSummaryList USERID=NULL");
			if (_1 != null)
			{
				_1(arg1: false, null);
			}
			return;
		}
		GetUserSummaryNetWork getUserSummaryNetWork = new GetUserSummaryNetWork(_1);
		getUserSummaryNetWork.EventOnStop += (Task task) =>
		{
			Action<bool, List<UserSummary>> action = _1;
			GetUserSummaryNetWork getUserSummaryNetWork2 = task as GetUserSummaryNetWork;
			if (getUserSummaryNetWork2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(getUserSummaryNetWork2.Result);
			}
			action?.Invoke(getUserSummaryNetWork2.Result == 0, getUserSummaryNetWork2.UserSummaryList);
		};
		getUserSummaryNetWork.Start();
	}

	public static void BuyFixStoreItem(int _1, FixedStoreItem _1, Action<bool, List<BagItem>> _1)
	{
		if (_1 == null)
		{
			if (_1 != null)
			{
				_1(arg1: false, null);
			}
			return;
		}
		BuyFixStoreItemNetWork buyFixStoreItemNetWork = new BuyFixStoreItemNetWork(_1, _1);
		buyFixStoreItemNetWork.EventOnStop += (Task task) =>
		{
			BuyFixStoreItemNetWork buyFixStoreItemNetWork2 = task as BuyFixStoreItemNetWork;
			if (buyFixStoreItemNetWork2 != null && buyFixStoreItemNetWork2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(buyFixStoreItemNetWork2.Result);
			}
			if (_1 != null)
			{
				_1(buyFixStoreItemNetWork2.Result == 0, buyFixStoreItemNetWork2.RewardList);
			}
		};
		buyFixStoreItemNetWork.Start();
	}

	public static bool IsSameIEnumerables<T1, T2>(IEnumerable<T1> _1, IEnumerable<T2> _1, Func<T1, bool> _1, Func<T2, bool> _1)
	{
		if (_1 == null || _1 == null)
		{
			return false;
		}
		bool num = _1 != null && _1.Any(_1);
		bool flag = _1 != null && _1.Any(_1);
		return !(num | flag);
	}

	public static IEnumerable<TResult> SelectFromIEnumerable<TSource, TResult>(IEnumerable<TSource> _1, Func<TSource, bool> _1, Func<TSource, TResult> _1)
	{
		if (_1 == null || _1 == null || _1 == null)
		{
			return null;
		}
		return _1.Where(_1).Select(_1);
	}

	public static void UpdateGuildInfo(GuildDataSectionId? _1, Action<bool> _1 = null)
	{
		GuildGetGuildInfoNetTask guildGetGuildInfoNetTask = new GuildGetGuildInfoNetTask(_1);
		guildGetGuildInfoNetTask.EventOnStop += (Task task) =>
		{
			GuildGetGuildInfoNetTask guildGetGuildInfoNetTask2 = task as GuildGetGuildInfoNetTask;
			if (guildGetGuildInfoNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(guildGetGuildInfoNetTask2.Result);
			}
			if (_1 != null)
			{
				_1(guildGetGuildInfoNetTask2.Result == 0);
			}
		};
		guildGetGuildInfoNetTask.Start();
	}
}
