using ProtoBuf;

namespace Azur.Gameplay.Core.Net;

public struct ProtoReplay
{
	public ushort protoId;

	public uint playerId;

	public uint seqNo;

	public bool isReceive;

	public ushort errorCode;

	public IExtensible proto;

	public byte[] bytes;

	public int repeatCount;
}
