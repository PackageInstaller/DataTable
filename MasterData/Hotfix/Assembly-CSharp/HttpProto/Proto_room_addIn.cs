using System;

namespace HttpProto;

[Serializable]
public class Proto_room_addIn : Proto_Base
{
	public ProtoData_roomData DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/room/pvp/addIn" + SessionVarify.Get() + "/{0}", in_strArgs);
	}
}
