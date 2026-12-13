using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class RewardItem : BagItem, IRewardItem
{
	public RewardItemWithTagUIController.ERewardState m_rwdstate;

	public RewardItemWithTagUIController.ERewardState RwdState => m_rwdstate;

	public RewardItem()
	{
		m_rwdstate = RewardItemWithTagUIController.ERewardState.None;
	}

	public RewardItem(BagItem _1, RewardItemWithTagUIController.ERewardState _1)
		: base(_1.m_type, _1.m_itemId, _1.m_count)
	{
		m_rwdstate = _1;
	}
}
