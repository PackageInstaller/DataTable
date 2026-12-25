using System.Net;

namespace FlyingWormConsole3.LiteNetLib.Layers;

public abstract class PacketLayerBase
{
	public readonly int ExtraPacketSizeForLayer;

	protected PacketLayerBase(int p1)
	{
		ExtraPacketSizeForLayer = p1;
	}

	public abstract void ProcessInboundPacket(IPEndPoint p1, ref byte[] p2, ref int p3, ref int p4);

	public abstract void ProcessOutBoundPacket(IPEndPoint p1, ref byte[] p2, ref int p3, ref int p4);
}
