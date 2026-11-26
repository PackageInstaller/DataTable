using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Protocal.Cs;

namespace Lens.Gameplay.UI.Home;

public class HomeExchangeOrderBoardData
{
	public bool IsValid;

	public uint startTime;

	public uint endTime;

	public uint refreshTimes;

	public List<HomeExchangeOrderData> orderList = new List<HomeExchangeOrderData>();

	public double lastUpdateTime;

	public bool NeedReqData => !ShouldSkipReqOrderBoard();

	public bool ShouldSkipReqOrderBoard()
	{
		if (IsValid && endTime != 0)
		{
			return TimeUtility.NowServer < (double)endTime;
		}
		return false;
	}

	public void Populate(ExchangeOrderBoard sData)
	{
		if (sData == null)
		{
			return;
		}
		lastUpdateTime = TimeUtility.Now;
		IsValid = true;
		startTime = sData.startTime;
		endTime = sData.endTime;
		refreshTimes = sData.refreshTimes;
		orderList.Clear();
		if (sData.orderGuids == null)
		{
			return;
		}
		foreach (OrderBase orderGuid in sData.orderGuids)
		{
			HomeExchangeOrderData item = default;
			item.Populate(orderGuid);
			orderList.Add(item);
		}
	}
}
