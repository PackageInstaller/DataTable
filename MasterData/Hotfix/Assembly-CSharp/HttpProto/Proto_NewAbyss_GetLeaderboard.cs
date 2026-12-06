using System;

namespace HttpProto;

[Serializable]
public class Proto_NewAbyss_GetLeaderboard : Proto_Base
{
	public ProtoData_NewAbyss_Leaderboard DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/newAbyss/leaderboard" + SessionVarify.Get(), in_strArgs);
	}
}
