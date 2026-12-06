using System;

namespace HttpProto;

[Serializable]
public class Proto_Room_getAll : Proto_Base
{
	public ProtoData_room[] ROOM_INFO_LIST;

	public ProtoData_room[] _ROOM_INFO_LIST => ROOM_INFO_LIST ?? new ProtoData_room[0];

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/room/pvp/getlist" + SessionVarify.Get(), in_strArgs);
	}
}
