using System;

namespace HttpProto;

[Serializable]
public class Proto_room_Create : Proto_Base
{
	public ProtoData_GameScene DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/room/pvp/create" + SessionVarify.Get(), in_strArgs);
	}
}
