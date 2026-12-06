using System;

namespace HttpProto;

[Serializable]
public class Proto_Package__unlock : Proto_Base
{
	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/item/unlock" + SessionVarify.Get() + "/{0}", in_strArgs);
	}
}
