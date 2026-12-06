using System;

namespace HttpProto;

[Serializable]
public class Proto_deleteAccount : Proto_Base
{
	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/del" + SessionVarify.Get(), in_strArgs);
	}
}
