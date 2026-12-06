using System;

namespace HttpProto;

[Serializable]
public class Proto_Friend__Getlist : Proto_Base
{
	public Proto_Friend__GetlistData DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/friend/list" + SessionVarify.Get(), in_strArgs);
	}
}
