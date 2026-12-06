using System;

namespace HttpProto;

[Serializable]
public class Proto_shareReward : Proto_Base
{
	public static string GetUrl(params object[] in_strArgs)
	{
		string text = "/user/share" + SessionVarify.Get() + "/{0}";
		Debug.LogError("share debug3: " + text);
		return string.Format(text, in_strArgs);
	}
}
