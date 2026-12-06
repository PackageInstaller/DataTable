using System;
using System.Collections;
using System.IO;
using System.Net;
using System.Net.Sockets;
using UnityEngine;

namespace Framework.Network;

public class SocketTcpClient
{
	private Socket _socket;

	private EndPoint _server;

	private MemoryStream _receivedBuffer = new MemoryStream();

	private long _readPos;

	public bool Connected => _socket?.Connected ?? false;

	public bool DataAvailable => _receivedBuffer.Length != 0;

	public int ReceiveBufferSize
	{
		get
		{
			return _socket.ReceiveBufferSize;
		}
		set
		{
			_socket.ReceiveBufferSize = value;
		}
	}

	public int SendBufferSize
	{
		get
		{
			return _socket.SendBufferSize;
		}
		set
		{
			_socket.SendBufferSize = value;
		}
	}

	public event Action<object> onSendComplete;

	public void Close()
	{
		if (_socket == null)
		{
			return;
		}
		if (_socket.Connected)
		{
			try
			{
				_socket.Shutdown(SocketShutdown.Both);
			}
			catch (Exception)
			{
			}
		}
		try
		{
			_socket.Close();
			_socket = null;
		}
		catch (Exception)
		{
		}
	}

	public void Connect(string host, int port, System.Action callback, object state)
	{
		Close();
		_socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
		_server = new IPEndPoint(IPAddress.Parse(host), port);
		SocketAsyncEventArgs e = new SocketAsyncEventArgs
		{
			RemoteEndPoint = _server
		};
		e.Completed += OnEventCompleted;
		e.UserToken = callback;
		_socket.ConnectAsync(e);
	}

	public int Read(byte[] buffer, int offset, int size)
	{
		int num;
		lock (_receivedBuffer)
		{
			_receivedBuffer.Position = _readPos;
			num = _receivedBuffer.Read(buffer, offset, size);
			_readPos += num;
			if (_readPos >= _receivedBuffer.Length)
			{
				_receivedBuffer = new MemoryStream();
				_readPos = 0L;
			}
		}
		return num;
	}

	public void Write(byte[] buffer, int size, object token)
	{
		SocketAsyncEventArgs e = new SocketAsyncEventArgs
		{
			RemoteEndPoint = _server
		};
		e.SetBuffer(buffer, 0, size);
		e.Completed += OnEventCompleted;
		e.UserToken = token;
		if (!_socket.SendAsync(e))
		{
			ProcessSend(e);
		}
	}

	private void ProcessConnect(SocketAsyncEventArgs e)
	{
		if (e.SocketError == SocketError.Success)
		{
			e.SetBuffer(new byte[200000], 0, 200000);
			if (!_socket.ReceiveAsync(e))
			{
				GameMain.RunTask(Task_ProcessReceive(e));
			}
		}
		((System.Action)e.UserToken)();
	}

	private void ProcessReceive(SocketAsyncEventArgs e)
	{
		if (e.SocketError == SocketError.Success)
		{
			if (e.BytesTransferred > 0)
			{
				lock (_receivedBuffer)
				{
					_receivedBuffer.Seek(0L, SeekOrigin.End);
					_receivedBuffer.Write(e.Buffer, 0, e.BytesTransferred);
				}
				if (!_socket.ReceiveAsync(e))
				{
					GameMain.RunTask(Task_ProcessReceive(e));
				}
			}
			else
			{
				Close();
			}
		}
		else if (e.SocketError == SocketError.ConnectionReset)
		{
			Close();
		}
	}

	private void ProcessSend(SocketAsyncEventArgs e)
	{
		_ = e.SocketError;
		onSendComplete?.Invoke(e.UserToken);
	}

	private void OnEventCompleted(object sender, SocketAsyncEventArgs e)
	{
		switch (e.LastOperation)
		{
		case SocketAsyncOperation.Connect:
			ProcessConnect(e);
			break;
		case SocketAsyncOperation.Receive:
			ProcessReceive(e);
			break;
		case SocketAsyncOperation.Send:
			ProcessSend(e);
			break;
		}
	}

	private IEnumerator Task_ProcessReceive(SocketAsyncEventArgs e)
	{
		yield return new WaitForEndOfFrame();
		ProcessReceive(e);
	}
}
