using System;
using System.Net;
using FlyingWormConsole3.LiteNetLib.Utils;

namespace FlyingWormConsole3.LiteNetLib;

internal sealed class NetConnectRequestPacket
{
	public const int HeaderSize = 14;

	public readonly long ConnectionTime;

	public readonly byte ConnectionNumber;

	public readonly byte[] TargetAddress;

	public readonly NetDataReader Data;

	private NetConnectRequestPacket(long p1, byte p2, byte[] p3, NetDataReader p4)
	{
		ConnectionTime = p1;
		ConnectionNumber = p2;
		TargetAddress = p3;
		Data = p4;
	}

	public static int GetProtocolId(NetPacket p1)
	{
		return BitConverter.ToInt32(p1.RawData, 1);
	}

	public static NetConnectRequestPacket FromData(NetPacket p1)
	{
		if (p1.ConnectionNumber >= 4)
		{
			return null;
		}
		long p2 = BitConverter.ToInt64(p1.RawData, 5);
		int num = p1.RawData[13];
		if (num != 16 && num != 28)
		{
			return null;
		}
		byte[] array = new byte[num];
		Buffer.BlockCopy(p1.RawData, 14, array, 0, num);
		NetDataReader netDataReader = new NetDataReader(null, 0, 0);
		if (p1.Size > 14 + num)
		{
			netDataReader.SetSource(p1.RawData, 14 + num, p1.Size);
		}
		return new NetConnectRequestPacket(p2, p1.ConnectionNumber, array, netDataReader);
	}

	public static NetPacket Make(NetDataWriter p1, SocketAddress p2, long p3)
	{
		NetPacket netPacket = new NetPacket(PacketProperty.ConnectRequest, p1.Length + p2.Size);
		FastBitConverter.GetBytes(netPacket.RawData, 1, 11);
		FastBitConverter.GetBytes(netPacket.RawData, 5, p3);
		netPacket.RawData[13] = (byte)p2.Size;
		for (int i = 0; i < p2.Size; i++)
		{
			netPacket.RawData[14 + i] = p2.get_Item(i);
		}
		Buffer.BlockCopy(p1.Data, 0, netPacket.RawData, 14 + p2.Size, p1.Length);
		return netPacket;
	}
}
