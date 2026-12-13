using System;
using System.IO;

namespace BlackJack.ProjectU.LibClient;

public class ClientFactory
{
	public static IClient CreateClient(IClientEventHandler _1, Func<Stream, Type, int, object> _1 = null)
	{
		return new Client(_1, _1);
	}
}
