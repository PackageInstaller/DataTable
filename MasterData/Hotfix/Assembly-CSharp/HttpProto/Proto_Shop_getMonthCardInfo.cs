using System;

namespace HttpProto;

[Serializable]
public class Proto_Shop_getMonthCardInfo : Proto_Base
{
	public ProtoData_MonthCard__info DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/shop/monthly/card/info" + SessionVarify.Get(), in_strArgs);
	}
}
