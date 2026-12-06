using System;

namespace HttpProto;

[Serializable]
public class Proto_Gacha__getPoolList : Proto_Base
{
	public ProtoData_Gacha__poolInfo DATA;

	public ProtoData_Gacha__poolInfo _DATA => DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/gacha/list" + SessionVarify.Get(), in_strArgs);
	}
}
