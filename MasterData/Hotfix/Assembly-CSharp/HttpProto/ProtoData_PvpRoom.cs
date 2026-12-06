using System;

namespace HttpProto;

[Serializable]
public class ProtoData_PvpRoom
{
	public long roomId;

	public string roomAddr;

	public ProtoData_UserId[] userList;

	public ProtoData_UserId[] _userList => userList ?? new ProtoData_UserId[0];
}
