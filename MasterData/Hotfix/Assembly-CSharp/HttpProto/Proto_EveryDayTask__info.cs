using System;

namespace HttpProto;

[Serializable]
public class Proto_EveryDayTask__info : Proto_Base
{
	public ProtoData_EveryDayTask__info DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/task/ext/info" + SessionVarify.Get(), in_strArgs);
	}
}
