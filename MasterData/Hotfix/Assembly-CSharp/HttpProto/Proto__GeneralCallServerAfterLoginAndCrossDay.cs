using System;

namespace HttpProto;

[Serializable]
public class Proto__GeneralCallServerAfterLoginAndCrossDay : Proto_Base
{
	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/login/after" + SessionVarify.Get(), in_strArgs);
	}
}
