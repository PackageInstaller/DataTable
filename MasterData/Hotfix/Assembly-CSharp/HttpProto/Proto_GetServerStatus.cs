using System;

namespace HttpProto;

[Serializable]
public class Proto_GetServerStatus : Proto_Base
{
	public ProtoData_GetServerStatus DATA;

	public ProtoData_ServerStatus[] ServerList
	{
		get
		{
			if (DATA != null && DATA.dirList != null && DATA.dirList.Length != 0)
			{
				return DATA.dirList;
			}
			return new ProtoData_ServerStatus[0];
		}
	}

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/get/servers?c={0}&v={1}&device={2}&channel={3}&pchannel={4}&os={5}", in_strArgs);
	}
}
