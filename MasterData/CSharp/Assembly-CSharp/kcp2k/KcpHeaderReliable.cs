namespace kcp2k;

public enum KcpHeaderReliable : byte
{
	Hello = 1,
	Ping = 2,
	Pong = 4,
	Data = 3
}
