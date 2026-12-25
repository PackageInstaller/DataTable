using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SecretsDailyCopyInfo
{
	public SecretsCopyType m_copyType;

	public List<int> m_completedSections = new List<int>();

	public int m_dailyRewardTimes;

	public int m_dailyRewardTimesNeverExpires;

	public int m_dailyChallengeTimes;

	public ArrestWarrantInfo m_arrestWarrantInfo;
}
