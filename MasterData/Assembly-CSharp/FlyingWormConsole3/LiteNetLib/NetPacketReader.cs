using System;
using FlyingWormConsole3.LiteNetLib.Utils;

namespace FlyingWormConsole3.LiteNetLib;

public sealed class NetPacketReader : NetDataReader
{
	private NetPacket _packet;

	private readonly NetManager _manager;

	private readonly NetEvent _evt;

	internal NetPacketReader(NetManager p1, NetEvent p2)
	{
		_manager = p1;
		_evt = p2;
	}

	internal void SetSource(NetPacket p1, int p2)
	{
		if (p1 != null)
		{
			_packet = p1;
			SetSource(p1.RawData, p2, p1.Size);
		}
	}

	internal void RecycleInternal()
	{
		Clear();
		if (_packet != null)
		{
			_manager.NetPacketPool.Recycle(_packet);
		}
		_packet = null;
		_manager.RecycleEvent(_evt);
	}

	public void Recycle()
	{
		if (_manager.AutoRecycle)
		{
			throw new Exception("Recycle called with AutoRecycle enabled");
		}
		RecycleInternal();
	}
}
