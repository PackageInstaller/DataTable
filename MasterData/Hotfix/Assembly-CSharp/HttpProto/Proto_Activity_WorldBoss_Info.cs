using System;

namespace HttpProto;

[Serializable]
public class Proto_Activity_WorldBoss_Info : Proto_Base
{
	public ProtoData_WorldBoss_RoomInfo ROOM_INFO;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/room/worldboss/getinfo" + SessionVarify.Get() + "/{0}", in_strArgs);
	}
}
