using System;
using System.Net;
using FlyingWormConsole3.LiteNetLib.Utils;

namespace FlyingWormConsole3.LiteNetLib.Layers;

public sealed class Crc32cLayer : PacketLayerBase
{
	public Crc32cLayer()
		: base(4)
	{
	}

	public override void ProcessInboundPacket(IPEndPoint _1, ref byte[] _1, ref int _1, ref int _1)
	{
		if (_1 < 5)
		{
			NetDebug.WriteError("[NM] DataReceived size: bad!");
			_1 = 0;
			return;
		}
		int num = _1 - 4;
		if (CRC32C.Compute(_1, _1, num) != BitConverter.ToUInt32(_1, num))
		{
			_1 = 0;
		}
		else
		{
			_1 -= 4;
		}
	}

	public override void ProcessOutBoundPacket(IPEndPoint _1, ref byte[] _1, ref int _1, ref int _1)
	{
		FastBitConverter.GetBytes(_1, _1, CRC32C.Compute(_1, _1, _1));
		_1 += 4;
	}
}
