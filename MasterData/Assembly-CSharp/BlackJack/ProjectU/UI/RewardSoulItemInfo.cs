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

	public RewardSoulItemInfo(SoulItemInfo _1, RewardItemWithTagUIController.ERewardState _1)
		: base(_1.m_type, _1.m_itemId, _1.InstanceId, _1.Level)
	{
		m_rwdstate = _1;
	}
}
