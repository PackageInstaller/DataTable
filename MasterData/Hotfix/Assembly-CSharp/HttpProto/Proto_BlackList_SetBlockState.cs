using System;

namespace HttpProto;

[Serializable]
public class Proto_BlackList_SetBlockState : Proto_Base
{
	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/chat/setchatblockstranger" + SessionVarify.Get() + "/{0}", in_strArgs);
	}
}
