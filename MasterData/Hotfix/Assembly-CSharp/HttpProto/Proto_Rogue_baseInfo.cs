using System;

namespace HttpProto;

[Serializable]
public class Proto_Rogue_baseInfo : Proto_Base
{
	public ProtoData_Rogue_baseInfo DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/rogue/get" + SessionVarify.Get(), in_strArgs);
	}
}
