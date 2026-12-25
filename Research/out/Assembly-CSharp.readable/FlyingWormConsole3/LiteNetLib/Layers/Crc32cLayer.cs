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

	public override void ProcessInboundPacket(IPEndPoint p1, ref byte[] p2, ref int p3, ref int p4)
	{
		if (p4 < 5)
		{
			NetDebug.WriteError("[NM] DataReceived size: bad!");
			p4 = 0;
			return;
		}
		int num = p4 - 4;
		if (CRC32C.Compute(p2, p3, num) != BitConverter.ToUInt32(p2, num))
		{
			p4 = 0;
		}
		else
		{
			p4 -= 4;
		}
	}

	public override void ProcessOutBoundPacket(IPEndPoint p1, ref byte[] p2, ref int p3, ref int p4)
	{
		FastBitConverter.GetBytes(p2, p4, CRC32C.Compute(p2, p3, p4));
		p4 += 4;
	}
}
