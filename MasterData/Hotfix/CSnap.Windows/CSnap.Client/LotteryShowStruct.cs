namespace CSnap.Client;

public struct LotteryShowStruct(bool isparent, int collectid, int lotteryid)
{
	public bool isParent = isparent;

	public int LotteryCollectRewardID = collectid;

	public int LotteryID = lotteryid;
}
