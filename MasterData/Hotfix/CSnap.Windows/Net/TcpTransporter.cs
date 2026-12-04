#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using CSnap.Client;
using CSnap.Core;
using CSnap.Util;
using Main.Client;

namespace Net;

public class TcpTransporter : ITransporter
{
	public enum EDisconnectReason
	{
		Destroy,
		Exception,
		ByClient,
		ByServer
	}

	private class ConnectParam
	{
		public Action<bool> callback;

		public Socket socket;
	}

	private const long BUFFER_ACC_STEP = 1024L;

	private Socket _socket;

	private int _recvBufSize;

	private int _sendBufSize;

	private bool _nodelay;

	private bool _isLittleEndian;

	private Queue<DoubleEndStream> _sendQueue;

	private Queue<DoubleEndStream> _recvQueue;

	private object _sendLock = new object();

	private object _recvLock = new object();

	private Thread _sendThread;

	private Thread _recvThread;

	private ManualResetEvent _sendEvt = new ManualResetEvent(initialState: false);

	private ManualResetEvent _connectEvt = new ManualResetEvent(initialState: false);

	private DoubleEndStream _sendingStream;

	private DoubleEndStream _receivingStream;

	private DoubleEndStream _headStream;

	private byte[] _sendHeadBuffer;

	private int _headLength;

	private int _maxRecvSize;

	private Stopwatch sw = new Stopwatch();

	public string ip { get; private set; }

	public int port { get; private set; }

	public ENetState state { get; private set; }

	public int maxSendSize { get; private set; }

	public event Action<EDisconnectReason> onDisconnected;

	public TcpTransporter(int sendBufSize, int recvBufSize, int headLength = 2, int maxSendSize = 1048576, int maxRecvSize = 1048576, bool isLittleEndian = true, bool nodelay = true)
	{
		_sendBufSize = sendBufSize;
		_recvBufSize = recvBufSize;
		_maxRecvSize = maxRecvSize;
		_headLength = headLength;
		_sendHeadBuffer = new byte[_headLength];
		_isLittleEndian = isLittleEndian;
		_nodelay = nodelay;
		this.maxSendSize = maxSendSize;
		_sendQueue = new Queue<DoubleEndStream>();
		_recvQueue = new Queue<DoubleEndStream>();
		_headStream = new DoubleEndStream(headLength, isReverse: false);
	}

