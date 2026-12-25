using System;

namespace FlyingWormConsole3.LiteNetLib;

public class InvalidPacketException : ArgumentException
{
	public InvalidPacketException(string p1)
		: base(p1)
	{
	}
}
