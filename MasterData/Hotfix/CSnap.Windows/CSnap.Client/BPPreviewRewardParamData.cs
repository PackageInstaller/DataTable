using Model;

namespace CSnap.Client;

public class BPPreviewRewardParamData : ActivityParamData
{
	public BPPreviewRewardData RewardData;

	public BPPreviewRewardParamData(int actId, BPPreviewRewardData rewardData)
		: base(actId)
	{
		RewardData = rewardData;
	}
}
