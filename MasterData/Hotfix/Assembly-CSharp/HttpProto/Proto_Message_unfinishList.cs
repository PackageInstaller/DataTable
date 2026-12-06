using System;

namespace HttpProto;

[Serializable]
public class Proto_Message_unfinishList : Proto_Base
{
	public ProtoData_Message_unfinish DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/chara/sms/list" + SessionVarify.Get(), in_strArgs);
	}
}
