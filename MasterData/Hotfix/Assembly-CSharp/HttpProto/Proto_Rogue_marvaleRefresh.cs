using System;

namespace HttpProto;

[Serializable]
public class Proto_Rogue_marvaleRefresh : Proto_Base
{
	public ProtoData_Rogue_marvaleRefresh DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/rogue/plugin/refresh" + SessionVarify.Get(), in_strArgs);
	}
}
