using System;
using FlyingWormConsole3.LiteNetLib.Utils;

namespace FlyingWormConsole3.LiteNetLib;

internal sealed class NetConnectAcceptPacket
{
	public const int Size = 11;

	public readonly long ConnectionId;

	public readonly byte ConnectionNumber;

	public readonly bool IsReusedPeer;

	private NetConnectAcceptPacket(long p1, byte p2, bool p3)
	{
		ConnectionId = p1;
		ConnectionNumber = p2;
		IsReusedPeer = p3;
	}

	public static NetConnectAcceptPacket FromData(NetPacket p1)
	{
		if (p1.Size > 11)
		{
			return null;
		}
		long p2 = BitConverter.ToInt64(p1.RawData, 1);
		byte b = p1.RawData[9];
		if (b >= 4)
		{
			return null;
		}
		byte b2 = p1.RawData[10];
		if (b2 > 1)
		{
			return null;
		}
		return new NetConnectAcceptPacket(p2, b, b2 == 1);
	}

	public static NetPacket Make(long p1, byte p2, bool p3)
	{
		NetPacket netPacket = new NetPacket(PacketProperty.ConnectAccept, 0);
		FastBitConverter.GetBytes(netPacket.RawData, 1, p1);
		netPacket.RawData[9] = p2;
		netPacket.RawData[10] = (byte)(p3 ? 1u : 0u);
		return netPacket;
	}
}
