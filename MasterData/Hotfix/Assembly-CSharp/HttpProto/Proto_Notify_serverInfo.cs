using System;

namespace HttpProto;

[Serializable]
public class Proto_Notify_serverInfo : Proto_Base
{
	public Proto_RoomInfo ROOM_INFO;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/notify/getroominfo" + SessionVarify.Get(), in_strArgs);
	}
}
