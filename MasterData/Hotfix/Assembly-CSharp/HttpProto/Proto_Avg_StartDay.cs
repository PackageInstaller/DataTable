using System;

namespace HttpProto;

[Serializable]
public class Proto_Avg_StartDay : Proto_Base
{
	public ProtoData_Avg_Event DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/avg/new/day" + SessionVarify.Get(), in_strArgs);
	}
}
