using CSnap.Core;

namespace CustomGamePlay;

public class StoreSingleRefreshS2CReliableMsg : BaseReliableMsg
{
	public int goodsIndex;

	public GoodsInfo goodsInfo;

	public bool isPreorder;

	public int preorderSlotIdx;

	public int remainBdBuyTimes;

	public override void OnReset()
	{
		goodsIndex = 0;
		goodsInfo = default;
		isPreorder = false;
		preorderSlotIdx = 0;
		remainBdBuyTimes = 0;
	}
}
