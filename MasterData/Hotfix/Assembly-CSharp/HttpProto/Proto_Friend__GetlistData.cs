using System;

namespace HttpProto;

[Serializable]
public class Proto_Friend__GetlistData
{
	public int received_count;

	public ProtoData_Friend__brief[] list;

	public ProtoData_Friend__brief[] _FRIEND_LIST => list ?? new ProtoData_Friend__brief[0];
}
