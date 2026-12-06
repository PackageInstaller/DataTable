using System;

namespace HttpProto;

[Serializable]
public class Proto_ActivityInfo : Proto_Base
{
	public ProtoData_ActivityInfoData DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/activity/info" + SessionVarify.Get(), in_strArgs);
	}
}
