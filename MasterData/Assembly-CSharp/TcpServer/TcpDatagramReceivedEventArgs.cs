using System;
using System.Net.Sockets;

namespace TcpServer;

public class TcpDatagramReceivedEventArgs<T> : EventArgs
{
	public TcpClientState Client { get; private set; }

	public TcpClient TcpClient { get; private set; }

	public T Datagram { get; private set; }

	public TcpDatagramReceivedEventArgs(TcpClientState p1, T p2)
	{
		Client = p1;
		TcpClient = p1.TcpClient;
		Datagram = p2;
	}
}
