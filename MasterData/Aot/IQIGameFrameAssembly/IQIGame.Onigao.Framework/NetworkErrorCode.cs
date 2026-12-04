namespace IQIGame.Onigao.Framework;

public enum NetworkErrorCode
{
	Unknown,
	AddressFamilyError,
	SocketError,
	SerializeError,
	DeserializePacketHeaderError,
	DeserializePacketError,
	ConnectError,
	SendError,
	ReceiveError
}
