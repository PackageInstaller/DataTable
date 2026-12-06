using System;

namespace HttpProto;

[Serializable]
public class Proto_pvp_reqFrame : Proto_Base
{
	public ProtoData_framePack DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/room/pvp/get/frames" + SessionVarify.Get() + "/{0}/{1}/{2}/{3}", in_strArgs);
	}
}
