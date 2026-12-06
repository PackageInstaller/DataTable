using System;

namespace HttpProto;

[Serializable]
public class ProtoData_Gate_serverInfo__room_server : Proto_Base
{
	public int serverID;

	public string ipAddr;

	public int port;
}
