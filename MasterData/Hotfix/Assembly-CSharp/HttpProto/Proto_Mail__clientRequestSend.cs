using System;

namespace HttpProto;

[Serializable]
public class Proto_Mail__clientRequestSend : Proto_Base
{
	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/mail/send" + SessionVarify.Get() + "/{0}", in_strArgs);
	}
}
