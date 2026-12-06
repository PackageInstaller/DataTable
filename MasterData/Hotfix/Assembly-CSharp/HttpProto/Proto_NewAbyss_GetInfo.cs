using System;

namespace HttpProto;

[Serializable]
public class Proto_NewAbyss_GetInfo : Proto_Base
{
	public ProtoData_NewAbyss_Info DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/newAbyss/info" + SessionVarify.Get(), in_strArgs);
	}
}
