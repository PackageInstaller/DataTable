using System;

namespace HttpProto;

[Serializable]
public class Proto_Package_getAll : Proto_Base
{
	public ProtoData_Item[] DATA;

	public ProtoData_Item[] _ITEM_LIST => DATA ?? new ProtoData_Item[0];

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/item/list" + SessionVarify.Get(), in_strArgs);
	}
}
