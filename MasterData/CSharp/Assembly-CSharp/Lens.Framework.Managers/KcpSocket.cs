using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Log;
using kcp2k;

namespace Lens.Framework.Managers;

public class KcpSocket : BaseSocket, IKcpBatchFlushSink
{
	private sealed class ConvSwitchRequest
	{
		public readonly uint Conv;

		public readonly ulong? Signature;

		public ConvSwitchRequest(uint conv, ulong? signature)
		{
			Conv = conv;
			Signature = signature;
		}
	}

	private enum KcpPacketDeserializeResult
	{
		Success,
		WaitingEncryptKey,
		Failed
	}

	public const int UdpSignatureLength = 8;

	private const uint KCP_NO_DELAY = 1u;

	private const int KCP_FAST_RESEND = 2;

	private const bool KCP_NO_CONGESTION_CONTROL = true;

	private const int SOCKET_RECV_BUFFER_SIZE = 5242880;

	private const int SOCKET_SEND_BUFFER_SIZE = 5242880;

	private const int MAX_SEND_QUEUE_COUNT = 10000;

	private const int MAX_KCP_WAIT_SEND_COUNT = 10000;

	private const int MAX_KCP_MESSAGE_SIZE = 1048576;

	private const int MAX_PACKET_LENGTH = 1048576;

	private const int MIN_PACKET_LENGTH = 25;

	private const int MIN_WORKER_WAIT_MILLISECONDS = 1;

	private const int MAX_WORKER_WAIT_MILLISECONDS = 10;

	private const int THREAD_JOIN_TIMEOUT_MILLISECONDS = 200;

	private const int INITIAL_KCP_MESSAGE_BUFFER_SIZE = 65536;

	private const int RAW_UDP_RECEIVE_BUFFER_SIZE = 65536;

	private const int MAX_PENDING_ENCRYPTED_PACKET_COUNT = 256;

	private const int PACKET_MSG_ID_BYTES = 2;

	private const int KCP_INPUT_DIAGNOSTIC_HEAD_BYTES = 32;

	private const int KCP_INPUT_DIAGNOSTIC_MSG_ID_OFFSET = 29;

	private Thread m_connectTask;

	private CancellationTokenSource m_connectTaskCancellationTokenSource;

	private CancellationToken m_connectCancellationToken;

	private Thread m_workerTask;

	private CancellationTokenSource m_workerTaskCancellationTokenSource;

	private CancellationToken m_workerCancellationToken;

	private readonly ConcurrentQueue<NetMsgData> m_SendingMsgQueue = new ConcurrentQueue<NetMsgData>();

	private readonly AutoResetEvent m_SendEvent = new AutoResetEvent(initialState: false);

	private readonly NetMsgProcessor m_NetMsgProcessor = new NetMsgProcessor();

	private List<NetworkEvent> m_netEventList = new List<NetworkEvent>();

	private List<NetworkEvent> m_netEventListExecuting = new List<NetworkEvent>();

	private readonly object m_eventLock = new object();

	private readonly List<IPAddress> m_IPAddressList = new List<IPAddress>();

	private readonly byte[] m_RawReceiveBuffer = new byte[65536];

	private byte[] m_KcpMessageBuffer = new byte[65536];

	private readonly Stopwatch m_KcpStopwatch = new Stopwatch();

	private readonly KcpSocketOptions m_Options;

	private readonly byte[] m_UdpSendBuffer;

	private readonly int m_ReliableKcpSendMaxSize;

	private Socket m_tryingSocket;

	private int m_socketTimeOut = 10000;

	private MemoryStream m_ReceiveStream;

	private Kcp m_Kcp;

	private uint m_Conv;

	private uint m_crcDelay;

	private readonly Queue<ushort> m_crcQue = new Queue<ushort>(4);

	private bool m_WaitEncryptKeyLogged;

	private int m_KcpDeadLinkRaised;

	private int m_KcpCongestionRaised;

	private int m_SendQueueCount;

	private ConvSwitchRequest m_PendingConvSwitch;

	private ulong m_UdpSignature;

	private KcpBatchStateMachine m_BatchState;

	private byte[] m_BatchSendBuffer;

	private int m_BatchSendBufferLength;

	private readonly Queue<ArraySegment<byte>> m_PendingEncryptedPackets = new Queue<ArraySegment<byte>>(16);

	private readonly object m_PendingEncryptedLock = new object();

	private bool m_EncryptedQueueOverflowLogged;

	private int m_EncryptedPendingFlushFlag;

	public override SocketType SocketType => SocketType.Dgram;

	public override ProtocolType ProtocolType => ProtocolType.Udp;

	public uint conv => m_Conv;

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

	public bool BatchingEnabled => m_Options.EnableBatching;

	public uint Interval => m_Options.Interval;

