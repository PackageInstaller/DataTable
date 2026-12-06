using System;

namespace HttpProto;

[Serializable]
public class Proto_Pay__produce : Proto_Base
{
	public ProtoData_Pay__produce DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/shop/currency/product" + SessionVarify.Get(), in_strArgs);
	}
}
