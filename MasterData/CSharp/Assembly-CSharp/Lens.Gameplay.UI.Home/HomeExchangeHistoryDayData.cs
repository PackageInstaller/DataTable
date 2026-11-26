using System;
using Azur.Gameplay.Core.Misc;
using Protocal.Cs;

namespace Lens.Gameplay.UI.Home;

public struct HomeExchangeHistoryDayData
{
	public uint profit;

	public DateTime date;

	public uint settleNum;

	public uint extraProfit;

	public void Populate(HistoryReportBase sData)
	{
		profit = sData.profit;
		settleNum = sData.settleNum;
		extraProfit = sData.extraNum;
		date = TimeUtility.TimestampToDateTime(sData.historyTime);
	}
}
