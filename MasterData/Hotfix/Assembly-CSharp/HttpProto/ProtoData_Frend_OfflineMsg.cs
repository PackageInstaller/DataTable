using System;

namespace HttpProto;

[Serializable]
public class ProtoData_Frend_OfflineMsg
{
	public int Type;

	public string SrcUserName;

	public int SrcUserId;

	public string Content;

	public int CreateTime;
}
