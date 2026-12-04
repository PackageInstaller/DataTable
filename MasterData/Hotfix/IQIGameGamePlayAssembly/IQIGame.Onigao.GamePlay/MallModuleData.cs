using System.Collections.Generic;

namespace IQIGame.Onigao.GamePlay;

public class MallModuleData
{
	public Dictionary<int, int> mallBuyCountRecords { get; private set; }

	public Dictionary<int, int> mallStartSellTime { get; private set; }

	public Dictionary<int, int> payCount { get; private set; }

	public Dictionary<int, int> monthCard { get; private set; }

	public MallModuleData(Dictionary<int, int> mallBuyCountRecords, Dictionary<int, int> mallStartSellTime, Dictionary<int, int> payCount, Dictionary<int, int> monthCard)
	{
		this.mallBuyCountRecords = mallBuyCountRecords;
		this.mallStartSellTime = mallStartSellTime;
		this.monthCard = monthCard;
		this.payCount = payCount;
	}

	public void RefreshMallBuyCountRecords(Dictionary<int, int> mallBuyCountRecords)
	{
		this.mallBuyCountRecords = mallBuyCountRecords;
	}

	public void RefreshMallStartSellTime(Dictionary<int, int> mallStartSellTime)
	{
		this.mallStartSellTime = mallStartSellTime;
	}

	public void RefreshMonthCard(Dictionary<int, int> monthCard)
	{
		this.monthCard = monthCard;
	}

	public void RefreshPayCount(Dictionary<int, int> payCount)
	{
		this.payCount = payCount;
	}
}
