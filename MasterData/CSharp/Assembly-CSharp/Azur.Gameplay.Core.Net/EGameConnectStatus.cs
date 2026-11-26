namespace Azur.Gameplay.Core.Net;

public enum EGameConnectStatus
{
	None = 2,
	InGame = 4,
	StartReconnect = 8,
	StartSimpleReconnect = 0x10,
	StartFullReconnect = 0x20,
	Reconnecting = 0x40,
	SimpleReconnected = 0x80,
	FullReconnected = 0x100,
	ReconnectFailure = 0x200
}
