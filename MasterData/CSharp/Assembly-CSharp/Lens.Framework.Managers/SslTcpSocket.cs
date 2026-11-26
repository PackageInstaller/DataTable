using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Threading.Tasks;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Log;

namespace Lens.Framework.Managers;

public class SslTcpSocket : BaseSocket
{
	private const int THREAD_JOIN_TIMEOUT_MILLISECONDS = 200;

	private SslStream m_SslStream;

	private string m_ServerHostName;

	private bool m_SkipCertificateValidation;

	private Task m_connectTask;

	private CancellationTokenSource m_connectTaskCancellationTokenSource;

	private CancellationToken m_connectCancellationToken;

	private Task m_sendTask;

	private CancellationTokenSource m_sendTaskCancellationTokenSource;

	private CancellationToken m_sendCancellationToken;

	private Task m_recvTask;

	private CancellationTokenSource m_recvTaskCancellationTokenSource;

	private CancellationToken m_recvCancellationToken;

	private ConcurrentQueue<NetMsgData> m_SendingMsgQueue = new ConcurrentQueue<NetMsgData>();

	private AutoResetEvent m_SendEvent = new AutoResetEvent(initialState: false);

	private MemoryStream m_ReceiveStream;

	private AutoResetEvent m_KeyEvent = new AutoResetEvent(initialState: false);

	private List<NetworkEvent> m_netEventList = new List<NetworkEvent>();

	private List<NetworkEvent> m_netEventListExecuting = new List<NetworkEvent>();

	private Socket m_receiveEofSocket;

	private object m_eventLock = new object();

	private int m_socketTimeOut = 10000;

	private Socket m_tryingSocket;

	protected List<IPAddress> m_IPAddressList = new List<IPAddress>();

	private uint m_crcDelay;

	private NetMsgProcessor m_NetMsgProcessor = new NetMsgProcessor();

	private Queue<ushort> m_crcQue = new Queue<ushort>(4);

	public override SocketType SocketType => SocketType.Stream;

	public override ProtocolType ProtocolType => ProtocolType.Tcp;

	private ConcurrentQueue<NetMsgData> m_ReceiveMsgQueue
	{
		get
		{
			if (m_NetMsgProcessor.receiveMsgQueue == null)
			{
				m_NetMsgProcessor.receiveMsgQueue = new ConcurrentQueue<NetMsgData>();
			}
			return m_NetMsgProcessor.receiveMsgQueue;
		}
	}

	public uint crcDelay
	{
		set
		{
			m_crcDelay = value;
		}
	}

	public SslTcpSocket(string ipOrHost, int port, bool skipCertValidation = false)
		: base(ipOrHost, port)
	{
		m_ServerHostName = ipOrHost;
		m_SkipCertificateValidation = skipCertValidation;
		InitIPAddressList();
	}

	public override void Connect(int socketTimeOut = 10000)
	{
		m_socketTimeOut = socketTimeOut;
		StartConnectThread();
	}

	private void StartConnectThread()
	{
		try
		{
			StopConnectThread();
		}
		catch (Exception)
		{
		}
		m_connectTaskCancellationTokenSource = new CancellationTokenSource();
		m_connectCancellationToken = m_connectTaskCancellationTokenSource.Token;
		m_connectCancellationToken.Register(() =>
		{
		});
		m_connectTask = new Task(ConnectAsync, m_connectCancellationToken);
		m_connectTask.Start();
	}

	private void StopConnectThread()
	{
		try
		{
			if (m_connectTask != null && m_connectTaskCancellationTokenSource != null)
			{
				m_connectTaskCancellationTokenSource.Cancel();
				m_connectTask = null;
			}
		}
		catch (Exception)
		{
		}
	}

	private void ConnectAsync()
	{
		try
		{
			m_connectCancellationToken.ThrowIfCancellationRequested();
			AddNetEvent(new NetworkEvent(this, 1, string.Empty, EventConnecting));
			Thread.Sleep(100);
			Connect((Socket socket) =>
			{
				m_connectCancellationToken.ThrowIfCancellationRequested();
				if (socket != null && socket.Connected)
				{
					m_Socket = socket;
					m_Socket.NoDelay = true;
					if (PerformSslHandshake())
					{
						AddNetEvent(new NetworkEvent(this, 2, string.Empty, EventConnected));
					}
					else
					{
						AddNetEvent(new NetworkEvent(this, 5, string.Empty, EventConnectFailed));
						MJLog.LogError("SSL握手失败", ELogModule.Net);
					}
				}
				else
				{
					AddNetEvent(new NetworkEvent(this, 5, string.Empty, EventConnectFailed));
					MJLog.LogError("EventConnectFailed: {0}", socket?.Connected, ELogModule.Net);
				}
			});
		}
		catch (SocketException arg)
		{
			AddNetEvent(new NetworkEvent(this, 5, string.Empty, EventConnectFailed));
			MJLog.LogError("EventConnectFailed: {0}", arg, ELogModule.Net);
		}
		finally
		{
			m_tryingSocket = null;
		}
	}

