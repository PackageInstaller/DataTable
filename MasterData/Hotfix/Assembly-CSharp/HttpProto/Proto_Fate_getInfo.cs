using System;

namespace HttpProto;

[Serializable]
public class Proto_Fate_getInfo : Proto_Base
{
	public ProtoData_Fate_info DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/fate/getinfo" + SessionVarify.Get(), in_strArgs);
	}
}
