using System;

namespace HttpProto;

[Serializable]
public class Proto_Shop_getAll : Proto_Base
{
	public Proto_Shop_HistoryListData DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/shop/list" + SessionVarify.Get(), in_strArgs);
	}
}
