using System;

namespace HttpProto;

[Serializable]
public class Proto_Shop_buy : Proto_Base
{
	public Protodata_buyPropsReturn DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/shop/purchase" + SessionVarify.Get() + "/{0}/{1}", in_strArgs);
	}
}
