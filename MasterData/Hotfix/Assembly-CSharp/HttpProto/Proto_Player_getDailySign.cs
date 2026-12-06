using System;

namespace HttpProto;

[Serializable]
public class Proto_Player_getDailySign : Proto_Base
{
	public ProtoData_DailySign__info DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/player/sign/info" + SessionVarify.Get(), in_strArgs);
	}
}
