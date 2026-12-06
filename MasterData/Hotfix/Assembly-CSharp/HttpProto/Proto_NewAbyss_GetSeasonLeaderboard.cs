using System;

namespace HttpProto;

[Serializable]
public class Proto_NewAbyss_GetSeasonLeaderboard : Proto_Base
{
	public ProtoData_NewAbyss_Leaderboard DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/newAbyss/leaderboard/lastSeason" + SessionVarify.Get(), in_strArgs);
	}
}
