using System;

namespace HttpProto;

[Serializable]
public class Proto_Shop_buyMonthCard : Proto_Base
{
	public ProtoData_MonthCard__buy DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/shop/monthly/card" + SessionVarify.Get(), in_strArgs);
	}
}
