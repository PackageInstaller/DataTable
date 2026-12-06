using System;

namespace HttpProto;

[Serializable]
public class Proto_Dungeon_respawn : Proto_Base
{
	public ProtoData_UseItem[] USE_ITEMLIST;

	public ProtoData_UseItem[] _USE_ITEMLIST => USE_ITEMLIST ?? new ProtoData_UseItem[0];

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/dungeon/respawn" + SessionVarify.Get(), in_strArgs);
	}
}