	public KcpSocket(string ipOrHost, int port, uint conv, KcpSocketOptions options = null)
		: base(ipOrHost, port)
	{
		m_Options = (options ?? KcpSocketOptions.Default).Sanitize();
		m_UdpSendBuffer = new byte[checked((int)m_Options.Mtu + 8)];
		m_ReliableKcpSendMaxSize = CalculateReliableKcpSendMaxSize(m_Options.Mtu, m_Options.SendWindowSize);
		m_Conv = NormalizeConv(conv);
		InitIPAddressList();
	}

	public override void Connect(int socketTimeOut = 10000)
	{
		m_socketTimeOut = socketTimeOut;
		StartConnectThread();
	}

	public override void Disconnect()
	{
		StopIoOnFailure();
		try
		{
			StopConnectThread();
			StopWorkerThread();
			m_tryingSocket?.Close();
		}
		catch (Exception)
		{
		}
		CloseSocket();
		ClearEnqueue();
		ClearSendState();
		m_Translator?.Reset();
		m_ReceiveStream = null;
		m_Kcp = null;
		m_KcpStopwatch.Reset();
		disconnectedHandler?.Invoke();
	}

	public override void Dispose()
	{
		lock (m_eventLock)
		{
			m_netEventList.Clear();
		}
		Disconnect();
		m_Translator = null;
		disconnectedHandler = null;
		disposeHandler?.Invoke();
		disposeHandler = null;
		ClearAction();
	}

	public override void SendMsg(INetMsg data)
	{
		if (data is NetMsgData item)
		{
			m_SendingMsgQueue.Enqueue(item);
			Interlocked.Increment(ref m_SendQueueCount);
			m_SendEvent.Set();
		}
	}

	public override void Update()
	{
		HandleEvent();
		UpdateReceiveMessage();
	}

	public void ChangeEncryptKey(byte[] key, uint crytype = 0u)
	{
		try
		{
			m_Translator?.SetEncryptKey(key, crytype);
		}
		catch
		{
			AddNetEvent(new NetworkEvent(this, 7, string.Empty, EventReceiveFailed));
			throw;
		}
		m_WaitEncryptKeyLogged = false;
		Interlocked.Exchange(ref m_EncryptedPendingFlushFlag, 1);
		m_SendEvent.Set();
	}

	public uint GetConv()
	{
		return m_Conv;
	}

	public void SetConv(uint conv)
	{
		uint num = NormalizeConv(conv);
		if (m_Kcp == null)
		{
			m_Conv = num;
			Interlocked.Exchange(ref m_PendingConvSwitch, null);
		}
		else
		{
			SwitchConvSilently(num);
		}
	}

	public bool SwitchConvSilently(uint conv)
	{
		return SwitchConvSilently(conv, null);
	}

	public bool SwitchConvSilently(uint conv, ulong? signature)
	{
		uint num = NormalizeConv(conv);
		Interlocked.Exchange(ref m_PendingConvSwitch, new ConvSwitchRequest(num, signature));
		m_SendEvent.Set();
		if (m_Kcp == null)
		{
			ApplyPendingConvSwitch();
		}
		return true;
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
		m_connectTask = new Thread(ConnectAsync)
		{
			Priority = ThreadPriority.Highest
		};
		m_connectTask.Start();
	}

