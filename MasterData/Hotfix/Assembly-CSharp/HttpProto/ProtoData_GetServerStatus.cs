using System;

namespace HttpProto;

[Serializable]
public class ProtoData_GetServerStatus
{
	public ProtoData_ServerStatus[] dirList;

	public int logLevel;

	public string downloadUrl;

	public string callbackUrl;
}
