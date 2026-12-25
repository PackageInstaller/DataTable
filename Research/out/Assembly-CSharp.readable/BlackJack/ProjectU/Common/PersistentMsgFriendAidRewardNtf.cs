namespace BlackJack.ProjectU.Common;

public class PersistentMsgFriendAidRewardNtf : PersistentMsgBase
{
	public int m_reputation;

	public PersistentMsgFriendAidRewardNtf()
	{
		m_type = PersistentMsgType.FriendAidReward;
	}
}
