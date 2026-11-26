using Lens.Gameplay.UI;
using Protocal.Cs;

namespace Azur.Gameplay.UI;

public class AbbysStarRewardData : IStoreData<AbyssStarRewardNode>
{
	public uint starNum;

	public bool hasReward;

	public void Populate(AbyssStarRewardNode data)
	{
		if (data != null)
		{
			starNum = data.stageNum;
			hasReward = data.rewardFlag;
		}
	}
}
