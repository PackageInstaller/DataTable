using System;

namespace HttpProto;

[Serializable]
public class Proto_Skin__set : Proto_Base
{
	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/skin/set" + SessionVarify.Get() + "/{0}/{1}/{2}", in_strArgs);
	}
}
