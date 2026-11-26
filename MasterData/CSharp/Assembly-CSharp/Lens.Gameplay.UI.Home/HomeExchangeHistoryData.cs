using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;

namespace Lens.Gameplay.UI.Home;

public class HomeExchangeHistoryData
{
	public bool IsValid;

	public List<HomeExchangeHistoryDayData> historyList = new List<HomeExchangeHistoryDayData>();

	public List<RewardData> rewardList = new List<RewardData>();

	public double lastUpdtaTime;

	public bool NeedReqData
	{
		get
		{
			if (IsValid)
			{
				return !TimeUtility.IsSameDay(lastUpdtaTime - (double)(TDGameExtend.intVal(TDGameTable.GetData("DAILY_REFRESH_TIME")) * 3600), TimeUtility.Now - (double)(TDGameExtend.intVal(TDGameTable.GetData("DAILY_REFRESH_TIME")) * 3600));
			}
			return true;
		}
	}

	public void Populate(SCHistoryReport sData)
	{
		lastUpdtaTime = TimeUtility.Now;
		IsValid = true;
		historyList.Clear();
		rewardList.Clear();
		if (sData.extraInfo != null)
		{
			foreach (Protocal.Cs.CommonItem reward in sData.extraInfo.award.rewards)
			{
				rewardList.Add(new RewardData
				{
					itemId = (int)reward.itemid,
					itemNum = (int)reward.itemnum,
					itemType = (int)reward.itemtype
				});
			}
		}
		if (sData.infoes == null)
		{
			return;
		}
		foreach (HistoryReportBase info in sData.infoes)
		{
			HomeExchangeHistoryDayData item = default;
			item.Populate(info);
			historyList.Add(item);
		}
	}

	public uint GetIncomeByDate(DateTime date)
	{
		foreach (HomeExchangeHistoryDayData history in historyList)
		{
			if (TimeUtility.IsSameDay(history.date, date))
			{
				return history.profit;
			}
		}
		return 0u;
	}

	public uint GetSettleNumByDate(DateTime date)
	{
		foreach (HomeExchangeHistoryDayData history in historyList)
		{
			if (TimeUtility.IsSameDay(history.date, date))
			{
				return history.settleNum;
			}
		}
		return 0u;
	}

	public uint GetExtraIncomeByDate(DateTime date)
	{
		foreach (HomeExchangeHistoryDayData history in historyList)
		{
			if (TimeUtility.IsSameDay(history.date, date))
			{
				return history.extraProfit;
			}
		}
		return 0u;
	}

	public List<HomeExchangeHistoryDayData> GetLastDaysHistory(int dayCount)
	{
		List<HomeExchangeHistoryDayData> list = new List<HomeExchangeHistoryDayData>();
		double now = TimeUtility.Now;
		int num = TDGameExtend.intVal(TDGameTable.GetData("DAILY_REFRESH_TIME")) * 3600;
		for (int num2 = dayCount; num2 >= 1; num2--)
		{
			DateTime date = TimeUtility.TimestampToDateTime(now - (double)(86400 * num2) - (double)num);
			uint incomeByDate = GetIncomeByDate(date);
			uint settleNumByDate = GetSettleNumByDate(date);
			uint extraIncomeByDate = GetExtraIncomeByDate(date);
			list.Add(new HomeExchangeHistoryDayData
			{
				date = date,
				profit = incomeByDate,
				settleNum = settleNumByDate,
				extraProfit = extraIncomeByDate
			});
		}
		return list;
	}
}
