namespace FlyingWormConsole3.LiteNetLib;

public class TooBigPacketException : InvalidPacketException
{
	public TooBigPacketException(string _1)
		: base(_1)
	{
	}
}
