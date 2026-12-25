using System;
using System.IO;

namespace BlackJack.ProjectU.LibClient;

public class ClientFactory
{
	public static IClient CreateClient(IClientEventHandler p1, Func<Stream, Type, int, object> p2 = null)
	{
		return new Client(p1, p2);
	}
}
