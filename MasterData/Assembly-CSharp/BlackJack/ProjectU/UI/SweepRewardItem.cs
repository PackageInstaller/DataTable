using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SweepRewardItem
{
	public BagItem RewardBagItem { get; private set; }

	public RewardItemWithTagUIController.ERewardState RewardState { get; private set; }

	public bool HighlightCount { get; private set; }

	public SweepRewardItem(BagItem _1, RewardItemWithTagUIController.ERewardState _1 = RewardItemWithTagUIController.ERewardState.None, bool _1 = false)
	{
		RewardBagItem = _1;
		RewardState = _1;
		HighlightCount = _1;
	}
}
