using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SweepRewardItem
{
	public BagItem RewardBagItem { get; private set; }

	public RewardItemWithTagUIController.ERewardState RewardState { get; private set; }

	public bool HighlightCount { get; private set; }

	public SweepRewardItem(BagItem p1, RewardItemWithTagUIController.ERewardState p2 = RewardItemWithTagUIController.ERewardState.None, bool p3 = false)
	{
		RewardBagItem = p1;
		RewardState = p2;
		HighlightCount = p3;
	}
}
