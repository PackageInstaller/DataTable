using System;

namespace HttpProto;

[Serializable]
public class Proto_Param_clearAll : Proto_Base
{
	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/bt/clear" + SessionVarify.Get(), in_strArgs);
	}
}
