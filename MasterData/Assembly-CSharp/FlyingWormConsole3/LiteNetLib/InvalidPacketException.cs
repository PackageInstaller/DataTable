using System;

namespace FlyingWormConsole3.LiteNetLib;

public class InvalidPacketException : ArgumentException
{
	public InvalidPacketException(string _1)
		: base(_1)
	{
	}
}
