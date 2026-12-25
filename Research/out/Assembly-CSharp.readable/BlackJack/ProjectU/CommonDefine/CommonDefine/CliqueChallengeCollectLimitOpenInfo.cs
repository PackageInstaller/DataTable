using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public class CliqueChallengeCollectLimitOpenInfo
{
	public CliqueChallengeCliqueType CliqueType { get; private set; }

	public DateTime StartDate { get; private set; }

	public DateTime EndDate { get; set; }

	public int Source { get; set; }

	public CliqueChallengeCollectLimitOpenInfo(CliqueChallengeCliqueType p1, DateTime p2, DateTime p3, int p4)
	{
		CliqueType = p1;
		StartDate = p2;
		EndDate = p3;
		Source = p4;
	}

	public bool IsValid(DateTime p1)
	{
		if (p1 >= StartDate)
		{
			return p1 <= EndDate;
		}
		return false;
	}
}
