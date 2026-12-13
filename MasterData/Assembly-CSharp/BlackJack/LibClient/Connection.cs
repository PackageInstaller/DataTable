using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Runtime.Remoting.Contexts;
using System.Text.RegularExpressions;
using System.Threading;
using BlackJack.LibClient.Protocol;
using UnityEngine;

namespace BlackJack.LibClient;

[Synchronization]
public class Connection
{
	private int m_currDecodeMsgSeq;

	private DateTime m_nextPrintLogTime = DateTime.MinValue;

	private IProtoProvider m_provider;

	private Socket m_socket;

	private Queue<KeyValuePair<int, object>> m_recvQueue = new Queue<KeyValuePair<int, object>>();

	private MessageBlock m_recvCache = new MessageBlock(65536);

	private int m_lastRecvCacheLength;

	private IPEndPoint m_ipEndPoint;

	private SocketAsyncEventArgs m_connEventArg = new SocketAsyncEventArgs();

	private SocketAsyncEventArgs m_receiveEventArg = new SocketAsyncEventArgs();

	private Timer m_disconnectTimer;

	private Func<Stream, Type, int, object> m_messageDeserializeAction;

	private bool m_needLog;

	private bool m_decodeMsgOnGetMessage = true;

	public ConnectionState State { get; private set; }

	public event Action<string> EventOnLogPrint;

	public Connection(IProtoProvider _1, Func<Stream, Type, int, object> _1 = null, bool _1 = false, bool _1 = true)
	{
		State = ConnectionState.None;
		m_provider = _1;
		m_messageDeserializeAction = _1;
		m_needLog = _1;
		m_decodeMsgOnGetMessage = _1;
	}

	public bool Initialize(string _1, int _1, string _1 = "")
	{
		if (Application.platform == RuntimePlatform.IPhonePlayer)
		{
			string _2 = "";
			AddressFamily _3 = AddressFamily.InterNetwork;
			GetIpType(_1, _1.ToString(), out _2, out _3);
			if (!string.IsNullOrEmpty(_2))
			{
				_1 = _2;
				Debug.Log($"Connection::Initialize, IPV6 remoteAddress = {_1}, remotePort = {_1} remoteDomain={_1}");
				Debug.Log($"Connection::Initialize, IPV6 newServerIp = {_2}, newAddressFamily = {_3.ToString()}");
			}
		}
		IPAddress iPAddress = null;
		if (!string.IsNullOrEmpty(_1))
		{
			iPAddress = ParseServerAdressFromDomain(_1);
			if (iPAddress == null)
			{
				UnityEngine.Debug.LogFormat("Client::Initialize remoteDomain={0}, ParseServerAdressFromDomain error.", _1);
			}
		}
		if (iPAddress != null)
		{
			m_ipEndPoint = new IPEndPoint(iPAddress, _1);
			UnityEngine.Debug.LogFormat("Client::Initialize remoteDomain={0}, domainRemoteAddress={1}", _1, m_ipEndPoint.Address.ToString());
		}
		else
		{
			if (!IPAddress.TryParse(_1, out var address))
			{
				return false;
			}
			m_ipEndPoint = new IPEndPoint(address, _1);
		}
		if (State != ConnectionState.None)
		{
			Close();
		}
		m_recvQueue.Clear();
		StartConnection();
		return true;
	}

