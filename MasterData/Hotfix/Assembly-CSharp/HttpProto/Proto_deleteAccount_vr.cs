using System;

namespace HttpProto;

[Serializable]
public class Proto_deleteAccount_vr : Proto_Base
{
	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/delete" + SessionVarify.Get(), in_strArgs);
	}
}
