using System;
using System.Net.Sockets;

namespace TcpServer;

public class TcpClientState
{
	public TcpClient TcpClient { get; private set; }

	public byte[] Buffer { get; private set; }

	public ProtoFilter Prot { get; private set; }

	public NetworkStream NetworkStream => TcpClient.GetStream();

	public TcpClientState(TcpClient _1, byte[] _1, ProtoFilter _1)
	{
		if (_1 == null)
		{
			throw new ArgumentNullException("tcpClient");
		}
		if (_1 == null)
		{
			throw new ArgumentNullException("buffer");
		}
		if (_1 == null)
		{
			throw new ArgumentNullException("prot");
		}
		TcpClient = _1;
		Buffer = _1;
		Prot = _1;
	}
}
