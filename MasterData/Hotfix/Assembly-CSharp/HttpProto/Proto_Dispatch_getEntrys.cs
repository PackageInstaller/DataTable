using System;

namespace HttpProto;

[Serializable]
public class Proto_Dispatch_getEntrys : Proto_Base
{
	public ProtoData_Dispatch_data DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/dispatch/info" + SessionVarify.Get(), in_strArgs);
	}
}
