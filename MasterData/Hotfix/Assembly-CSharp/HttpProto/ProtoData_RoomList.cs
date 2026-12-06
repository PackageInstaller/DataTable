using System;

namespace HttpProto;

[Serializable]
public class ProtoData_RoomList
{
	public ProtoData_room[] roomlist;

	public ProtoData_room[] _roomlist => roomlist ?? new ProtoData_room[0];
}
