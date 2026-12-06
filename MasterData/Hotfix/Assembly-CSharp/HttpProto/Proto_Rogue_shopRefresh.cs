using System;

namespace HttpProto;

[Serializable]
public class Proto_Rogue_shopRefresh : Proto_Base
{
	public ProtoData_Rogue_shopRefresh DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/rogue/shop/refresh" + SessionVarify.Get(), in_strArgs);
	}
}
