using System;

namespace HttpProto;

[Serializable]
public class Proto_Avg_GetReward : Proto_Base
{
	public ProtoData_Item[] DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/avg/reward" + SessionVarify.Get(), in_strArgs);
	}
}
