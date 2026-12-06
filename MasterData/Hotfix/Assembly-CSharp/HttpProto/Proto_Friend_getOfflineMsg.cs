using System;

namespace HttpProto;

[Serializable]
public class Proto_Friend_getOfflineMsg : Proto_Base
{
	public ProtoData_Frend_OfflineMsg[] LIST;

	public ProtoData_Frend_OfflineMsg[] _LIST => LIST ?? new ProtoData_Frend_OfflineMsg[0];

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/friend/offlinemsg" + SessionVarify.Get(), in_strArgs);
	}
}
