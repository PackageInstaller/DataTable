using System;
using System.Net.Sockets;
using System.Threading;
using Azur.Gameplay.Core.Net;

namespace Lens.Framework.Managers;

public abstract class BaseSocket
{
	protected int m_ioFailed;

	public Action connectingHandler;

	public Action connectedHandler;

	public Action connectFailureHandler;

	public Action sendFailureHandler;

	public Action receiveFailureHandler;

	public Action<INetMsg> receiveThreadHandler;

	public Action disconnectedHandler;

	public Action disposeHandler;

	public Action<INetMsg, byte[], int, int> sendedHandler;

	public Action<INetMsg> receiveHandler;

	protected Socket m_Socket;

	protected INetTranslator m_Translator;

	protected string p_ipOrHost;

	protected int p_port;

	public bool IsConnect
	{
		get
		{
			if (Volatile.Read(ref m_ioFailed) == 0 && m_Socket != null)
			{
				return m_Socket.Connected;
			}
			return false;
		}
	}

	public bool HasSocket => m_Socket != null;

	public abstract SocketType SocketType { get; }

	public abstract ProtocolType ProtocolType { get; }

	protected bool StopIoOnFailure()
	{
		if (Interlocked.Exchange(ref m_ioFailed, 1) != 0)
		{
			return false;
		}
		Socket socket = m_Socket;
		try
		{
			socket?.Shutdown(SocketShutdown.Both);
		}
		catch (ObjectDisposedException)
		{
		}
		catch (SocketException)
		{
		}
		try
		{
			socket?.Close();
		}
		catch (ObjectDisposedException)
		{
		}
		catch (SocketException)
		{
		}
		return true;
	}

	protected BaseSocket(string ipOrHost, int port)
	{
		p_ipOrHost = ipOrHost;
		p_port = port;
	}

	public void GetEndpointInfo(out string targetAddress, out int targetPort, out string localEndPoint, out string remoteEndPoint)
	{
		targetAddress = (string.IsNullOrEmpty(p_ipOrHost) ? "Unavailable" : p_ipOrHost);
		targetPort = p_port;
		localEndPoint = "Unavailable";
		remoteEndPoint = "Unavailable";
		Socket socket = m_Socket;
		if (socket == null)
		{
			return;
		}
		try
		{
			localEndPoint = socket.LocalEndPoint?.ToString() ?? "Unavailable";
			remoteEndPoint = socket.RemoteEndPoint?.ToString() ?? "Unavailable";
		}
		catch (ObjectDisposedException)
		{
		}
		catch (SocketException)
		{
		}
	}

	public abstract void Connect(int socketTimeOut = 10000);

	public abstract void Disconnect();

	public abstract void Dispose();

	protected bool IsV6Ip(string ip)
	{
		return ip.Contains(":");
	}

	public virtual void SetTranslator(INetTranslator netTranslator)
	{
		m_Translator = netTranslator;
	}

	public virtual void SetSignature(ulong signature)
	{
		m_Translator?.SetSignature(signature);
	}

	public abstract void SendMsg(INetMsg data);

	public abstract void Update();
}
