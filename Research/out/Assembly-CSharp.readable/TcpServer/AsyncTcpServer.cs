using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace TcpServer;

public class AsyncTcpServer : IDisposable
{
	private TcpListener _listener;

	private ConcurrentDictionary<string, TcpClientState> _clients;

	private bool _disposed;

	public bool IsRunning { get; private set; }

	public IPAddress Address { get; private set; }

	public int Port { get; private set; }

	public Encoding Encoding { get; set; }

	public event EventHandler<TcpDatagramReceivedEventArgs<byte[]>> DatagramReceived;

	public event EventHandler<TcpDatagramReceivedEventArgs<string>> PlaintextReceived;

	public event EventHandler<TcpClientConnectedEventArgs> ClientConnected;

	public event EventHandler<TcpClientDisconnectedEventArgs> ClientDisconnected;

	public AsyncTcpServer(int p1)
		: this(IPAddress.Any, p1)
	{
	}

	public AsyncTcpServer(IPEndPoint p1)
		: this(p1.Address, p1.Port)
	{
	}

	public AsyncTcpServer(IPAddress p1, int p2)
	{
		Address = p1;
		Port = p2;
		Encoding = Encoding.Default;
		_clients = new ConcurrentDictionary<string, TcpClientState>();
		_listener = new TcpListener(Address, Port);
	}

	public AsyncTcpServer Start()
	{
		Debug.Log("start server");
		return Start(10);
	}

	public AsyncTcpServer Start(int p1)
	{
		if (IsRunning)
		{
			return this;
		}
		IsRunning = true;
		_listener.Start(p1);
		ContinueAcceptTcpClient(_listener);
		return this;
	}

	public AsyncTcpServer Stop()
	{
		if (!IsRunning)
		{
			return this;
		}
		try
		{
			_listener.Stop();
			foreach (TcpClientState value in _clients.Values)
			{
				value.TcpClient.Client.Disconnect(reuseSocket: false);
			}
			_clients.Clear();
		}
		catch (ObjectDisposedException ex)
		{
			Debug.Log(ex);
		}
		catch (SocketException ex2)
		{
			Debug.Log(ex2);
		}
		IsRunning = false;
		return this;
	}

	private void ContinueAcceptTcpClient(TcpListener p1)
	{
		try
		{
			p1.BeginAcceptTcpClient(HandleTcpClientAccepted, p1);
		}
		catch (ObjectDisposedException ex)
		{
			Debug.Log(ex);
		}
		catch (SocketException ex2)
		{
			Debug.Log(ex2);
		}
	}

	private void HandleTcpClientAccepted(IAsyncResult p1)
	{
		if (!IsRunning)
		{
			return;
		}
		TcpListener tcpListener = (TcpListener)p1.AsyncState;
		TcpClient tcpClient = tcpListener.EndAcceptTcpClient(p1);
		if (tcpClient.Connected)
		{
			byte[] p2 = new byte[tcpClient.ReceiveBufferSize];
			SimpleProtocolFilter p3 = new SimpleProtocolFilter();
			TcpClientState internalClient = new TcpClientState(tcpClient, p2, p3);
			string p4 = internalClient.TcpClient.Client.RemoteEndPoint.ToString();
			_clients.AddOrUpdate(p4, internalClient, (string text, TcpClientState tcpClientState) => internalClient);
			RaiseClientConnected(tcpClient);
			NetworkStream networkStream = internalClient.NetworkStream;
			ContinueReadBuffer(internalClient, networkStream);
			ContinueAcceptTcpClient(tcpListener);
		}
	}

	private void HandleDatagramReceived(IAsyncResult p1)
	{
		if (!IsRunning)
		{
			return;
		}
		try
		{
			TcpClientState tcpClientState = (TcpClientState)p1.AsyncState;
			if (tcpClientState.TcpClient.Connected)
			{
				NetworkStream networkStream = tcpClientState.NetworkStream;
				int num = 0;
				try
				{
					num = networkStream.EndRead(p1);
				}
				catch (Exception ex)
				{
					Debug.Log(ex);
					num = 0;
				}
				if (num == 0)
				{
					string p2 = tcpClientState.TcpClient.Client.RemoteEndPoint.ToString();
					_clients.TryRemove(p2, out var _);
					RaiseClientDisconnected(tcpClientState.TcpClient);
				}
				else
				{
					byte[] array = new byte[num];
					Array.Copy(tcpClientState.Buffer, 0, array, 0, num);
					tcpClientState.Prot.input(array);
					RaiseDatagramReceived(tcpClientState, array);
					ContinueReadBuffer(tcpClientState, networkStream);
				}
			}
		}
		catch (InvalidOperationException ex2)
		{
			Debug.Log(ex2);
		}
	}