	private bool PerformSslHandshake()
	{
		try
		{
			NetworkStream innerStream = new NetworkStream(m_Socket, ownsSocket: false);
			if (m_SkipCertificateValidation)
			{
				m_SslStream = new SslStream(innerStream, leaveInnerStreamOpen: false, ValidateCertificateSkip, null);
			}
			else
			{
				m_SslStream = new SslStream(innerStream, leaveInnerStreamOpen: false, ValidateCertificate, null);
			}
			m_SslStream.AuthenticateAsClient(m_ServerHostName, null, SslProtocols.Tls12 | SslProtocols.Tls13, checkCertificateRevocation: false);
			return true;
		}
		catch (Exception ex)
		{
			MJLog.LogError("SSL握手异常: {0}\nStackTrace: {1}\nInner: {2}", ex.Message, ex.StackTrace, ex.InnerException, ELogModule.Net);
			m_SslStream?.Dispose();
			m_SslStream = null;
			return false;
		}
	}

	private bool ValidateCertificate(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
	{
		if (sslPolicyErrors == SslPolicyErrors.None)
		{
			return true;
		}
		return false;
	}

	private bool ValidateCertificateSkip(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
	{
		return true;
	}

	private void Connect(Action<Socket> callBack)
	{
		foreach (IPAddress iPAddress in m_IPAddressList)
		{
			m_connectCancellationToken.ThrowIfCancellationRequested();
			m_tryingSocket = CreateSocket(iPAddress);
			Socket tryingSocket = m_tryingSocket;
			IPEndPoint remoteEP = new IPEndPoint(iPAddress, p_port);
			IAsyncResult asyncResult = tryingSocket.BeginConnect(remoteEP, null, null);
			asyncResult.AsyncWaitHandle.WaitOne(m_socketTimeOut);
			if (tryingSocket.Connected)
			{
				tryingSocket.EndConnect(asyncResult);
				callBack?.Invoke(tryingSocket);
				return;
			}
			tryingSocket.Close();
		}
		callBack?.Invoke(null);
	}

	private Socket CreateSocket(IPAddress ipAddr)
	{
		AddressFamily addressFamily = ((ipAddr.AddressFamily != AddressFamily.InterNetworkV6) ? AddressFamily.InterNetwork : AddressFamily.InterNetworkV6);
		return new Socket(addressFamily, SocketType, ProtocolType);
	}

	protected void InitIPAddressList()
	{
		try
		{
			m_IPAddressList.Clear();
			IPAddress[] array = ((!IPAddress.TryParse(p_ipOrHost, out var address)) ? Dns.GetHostEntry(p_ipOrHost).AddressList : new IPAddress[1] { address });
			if (array == null || array.Length == 0)
			{
				MJLog.LogError("地址解析的时候出现错误", ELogModule.Net);
				return;
			}
			IPAddress[] array2 = array;
			foreach (IPAddress iPAddress in array2)
			{
				if (IsV6Ip(iPAddress.ToString()))
				{
					m_IPAddressList.Insert(0, iPAddress);
				}
				else
				{
					m_IPAddressList.Insert(m_IPAddressList.Count, iPAddress);
				}
			}
		}
		catch (Exception ex)
		{
			MJLog.LogError("{0}, 地址解析错误:{1}", p_ipOrHost, ex.Message, ELogModule.Net);
		}
	}

	private void CloseSocket()
	{
		try
		{
			if (m_SslStream != null)
			{
				m_SslStream.Close();
				m_SslStream.Dispose();
				m_SslStream = null;
			}
		}
		catch (Exception)
		{
		}
		try
		{
			if (m_Socket != null)
			{
				m_Socket.Shutdown(SocketShutdown.Both);
			}
		}
		catch (Exception)
		{
		}
		try
		{
			if (m_Socket != null)
			{
				m_Socket.Disconnect(reuseSocket: false);
			}
		}
		catch (Exception)
		{
		}
		try
		{
			if (m_Socket != null)
			{
				m_Socket.Close();
			}
		}
		catch (Exception)
		{
		}
		try
		{
			if (m_Socket != null)
			{
				m_Socket.Dispose();
			}
		}
		catch (Exception)
		{
		}
		m_Socket = null;
	}

	private void SocketConnectSuccess()
	{
		Volatile.Write(ref m_ioFailed, 0);
		m_Translator.Init();
		m_ReceiveStream = m_Translator.ReceiveStream as MemoryStream;
		StartReceiveThread();
		StartSendThread();
		StopConnectThread();
	}

	private void ClearAction()
	{
		connectingHandler = null;
		connectedHandler = null;
		connectFailureHandler = null;
		sendFailureHandler = null;
		receiveFailureHandler = null;
	}

	private void ClearEnqueue()
	{
		m_SendingMsgQueue.Clear();
		NetMsgData result;
		while (m_ReceiveMsgQueue.TryDequeue(out result))
		{
			NetMsgData.Return(result);
		}
	}

	private void ClearSendState()
	{
		m_crcDelay = 0u;
		m_crcQue.Clear();
	}

	public override void Disconnect()
	{
		m_receiveEofSocket = null;
		StopIoOnFailure();
		try
		{
			StopConnectThread();
			StopSendThread();
			StopReceiveThread();
			m_tryingSocket?.Close();
		}
		catch (Exception)
		{
		}
		CloseSocket();
		ClearEnqueue();
		ClearSendState();
		m_Translator?.Reset();
		disconnectedHandler?.Invoke();
	}

	public override void Dispose()
	{
		lock (m_eventLock)
		{
			m_netEventList.Clear();
			m_netEventListExecuting.Clear();
		}
		Disconnect();
		m_Translator = null;
		disconnectedHandler = null;
		disposeHandler?.Invoke();
		disposeHandler = null;
		ClearAction();
	}

	private void StartSendThread()
	{
		try
		{
			StopSendThread();
		}
		catch (Exception)
		{
		}
		m_sendTaskCancellationTokenSource = new CancellationTokenSource();
		m_sendCancellationToken = m_sendTaskCancellationTokenSource.Token;
		m_sendCancellationToken.Register(() =>
		{
		});
		m_sendTask = new Task(SendThread, m_sendCancellationToken, TaskCreationOptions.LongRunning);
		m_sendTask.Start();
	}

	private void StopSendThread()
	{
		try
		{
			if (m_sendTask != null && m_sendTaskCancellationTokenSource != null)
			{
				m_sendTaskCancellationTokenSource.Cancel();
				m_SendEvent.Set();
				if (m_sendTask.Id != Task.CurrentId && !m_sendTask.Wait(200))
				{
					MJLog.LogError("[TLS] StopSendThread wait timeout.", ELogModule.Net);
				}
				m_sendTask = null;
			}
			Thread.MemoryBarrier();
			m_SendEvent.Set();
		}
		catch (Exception)
		{
		}
	}

	private void SendThread()
	{
		while (!m_sendTaskCancellationTokenSource.IsCancellationRequested && IsConnect)
		{
			try
			{
				m_sendCancellationToken.ThrowIfCancellationRequested();
				if (m_SendingMsgQueue.Count == 0)
				{
					m_SendEvent.WaitOne();
				}
				else
				{
					ToSend();
				}
			}
			catch (SocketException)
			{
				AddNetEvent(new NetworkEvent(this, 7, string.Empty, EventSendFailed));
			}
			catch (ObjectDisposedException)
			{
			}
			catch (OperationCanceledException)
			{
			}
			catch (Exception ex4)
			{
				MJLog.LogError("SendThread: {0}", ex4.ToString(), ELogModule.Net);
				AddNetEvent(new NetworkEvent(this, 7, string.Empty, EventSendFailed));
			}
		}
	}

	private void ToSend()
	{
		if (m_SendingMsgQueue.TryDequeue(out var result))
		{
			m_sendCancellationToken.ThrowIfCancellationRequested();
			if (m_crcQue.Count > 0)
			{
				result.crc16 = m_crcQue.Peek();
			}
			m_Translator.Pack(result, out var len, out var data);
			ushort crc = result.crc16;
			sendedHandler?.Invoke(result, data, 0, len);
			if (m_SslStream == null || !m_SslStream.CanWrite)
			{
				throw new IOException("SslStream不可写");
			}
			m_SslStream.Write(data, 0, len);
			m_SslStream.Flush();
			m_crcQue.Enqueue(crc);
			if (m_crcQue.Count > m_crcDelay)
			{
				m_crcQue.Dequeue();
			}
		}
	}

	public override void SendMsg(INetMsg data)
	{
		m_SendingMsgQueue.Enqueue((NetMsgData)data);
		Thread.MemoryBarrier();
		m_SendEvent.Set();
	}

	private void StartReceiveThread()
	{
		try
		{
			StopReceiveThread();
		}
		catch (Exception)
		{
		}
		m_recvTaskCancellationTokenSource = new CancellationTokenSource();
		m_recvCancellationToken = m_recvTaskCancellationTokenSource.Token;
		m_recvCancellationToken.Register(() =>
		{
		});
		m_recvTask = new Task(ReceiveThread, m_recvCancellationToken, TaskCreationOptions.LongRunning);
		m_recvTask.Start();
	}

	private void StopReceiveThread()
	{
		try
		{
			if (m_recvTask != null && m_recvTaskCancellationTokenSource != null)
			{
				m_recvTaskCancellationTokenSource.Cancel();
				m_KeyEvent.Set();
				if (m_recvTask.Id != Task.CurrentId && !m_recvTask.Wait(200))
				{
					MJLog.LogError("[TLS] StopReceiveThread wait timeout.", ELogModule.Net);
				}
				m_recvTask = null;
			}
			Thread.MemoryBarrier();
			m_KeyEvent.Set();
		}
		catch (Exception ex)
		{
			MJLog.LogError("StopReceiveThread: {0}", ex.ToString(), ELogModule.Net);
		}
	}

	private void ReceiveThread()
	{
		try
		{
			while (!m_recvTaskCancellationTokenSource.IsCancellationRequested && IsConnect)
			{
				Receive();
			}
		}
		catch (Exception)
		{
		}
	}

	private void Receive()
	{
		try
		{
			ToReceive();
		}
		catch (EndOfStreamException)
		{
			AddNetEvent(new NetworkEvent(m_Socket, 7, string.Empty, EventReceiveEof));
		}
		catch (SocketException)
		{
			AddNetEvent(new NetworkEvent(this, 7, string.Empty, EventReceiveFailed));
		}
		catch (ObjectDisposedException)
		{
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception ex5)
		{
			MJLog.LogError("ReceiveThread: {0}", ex5.ToString(), ELogModule.Net);
			AddNetEvent(new NetworkEvent(this, 7, string.Empty, EventReceiveFailed));
		}
	}

	private INetMsg ReceiveHeader(out MessageFlag flag, out int packetLength)
	{
		flag = MessageFlag.None;
		ResetReceiveStream(4L);
		WaitReceiveFinish();
		byte b = (byte)m_ReceiveStream.ReadByte();
		byte b2 = (byte)m_ReceiveStream.ReadByte();
		byte b3 = (byte)m_ReceiveStream.ReadByte();
		byte b4 = (byte)m_ReceiveStream.ReadByte();
		packetLength = (b << 24) | (b2 << 16) | (b3 << 8) | b4;
		if (packetLength < 25 || packetLength > 1048576)
		{
			throw new InvalidDataException("Gate wire packet length out of range.");
		}
		m_ReceiveStream.SetLength(packetLength);
		WaitReceiveFinish();
		m_ReceiveStream.Position = 0L;
		INetMsg msg;
		while (true)
		{
			if (m_recvCancellationToken.IsCancellationRequested || !IsConnect)
			{
				return null;
			}
			if (m_Translator.UnPackHeader(out msg, out flag, out var _) != NetPacketReadResult.WaitingEncryptKey)
			{
				break;
			}
			m_KeyEvent.WaitOne();
		}
		return msg;
	}

	private void ReceivePacket(INetMsg msg, MessageFlag flag)
	{
		if (!m_Translator.UnPackPacket(msg, flag))
		{
			throw new Exception("Net: UnPackPacket error");
		}
	}

	private void WaitReceiveFinish()
	{
		int num = (int)m_ReceiveStream.Length;
		if (num <= 0)
		{
			return;
		}
		int num2 = (int)m_ReceiveStream.Position;
		while (true)
		{
			m_recvCancellationToken.ThrowIfCancellationRequested();
			int num3 = 0;
			if (m_SslStream != null && m_SslStream.CanRead)
			{
				num3 = m_SslStream.Read(m_ReceiveStream.GetBuffer(), num2, num - num2);
				num2 += num3;
				if (num2 < num)
				{
					if (num3 == 0)
					{
						throw new EndOfStreamException("Gate connection closed during a frame.");
					}
					continue;
				}
				break;
			}
			throw new IOException("SslStream不可读");
		}
	}

	private void ToReceive()
	{
		INetMsg netMsg = ReceiveHeader(out var flag, out var _);
		if (netMsg != null)
		{
			NetMsgData netMsgData = (NetMsgData)netMsg;
			try
			{
				ReceivePacket(netMsg, flag);
			}
			catch
			{
				NetMsgData.Return(netMsgData);
				throw;
			}
			m_ReceiveMsgQueue.Enqueue(netMsgData);
			receiveThreadHandler?.Invoke(netMsg);
		}
	}

	private void ResetReceiveStream(long len)
	{
		m_ReceiveStream.Position = 0L;
		m_ReceiveStream.SetLength(len);
	}

	private void AddNetEvent(NetworkEvent networkEvent)
	{
		if (networkEvent.result == 7)
		{
			if (!StopIoOnFailure())
			{
				return;
			}
			m_SendEvent.Set();
			m_KeyEvent.Set();
		}
		lock (m_eventLock)
		{
			m_netEventList.Add(networkEvent);
		}
	}

	private void HandleEvent()
	{
		lock (m_eventLock)
		{
			if (m_netEventList.Count == 0)
			{
				return;
			}
			List<NetworkEvent> netEventListExecuting = m_netEventListExecuting;
			List<NetworkEvent> netEventList = m_netEventList;
			m_netEventList = netEventListExecuting;
			m_netEventListExecuting = netEventList;
		}
		for (int i = 0; i < m_netEventListExecuting.Count; i++)
		{
			NetworkEvent networkEvent = m_netEventListExecuting.get_Item(i);
			networkEvent.handler?.Invoke(networkEvent.sender, networkEvent.result, networkEvent.msg);
		}
		m_netEventListExecuting.Clear();
	}

	private void EventConnecting(object sender, int result, string msg)
	{
		connectingHandler?.Invoke();
	}

	private void EventConnected(object sender, int result, string msg)
	{
		SocketConnectSuccess();
		connectedHandler?.Invoke();
	}

	private void EventConnectFailed(object sender, int result, string msg)
	{
		connectFailureHandler?.Invoke();
	}

	private void EventSendFailed(object sender, int result, string msg)
	{
		sendFailureHandler?.Invoke();
	}

	private void EventReceiveFailed(object sender, int result, string msg)
	{
		receiveFailureHandler?.Invoke();
	}

	private void EventReceiveEof(object sender, int result, string msg)
	{
		if (sender == m_Socket)
		{
			m_receiveEofSocket = m_Socket;
		}
	}

	public override void Update()
	{
		HandleEvent();
		UpdateReceiveMessage();
		if (m_receiveEofSocket != null && m_receiveEofSocket == m_Socket && m_ReceiveMsgQueue.IsEmpty)
		{
			m_receiveEofSocket = null;
			EventReceiveFailed(this, 7, string.Empty);
		}
	}

	private void UpdateReceiveMessage()
	{
		if (Volatile.Read(ref m_ioFailed) != 0 && m_receiveEofSocket == null)
		{
			return;
		}
		if (NetManager.GameConnectStatus == EGameConnectStatus.InGame)
		{
			if (m_NetMsgProcessor.receiveHandler == null)
			{
				m_NetMsgProcessor.receiveHandler = receiveHandler;
			}
			m_NetMsgProcessor.Update();
		}
		else
		{
			NetMsgData result;
			while (m_ReceiveMsgQueue.TryDequeue(out result))
			{
				receiveHandler?.Invoke(result);
			}
		}
	}

	public void ChangeEncryptKey(byte[] key, uint crytype = 0u)
	{
		try
		{
			m_Translator.SetEncryptKey(key, crytype);
		}
		catch
		{
			AddNetEvent(new NetworkEvent(this, 7, string.Empty, EventReceiveFailed));
			throw;
		}
		Thread.MemoryBarrier();
		m_KeyEvent.Set();
	}
}
