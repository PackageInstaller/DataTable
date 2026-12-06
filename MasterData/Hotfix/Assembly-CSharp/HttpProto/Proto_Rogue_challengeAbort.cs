using System;

namespace HttpProto;

[Serializable]
public class Proto_Rogue_challengeAbort : Proto_Base
{
	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/rogue/end" + SessionVarify.Get(), in_strArgs);
	}
}
