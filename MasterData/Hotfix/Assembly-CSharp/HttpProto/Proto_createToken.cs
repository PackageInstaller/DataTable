using System;

namespace HttpProto;

[Serializable]
public class Proto_createToken : Proto_Base
{
	public ProtoData_Token ACCESS_TOKEN_DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/accessToken/create" + SessionVarify.Get(), in_strArgs);
	}
}
