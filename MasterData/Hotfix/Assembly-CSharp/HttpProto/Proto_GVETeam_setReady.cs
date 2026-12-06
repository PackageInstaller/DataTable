using System;

namespace HttpProto;

[Serializable]
public class Proto_GVETeam_setReady : Proto_Base
{
	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/pvp/teamReady" + SessionVarify.Get(), in_strArgs);
	}
}
