using System;

namespace HttpProto;

[Serializable]
public class Proto_Param_getAll : Proto_Base
{
	public ProtoData_Param_all DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/bt/get" + SessionVarify.Get(), in_strArgs);
	}
}
