using System;

namespace HttpProto;

[Serializable]
public class ProtoData_Mail_Data
{
	public int total;

	public int limit;

	public ProtoData_Mail_BaseInfo[] list;

	public ProtoData_Mail_BaseInfo[] _list => list ?? new ProtoData_Mail_BaseInfo[0];
}
