using System;

namespace HttpProto;

[Serializable]
public class Proto_Avg_GetProcess : Proto_Base
{
	public ProtoData_Avg_Process DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/avg/get/info" + SessionVarify.Get(), in_strArgs);
	}
}
