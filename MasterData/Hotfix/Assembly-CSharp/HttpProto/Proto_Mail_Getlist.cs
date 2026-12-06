using System;

namespace HttpProto;

[Serializable]
public class Proto_Mail_Getlist : Proto_Base
{
	public ProtoData_Mail_Data DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/mail/list" + SessionVarify.Get(), in_strArgs);
	}
}
