using System;
using System.Threading;

namespace FlyingWormConsole3.LiteNetLib;

internal sealed class NetPacketPool
{
	private NetPacket _head;

	private int _count;

	private readonly object _lock = new object();

	public NetPacket GetWithData(PacketProperty p1, byte[] p2, int p3, int p4)
	{
		int headerSize = NetPacket.GetHeaderSize(p1);
		NetPacket packet = GetPacket(p4 + headerSize);
		packet.Property = p1;
		Buffer.BlockCopy(p2, p3, packet.RawData, headerSize, p4);
		return packet;
	}

	public NetPacket GetWithProperty(PacketProperty p1, int p2)
	{
		NetPacket packet = GetPacket(p2 + NetPacket.GetHeaderSize(p1));
		packet.Property = p1;
		return packet;
	}

	public NetPacket GetWithProperty(PacketProperty p1)
	{
		NetPacket packet = GetPacket(NetPacket.GetHeaderSize(p1));
		packet.Property = p1;
		return packet;
	}

	public NetPacket GetPacket(int p1)
	{
		if (p1 > NetConstants.MaxPacketSize)
		{
			return new NetPacket(p1);
		}
		NetPacket head;
		lock (_lock)
		{
			head = _head;
			if (head == null)
			{
				return new NetPacket(p1);
			}
			_head = _head.Next;
		}
		Interlocked.Decrement(ref _count);
		head.Size = p1;
		if (head.RawData.Length < p1)
		{
			head.RawData = new byte[p1];
		}
		return head;
	}

	public void Recycle(NetPacket p1)
	{
		if (p1.RawData.Length > NetConstants.MaxPacketSize || _count >= 1000)
		{
			return;
		}
		Interlocked.Increment(ref _count);
		p1.RawData[0] = 0;
		lock (_lock)
		{
			p1.Next = _head;
			_head = p1;
		}
	}
}
