using System;

namespace HttpProto;

[Serializable]
public class Proto_Rogue_challengeStart : Proto_Base
{
	public ProtoData_Rogue_challengeStart DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/rogue/new" + SessionVarify.Get() + "/{0}/{1}", in_strArgs);
	}
}
