using System;

namespace HttpProto;

[Serializable]
public class Proto_Gate_serverInfo : Proto_Base
{
	public ProtoData_Gate_serverInfo__room ROOM_INFO;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/gate/get" + SessionVarify.Get(), in_strArgs);
	}
}
