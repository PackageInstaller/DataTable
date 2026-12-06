using System;

namespace HttpProto;

[Serializable]
public class Proto_pvp_start : Proto_Base
{
	public ProtoData_GameScene DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/room/pvp/ready" + SessionVarify.Get() + "/{0}", in_strArgs);
	}
}
