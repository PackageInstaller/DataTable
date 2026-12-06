using System;

namespace HttpProto;

[Serializable]
public class Proto_Proto_Package_getItem : Proto_Base
{
	public ProtoData_Item ITEM_DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/item/getcitem" + SessionVarify.Get() + "/{0}", in_strArgs);
	}
}
