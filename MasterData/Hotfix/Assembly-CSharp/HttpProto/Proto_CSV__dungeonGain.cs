using System;

namespace HttpProto;

[Serializable]
public class Proto_CSV__dungeonGain : Proto_Base
{
	public ProtoData_CSV__dungeonGain DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/config/check" + SessionVarify.Get() + "/{0}/{1}", in_strArgs);
	}
}
