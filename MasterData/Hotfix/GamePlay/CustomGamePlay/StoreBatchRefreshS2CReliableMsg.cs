using CSnap.Core;

namespace CustomGamePlay;

public class StoreBatchRefreshS2CReliableMsg : BaseReliableMsg
{
	public int curRefreshTimes;

	public int refresh_times;

	public uint refresh_addFrame;

	public int remainRoleBdBuyTimes;

	public VersionList<GoodsInfo> roleBDGoodsList = new VersionList<GoodsInfo>();

	public int remainNormalBdBuyTimes;

	public VersionList<GoodsInfo> normalBDGoodsList = new VersionList<GoodsInfo>();

	public InGameGoodsType preorderType;

	public int preorderIdx;

	public int preorderSlotIdx;

	public override void OnReset()
	{
		curRefreshTimes = 0;
		refresh_times = 0;
		refresh_addFrame = 0u;
		remainRoleBdBuyTimes = 0;
		remainNormalBdBuyTimes = 0;
		roleBDGoodsList.Clear();
		normalBDGoodsList.Clear();
		preorderType = InGameGoodsType.None;
		preorderIdx = 0;
		preorderSlotIdx = 0;
	}
}