	private void StopConnectThread()
	{
		Thread connectTask = m_connectTask;
		CancellationTokenSource connectTaskCancellationTokenSource = m_connectTaskCancellationTokenSource;
		try
		{
			connectTaskCancellationTokenSource?.Cancel();
			m_tryingSocket?.Close();
			if (connectTask != null && connectTask.IsAlive && connectTask.ManagedThreadId != Thread.CurrentThread.ManagedThreadId && !connectTask.Join(200))
			{
				MJLog.LogError("[KCP] StopConnectThread join timeout.", ELogModule.Net);
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			m_connectTask = null;
			if (m_connectTaskCancellationTokenSource == connectTaskCancellationTokenSource)
			{
				m_connectTaskCancellationTokenSource = null;
			}
			connectTaskCancellationTokenSource?.Dispose();
			m_connectCancellationToken = CancellationToken.None;
		}
	}

	private void ConnectAsync()
	{
		try
		{
			m_connectCancellationToken.ThrowIfCancellationRequested();
			AddNetEvent(new NetworkEvent(this, 1, string.Empty, EventConnecting));
			ConnectSocket((Socket socket) =>
			{
				m_connectCancellationToken.ThrowIfCancellationRequested();
				if (socket != null && socket.Connected)
				{
					m_Socket = socket;
					AddNetEvent(new NetworkEvent(this, 2, string.Empty, EventConnected));
				}
				else
				{
					AddNetEvent(new NetworkEvent(this, 5, string.Empty, EventConnectFailed));
					MJLog.LogError("[KCP] EventConnectFailed:{0}", socket?.Connected, ELogModule.Net);
				}
			});
		}
		catch (ThreadAbortException)
		{
		}
		catch (SocketException)
		{
			AddNetEvent(new NetworkEvent(this, 5, string.Empty, EventConnectFailed));
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception arg)
		{
			MJLog.LogError("[KCP] Connect failed: {0}", arg, ELogModule.Net);
			AddNetEvent(new NetworkEvent(this, 5, string.Empty, EventConnectFailed));
		}
		finally
		{
			m_tryingSocket = null;
		}
	}

	private void ConnectSocket(Action<Socket> callback)
	{
		foreach (IPAddress iPAddress in m_IPAddressList)
		{
			m_connectCancellationToken.ThrowIfCancellationRequested();
			m_tryingSocket = CreateSocket(iPAddress);
			Socket tryingSocket = m_tryingSocket;
			IPEndPoint remoteEP = new IPEndPoint(iPAddress, p_port);
			try
			{
				tryingSocket.Blocking = false;
				ConfigureSocketBuffers(tryingSocket);
				tryingSocket.Connect(remoteEP);
				if (tryingSocket.Connected)
				{
					callback?.Invoke(tryingSocket);
					return;
				}
			}
			catch (SocketException)
			{
			}
			catch (ObjectDisposedException)
			{
			}
			finally
			{
				if (tryingSocket != null && !tryingSocket.Connected)
				{
					try
					{
						tryingSocket.Close();
					}
					catch
					{
					}
				}
			}
		}
		callback?.Invoke(null);
	}

	private Socket CreateSocket(IPAddress ipAddr)
	{
		return new Socket((ipAddr.AddressFamily == AddressFamily.InterNetworkV6) ? AddressFamily.InterNetworkV6 : AddressFamily.InterNetwork, SocketType, ProtocolType);
	}

	private static void ConfigureSocketBuffers(Socket socket)
	{
		if (socket == null)
		{
			return;
		}
		try
		{
			socket.ReceiveBufferSize = 5242880;
			socket.SendBufferSize = 5242880;
		}
		catch (SocketException)
		{
		}
	}

	private void InitIPAddressList()
	{
		try
		{
			m_IPAddressList.Clear();
			IPAddress[] array = ((!IPAddress.TryParse(p_ipOrHost, out var address)) ? Dns.GetHostEntry(p_ipOrHost).AddressList : new IPAddress[1] { address });
			if (array == null || array.Length == 0)
			{
				MJLog.LogError("[KCP] 地址解析失败", ELogModule.Net);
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
					m_IPAddressList.Add(iPAddress);
				}
			}
		}
		catch (Exception ex)
		{
			MJLog.LogError("[KCP] {0}, 地址解析错误: {1}", p_ipOrHost, ex.Message, ELogModule.Net);
		}
	}

