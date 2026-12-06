using System;

namespace HttpProto;

[Serializable]
public class Proto_Player_setDailySignExtra_normal : Proto_Base
{
	public ProtoData_DailySignExtra_normal DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/player/sign/extra/normal" + SessionVarify.Get(), in_strArgs);
	}
}
