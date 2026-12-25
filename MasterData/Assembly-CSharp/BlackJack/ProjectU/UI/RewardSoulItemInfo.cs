using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class RewardSoulItemInfo : SoulItemInfo, IRewardItem
{
	public RewardItemWithTagUIController.ERewardState m_rwdstate;

	public RewardItemWithTagUIController.ERewardState RwdState => m_rwdstate;

	public RewardSoulItemInfo()
	{
		m_rwdstate = RewardItemWithTagUIController.ERewardState.None;
	}

	public RewardSoulItemInfo(SoulItemInfo p1, RewardItemWithTagUIController.ERewardState p2)
		: base(p1.m_type, p1.m_itemId, p1.InstanceId, p1.Level)
	{
		m_rwdstate = p2;
	}
}
