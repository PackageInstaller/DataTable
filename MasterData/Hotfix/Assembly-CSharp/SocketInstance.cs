using System;
using System.Collections.Generic;
using Framework.Network;

public class SocketInstance : IDisposable
{
	public delegate void NetworkFail();

	public delegate void BufferReceived(byte[] buffer, int length);

	private SocketTcpClient _socketClient;

	private bool _disposed;

	protected bool _connecting;

	protected bool _connectState;

	protected Action<NetworkConnectResult> _connectResultAction;

	private byte[] _rawBuffer = new byte[200000];

	private readonly BufferPool _bufPool = new BufferPool();

	private readonly List<BufferObject> _recyclePool = new List<BufferObject>(5);

	public string Domain { get; private set; }

	public int Port { get; private set; }

	public bool Connected
	{
		get
		{
			if (!_connecting)
			{
				return _connectState;
			}
			return false;
		}
	}

	public event NetworkFail OnNetworkFail;

	public event BufferReceived OnBufferReceived;

	public SocketInstance()
	{
		_socketClient = new SocketTcpClient();
		_socketClient.onSendComplete += RecycleBuffer;
	}

	public void ResetConnection()
	{
		ResetConnector();
		ResetSender();
		ResetReceiver();
	}

	public void Update()
	{
		UpdateConnector();
		UpdateSender();
		UpdateReceiver();
	}

	public void Dispose()
	{
		_disposed = true;
		ResetConnection();
	}

	public void AsyncConnect(Action<NetworkConnectResult> resultAction, string domain, int port)
	{
		if (_connecting)
		{
			return;
		}
		if (_socketClient.Connected && Domain == domain && Port == port)
		{
			resultAction?.Invoke(NetworkConnectResult.AlreadyConnect);
			return;
		}
		Domain = domain;
		Port = port;
		_connecting = true;
		_connectResultAction = null;
		_socketClient.Connect(Domain, Port, () =>
		{
			_connectResultAction = resultAction;
		}, _socketClient);
	}

	public void Disconnect(Action resultAction)
	{
		if (!_socketClient.Connected)
		{
			return;
		}
		try
		{
			_socketClient.Close();
			_socketClient = new SocketTcpClient();
		}
		finally
		{
			resultAction?.Invoke();
		}
	}

	private void ResetConnector()
	{
		_socketClient.Close();
		_socketClient = new SocketTcpClient();
		Domain = string.Empty;
		Port = 0;
		_connectState = false;
		_connectResultAction = null;
	}

	private void UpdateConnector()
	{
		if (_disposed)
		{
			return;
		}
		if (_connectResultAction != null)
		{
			_connecting = false;
			if (!_socketClient.Connected)
			{
				_connectState = false;
				_connectResultAction(NetworkConnectResult.Failed);
			}
			else
			{
				_connectState = true;
				_connectResultAction(NetworkConnectResult.Succeed);
			}
			_connectResultAction = null;
		}
		if (!_socketClient.Connected && _connectState)
		{
			_connectState = false;
			OnNetworkFail?.Invoke();
		}
	}

	private void ResetReceiver()
	{
	}

	private void UpdateReceiver()
	{
		if (_disposed)
		{
			return;
		}
		try
		{
			if (_connectState && _socketClient.DataAvailable)
			{
				OnBufferReceived(_rawBuffer, _socketClient.Read(_rawBuffer, 0, _rawBuffer.Length));
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("Network: receive exception: " + ex.Message + ex.StackTrace);
		}
	}

	public void SendMsg(Action<BufferObject> initAction, bool withFlush)
	{
		initAction(_bufPool.TakeOne());
		if (withFlush)
		{
			Flush();
		}
	}

	private void ResetSender()
	{
		_bufPool.Reset();
	}

	private void UpdateSender()
	{
		if (!_disposed && _connectState)
		{
			Flush();
		}
		lock (_recyclePool)
		{
			for (int i = 0; i < _recyclePool.Count; i++)
			{
				_bufPool.Recycle(_recyclePool.get_Item(i));
			}
			_recyclePool.Clear();
		}
	}

	private void Flush()
	{
		for (int i = 0; i < _bufPool.Count; i++)
		{
			BufferObject bufferObject = _bufPool[i];
			if (!bufferObject.Submitted)
			{
				try
				{
					_socketClient.Write(bufferObject.Buffer, bufferObject.Length, bufferObject);
					bufferObject.Submitted = true;
				}
				catch (Exception ex)
				{
					Debug.LogError("Error send msg to server: " + bufferObject.Desc + ". Error: " + ex.Message);
				}
			}
		}
	}

	private void RecycleBuffer(object buffer)
	{
		if (buffer is BufferObject item)
		{
			lock (_recyclePool)
			{
				_recyclePool.Add(item);
			}
		}
	}
}
