using System.Net;

namespace FlyingWormConsole3.LiteNetLib.Layers;

public abstract class PacketLayerBase
{
	public readonly int ExtraPacketSizeForLayer;

	protected PacketLayerBase(int _1)
	{
		ExtraPacketSizeForLayer = _1;
	}

	public abstract void ProcessInboundPacket(IPEndPoint _1, ref byte[] _1, ref int _1, ref int _1);

	public abstract void ProcessOutBoundPacket(IPEndPoint _1, ref byte[] _1, ref int _1, ref int _1);
}
