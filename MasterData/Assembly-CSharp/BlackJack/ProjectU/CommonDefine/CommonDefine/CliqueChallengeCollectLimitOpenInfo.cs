using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public class CliqueChallengeCollectLimitOpenInfo
{
	public CliqueChallengeCliqueType CliqueType { get; private set; }

	public DateTime StartDate { get; private set; }

	public DateTime EndDate { get; set; }

	public int Source { get; set; }

	public CliqueChallengeCollectLimitOpenInfo(CliqueChallengeCliqueType _1, DateTime _1, DateTime _1, int _1)
	{
		CliqueType = _1;
		StartDate = _1;
		EndDate = _1;
		Source = _1;
	}

	public bool IsValid(DateTime _1)
	{
		if (_1 >= StartDate)
		{
			return _1 <= EndDate;
		}
		return false;
	}
}
