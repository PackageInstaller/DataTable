using System;

namespace HttpProto;

[Serializable]
public class Proto_GVETeam_getRecentPlayerList : Proto_Base
{
	public ProtoData_GVETeam_recentPlayer[] DATA;

	public ProtoData_GVETeam_recentPlayer[] _DATA => DATA ?? new ProtoData_GVETeam_recentPlayer[0];

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/pvp/getTeamPlayList" + SessionVarify.Get(), in_strArgs);
	}
}
