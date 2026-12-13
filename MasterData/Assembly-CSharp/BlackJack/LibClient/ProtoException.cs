using System;

namespace BlackJack.LibClient;

public class ProtoException : Exception
{
	public ProtoException(string _1)
		: base(_1)
	{
	}
}
