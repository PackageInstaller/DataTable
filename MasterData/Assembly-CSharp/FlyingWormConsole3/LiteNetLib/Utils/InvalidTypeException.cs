using System;

namespace FlyingWormConsole3.LiteNetLib.Utils;

public class InvalidTypeException : ArgumentException
{
	public InvalidTypeException(string _1)
		: base(_1)
	{
	}
}
