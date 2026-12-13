using System;
using FlyingWormConsole3.LiteNetLib.Utils;

namespace FlyingWormConsole3.LiteNetLib;

public sealed class NetPacketReader : NetDataReader
{
	private NetPacket _packet;

	private readonly NetManager _manager;

	private readonly NetEvent _evt;

	internal NetPacketReader(NetManager _1, NetEvent _1)
	{
		_manager = _1;
		_evt = _1;
	}

	internal void SetSource(NetPacket _1, int _1)
	{
		if (_1 != null)
		{
			_packet = _1;
			SetSource(_1.RawData, _1, _1.Size);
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
