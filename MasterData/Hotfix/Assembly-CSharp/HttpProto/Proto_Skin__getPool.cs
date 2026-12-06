using System;

namespace HttpProto;

[Serializable]
public class Proto_Skin__getPool : Proto_Base
{
	public int[] DATA;

	public int[] _DATA => DATA ?? new int[0];

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/skin/list" + SessionVarify.Get(), in_strArgs);
	}
}
