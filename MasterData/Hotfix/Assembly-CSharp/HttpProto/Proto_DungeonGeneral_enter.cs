using System;

namespace HttpProto;

[Serializable]
public class Proto_DungeonGeneral_enter : Proto_Base
{
	public ProtoData_UseItem[] USE_ITEMLIST;

	public ProtoData_UseItem[] _USE_ITEMLIST => USE_ITEMLIST ?? new ProtoData_UseItem[0];

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/dungeon/general/enter" + SessionVarify.Get() + "/{0}", in_strArgs);
	}
}
