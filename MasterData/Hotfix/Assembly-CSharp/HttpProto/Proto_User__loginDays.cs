using System;

namespace HttpProto;

[Serializable]
public class Proto_User__loginDays : Proto_Base
{
	public ProtoData_User__loginDay DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/login/days" + SessionVarify.Get(), in_strArgs);
	}
}
