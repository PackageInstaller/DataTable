using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class PeakArenaPlayOffMatchupInfo
{
	public int Round;

	public int MatchupId;

	public PeakArenaPlayOffPlayerInfo PlayerOnLeft;

	public PeakArenaPlayOffPlayerInfo PlayerOnRight;

	public string WinnerId;

	public List<PeakArenaPlayOffBattleInfo> BattleInfos = new List<PeakArenaPlayOffBattleInfo>();

	public int NextMatchupId;

	public int PrevLeftMatchupId;

	public int PrevRightMatchupId;
}
