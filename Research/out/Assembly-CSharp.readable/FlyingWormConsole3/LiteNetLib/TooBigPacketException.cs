namespace FlyingWormConsole3.LiteNetLib;

public class TooBigPacketException : InvalidPacketException
{
	public TooBigPacketException(string p1)
		: base(p1)
	{
	}
}
