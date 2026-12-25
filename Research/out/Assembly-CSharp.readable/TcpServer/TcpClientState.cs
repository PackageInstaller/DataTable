using System;
using System.Net.Sockets;

namespace TcpServer;

public class TcpClientState
{
	public TcpClient TcpClient { get; private set; }

	public byte[] Buffer { get; private set; }

	public ProtoFilter Prot { get; private set; }

	public NetworkStream NetworkStream => TcpClient.GetStream();

	public TcpClientState(TcpClient p1, byte[] p2, ProtoFilter p3)
	{
		if (p1 == null)
		{
			throw new ArgumentNullException("tcpClient");
		}
		if (p2 == null)
		{
			throw new ArgumentNullException("buffer");
		}
		if (p3 == null)
		{
			throw new ArgumentNullException("prot");
		}
		TcpClient = p1;
		Buffer = p2;
		Prot = p3;
	}
}
