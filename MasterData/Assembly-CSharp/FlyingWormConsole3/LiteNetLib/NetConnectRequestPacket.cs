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

	private NetConnectRequestPacket(long _1, byte _1, byte[] _1, NetDataReader _1)
	{
		ConnectionTime = _1;
		ConnectionNumber = _1;
		TargetAddress = _1;
		Data = _1;
	}

	public static int GetProtocolId(NetPacket _1)
	{
		return BitConverter.ToInt32(_1.RawData, 1);
	}

	public static NetConnectRequestPacket FromData(NetPacket _1)
	{
		if (_1.ConnectionNumber >= 4)
		{
			return null;
		}
		long num = BitConverter.ToInt64(_1.RawData, 5);
		int num2 = _1.RawData[13];
		if (num2 != 16 && num2 != 28)
		{
			return null;
		}
		byte[] array = new byte[num2];
		Buffer.BlockCopy(_1.RawData, 14, array, 0, num2);
		NetDataReader netDataReader = new NetDataReader(null, 0, 0);
		if (_1.Size > 14 + num2)
		{
			netDataReader.SetSource(_1.RawData, 14 + num2, _1.Size);
		}
		return new NetConnectRequestPacket(num, _1.ConnectionNumber, array, netDataReader);
	}

	public static NetPacket Make(NetDataWriter _1, SocketAddress _1, long _1)
	{
		NetPacket netPacket = new NetPacket(PacketProperty.ConnectRequest, _1.Length + _1.Size);
		FastBitConverter.GetBytes(netPacket.RawData, 1, 11);
		FastBitConverter.GetBytes(netPacket.RawData, 5, _1);
		netPacket.RawData[13] = (byte)_1.Size;
		for (int i = 0; i < _1.Size; i++)
		{
			netPacket.RawData[14 + i] = _1.get_Item(i);
		}
		Buffer.BlockCopy(_1.Data, 0, netPacket.RawData, 14 + _1.Size, _1.Length);
		return netPacket;
	}
}
