using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class PeakArenaGlobalSeasonInfo
{
	public int Season;

	public List<PeakArenaPlayOffMatchupInfo> MatchupInfos = new List<PeakArenaPlayOffMatchupInfo>();

	public DateTime SeasonEndTime = DateTime.MinValue;
}
