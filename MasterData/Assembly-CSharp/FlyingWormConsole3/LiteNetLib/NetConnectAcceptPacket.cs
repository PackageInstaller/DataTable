using System;
using FlyingWormConsole3.LiteNetLib.Utils;

namespace FlyingWormConsole3.LiteNetLib;

internal sealed class NetConnectAcceptPacket
{
	public const int Size = 11;

	public readonly long ConnectionId;

	public readonly byte ConnectionNumber;

	public readonly bool IsReusedPeer;

	private NetConnectAcceptPacket(long _1, byte _1, bool _1)
	{
		ConnectionId = _1;
		ConnectionNumber = _1;
		IsReusedPeer = _1;
	}

	public static NetConnectAcceptPacket FromData(NetPacket _1)
	{
		if (_1.Size > 11)
		{
			return null;
		}
		long num = BitConverter.ToInt64(_1.RawData, 1);
		byte b = _1.RawData[9];
		if (b >= 4)
		{
			return null;
		}
		byte b2 = _1.RawData[10];
		if (b2 > 1)
		{
			return null;
		}
		return new NetConnectAcceptPacket(num, b, b2 == 1);
	}

	public static NetPacket Make(long _1, byte _1, bool _1)
	{
		NetPacket netPacket = new NetPacket(PacketProperty.ConnectAccept, 0);
		FastBitConverter.GetBytes(netPacket.RawData, 1, _1);
		netPacket.RawData[9] = _1;
		netPacket.RawData[10] = (byte)(_1 ? 1u : 0u);
		return netPacket;
	}
}
