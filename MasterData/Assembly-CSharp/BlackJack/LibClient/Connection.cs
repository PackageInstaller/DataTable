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

	public Connection(IProtoProvider p1, Func<Stream, Type, int, object> p2 = null, bool p3 = false, bool p4 = true)
	{
		State = ConnectionState.None;
		m_provider = p1;
		m_messageDeserializeAction = p2;
		m_needLog = p3;
		m_decodeMsgOnGetMessage = p4;
	}

	public bool Initialize(string p1, int p2, string p3 = "")
	{
		if (Application.platform == RuntimePlatform.IPhonePlayer)
		{
			string p4 = "";
			AddressFamily p5 = AddressFamily.InterNetwork;
			GetIpType(p1, p2.ToString(), out p4, out p5);
			if (!string.IsNullOrEmpty(p4))
			{
				p1 = p4;
				Debug.Log($"Connection::Initialize, IPV6 remoteAddress = {p1}, remotePort = {p2} remoteDomain={p3}");
				Debug.Log($"Connection::Initialize, IPV6 newServerIp = {p4}, newAddressFamily = {p5.ToString()}");
			}
		}
		IPAddress iPAddress = null;
		if (!string.IsNullOrEmpty(p3))
		{
			iPAddress = ParseServerAdressFromDomain(p3);
			if (iPAddress == null)
			{
				UnityEngine.Debug.LogFormat("Client::Initialize remoteDomain={0}, ParseServerAdressFromDomain error.", p3);
			}
		}
		if (iPAddress != null)
		{
			m_ipEndPoint = new IPEndPoint(iPAddress, p2);
			UnityEngine.Debug.LogFormat("Client::Initialize remoteDomain={0}, domainRemoteAddress={1}", p3, m_ipEndPoint.Address.ToString());
		}
		else
		{
			if (!IPAddress.TryParse(p1, out var address))
			{
				return false;
			}
			m_ipEndPoint = new IPEndPoint(address, p2);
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
			m_disconnectTimer = new Timer((object obj) =>
			{
				if (oldSocket == m_socket && !m_socket.Connected && State == ConnectionState.Disconnecting)
				{
					FireEventOnLogPrint("Disconnect.Timerstate=" + State);
					State = ConnectionState.Closed;
					CCMSGConnectionBreak p2 = new CCMSGConnectionBreak
					{
						MessageId = 9002
					};
					WriteMsg2RecvCache(p2);
				}
			}, null, 500, 1000);
			try
			{
				m_socket.Shutdown(SocketShutdown.Both);
				FireEventOnLogPrint("Disconnect " + State.ToString() + DateTime.Now.ToString("F"));
			}
			catch (Exception arg)
			{
				string p = $"{arg}";
				FireEventOnLogPrint(p);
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

	public void SendMessage(object p1, ulong? p2 = null)
	{
		if (State != ConnectionState.Established)
		{
			Debug.WriteLine($"SendMessage Error:in State {State}");
			return;
		}
		if (p1 == null)
		{
			Debug.WriteLine("SendMessage Error:msg is null");
			return;
		}
		ArraySegment<byte> arraySegment = ProtoHelper.EncodeMessage(p1, m_provider, p2);
		SocketAsyncEventArgs e = new SocketAsyncEventArgs();
		e.Completed += OnCompletedForSend;
		e.SetBuffer(arraySegment.Array, arraySegment.Offset, arraySegment.Count);
		Debug.WriteLine($"SendMessage Send {p1.GetType().Name}");
		if (!m_socket.SendAsync(e))
		{
			OnCompletedForSendImpl(e);
			e.Dispose();
		}
	}

	private void OnCompletedForSend(object p1, SocketAsyncEventArgs p2)
	{
		OnCompletedForSendImpl(p2);
		p2.Dispose();
	}

	private void OnCompletedForSendImpl(SocketAsyncEventArgs p1)
	{
		try
		{
			if (p1.SocketError == SocketError.Success)
			{
				return;
			}
			throw new Exception("The result of SendAsync is not correct");
		}
		catch (Exception ex)
		{
			CCMSGConnectionSendFailure p2 = new CCMSGConnectionSendFailure
			{
				MessageId = 9004,
				ExceptionInfo = ex.ToString()
			};
			WriteMsg2RecvCache(p2);
		}
		if (State == ConnectionState.Established)
		{
			State = ConnectionState.Closed;
			CCMSGConnectionBreak p3 = new CCMSGConnectionBreak
			{
				MessageId = 9002
			};
			WriteMsg2RecvCache(p3);
			FireEventOnLogPrint("OnCompletedForSendImpl");
		}
	}

	private void OnCompletedForConnect(object p1, SocketAsyncEventArgs p2)
	{
		try
		{
			if (p2.SocketError != SocketError.Success)
			{
				CCMSGConnectionFailure p3 = new CCMSGConnectionFailure
				{
					MessageId = 9003
				};
				WriteMsg2RecvCache(p3);
				State = ConnectionState.Closed;
				return;
			}
			State = ConnectionState.Established;
			Debug.Log($"Connection::OnCompletedForConnect serverIp = {m_ipEndPoint.Address}, remotePort = {m_ipEndPoint.Port} ");
			CCMSGConnectionReady p4 = new CCMSGConnectionReady
			{
				MessageId = 9001
			};
			WriteMsg2RecvCache(p4);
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

	private void OnCompletedForReceive(object p1, SocketAsyncEventArgs p2)
	{
		try
		{
			if (p2.SocketError != SocketError.Success)
			{
				FireEventOnLogPrint("Socket Error: " + p2.SocketError.ToString() + DateTime.Now.ToString("F"));
				throw new Exception($"The result of ReceiveAsync is not correct, SocketError={p2.SocketError}");
			}
			if (p2.BytesTransferred != 0)
			{
				lock (m_recvCache)
				{
					m_recvCache.Write(p2.Buffer, p2.BytesTransferred);
				}
				if (!m_decodeMsgOnGetMessage)
				{
					TryDecodeMsg();
				}
				if (m_needLog)
				{
					Debug.Log($"OnCompletedForReceiveImpl Receive {p2.BytesTransferred} RecvCache.Length={m_recvCache.Length}");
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
			FireEventOnLogPrint("Socket Error Try Catch: " + p2.SocketError.ToString() + DateTime.Now.ToString("F"));
			CCMSGConnectionRecvFailure p3 = new CCMSGConnectionRecvFailure
			{
				MessageId = 9005,
				ExceptionInfo = ex.ToString()
			};
			WriteMsg2RecvCache(p3);
		}
		if (State == ConnectionState.Established || State == ConnectionState.Disconnecting)
		{
			FireEventOnLogPrint("eventArgs.BytesTransferred == 0 LB_CONNBREAK " + State.ToString() + DateTime.Now.ToString("F"));
			FireEventOnLogPrint("OnCompletedForReceivestate=" + State);
			State = ConnectionState.Closed;
			CCMSGConnectionBreak p4 = new CCMSGConnectionBreak
			{
				MessageId = 9002
			};
			WriteMsg2RecvCache(p4);
		}
	}

	private void WriteMsg2RecvCache(object p1)
	{
		lock (m_recvCache)
		{
			ArraySegment<byte> arraySegment = ProtoHelper.EncodeMessage(p1, m_provider);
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
				object obj = ProtoHelper.DecodeMessage(m_recvCache, m_provider, out var p, m_messageDeserializeAction, m_needLog);
				if (obj == null)
				{
					break;
				}
				if (m_needLog)
				{
					Debug.Log($"Connection::TryDecodeMsg, msgId = {p}");
				}
				KeyValuePair<int, object> item = new KeyValuePair<int, object>(p, obj);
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

	public static string GetIPv6String(string p1, string p2)
	{
		return p1 + "&&ipv4";
	}

	private void GetIpType(string p1, string p2, out string p3, out AddressFamily p4)
	{
		p4 = AddressFamily.InterNetwork;
		p3 = p1;
		try
		{
			string iPv6String = GetIPv6String(p1, p2);
			Debug.Log($"Connection::GetIpType, IPV6 serverIp = {p1}, remotePort = {p2} mIPv6={iPv6String}");
			if (!string.IsNullOrEmpty(iPv6String))
			{
				string[] array = Regex.Split(iPv6String, "&&");
				if (array != null && array.Length >= 2 && array[1] == "ipv6")
				{
					p3 = array[0];
					p4 = AddressFamily.InterNetworkV6;
				}
			}
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}

	public IPAddress ParseServerAdressFromDomain(string p1)
	{
		try
		{
			IPHostEntry hostEntry = Dns.GetHostEntry(p1);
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

	private void FireEventOnLogPrint(string p1, string p2 = "")
	{
		if (string.IsNullOrEmpty(p2))
		{
			p2 = $"m_ipEndPoint={m_ipEndPoint.Address.ToString()}:{m_ipEndPoint.Port} CCMSGConnectionBreak happen. callFun={p1}";
		}
		if (EventOnLogPrint != null)
		{
			EventOnLogPrint(p2);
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
