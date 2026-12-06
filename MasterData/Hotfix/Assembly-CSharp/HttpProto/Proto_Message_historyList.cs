using System;

namespace HttpProto;

[Serializable]
public class Proto_Message_historyList : Proto_Base
{
	public ProtoData_Message_progress[] DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/chara/sms/history" + SessionVarify.Get(), in_strArgs);
	}
}
