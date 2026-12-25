using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public static class PeakArenaDataUtils
{
	public static void Init()
	{
	}

	public static PeakArenaSeasonInfo GetPeakArenaSeasonInfo()
	{
		return GameStaticVar.gamePlayer._0024dGD();
	}

	public static int GetPeakArenaCurrentSeasonId()
	{
		return GameStaticVar.gamePlayer._0024QAe();
	}

	public static DateTime GetCurrServerTime()
	{
		return GameStaticVar.playerContext.GetCurrServerTime();
	}

	public static List<PeakArenaPlayOffMatchupInfo> GetPlayOffMatchupInfosByRound(int p1)
	{
		return GameStaticVar.gamePlayer._0024LZd(p1);
	}

	public static ArenaKnockoutsMatchState GetMatchupInfoState(int p1)
	{
		return GameStaticVar.gamePlayer._0024mZd(p1);
	}
}
