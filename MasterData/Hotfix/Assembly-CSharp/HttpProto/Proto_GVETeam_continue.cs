using System;

namespace HttpProto;

[Serializable]
public class Proto_GVETeam_continue : Proto_Base
{
	public ProtoData_GVETeam_continue TEAM_CONTINUE;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/pvp/teamContinue" + SessionVarify.Get(), in_strArgs);
	}
}
