using System;

namespace HttpProto;

[Serializable]
public class Proto_PayInfo : Proto_Base
{
	public ProtoData_PayInfo DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/pay/info" + SessionVarify.Get(), in_strArgs);
	}
}
