using System;

namespace HttpProto;

[Serializable]
public class ProtoData_Gate_serverInfo__room : Proto_Base
{
	public ProtoData_Gate_serverInfo__room_line[] lineList;

	public ProtoData_Gate_serverInfo__room_server[] serverList;

	public int maxLinePlayerCount;

	public ProtoData_Gate_serverInfo__room_line[] _lineList => lineList ?? new ProtoData_Gate_serverInfo__room_line[0];

	public ProtoData_Gate_serverInfo__room_server[] _serverList => serverList ?? new ProtoData_Gate_serverInfo__room_server[0];
}
