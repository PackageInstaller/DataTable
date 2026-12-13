using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public class CliqueChallengeSparringMatchInfo
{
	public int RacingRewardIndex { get; set; }

	public DateTime RacingPassTime { get; set; }

	public Dictionary<int, int> RacingFastPassInfo { get; private set; }

	public CliqueChallengeSparringMatchInfo()
	{
		RacingPassTime = DateTime.MinValue;
		RacingFastPassInfo = new Dictionary<int, int>();
	}

	public bool IsRacingPass()
	{
		return RacingPassTime != DateTime.MinValue;
	}
}