	private void StartConnection()
	{
		State = ConnectionState.Connecting;
		m_socket = new Socket(m_ipEndPoint.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
		m_connEventArg = new SocketAsyncEventArgs();
		m_connEventArg.Completed += OnCompletedForConnect;
		m_connEventArg.RemoteEndPoint = m_ipEndPoint;
		if (!m_socket.ConnectAsync(m_connEventArg))
		{
			OnCompletedForConnect(null, m_connEventArg);
		}
	}

	public void Disconnect()
	{
		if (State != ConnectionState.Established)
		{
			return;
		}
		Socket oldSocket = m_socket;
		if (m_disconnectTimer == null)
		{
			m_disconnectTimer = new Timer(delegate
			{
				if (oldSocket == m_socket && !m_socket.Connected && State == ConnectionState.Disconnecting)
				{
					FireEventOnLogPrint("Disconnect.Timerstate=" + State);
					State = ConnectionState.Closed;
					CCMSGConnectionBreak cCMSGConnectionBreak = new CCMSGConnectionBreak
					{
						MessageId = 9002
					};
					WriteMsg2RecvCache(cCMSGConnectionBreak);
				}
			}, null, 500, 1000);
			try
			{
				m_socket.Shutdown(SocketShutdown.Both);
				FireEventOnLogPrint("Disconnect " + State.ToString() + DateTime.Now.ToString("F"));
			}
			catch (Exception arg)
			{
				string text = $"{arg}";
				FireEventOnLogPrint(text);
			}
		}
		State = ConnectionState.Disconnecting;
	}

	public void Close()
	{
		try
		{
			if (m_socket != null)
			{
				m_socket.Close();
			}
			if (m_connEventArg != null)
			{
				m_connEventArg.Dispose();
				m_connEventArg = null;
			}
			if (m_receiveEventArg != null)
			{
				m_receiveEventArg.Dispose();
				m_receiveEventArg = null;
			}
			if (m_disconnectTimer != null)
			{
				m_disconnectTimer.Dispose();
				m_disconnectTimer = null;
			}
		}
		catch (Exception ex)
		{
			Debug.WriteLine($"{ex.GetType()}:{ex.Message}");
		}
		State = ConnectionState.None;
	}

	public KeyValuePair<int, object> GetMessagePair()
	{
		if (m_decodeMsgOnGetMessage)
		{
			TryDecodeMsg();
		}
		KeyValuePair<int, object> result = new KeyValuePair<int, object>(0, null);
		lock (m_recvQueue)
		{
			if (m_recvQueue.Count > 0)
			{
				result = m_recvQueue.Dequeue();
			}
			if (m_needLog)
			{
				DateTime now = DateTime.Now;
				if (now >= m_nextPrintLogTime)
				{
					Debug.Log($"Connection::GetMessagePair, msgId = {result.Key}, currRecvQueueCount = {m_recvQueue.Count}");
					m_nextPrintLogTime = now.AddSeconds(2.0);
				}
			}
		}
		return result;
	}

	public void SendMessage(object _1, ulong? _1 = null)
	{
		if (State != ConnectionState.Established)
		{
			Debug.WriteLine($"SendMessage Error:in State {State}");
			return;
		}
		if (_1 == null)
		{
			Debug.WriteLine("SendMessage Error:msg is null");
			return;
		}
		ArraySegment<byte> arraySegment = ProtoHelper.EncodeMessage(_1, m_provider, _1);
		SocketAsyncEventArgs e = new SocketAsyncEventArgs();
		e.Completed += OnCompletedForSend;
		e.SetBuffer(arraySegment.Array, arraySegment.Offset, arraySegment.Count);
		Debug.WriteLine($"SendMessage Send {_1.GetType().Name}");
		if (!m_socket.SendAsync(e))
		{
			OnCompletedForSendImpl(e);
			e.Dispose();
		}
	}

	private void OnCompletedForSend(object _1, SocketAsyncEventArgs _1)
	{
		OnCompletedForSendImpl(_1);
		_1.Dispose();
	}

	private void OnCompletedForSendImpl(SocketAsyncEventArgs _1)
	{
		try
		{
			if (_1.SocketError == SocketError.Success)
			{
				return;
			}
			throw new Exception("The result of SendAsync is not correct");
		}
		catch (Exception ex)
		{
			CCMSGConnectionSendFailure cCMSGConnectionSendFailure = new CCMSGConnectionSendFailure
			{
				MessageId = 9004,
				ExceptionInfo = ex.ToString()
			};
			WriteMsg2RecvCache(cCMSGConnectionSendFailure);
		}
		if (State == ConnectionState.Established)
		{
			State = ConnectionState.Closed;
			CCMSGConnectionBreak cCMSGConnectionBreak = new CCMSGConnectionBreak
			{
				MessageId = 9002
			};
			WriteMsg2RecvCache(cCMSGConnectionBreak);
			FireEventOnLogPrint("OnCompletedForSendImpl");
		}
	}

	private void OnCompletedForConnect(object _1, SocketAsyncEventArgs _1)
	{
		try
		{
			if (_1.SocketError != SocketError.Success)
			{
				CCMSGConnectionFailure cCMSGConnectionFailure = new CCMSGConnectionFailure
				{
					MessageId = 9003
				};
				WriteMsg2RecvCache(cCMSGConnectionFailure);
				State = ConnectionState.Closed;
				return;
			}
			State = ConnectionState.Established;
			Debug.Log($"Connection::OnCompletedForConnect serverIp = {m_ipEndPoint.Address}, remotePort = {m_ipEndPoint.Port} ");
			CCMSGConnectionReady cCMSGConnectionReady = new CCMSGConnectionReady
			{
				MessageId = 9001
			};
			WriteMsg2RecvCache(cCMSGConnectionReady);
			m_receiveEventArg = new SocketAsyncEventArgs();
			m_receiveEventArg.Completed += OnCompletedForReceive;
			m_receiveEventArg.SetBuffer(new byte[65536], 0, 65536);
			if (!m_socket.ReceiveAsync(m_receiveEventArg))
			{
				OnCompletedForReceive(null, m_receiveEventArg);
			}
		}
		catch
		{
		}
	}

	private void OnCompletedForReceive(object _1, SocketAsyncEventArgs _1)
	{
		try
		{
			if (_1.SocketError != SocketError.Success)
			{
				FireEventOnLogPrint("Socket Error: " + _1.SocketError.ToString() + DateTime.Now.ToString("F"));
				throw new Exception($"The result of ReceiveAsync is not correct, SocketError={_1.SocketError}");
			}
			if (_1.BytesTransferred != 0)
			{
				lock (m_recvCache)
				{
					m_recvCache.Write(_1.Buffer, _1.BytesTransferred);
				}
				if (!m_decodeMsgOnGetMessage)
				{
					TryDecodeMsg();
				}
				if (m_needLog)
				{
					Debug.Log($"OnCompletedForReceiveImpl Receive {_1.BytesTransferred} RecvCache.Length={m_recvCache.Length}");
				}
				if (m_receiveEventArg != null)
				{
					m_receiveEventArg.SetBuffer(0, 65536);
					if (!m_socket.ReceiveAsync(m_receiveEventArg))
					{
						OnCompletedForReceive(null, m_receiveEventArg);
					}
				}
				return;
			}
			FireEventOnLogPrint("eventArgs.BytesTransferred == 0 " + DateTime.Now.ToString("F"));
		}
		catch (Exception ex)
		{
			FireEventOnLogPrint("Socket Error Try Catch: " + _1.SocketError.ToString() + DateTime.Now.ToString("F"));
			CCMSGConnectionRecvFailure cCMSGConnectionRecvFailure = new CCMSGConnectionRecvFailure
			{
				MessageId = 9005,
				ExceptionInfo = ex.ToString()
			};
			WriteMsg2RecvCache(cCMSGConnectionRecvFailure);
		}
		if (State == ConnectionState.Established || State == ConnectionState.Disconnecting)
		{
			FireEventOnLogPrint("eventArgs.BytesTransferred == 0 LB_CONNBREAK " + State.ToString() + DateTime.Now.ToString("F"));
			FireEventOnLogPrint("OnCompletedForReceivestate=" + State);
			State = ConnectionState.Closed;
			CCMSGConnectionBreak cCMSGConnectionBreak = new CCMSGConnectionBreak
			{
				MessageId = 9002
			};
			WriteMsg2RecvCache(cCMSGConnectionBreak);
		}
	}

	private void WriteMsg2RecvCache(object _1)
	{
		lock (m_recvCache)
		{
			ArraySegment<byte> arraySegment = ProtoHelper.EncodeMessage(_1, m_provider);
			m_recvCache.Write(arraySegment.Array, arraySegment.Count);
		}
		if (!m_decodeMsgOnGetMessage)
		{
			TryDecodeMsg();
		}
	}

	private void TryDecodeMsg()
	{
		lock (m_recvCache)
		{
			if (m_lastRecvCacheLength == m_recvCache.Length)
			{
				return;
			}
			do
			{
				object obj = ProtoHelper.DecodeMessage(m_recvCache, m_provider, out var , m_messageDeserializeAction, m_needLog);
				if (obj == null)
				{
					break;
				}
				if (m_needLog)
				{
					Debug.Log($"Connection::TryDecodeMsg, msgId = {}");
				}
				KeyValuePair<int, object> item = new KeyValuePair<int, object>(, obj);
				lock (m_recvQueue)
				{
					m_recvQueue.Enqueue(item);
				}
			}
			while (m_recvCache.Length != 0);
			if (m_needLog)
			{
				Debug.Log($"OnCompletedForReceiveImpl Receive End, RecvCache.Length={m_recvCache.Length}");
			}
			m_recvCache.Crunch();
			m_lastRecvCacheLength = m_recvCache.Length;
		}
	}

	public static string GetIPv6String(string _1, string _1)
	{
		return _1 + "&&ipv4";
	}

	private void GetIpType(string _1, string _1, out string _1, out AddressFamily _1)
	{
		_1 = AddressFamily.InterNetwork;
		_1 = _1;
		try
		{
			string iPv6String = GetIPv6String(_1, _1);
			Debug.Log($"Connection::GetIpType, IPV6 serverIp = {_1}, remotePort = {_1} mIPv6={iPv6String}");
			if (!string.IsNullOrEmpty(iPv6String))
			{
				string[] array = Regex.Split(iPv6String, "&&");
				if (array != null && array.Length >= 2 && array[1] == "ipv6")
				{
					_1 = array[0];
					_1 = AddressFamily.InterNetworkV6;
				}
			}
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}

	public IPAddress ParseServerAdressFromDomain(string _1)
	{
		try
		{
			IPHostEntry hostEntry = Dns.GetHostEntry(_1);
			if (hostEntry.AddressList.Length != 0)
			{
				return hostEntry.AddressList[0];
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	private void FireEventOnLogPrint(string _1, string _1 = "")
	{
		if (string.IsNullOrEmpty(_1))
		{
			_1 = $"m_ipEndPoint={m_ipEndPoint.Address.ToString()}:{m_ipEndPoint.Port} CCMSGConnectionBreak happen. callFun={_1}";
		}
		if (EventOnLogPrint != null)
		{
			EventOnLogPrint(_1);
		}
	}

	public int GetEndpoint()
	{
		if (m_ipEndPoint == null)
		{
			return 0;
		}
		return m_ipEndPoint.Port;
	}
}
