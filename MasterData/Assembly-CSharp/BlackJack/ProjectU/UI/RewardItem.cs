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

	public RewardItem(BagItem p1, RewardItemWithTagUIController.ERewardState p2)
		: base(p1.m_type, p1.m_itemId, p1.m_count)
	{
		m_rwdstate = p2;
	}
}
