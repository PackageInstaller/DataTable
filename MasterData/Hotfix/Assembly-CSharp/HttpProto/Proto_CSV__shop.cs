using System;

namespace HttpProto;

[Serializable]
public class Proto_CSV__shop : Proto_Base
{
	public ProtoData_CSV__shop DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/config/check" + SessionVarify.Get() + "/{0}/{1}", in_strArgs);
	}
}
