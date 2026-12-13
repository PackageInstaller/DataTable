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

	public AsyncTcpServer(int _1)
		: this(IPAddress.Any, _1)
	{
	}

	public AsyncTcpServer(IPEndPoint _1)
		: this(_1.Address, _1.Port)
	{
	}

	public AsyncTcpServer(IPAddress _1, int _1)
	{
		Address = _1;
		Port = _1;
		Encoding = Encoding.Default;
		_clients = new ConcurrentDictionary<string, TcpClientState>();
		_listener = new TcpListener(Address, Port);
	}

	public AsyncTcpServer Start()
	{
		Debug.Log("start server");
		return Start(10);
	}

	public AsyncTcpServer Start(int _1)
	{
		if (IsRunning)
		{
			return this;
		}
		IsRunning = true;
		_listener.Start(_1);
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

	private void ContinueAcceptTcpClient(TcpListener _1)
	{
		try
		{
			_1.BeginAcceptTcpClient(HandleTcpClientAccepted, _1);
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

	private void HandleTcpClientAccepted(IAsyncResult _1)
	{
		if (!IsRunning)
		{
			return;
		}
		TcpListener tcpListener = (TcpListener)_1.AsyncState;
		TcpClient tcpClient = tcpListener.EndAcceptTcpClient(_1);
		if (tcpClient.Connected)
		{
			byte[] array = new byte[tcpClient.ReceiveBufferSize];
			SimpleProtocolFilter simpleProtocolFilter = new SimpleProtocolFilter();
			TcpClientState internalClient = new TcpClientState(tcpClient, array, simpleProtocolFilter);
			string text = internalClient.TcpClient.Client.RemoteEndPoint.ToString();
			_clients.AddOrUpdate(text, internalClient, delegate
			{
				return internalClient;
			});
			RaiseClientConnected(tcpClient);
			NetworkStream networkStream = internalClient.NetworkStream;
			ContinueReadBuffer(internalClient, networkStream);
			ContinueAcceptTcpClient(tcpListener);
		}
	}

	private void HandleDatagramReceived(IAsyncResult _1)
	{
		if (!IsRunning)
		{
			return;
		}
		try
		{
			TcpClientState tcpClientState = (TcpClientState)_1.AsyncState;
			if (tcpClientState.TcpClient.Connected)
			{
				NetworkStream networkStream = tcpClientState.NetworkStream;
				int num = 0;
				try
				{
					num = networkStream.EndRead(_1);
				}
				catch (Exception ex)
				{
					Debug.Log(ex);
					num = 0;
				}
				if (num == 0)
				{
					string text = tcpClientState.TcpClient.Client.RemoteEndPoint.ToString();
					_clients.TryRemove(text, out var _);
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

	private void ContinueReadBuffer(TcpClientState _1, NetworkStream _1)
	{
		try
		{
			_1.BeginRead(_1.Buffer, 0, _1.Buffer.Length, HandleDatagramReceived, _1);
		}
		catch (ObjectDisposedException ex)
		{
			Debug.Log(ex);
		}
	}

	private void RaiseDatagramReceived(TcpClientState _1, byte[] _1)
	{
		if (DatagramReceived != null)
		{
			DatagramReceived(this, new TcpDatagramReceivedEventArgs<byte[]>(_1, _1));
		}
	}

	private void RaisePlaintextReceived(TcpClientState _1, byte[] _1)
	{
		if (PlaintextReceived != null)
		{
			PlaintextReceived(this, new TcpDatagramReceivedEventArgs<string>(_1, Encoding.GetString(_1, 0, _1.Length)));
		}
	}

	private void RaiseClientConnected(TcpClient _1)
	{
		if (ClientConnected != null)
		{
			ClientConnected(this, new TcpClientConnectedEventArgs(_1));
		}
	}

	private void RaiseClientDisconnected(TcpClient _1)
	{
		if (ClientDisconnected != null)
		{
			ClientDisconnected(this, new TcpClientDisconnectedEventArgs(_1));
		}
	}

	private void GuardRunning()
	{
		if (!IsRunning)
		{
			throw new InvalidProgramException("This TCP server has not been started yet.");
		}
	}

	public void Send(TcpClient _1, byte[] _1)
	{
		GuardRunning();
		if (_1 == null)
		{
			throw new ArgumentNullException("tcpClient");
		}
		if (_1 == null)
		{
			throw new ArgumentNullException("datagram");
		}
		try
		{
			NetworkStream stream = _1.GetStream();
			if (stream.CanWrite)
			{
				stream.BeginWrite(_1, 0, _1.Length, HandleDatagramWritten, _1);
			}
		}
		catch (ObjectDisposedException ex)
		{
			Debug.Log(ex);
		}
	}

	public void Send(TcpClient _1, string _1)
	{
		Send(_1, Encoding.GetBytes(_1));
	}

	public void SendToAll(byte[] _1)
	{
		GuardRunning();
		foreach (TcpClientState value in _clients.Values)
		{
			Send(value.TcpClient, _1);
		}
	}

	public void SendToAll(string _1)
	{
		GuardRunning();
		SendToAll(Encoding.GetBytes(_1));
	}

	private void HandleDatagramWritten(IAsyncResult _1)
	{
		try
		{
			((TcpClient)_1.AsyncState).GetStream().EndWrite(_1);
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

	public void SyncSend(TcpClient _1, byte[] _1)
	{
		GuardRunning();
		if (_1 == null)
		{
			throw new ArgumentNullException("tcpClient");
		}
		if (_1 == null)
		{
			throw new ArgumentNullException("datagram");
		}
		try
		{
			NetworkStream stream = _1.GetStream();
			if (stream.CanWrite)
			{
				stream.Write(_1, 0, _1.Length);
			}
		}
		catch (ObjectDisposedException ex)
		{
			Debug.Log(ex);
		}
	}

	public void SyncSend(TcpClient _1, string _1)
	{
		SyncSend(_1, Encoding.GetBytes(_1));
	}

	public void SyncSendToAll(byte[] _1)
	{
		GuardRunning();
		foreach (TcpClientState value in _clients.Values)
		{
			SyncSend(value.TcpClient, _1);
		}
	}

	public void SyncSendToAll(string _1)
	{
		GuardRunning();
		SyncSendToAll(Encoding.GetBytes(_1));
	}

	public void Dispose()
	{
		Dispose(_1: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool _1)
	{
		if (_disposed)
		{
			return;
		}
		if (_1)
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
