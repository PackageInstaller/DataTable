using System;

namespace HttpProto;

[Serializable]
public class ProtoData_Gate_serverInfo__room_line : Proto_Base
{
	public int lineNo;

	public int serverID;

	public int playerCount;
}