	private void CloseSocket()
	{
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

	private bool SocketConnectSuccess()
	{
		if (m_Translator == null)
		{
			MJLog.LogError("[KCP] translator is null before connect success", ELogModule.Net);
			return false;
		}
		Volatile.Write(ref m_ioFailed, 0);
		m_Translator.Init();
		m_ReceiveStream = m_Translator.ReceiveStream as MemoryStream;
		if (m_ReceiveStream == null)
		{
			MJLog.LogError("[KCP] translator receive stream is invalid", ELogModule.Net);
			return false;
		}
		InitKcp();
		StartWorkerThread();
		StopConnectThread();
		return true;
	}

	private void InitKcp()
	{
		BuildKcpForCurrentConv();
	}

	private void BuildKcpForCurrentConv()
	{
		m_Kcp = new Kcp(m_Conv, RawKcpOutput);
		m_Kcp.SetNoDelay(1u, m_Options.Interval, 2, nocwnd: true);
		m_Kcp.SetMtu(m_Options.Mtu);
		m_Kcp.SetWindowSize(m_Options.SendWindowSize, m_Options.ReceiveWindowSize);
		m_KcpStopwatch.Restart();
		ResetKcpHealthState();
	}

	private void RawKcpOutput(byte[] data, int len)
	{
		if (len <= 0 || m_Socket == null)
		{
			return;
		}
		int size = 8 + len;
		try
		{
			ulong udpSignature = m_UdpSignature;
			for (int i = 0; i < 8; i++)
			{
				m_UdpSendBuffer[i] = (byte)(udpSignature >> (7 - i) * 8);
			}
			Buffer.BlockCopy(data, 0, m_UdpSendBuffer, 8, len);
			m_Socket.Send(m_UdpSendBuffer, 0, size, SocketFlags.None, out var errorCode);
			if (errorCode != SocketError.Success && errorCode != SocketError.WouldBlock)
			{
				AddNetEvent(new NetworkEvent(this, 7, string.Empty, EventSendFailed));
			}
		}
		catch (ObjectDisposedException)
		{
		}
		catch (Exception arg)
		{
			MJLog.LogError("[KCP] RawKcpOutput error: {0}", arg, ELogModule.Net);
			AddNetEvent(new NetworkEvent(this, 7, string.Empty, EventSendFailed));
		}
	}

	private void StartWorkerThread()
	{
		try
		{
			StopWorkerThread();
		}
		catch (Exception)
		{
		}
		m_workerTaskCancellationTokenSource = new CancellationTokenSource();
		m_workerCancellationToken = m_workerTaskCancellationTokenSource.Token;
		m_workerTask = new Thread(WorkerThread)
		{
			Priority = ThreadPriority.AboveNormal
		};
		m_workerTask.Start();
	}

	private void StopWorkerThread()
	{
		Thread workerTask = m_workerTask;
		CancellationTokenSource workerTaskCancellationTokenSource = m_workerTaskCancellationTokenSource;
		try
		{
			workerTaskCancellationTokenSource?.Cancel();
			m_SendEvent.Set();
			if (workerTask != null && workerTask.IsAlive && workerTask.ManagedThreadId != Thread.CurrentThread.ManagedThreadId && !workerTask.Join(200))
			{
				MJLog.LogError("[KCP] StopWorkerThread join timeout.", ELogModule.Net);
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			m_workerTask = null;
			if (m_workerTaskCancellationTokenSource == workerTaskCancellationTokenSource)
			{
				m_workerTaskCancellationTokenSource = null;
			}
			workerTaskCancellationTokenSource?.Dispose();
			m_workerCancellationToken = CancellationToken.None;
		}
	}

	private void WorkerThread()
	{
		while (true)
		{
			CancellationTokenSource workerTaskCancellationTokenSource = m_workerTaskCancellationTokenSource;
			if (workerTaskCancellationTokenSource == null || workerTaskCancellationTokenSource.IsCancellationRequested || !IsConnect || m_Kcp == null)
			{
				break;
			}
			try
			{
				m_workerCancellationToken.ThrowIfCancellationRequested();
				ApplyPendingConvSwitch();
				ProcessPendingEncryptedPackets();
				if (!IsConnect)
				{
					break;
				}
				ProcessSendQueue();
				if (!IsConnect)
				{
					break;
				}
				ProcessReceivePackets();
				if (!IsConnect)
				{
					break;
				}
				TickKcp();
				UpdateKcpCongestionState();
				int num = CalculateWorkerWaitMilliseconds();
				if (num > 0)
				{
					m_SendEvent.WaitOne(num);
				}
			}
			catch (ThreadAbortException)
			{
				break;
			}
			catch (OperationCanceledException)
			{
				break;
			}
			catch (ObjectDisposedException)
			{
				break;
			}
			catch (Exception arg)
			{
				MJLog.LogError("[KCP] WorkerThread exception: {0}", arg, ELogModule.Net);
				AddNetEvent(new NetworkEvent(this, 7, string.Empty, EventReceiveFailed));
			}
		}
	}

	private int CalculateWorkerWaitMilliseconds()
	{
		if (m_Kcp == null)
		{
			return 10;
		}
		if (!m_SendingMsgQueue.IsEmpty || Volatile.Read(ref m_PendingConvSwitch) != null || Volatile.Read(ref m_EncryptedPendingFlushFlag) == 1)
		{
			return 1;
		}
		uint num = (uint)m_KcpStopwatch.ElapsedMilliseconds;
		uint num2 = m_Kcp.Check(num);
		int num3 = (int)((num2 > num) ? (num2 - num) : 0);
		if (num3 < 1)
		{
			num3 = 1;
		}
		else if (num3 > 10)
		{
			num3 = 10;
		}
		return num3;
	}

	private void ProcessSendQueue()
	{
		if (m_Translator == null || m_Kcp == null)
		{
			return;
		}
		NetMsgData result;
		while (IsConnect && m_SendingMsgQueue.TryDequeue(out result))
		{
			Interlocked.Decrement(ref m_SendQueueCount);
			m_workerCancellationToken.ThrowIfCancellationRequested();
			if (m_crcQue.Count > 0)
			{
				result.crc16 = m_crcQue.Peek();
			}
			m_Translator.Pack(result, out var len, out var data);
			if (!ValidateReliableSendSize(len, result.msgId))
			{
				MJLog.LogError("[KCP] ProcessSendQueue ValidateReliableSendSize, msgId={0}, len={1}", result.msgId, len, ELogModule.Net);
				AddNetEvent(new NetworkEvent(this, 7, string.Empty, EventSendFailed));
				continue;
			}
			ushort crc = result.crc16;
			sendedHandler?.Invoke(result, data, 0, len);
			bool threw = false;
			if (m_Options.EnableBatching)
			{
				long timestamp = Stopwatch.GetTimestamp();
				KcpBatchStateMachine kcpBatchStateMachine = EnsureBatchState();
				if (kcpBatchStateMachine.AddPacket(len, timestamp) == KcpBatchPacketAction.Buffered)
				{
					EnsureBatchSendBuffer();
					Buffer.BlockCopy(data, 0, m_BatchSendBuffer, m_BatchSendBufferLength, len);
					m_BatchSendBufferLength += len;
				}
				else
				{
					TrySendKcpPayload(data, 0, len, result.msgId, kcpBatchStateMachine, 1, KcpBatchFlushReason.Oversized, out threw);
				}
				ReportBatchPending(kcpBatchStateMachine);
			}
			else
			{
				TrySendKcpPayload(data, 0, len, result.msgId, null, out threw);
			}
			if (!threw)
			{
				m_crcQue.Enqueue(crc);
				if (m_crcQue.Count > m_crcDelay)
				{
					m_crcQue.Dequeue();
				}
			}
		}
	}

	private bool TrySendKcpPayload(byte[] data, int offset, int len, ushort msgId, KcpBatchStateMachine batchState, out bool threw)
	{
		return TrySendKcpPayload(data, offset, len, msgId, batchState, 0, KcpBatchFlushReason.KcpBoundary, out threw);
	}

	private bool TrySendKcpPayload(byte[] data, int offset, int len, ushort msgId, KcpBatchStateMachine batchState, int batchPacketCount, KcpBatchFlushReason batchReason, out bool threw)
	{
		threw = false;
		int num;
		try
		{
			num = m_Kcp.Send(data, offset, len);
		}
		catch (Exception ex)
		{
			threw = true;
			if (batchState != null)
			{
				MJLog.LogError("[KCP] batch Kcp.Send exception, packets={0}, len={1}, reason={2}, error={3}", batchPacketCount, len, batchReason, ex.Message, ELogModule.Net);
			}
			else
			{
				MJLog.LogError("[KCP] Kcp.Send exception, msgId={0}, len={1}, error={2}", msgId, len, ex.Message, ELogModule.Net);
			}
			AddNetEvent(new NetworkEvent(this, 7, string.Empty, EventSendFailed));
			return false;
		}
		if (num < 0)
		{
			if (batchState != null)
			{
				MJLog.LogError("[KCP] batch Kcp.Send failed, result={0}, packets={1}, len={2}, reason={3}", num, batchPacketCount, len, batchReason, ELogModule.Net);
			}
			else
			{
				MJLog.LogError("[KCP] Kcp.Send failed, result={0}, msgId={1}, len={2}", num, msgId, len, ELogModule.Net);
			}
			AddNetEvent(new NetworkEvent(this, 7, string.Empty, EventSendFailed));
			return false;
		}
		return true;
	}

	public void OnBatchFlush(KcpBatchStateMachine state, KcpBatchFlushReason reason, int packetCount, int payloadBytes, long flushTicks, long[] arrivalTicks, int[] packetLengths)
	{
		if (state == m_BatchState)
		{
			TrySendKcpPayload(m_BatchSendBuffer, 0, payloadBytes, 0, state, packetCount, reason, out var _);
			m_BatchSendBufferLength = 0;
		}
	}

	private KcpBatchStateMachine EnsureBatchState()
	{
		int mss = checked((int)m_Kcp.mss);
		if (m_BatchState == null)
		{
			m_BatchState = new KcpBatchStateMachine(mss, this);
		}
		else
		{
			m_BatchState.SetMss(mss);
		}
		return m_BatchState;
	}

	private void EnsureBatchSendBuffer()
	{
		int num = checked((int)m_Kcp.mss);
		if (m_BatchSendBuffer == null || m_BatchSendBuffer.Length < num)
		{
			m_BatchSendBuffer = new byte[num];
		}
	}

	private void ReportBatchPending(KcpBatchStateMachine state)
	{
	}

	private void DiscardPendingBatch(KcpBatchFlushReason reason)
	{
		if (m_BatchState != null && m_BatchState.PendingPacketCount > 0)
		{
			m_BatchState.Reset();
		}
		m_BatchSendBufferLength = 0;
	}

	private void UpdateKcpCongestionState()
	{
		if (m_Kcp == null)
		{
			Volatile.Write(ref m_KcpCongestionRaised, 0);
			return;
		}
		int waitSnd = m_Kcp.WaitSnd;
		int num = Volatile.Read(ref m_SendQueueCount);
		if (waitSnd < 10000 && num < 10000)
		{
			Volatile.Write(ref m_KcpCongestionRaised, 0);
		}
		else if (Interlocked.CompareExchange(ref m_KcpCongestionRaised, 1, 0) == 0)
		{
			AddNetEvent(new NetworkEvent(this, 7, string.Empty, EventSendFailed));
		}
	}

	private void ProcessReceivePackets()
	{
		if (m_Socket == null || m_Kcp == null)
		{
			return;
		}
		while (m_Socket.Poll(0, SelectMode.SelectRead))
		{
			int num = 0;
			try
			{
				num = m_Socket.Receive(m_RawReceiveBuffer, 0, m_RawReceiveBuffer.Length, SocketFlags.None);
			}
			catch (SocketException ex)
			{
				if (ex.SocketErrorCode != SocketError.WouldBlock)
				{
					AddNetEvent(new NetworkEvent(this, 7, string.Empty, EventReceiveFailed));
				}
				break;
			}
			if (num > 0)
			{
				int num2 = m_Kcp.Input(m_RawReceiveBuffer, 0, num);
				if (num2 < 0)
				{
					LogKcpInputFailure(num2, num);
				}
				continue;
			}
			break;
		}
	}

	private void LogKcpInputFailure(int inputResult, int size)
	{
		int num = Math.Min(size, 32);
		string arg = ((num > 0) ? BitConverter.ToString(m_RawReceiveBuffer, 0, num) : string.Empty);
		if (size >= 24)
		{
			Utils.Decode32U(m_RawReceiveBuffer, 0, out var value);
			if (value != m_Conv)
			{
				TryReadKcpPayloadMsgId(size, out var _);
			}
			else
			{
				MJLog.LogError("[KCP] Kcp.Input failed, result={0}, len={1}, currentConv={2}, packetConv={3}, head={4}", inputResult, size, m_Conv, value, arg, ELogModule.Net);
			}
		}
	}

	private bool TryReadKcpPayloadMsgId(int size, out ushort msgId)
	{
		msgId = 0;
		if (size < 31)
		{
			return false;
		}
		msgId = (ushort)((m_RawReceiveBuffer[29] << 8) | m_RawReceiveBuffer[30]);
		return true;
	}

	private void TickKcp()
	{
		if (m_Kcp != null)
		{
			uint num = (uint)m_KcpStopwatch.ElapsedMilliseconds;
			if (IsKcpFlushDue(m_Kcp, num) && m_Options.EnableBatching && m_BatchState != null)
			{
				m_BatchState.Flush(Stopwatch.GetTimestamp(), KcpBatchFlushReason.KcpBoundary);
				ReportBatchPending(m_BatchState);
			}
			m_Kcp.Update(num);
			ProcessKcpMessages();
			CheckKcpHealth();
		}
	}

	private static bool IsKcpFlushDue(Kcp kcp, uint now)
	{
		if (!kcp.updated)
		{
			return true;
		}
		int num = Utils.TimeDiff(now, kcp.ts_flush);
		if (num < 0)
		{
			return num < -10000;
		}
		return true;
	}

	private void CheckKcpHealth()
	{
		if (m_Kcp != null && m_Kcp.state == -1 && Interlocked.CompareExchange(ref m_KcpDeadLinkRaised, 1, 0) == 0)
		{
			AddNetEvent(new NetworkEvent(this, 7, string.Empty, EventReceiveFailed));
		}
	}

	private void ProcessKcpMessages()
	{
		if (HasPendingEncryptedPacket())
		{
			return;
		}
		while (IsConnect && m_Kcp != null)
		{
			int num = m_Kcp.PeekSize();
			if (num > 0)
			{
				if (num > 1048576)
				{
					MJLog.LogError("[KCP] Kcp.PeekSize too large, msgSize={0}, max={1}", num, 1048576, ELogModule.Net);
					AddNetEvent(new NetworkEvent(this, 7, string.Empty, EventReceiveFailed));
					break;
				}
				EnsureKcpMessageBuffer(num);
				int num2 = m_Kcp.Receive(m_KcpMessageBuffer, num);
				if (num2 <= 0 || !DeserializeKcpMessage(m_KcpMessageBuffer, num2))
				{
					break;
				}
				continue;
			}
			break;
		}
	}

	private void EnsureKcpMessageBuffer(int msgSize)
	{
		if (msgSize > m_KcpMessageBuffer.Length)
		{
			m_KcpMessageBuffer = new byte[msgSize];
		}
	}

	private bool DeserializeKcpMessage(byte[] data, int len)
	{
		return DeserializeKcpMessage(data, 0, len);
	}

	private bool DeserializeKcpMessage(byte[] data, int offset, int len)
	{
		if (m_Translator == null || m_ReceiveStream == null || len <= 0)
		{
			return true;
		}
		if (!KcpBatchFrameCodec.TryValidateFrames(data, offset, len, 25, 1048576, out var frameCount, out var invalidOffset))
		{
			MJLog.LogError("[KCP] invalid batched message frame, len={0}, invalidOffset={1}", len, invalidOffset - offset, ELogModule.Net);
			AddNetEvent(new NetworkEvent(this, 7, string.Empty, EventReceiveFailed));
			return true;
		}
		int num = offset;
		int num2 = offset + len;
		for (int i = 0; i < frameCount; i++)
		{
			KcpBatchFrameCodec.TryReadFrameLength(data, num, num2 - num, 25, 1048576, out var frameLength);
			switch (DeserializeKcpPacket(data, num, frameLength))
			{
			case KcpPacketDeserializeResult.WaitingEncryptKey:
				EnqueuePendingEncryptedFrames(data, num, num2);
				return false;
			case KcpPacketDeserializeResult.Failed:
				return false;
			}
			num += frameLength;
		}
		return true;
	}

	private KcpPacketDeserializeResult DeserializeKcpPacket(byte[] data, int offset, int len)
	{
		NetMsgData netMsgData = null;
		try
		{
			ResetReceiveStream(len);
			Buffer.BlockCopy(data, offset, m_ReceiveStream.GetBuffer(), 0, len);
			m_ReceiveStream.Position = 0L;
			NetPacketReadResult netPacketReadResult = m_Translator.UnPackHeader(out var msg, out var flag, out var packetLength);
			if (packetLength <= 0 || msg == null)
			{
				if (netPacketReadResult == NetPacketReadResult.WaitingEncryptKey)
				{
					if (!m_WaitEncryptKeyLogged)
					{
						m_WaitEncryptKeyLogged = true;
					}
					return KcpPacketDeserializeResult.WaitingEncryptKey;
				}
				MJLog.LogError("[KCP] UnPackHeader failed, packetLength={0}, len={1}, flag={2}", packetLength, len, flag, ELogModule.Net);
				AddNetEvent(new NetworkEvent(this, 7, string.Empty, EventReceiveFailed));
				return KcpPacketDeserializeResult.Failed;
			}
			if (packetLength < 25 || packetLength > 8388608)
			{
				if (msg is NetMsgData obj)
				{
					NetMsgData.Return(obj);
				}
				MJLog.LogError("[KCP] invalid packet length, packetLength={0}, frameLen={1}", packetLength, len, ELogModule.Net);
				AddNetEvent(new NetworkEvent(this, 7, string.Empty, EventReceiveFailed));
				return KcpPacketDeserializeResult.Failed;
			}
			netMsgData = msg as NetMsgData;
			ushort arg = netMsgData?.msgId ?? 0;
			if (!m_Translator.UnPackPacket(msg, flag))
			{
				if (msg is NetMsgData obj2)
				{
					NetMsgData.Return(obj2);
					netMsgData = null;
				}
				MJLog.LogError("[KCP] UnPackPacket failed, msg={0}", arg, ELogModule.Net);
				AddNetEvent(new NetworkEvent(this, 7, string.Empty, EventReceiveFailed));
				return KcpPacketDeserializeResult.Failed;
			}
			if (msg is NetMsgData netMsgData2)
			{
				m_ReceiveMsgQueue.Enqueue(netMsgData2);
				netMsgData = null;
				receiveThreadHandler?.Invoke(netMsgData2);
			}
			return KcpPacketDeserializeResult.Success;
		}
		catch (Exception arg2)
		{
			if (netMsgData != null)
			{
				NetMsgData.Return(netMsgData);
			}
			MJLog.LogError("[KCP] Deserialize packet error: {0}", arg2, ELogModule.Net);
			AddNetEvent(new NetworkEvent(this, 7, string.Empty, EventReceiveFailed));
			return KcpPacketDeserializeResult.Failed;
		}
	}

	private void ResetReceiveStream(long len)
	{
		m_ReceiveStream.Position = 0L;
		m_ReceiveStream.SetLength(len);
	}

	private void ApplyPendingConvSwitch()
	{
		ConvSwitchRequest convSwitchRequest = Interlocked.Exchange(ref m_PendingConvSwitch, null);
		if (convSwitchRequest == null)
		{
			return;
		}
		if (convSwitchRequest.Signature.HasValue)
		{
			m_UdpSignature = convSwitchRequest.Signature.Value;
			base.SetSignature(m_UdpSignature);
		}
		uint num = convSwitchRequest.Conv;
		if (num != m_Conv || m_Kcp == null)
		{
			DiscardPendingBatch(KcpBatchFlushReason.ConvSwitch);
			m_Conv = num;
			if (m_Kcp != null)
			{
				BuildKcpForCurrentConv();
				ClearPendingEncryptedPackets();
			}
		}
	}

	private void EnqueuePendingEncryptedFrames(byte[] data, int offset, int end)
	{
		int frameLength;
		for (int i = offset; i < end; i += frameLength)
		{
			KcpBatchFrameCodec.TryReadFrameLength(data, i, end - i, 25, 1048576, out frameLength);
			EnqueuePendingEncryptedPacket(data, i, frameLength);
		}
	}

	private void EnqueuePendingEncryptedPacket(byte[] data, int offset, int len)
	{
		if (data == null || len <= 0)
		{
			return;
		}
		byte[] array = new byte[len];
		Buffer.BlockCopy(data, offset, array, 0, len);
		lock (m_PendingEncryptedLock)
		{
			if (m_PendingEncryptedPackets.Count >= 256)
			{
				m_PendingEncryptedPackets.Dequeue();
				if (!m_EncryptedQueueOverflowLogged)
				{
					m_EncryptedQueueOverflowLogged = true;
					MJLog.LogError("[KCP] waiting-encrypted queue overflow, keeping latest {0} packets.", 256, ELogModule.Net);
				}
			}
			m_PendingEncryptedPackets.Enqueue(new ArraySegment<byte>(array, 0, len));
		}
	}

	private void ProcessPendingEncryptedPackets()
	{
		if ((Interlocked.Exchange(ref m_EncryptedPendingFlushFlag, 0) == 1 || HasPendingEncryptedPacket()) && m_Translator is Translator { HasEncryptKey: not false })
		{
			ArraySegment<byte> packet;
			while (TryPeekPendingEncryptedPacket(out packet) && DeserializeKcpPacket(packet.Array, packet.Offset, packet.Count) == KcpPacketDeserializeResult.Success)
			{
				DequeuePendingEncryptedPacket();
			}
		}
	}

	private bool HasPendingEncryptedPacket()
	{
		lock (m_PendingEncryptedLock)
		{
			return m_PendingEncryptedPackets.Count > 0;
		}
	}

	private bool TryPeekPendingEncryptedPacket(out ArraySegment<byte> packet)
	{
		lock (m_PendingEncryptedLock)
		{
			if (m_PendingEncryptedPackets.Count == 0)
			{
				packet = default;
				return false;
			}
			packet = m_PendingEncryptedPackets.Peek();
			return true;
		}
	}

	private void DequeuePendingEncryptedPacket()
	{
		lock (m_PendingEncryptedLock)
		{
			if (m_PendingEncryptedPackets.Count != 0)
			{
				m_PendingEncryptedPackets.Dequeue();
				if (m_PendingEncryptedPackets.Count == 0)
				{
					m_EncryptedQueueOverflowLogged = false;
				}
			}
		}
	}

	private void ClearPendingEncryptedPackets()
	{
		lock (m_PendingEncryptedLock)
		{
			m_PendingEncryptedPackets.Clear();
		}
		m_EncryptedQueueOverflowLogged = false;
		m_WaitEncryptKeyLogged = false;
		Interlocked.Exchange(ref m_EncryptedPendingFlushFlag, 0);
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
		if (SocketConnectSuccess())
		{
			connectedHandler?.Invoke();
		}
		else
		{
			connectFailureHandler?.Invoke();
		}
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

	private void UpdateReceiveMessage()
	{
		if (Volatile.Read(ref m_ioFailed) != 0)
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
		Volatile.Write(ref m_SendQueueCount, 0);
		NetMsgData result;
		while (m_ReceiveMsgQueue.TryDequeue(out result))
		{
			NetMsgData.Return(result);
		}
	}

	private void ClearSendState()
	{
		DiscardPendingBatch(KcpBatchFlushReason.Disconnect);
		m_crcDelay = 0u;
		m_crcQue.Clear();
		ResetKcpHealthState();
		ClearPendingEncryptedPackets();
		Interlocked.Exchange(ref m_PendingConvSwitch, null);
	}

	private void ResetKcpHealthState()
	{
		Volatile.Write(ref m_KcpDeadLinkRaised, 0);
		Volatile.Write(ref m_KcpCongestionRaised, 0);
	}

	private static uint NormalizeConv(uint conv)
	{
		if (conv != 0)
		{
			return conv;
		}
		return 1u;
	}

	private static int CalculateReliableKcpSendMaxSize(uint mtu, uint receiveWindowSize)
	{
		int num = (int)Math.Min(receiveWindowSize, 255u);
		if (num <= 1 || mtu <= 24)
		{
			return 0;
		}
		return (int)(mtu - 24) * (num - 1) - 1;
	}

	private bool ValidateReliableSendSize(int len, ushort msgId)
	{
		if (len <= 0)
		{
			MJLog.LogError("[KCP] invalid send length={0}, msgId={1}", len, msgId, ELogModule.Net);
			return false;
		}
		if (len > m_ReliableKcpSendMaxSize)
		{
			MJLog.LogError("[KCP] reliable message too large for raw KCP send, msgId={0}, len={1}, max={2}, mtu={3}, rcvWnd={4}", msgId, len, m_ReliableKcpSendMaxSize, m_Options.Mtu, m_Options.ReceiveWindowSize, ELogModule.Net);
			return false;
		}
		return true;
	}
}
