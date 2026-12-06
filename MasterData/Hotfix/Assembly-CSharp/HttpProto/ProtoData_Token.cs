using System;

namespace HttpProto;

[Serializable]
public class ProtoData_Token
{
	public string session_id;

	public string access_token;

	public ProtoData_TokenRetry retry;
}
