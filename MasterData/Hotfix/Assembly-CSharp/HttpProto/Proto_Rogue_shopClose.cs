using System;

namespace HttpProto;

[Serializable]
public class Proto_Rogue_shopClose : Proto_Base
{
	public ProtoData_Rogue_shopClose DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/rogue/shop/close" + SessionVarify.Get(), in_strArgs);
	}
}
