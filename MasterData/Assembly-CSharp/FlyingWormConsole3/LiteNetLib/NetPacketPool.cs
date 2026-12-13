using System;
using System.Threading;

namespace FlyingWormConsole3.LiteNetLib;

internal sealed class NetPacketPool
{
	private NetPacket _head;

	private int _count;

	private readonly object _lock = new object();

	public NetPacket GetWithData(PacketProperty _1, byte[] _1, int _1, int _1)
	{
		int headerSize = NetPacket.GetHeaderSize(_1);
		NetPacket packet = GetPacket(_1 + headerSize);
		packet.Property = _1;
		Buffer.BlockCopy(_1, _1, packet.RawData, headerSize, _1);
		return packet;
	}

	public NetPacket GetWithProperty(PacketProperty _1, int _1)
	{
		NetPacket packet = GetPacket(_1 + NetPacket.GetHeaderSize(_1));
		packet.Property = _1;
		return packet;
	}

	public NetPacket GetWithProperty(PacketProperty _1)
	{
		NetPacket packet = GetPacket(NetPacket.GetHeaderSize(_1));
		packet.Property = _1;
		return packet;
	}

	public NetPacket GetPacket(int _1)
	{
		if (_1 > NetConstants.MaxPacketSize)
		{
			return new NetPacket(_1);
		}
		NetPacket head;
		lock (_lock)
		{
			head = _head;
			if (head == null)
			{
				return new NetPacket(_1);
			}
			_head = _head.Next;
		}
		Interlocked.Decrement(ref _count);
		head.Size = _1;
		if (head.RawData.Length < _1)
		{
			head.RawData = new byte[_1];
		}
		return head;
	}

	public void Recycle(NetPacket _1)
	{
		if (_1.RawData.Length > NetConstants.MaxPacketSize || _count >= 1000)
		{
			return;
		}
		Interlocked.Increment(ref _count);
		_1.RawData[0] = 0;
		lock (_lock)
		{
			_1.Next = _head;
			_head = _1;
		}
	}
}
