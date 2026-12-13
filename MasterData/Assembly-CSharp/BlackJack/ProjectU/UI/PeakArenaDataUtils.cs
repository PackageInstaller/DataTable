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
		return GameStaticVar.gamePlayer._0024CAD();
	}

	public static int GetPeakArenaCurrentSeasonId()
	{
		return GameStaticVar.gamePlayer._0024xuD();
	}

	public static DateTime GetCurrServerTime()
	{
		return GameStaticVar.playerContext.GetCurrServerTime();
	}

	public static List<PeakArenaPlayOffMatchupInfo> GetPlayOffMatchupInfosByRound(int _1)
	{
		return GameStaticVar.gamePlayer._0024ZTd(_1);
	}

	public static ArenaKnockoutsMatchState GetMatchupInfoState(int _1)
	{
		return GameStaticVar.gamePlayer._0024aud(_1);
	}
}
