using System.Collections.Generic;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public class CliqueChallengeSMatchChallengeInfo
{
	public Dictionary<int, int> ChallengeRewards { get; private set; }

	public CliqueChallengeSMatchChallengeInfo()
	{
		ChallengeRewards = new Dictionary<int, int>();
	}
}