	private void ContinueReadBuffer(TcpClientState p1, NetworkStream p2)
	{
		try
		{
			p2.BeginRead(p1.Buffer, 0, p1.Buffer.Length, HandleDatagramReceived, p1);
		}
		catch (ObjectDisposedException ex)
		{
			Debug.Log(ex);
		}
	}

	private void RaiseDatagramReceived(TcpClientState p1, byte[] p2)
	{
		if (DatagramReceived != null)
		{
			DatagramReceived(this, new TcpDatagramReceivedEventArgs<byte[]>(p1, p2));
		}
	}

	private void RaisePlaintextReceived(TcpClientState p1, byte[] p2)
	{
		if (PlaintextReceived != null)
		{
			PlaintextReceived(this, new TcpDatagramReceivedEventArgs<string>(p1, Encoding.GetString(p2, 0, p2.Length)));
		}
	}

	private void RaiseClientConnected(TcpClient p1)
	{
		if (ClientConnected != null)
		{
			ClientConnected(this, new TcpClientConnectedEventArgs(p1));
		}
	}

	private void RaiseClientDisconnected(TcpClient p1)
	{
		if (ClientDisconnected != null)
		{
			ClientDisconnected(this, new TcpClientDisconnectedEventArgs(p1));
		}
	}

	private void GuardRunning()
	{
		if (!IsRunning)
		{
			throw new InvalidProgramException("This TCP server has not been started yet.");
		}
	}

	public void Send(TcpClient p1, byte[] p2)
	{
		GuardRunning();
		if (p1 == null)
		{
			throw new ArgumentNullException("tcpClient");
		}
		if (p2 == null)
		{
			throw new ArgumentNullException("datagram");
		}
		try
		{
			NetworkStream stream = p1.GetStream();
			if (stream.CanWrite)
			{
				stream.BeginWrite(p2, 0, p2.Length, HandleDatagramWritten, p1);
			}
		}
		catch (ObjectDisposedException ex)
		{
			Debug.Log(ex);
		}
	}

	public void Send(TcpClient p1, string p2)
	{
		Send(p1, Encoding.GetBytes(p2));
	}

	public void SendToAll(byte[] p1)
	{
		GuardRunning();
		foreach (TcpClientState value in _clients.Values)
		{
			Send(value.TcpClient, p1);
		}
	}

	public void SendToAll(string p1)
	{
		GuardRunning();
		SendToAll(Encoding.GetBytes(p1));
	}

	private void HandleDatagramWritten(IAsyncResult p1)
	{
		try
		{
			((TcpClient)p1.AsyncState).GetStream().EndWrite(p1);
		}
		catch (ObjectDisposedException ex)
		{
			Debug.Log(ex);
		}
		catch (InvalidOperationException ex2)
		{
			Debug.Log(ex2);
		}
		catch (IOException ex3)
		{
			Debug.Log(ex3);
		}
	}

	public void SyncSend(TcpClient p1, byte[] p2)
	{
		GuardRunning();
		if (p1 == null)
		{
			throw new ArgumentNullException("tcpClient");
		}
		if (p2 == null)
		{
			throw new ArgumentNullException("datagram");
		}
		try
		{
			NetworkStream stream = p1.GetStream();
			if (stream.CanWrite)
			{
				stream.Write(p2, 0, p2.Length);
			}
		}
		catch (ObjectDisposedException ex)
		{
			Debug.Log(ex);
		}
	}

	public void SyncSend(TcpClient p1, string p2)
	{
		SyncSend(p1, Encoding.GetBytes(p2));
	}

	public void SyncSendToAll(byte[] p1)
	{
		GuardRunning();
		foreach (TcpClientState value in _clients.Values)
		{
			SyncSend(value.TcpClient, p1);
		}
	}

	public void SyncSendToAll(string p1)
	{
		GuardRunning();
		SyncSendToAll(Encoding.GetBytes(p1));
	}

	public void Dispose()
	{
		Dispose(p1: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool p1)
	{
		if (_disposed)
		{
			return;
		}
		if (p1)
		{
			try
			{
				Stop();
				if (_listener != null)
				{
					_listener = null;
				}
			}
			catch (SocketException ex)
			{
				Debug.Log(ex);
			}
		}
		_disposed = true;
	}
}
