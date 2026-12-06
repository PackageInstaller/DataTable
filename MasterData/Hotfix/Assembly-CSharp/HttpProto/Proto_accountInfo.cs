using System;

namespace HttpProto;

[Serializable]
public class Proto_accountInfo : Proto_Base
{
	public ProtoData_accountInfo DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/get" + SessionVarify.Get(), in_strArgs);
	}
}
