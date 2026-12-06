using System;

namespace HttpProto;

[Serializable]
public class Proto_Activity_PayExtInfo : Proto_Base
{
	public ProtoData_activityPayInfo[] DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/activity/pay/info" + SessionVarify.Get(), in_strArgs);
	}
}
