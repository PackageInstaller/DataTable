using System;

namespace HttpProto;

[Serializable]
public class Proto_User__chatUserSig : Proto_Base
{
	public string DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/chat/sig" + SessionVarify.Get(), in_strArgs);
	}
}
