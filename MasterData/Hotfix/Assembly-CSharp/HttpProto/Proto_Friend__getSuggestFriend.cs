using System;

namespace HttpProto;

[Serializable]
public class Proto_Friend__getSuggestFriend : Proto_Base
{
	public ProtoData_Friend__brief[] DATA;

	public ProtoData_Friend__brief[] _LIST => DATA ?? new ProtoData_Friend__brief[0];

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/friend/recommend" + SessionVarify.Get(), in_strArgs);
	}
}