	public async void Connect(string ip, int port, int timeout, AddressFamily addressFamily, Action<bool> callback)
	{
		if (state != ENetState.Disconnect)
		{
			return;
		}
		state = ENetState.Connecting;
		this.ip = ip;
		this.port = port;
		ClearQueue();
		Socket socket = new Socket(addressFamily, SocketType.Stream, ProtocolType.Tcp);
		socket.NoDelay = _nodelay;
		socket.SendBufferSize = _sendBufSize;
		socket.ReceiveBufferSize = _recvBufSize;
		socket.Blocking = true;
		socket.SendTimeout = 3000;
		socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.DontLinger, optionValue: true);
		_connectEvt.Reset();
		sw.Start();
		IAsyncResult ar = socket.BeginConnect(ip, port, null, null);
		await Task.Run(() =>
		{
			ar.AsyncWaitHandle.WaitOne(timeout);
			try
			{
				if (ar.IsCompleted)
				{
					socket.EndConnect(ar);
					if (socket.Connected)
					{
						state = ENetState.Connected;
						_socket = socket;
						_sendThread = new Thread(SendThread);
						_recvThread = new Thread(RecvThread);
						_sendThread.Name = "Tcp Send Thread";
						_recvThread.Name = "Tcp Recv Thread";
						_sendThread.Start();
						_recvThread.Start();
					}
					else
					{
						state = ENetState.Disconnect;
					}
				}
				else
				{
					CSnapLogInstance.Error("[TCP Connect] timeout");
					state = ENetState.Disconnect;
				}
			}
			catch (Exception ex)
			{
				state = ENetState.Disconnect;
				CSnapLogInstance.Error("{0} {1}", ex.Message, ex.StackTrace);
			}
			try
			{
				XSingleton<UnityThread>.Instance?.Call(() =>
				{
					callback?.Invoke(state == ENetState.Connected);
				});
			}
			catch (Exception ex2)
			{
				CSnapLogInstance.Error("{0} {1}", ex2.Message, ex2.StackTrace);
			}
			finally
			{
				_connectEvt.Set();
				if (state != ENetState.Connected)
				{
					socket.Close(1000);
				}
			}
		});
	}

	public void Destroy()
	{
		Disconnect(EDisconnectReason.Destroy);
	}

	public void Disconnect(EDisconnectReason reason, string msg = null)
	{
		if (state == ENetState.Disconnect)
		{
			return;
		}
		_connectEvt.WaitOne();
		state = ENetState.Disconnect;
		try
		{
			if (_socket != null)
			{
				if (_socket.Connected)
				{
					_socket.Shutdown(SocketShutdown.Both);
				}
				_socket.Close(1000);
			}
		}
		catch (Exception ex)
		{
			CSnapLogInstance.Error("{0} {1}", ex.Message, ex.StackTrace);
		}
		_sendEvt.Set();
		_sendThread?.Join(1000);
		_recvThread?.Join(1000);
		_socket = null;
		_sendThread = null;
		_recvThread = null;
		SingletonCtor<StreamPool>.Instance.Release(_sendingStream);
		SingletonCtor<StreamPool>.Instance.Release(_receivingStream);
		_sendingStream = null;
		_receivingStream = null;
		onDisconnected?.Invoke(reason);
	}

	public bool Receive(Queue<DoubleEndStream> streamQueue)
	{
		bool result = false;
		lock (_recvLock)
		{
			if (state != ENetState.Connected && _recvQueue.Count == 0)
			{
				return false;
			}
			while (_recvQueue.Count > 0)
			{
				streamQueue.Enqueue(_recvQueue.Dequeue());
				result = true;
			}
			return result;
		}
	}

	public void Send(DoubleEndStream stream)
	{
		if (state != ENetState.Connected)
		{
			return;
		}
		if (stream == null)
		{
			CSnapLogInstance.Error("send error, stream is null");
			return;
		}
		long num = stream.Length + _headLength;
		if (num <= 0)
		{
			CSnapLogInstance.Error("send error, stream length can't be zero");
			return;
		}
		lock (_sendLock)
		{
			for (int i = 0; i < _headLength; i++)
			{
				if (_isLittleEndian)
				{
					_sendHeadBuffer[i] = (byte)((num >> i * 8) & 0xFF);
				}
				else
				{
					_sendHeadBuffer[i] = (byte)((num >> (_headLength - i - 1) * 8) & 0xFF);
				}
			}
			stream.Write(_sendHeadBuffer, 0, _headLength);
			_sendQueue.Enqueue(stream);
		}
		_sendEvt.Set();
	}

	private void ClearQueue()
	{
		while (_sendQueue.Count > 0)
		{
			DoubleEndStream stream = _sendQueue.Dequeue();
			SingletonCtor<StreamPool>.Instance.Release(stream);
		}
		while (_recvQueue.Count > 0)
		{
			DoubleEndStream stream2 = _recvQueue.Dequeue();
			SingletonCtor<StreamPool>.Instance.Release(stream2);
		}
	}

	private void SendThread()
	{
		AndroidSysUtils.SetThreadName("TCP Send");
		int threadId = AndroidSysUtils.GetThreadId();
		GlobalDataStoreManager.ThreadInfoDataStore.RegisterThreadInfo(threadId, "TCP Send");
		while (state == ENetState.Connected)
		{
			if (_sendingStream == null)
			{
				lock (_sendLock)
				{
					if (_sendQueue.Count > 0)
					{
						_sendingStream = _sendQueue.Dequeue();
					}
				}
			}
			if (_sendingStream == null)
			{
				_sendEvt.Reset();
				_sendEvt.WaitOne();
				lock (_sendLock)
				{
					if (_sendQueue.Count == 0)
					{
						return;
					}
					_sendingStream = _sendQueue.Dequeue();
				}
			}
			try
			{
				long num = (_sendingStream.isReverse ? (_sendingStream.Position + 1) : 0);
				int num2 = _socket.Send(_sendingStream.buffer, (int)num, (int)_sendingStream.Length, SocketFlags.None);
				_sendingStream.SetLength(_sendingStream.Length - num2);
				if (_sendingStream.Length == 0L)
				{
					SingletonCtor<StreamPool>.Instance.Release(_sendingStream);
					_sendingStream = null;
				}
			}
			catch (Exception ex)
			{
				Disconnect(EDisconnectReason.Exception, ex.ToString());
			}
		}
		GlobalDataStoreManager.ThreadInfoDataStore.UnRegisterThreadInfo(threadId);
	}

	private void RecvThread()
	{
		AndroidSysUtils.SetThreadName("TCP Recv");
		int threadId = AndroidSysUtils.GetThreadId();
		GlobalDataStoreManager.ThreadInfoDataStore.RegisterThreadInfo(threadId, "TCP Recv");
		long num = 0L;
		bool flag = false;
		while (state == ENetState.Connected)
		{
			try
			{
				DoubleEndStream doubleEndStream = (flag ? _receivingStream : _headStream);
				long num2 = (flag ? (num - _receivingStream.Position) : (_headLength - _headStream.Position));
				int num3 = _socket.Receive(doubleEndStream.buffer, (int)doubleEndStream.Position, (int)num2, SocketFlags.None);
				if (num3 == 0)
				{
					Disconnect(EDisconnectReason.ByServer);
					return;
				}
				doubleEndStream.SetLength(num3 + doubleEndStream.Length);
				doubleEndStream.Seek(num3, SeekOrigin.Current);
				if (!flag && doubleEndStream.Position == _headLength)
				{
					num = 0L;
					byte[] buffer = doubleEndStream.buffer;
					for (int i = 0; i < _headLength; i++)
					{
						num = ((!_isLittleEndian) ? (num | (buffer[i] << (_headLength - i - 1) * 8)) : (num | (buffer[i] << i * 8)));
					}
					num -= _headLength;
					flag = true;
					_headStream.Reset(isReverse: false);
					if (flag)
					{
						if (num > _maxRecvSize - _headLength)
						{
							throw new Exception("tcp message is over receive buffer size");
						}
						if (num == 0L)
						{
							throw new Exception("tcp message is null");
						}
					}
					long bufferSizeByStep = GetBufferSizeByStep(num);
					_receivingStream = SingletonCtor<StreamPool>.Instance.Generate((int)bufferSizeByStep, isReverse: false);
				}
				if (flag && num == doubleEndStream.Length)
				{
					doubleEndStream.Position = 0L;
					lock (_recvLock)
					{
						_recvQueue.Enqueue(doubleEndStream);
					}
					_receivingStream = null;
					flag = false;
				}
			}
			catch (Exception ex)
			{
				Disconnect(EDisconnectReason.Exception, ex.ToString());
			}
		}
		GlobalDataStoreManager.ThreadInfoDataStore.UnRegisterThreadInfo(threadId);
	}

	private long GetBufferSizeByStep(long size)
	{
		long num;
		for (num = 1024L; size > num; num += 1024)
		{
		}
		if (num > _maxRecvSize)
		{
			num = _maxRecvSize;
		}
		return num;
	}
}
