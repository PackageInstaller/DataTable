using System;

namespace HttpProto;

[Serializable]
public class Proto_Player_setDailySign : Proto_Base
{
	public ProtoData_DailySign__sign DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/player/sign/in" + SessionVarify.Get(), in_strArgs);
	}
}
