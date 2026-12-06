using System;

namespace HttpProto;

[Serializable]
public class Proto_Team_getAll : Proto_Base
{
	public ProtoData_TeamList DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/team/getTeamList" + SessionVarify.Get(), in_strArgs);
	}
}
