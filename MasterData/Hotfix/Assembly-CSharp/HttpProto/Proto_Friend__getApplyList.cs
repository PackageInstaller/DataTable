using System;

namespace HttpProto;

[Serializable]
public class Proto_Friend__getApplyList : Proto_Base
{
	public ProtoData_Friend__brief[] DATA;

	public ProtoData_Friend__brief[] _APPLY_LIST => DATA ?? new ProtoData_Friend__brief[0];

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/friend/applylist" + SessionVarify.Get(), in_strArgs);
	}
}
