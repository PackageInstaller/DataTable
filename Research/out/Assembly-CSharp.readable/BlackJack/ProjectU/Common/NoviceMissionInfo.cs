using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class NoviceMissionInfo
{
	public int m_groupId;

	public int m_noviceScore;

	public Dictionary<int, bool> m_rewardStatus = new Dictionary<int, bool>();

	public HashSet<int> m_extraRewards = new HashSet<int>();
}
