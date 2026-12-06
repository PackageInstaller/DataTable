using System;

namespace HttpProto;

[Serializable]
public class Proto_Shop_PayList : Proto_Base
{
	public ProtoData_Pay[] CURRENCY_PRODUCT_LIST;

	public int[] PAY_LIST;

	public ProtoData_Pay[] _CURRENCY_PRODUCT_LIST => CURRENCY_PRODUCT_LIST ?? new ProtoData_Pay[0];

	public int[] _PAY_LIST => PAY_LIST ?? new int[0];

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/shop/currency/product" + SessionVarify.Get() + "/{0}", in_strArgs);
	}
}
