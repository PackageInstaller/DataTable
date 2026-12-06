using System;

namespace HttpProto;

[Serializable]
public class Proto_Player_getSelfInfo : Proto_Base
{
	private delegate void delegateCreateForm();

	public ProtoData_Player_SelfInfo DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/player/get/info" + SessionVarify.Get(), in_strArgs);
	}
}
