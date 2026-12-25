using System;

namespace BlackJack.LibClient;

public class ProtoException : Exception
{
	public ProtoException(string p1)
		: base(p1)
	{
	}
}
