using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace IQIGame.Onigao.Framework;

public sealed class NetworkChannel : INetworkChannel, IDisposable
{
	private sealed class ConnectionState
	{
		internal readonly Socket Socket;

		internal readonly long Generation;

		internal readonly SendState Send = new SendState();

		internal readonly ReceiveState Receive = new ReceiveState();

		internal readonly HeartBeatState HeartBeat = new HeartBeatState();

		internal readonly Queue<BasePacket> Packets = new Queue<BasePacket>();

		internal volatile bool Active;

		internal int SentCount;

		internal int ReceivedCount;

		private readonly object m_Gate = new object();

		private readonly TaskCompletionSource<bool> m_Drained = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

		private int m_Processing;

		private int m_PendingIO;

		private bool m_Closed;

		private bool m_Disposed;

		internal Task Drained => m_Drained.Task;

		internal ConnectionState(Socket socket, int headerLength, long generation)
		{
			Socket = socket;
			Generation = generation;
			Receive.PrepareForPacketHeader(headerLength);
		}

		internal void EnterProcessing()
		{
			lock (m_Gate)
			{
				m_Processing++;
			}
		}

		internal void ExitProcessing()
		{
			lock (m_Gate)
			{
				m_Processing--;
				CompleteIfIdle();
			}
		}

		internal void EnterIO()
		{
			lock (m_Gate)
			{
				m_PendingIO++;
			}
		}

		internal void ExitIO()
		{
			lock (m_Gate)
			{
				m_PendingIO--;
				CompleteIfIdle();
			}
		}

		internal void Retire()
		{
			lock (m_Gate)
			{
				m_Closed = true;
				Active = false;
				CompleteIfIdle();
			}
		}

		private void CompleteIfIdle()
		{
			if (m_Closed && m_Processing == 0)
			{
				m_Drained.TrySetResult(result: true);
				if (m_PendingIO == 0 && !m_Disposed)
				{
					m_Disposed = true;
					Send.Dispose();
					Receive.Dispose();
				}
			}
		}
	}

	private sealed class HeartBeatState
	{
		private float m_HeartBeatElapseSeconds;

		private int m_MissHeartBeatCount;

		public float HeartBeatElapseSeconds
		{
			get
			{
				return m_HeartBeatElapseSeconds;
			}
			set
			{
				m_HeartBeatElapseSeconds = value;
			}
		}

		public int MissHeartBeatCount
		{
			get
			{
				return m_MissHeartBeatCount;
			}
			set
			{
				m_MissHeartBeatCount = value;
			}
		}

		public HeartBeatState()
		{
			m_HeartBeatElapseSeconds = 0f;
			m_MissHeartBeatCount = 0;
		}

		public void Reset(bool resetHeartBeatElapseSeconds)
		{
			if (resetHeartBeatElapseSeconds)
			{
				m_HeartBeatElapseSeconds = 0f;
			}
			m_MissHeartBeatCount = 0;
		}
	}

	private sealed class ReceiveState : IDisposable
	{
		private const int DefaultBufferLength = 8192;

		private MemoryStream m_Stream;

		private PacketHeader m_PacketHeader;

		private bool m_Disposed;

		public MemoryStream Stream => m_Stream;

		public PacketHeader PacketHeader => m_PacketHeader;

		public ReceiveState()
		{
			m_Stream = new MemoryStream(8192);
			m_PacketHeader = null;
			m_Disposed = false;
		}

		public void PrepareForPacketHeader(int packetHeaderLength)
		{
			Reset(packetHeaderLength, null);
		}

		public void PrepareForPacket(PacketHeader packetHeader)
		{
			if (packetHeader == null)
			{
				throw new FrameworkException("Packet header is invalid.");
			}
			Reset(packetHeader.PacketLength, packetHeader);
		}

		public void Dispose()
		{
			Dispose(disposing: true);
			GC.SuppressFinalize(this);
		}

		private void Dispose(bool disposing)
		{
			if (!m_Disposed)
			{
				if (disposing && m_Stream != null)
				{
					m_Stream.Dispose();
					m_Stream = null;
				}
				if (m_PacketHeader != null)
				{
					ConcurrentClassPool<PacketHeader>.Put(m_PacketHeader);
					m_PacketHeader = null;
				}
				m_Disposed = true;
			}
		}

		private void Reset(int targetLength, PacketHeader packetHeader)
		{
			if (targetLength < 0)
			{
				throw new FrameworkException("Target length is invalid.");
			}
			m_Stream.Position = 0L;
			m_Stream.SetLength(targetLength);
			if (m_PacketHeader != null)
			{
				ConcurrentClassPool<PacketHeader>.Put(m_PacketHeader);
			}
			m_PacketHeader = packetHeader;
		}
	}

	private sealed class SendState : IDisposable
	{
		private const int DefaultBufferLength = 8192;

		private MemoryStream m_Stream;

		private bool m_Disposed;

		public MemoryStream Stream => m_Stream;

		public SendState()
		{
			m_Stream = new MemoryStream(8192);
			m_Disposed = false;
		}

		public void Reset()
		{
			m_Stream.Position = 0L;
			m_Stream.SetLength(0L);
		}

		public void Dispose()
		{
			Dispose(disposing: true);
			GC.SuppressFinalize(this);
		}

		private void Dispose(bool disposing)
		{
			if (!m_Disposed)
			{
				if (disposing && m_Stream != null)
				{
					m_Stream.Dispose();
					m_Stream = null;
				}
				m_Disposed = true;
			}
		}
	}

	private readonly string m_Name;

	private readonly INetworkChannelHelper m_NetworkChannelHelper;

	private readonly object m_LifecycleGate = new object();

	private ConnectionState m_Connection;

	private Task m_Retiring = Task.CompletedTask;

	private long m_ConnectVersion;

	private bool m_Disposed;

	private bool m_ConnectAllowed;

	private bool m_ConnectStarted;

	private NetworkType m_NetworkType;

	private bool m_ResetHeartBeatElapseSecondsWhenReceivePacket;

	private float m_HeartBeatInterval = 30f;

	private ConnectionState Current => Volatile.Read(ref m_Connection);

	public string Name => m_Name;

	public bool Connected => Current?.Socket.Connected ?? false;

	public bool Active
	{
		get
		{
			ConnectionState current = Current;
			if (current == null)
			{
				return false;
			}
			return current.Active;
		}
	}

	public bool IsAvailable => Current != null;

	public NetworkType NetworkType => m_NetworkType;

	public int SentPacketCount => Current?.SentCount ?? 0;

	public int ReceivedPacketCount => Current?.ReceivedCount ?? 0;

	public int MissHeartBeatCount => Current?.HeartBeat.MissHeartBeatCount ?? 0;

	public float HeartBeatElapseSeconds => Current?.HeartBeat.HeartBeatElapseSeconds ?? 0f;

	public float HeartBeatInterval
	{
		get
		{
			return m_HeartBeatInterval;
		}
		set
		{
			m_HeartBeatInterval = value;
		}
	}

	public bool ResetHeartBeatElapseSecondsWhenReceivePacket
	{
		get
		{
			return m_ResetHeartBeatElapseSecondsWhenReceivePacket;
		}
		set
		{
			m_ResetHeartBeatElapseSecondsWhenReceivePacket = value;
		}
	}

	public int SendPacketCount
	{
		get
		{
			ConnectionState current = Current;
			if (current == null)
			{
				return 0;
			}
			lock (current.Packets)
			{
				return current.Packets.Count;
			}
		}
	}

	public long ConnectionGeneration
	{
		get
		{
			lock (m_LifecycleGate)
			{
				return m_ConnectVersion;
			}
		}
	}

	private event Action<BasePacket, INetworkChannel, long> receivePacketEvent;

	public event Action<NetworkChannel, long> NetworkChannelClosed;

	public event Action<NetworkChannel, int> NetworkChannelMissHeartBeat;

	public event Action<NetworkChannel, long, NetworkErrorCode, SocketError, string, object> NetworkChannelError;

	public event Action<NetworkChannel, object> NetworkChannelCustomError;

	public NetworkChannel(string name, INetworkChannelHelper networkChannelHelper)
	{
		m_Name = name ?? string.Empty;
		m_NetworkChannelHelper = networkChannelHelper;
		networkChannelHelper.Initialize(this);
	}

	private bool TryEnter(ConnectionState connection)
	{
		lock (m_LifecycleGate)
		{
			if (connection == null || connection != m_Connection)
			{
				return false;
			}
			connection.EnterProcessing();
			return true;
		}
	}

	private bool IsCurrent(ConnectionState connection)
	{
		return connection == Current;
	}

	public void RegisterHandler(Action<BasePacket, INetworkChannel, long> handler)
	{
		if (handler == null)
		{
			throw new FrameworkException("Packet handler is invalid.");
		}
		receivePacketEvent += handler;
	}

	public long BeginConnection()
	{
		long result;
		ConnectionState connection;
		lock (m_LifecycleGate)
		{
			if (m_Disposed)
			{
				throw new ObjectDisposedException("NetworkChannel");
			}
			result = ++m_ConnectVersion;
			m_ConnectAllowed = true;
			m_ConnectStarted = false;
			connection = DetachCurrent();
		}
		FinishClose(connection, notify: false);
		return result;
	}

	public Task WaitForPendingCallbacks()
	{
		lock (m_LifecycleGate)
		{
			return m_Retiring;
		}
	}

	public Task<bool> Connect(IPAddress ipAddress, int port, object userData)
	{
		lock (m_LifecycleGate)
		{
			if (m_Disposed)
			{
				return Task.FromResult(result: false);
			}
		}
		return Connect(BeginConnection(), ipAddress, port, userData);
	}

	public async Task<bool> Connect(long version, IPAddress ipAddress, int port, object userData)
	{
		await WaitForPendingCallbacks();
		lock (m_LifecycleGate)
		{
			if (m_Disposed || version != m_ConnectVersion || !m_ConnectAllowed || m_ConnectStarted)
			{
				return false;
			}
			m_ConnectStarted = true;
		}
		if (ipAddress.AddressFamily != AddressFamily.InterNetwork && ipAddress.AddressFamily != AddressFamily.InterNetworkV6)
		{
			lock (m_LifecycleGate)
			{
				if (m_Disposed || version != m_ConnectVersion || !m_ConnectAllowed)
				{
					return false;
				}
			}
			string text = $"Not supported address family '{ipAddress.AddressFamily}'.";
			if (NetworkChannelError != null)
			{
				NetworkChannelError(this, version, NetworkErrorCode.AddressFamilyError, SocketError.Success, text, userData);
				return false;
			}
			throw new FrameworkException(text);
		}
		ConnectionState connection;
		lock (m_LifecycleGate)
		{
			if (m_Disposed || version != m_ConnectVersion || !m_ConnectAllowed)
			{
				return false;
			}
			m_NetworkType = ((ipAddress.AddressFamily == AddressFamily.InterNetwork) ? NetworkType.IPv4 : NetworkType.IPv6);
			connection = new ConnectionState(new Socket(ipAddress.AddressFamily, SocketType.Stream, ProtocolType.Tcp), m_NetworkChannelHelper.PacketHeaderLength, version);
			Volatile.Write(ref m_Connection, connection);
		}
		try
		{
			Task connect = connection.Socket.ConnectAsync(ipAddress, port);
			using CancellationTokenSource timeout = new CancellationTokenSource();
			Task task = await Task.WhenAny(connect, Task.Delay(3000, timeout.Token));
			timeout.Cancel();
			if (task != connect)
			{
				connect.ContinueWith((Task t) =>
				{
					_ = t.Exception;
				}, CancellationToken.None, TaskContinuationOptions.OnlyOnFaulted | TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
				throw new TimeoutException("Connect server timeout");
			}
			await connect;
			if (!TryEnter(connection))
			{
				return false;
			}
			try
			{
				if (!IsCurrent(connection))
				{
					return false;
				}
				connection.Active = true;
				Receive(connection);
				return IsCurrent(connection) && connection.Active;
			}
			finally
			{
				connection.ExitProcessing();
			}
		}
		catch (Exception ex)
		{
			if (!TryEnter(connection))
			{
				return false;
			}
			try
			{
				if (!Close(connection, notify: false))
				{
					return false;
				}
				NetworkChannelError?.Invoke(this, connection.Generation, NetworkErrorCode.ConnectError, (ex is SocketException ex2) ? ex2.SocketErrorCode : SocketError.Success, ex.Message, userData);
				return false;
			}
			finally
			{
				connection.ExitProcessing();
			}
		}
	}

	private ConnectionState DetachCurrent()
	{
		ConnectionState connection = m_Connection;
		if (connection == null)
		{
			return null;
		}
		connection.EnterProcessing();
		Volatile.Write(ref m_Connection, null);
		connection.Retire();
		m_Retiring = (m_Retiring.IsCompleted ? connection.Drained : Task.WhenAll(m_Retiring, connection.Drained));
		return connection;
	}

	private void FinishClose(ConnectionState connection, bool notify)
	{
		if (connection == null)
		{
			return;
		}
		try
		{
			try
			{
				connection.Socket.Shutdown(SocketShutdown.Both);
			}
			catch
			{
			}
			connection.Socket.Dispose();
			lock (connection.Packets)
			{
				while (connection.Packets.Count > 0)
				{
					connection.Packets.Dequeue().Active = false;
				}
			}
			if (notify)
			{
				try
				{
					NetworkChannelClosed?.Invoke(this, connection.Generation);
					return;
				}
				catch (Exception e)
				{
					LogGame.LogException(e);
					return;
				}
			}
		}
		finally
		{
			connection.ExitProcessing();
		}
	}

	private bool Close(ConnectionState expected, bool notify = true, long? generation = null)
	{
		ConnectionState connection;
		lock (m_LifecycleGate)
		{
			if (expected != null && expected != m_Connection)
			{
				return false;
			}
			if (generation.HasValue && generation.Value != m_ConnectVersion)
			{
				return false;
			}
			m_ConnectAllowed = false;
			connection = DetachCurrent();
		}
		FinishClose(connection, notify);
		return true;
	}

	public void Close(bool notify = true, long? generation = null)
	{
		Close(null, notify, generation);
	}

	public void Shutdown()
	{
		Dispose();
	}

	public void Dispose()
	{
		lock (m_LifecycleGate)
		{
			if (m_Disposed)
			{
				return;
			}
			m_Disposed = true;
			receivePacketEvent = null;
		}
		Close(notify: false);
		m_NetworkChannelHelper.Shutdown(this);
		GC.SuppressFinalize(this);
	}

	public void Send<T>(T packet) where T : BasePacket
	{
		ConnectionState connection;
		long connectVersion;
		lock (m_LifecycleGate)
		{
			connection = m_Connection;
			connectVersion = m_ConnectVersion;
		}
		if (!TryEnter(connection))
		{
			if (NetworkChannelError != null)
			{
				NetworkChannelError(this, connectVersion, NetworkErrorCode.SendError, SocketError.Success, "You must connect first.", null);
				return;
			}
			throw new FrameworkException("You must connect first.");
		}
		try
		{
			if (!connection.Active || packet == null)
			{
				ReportError(connection, NetworkErrorCode.SendError, new FrameworkException((packet == null) ? "Packet is invalid." : "Socket is not active."), deactivate: false);
				return;
			}
			lock (m_LifecycleGate)
			{
				if (connection != m_Connection)
				{
					return;
				}
				lock (connection.Packets)
				{
					packet.Active = true;
					connection.Packets.Enqueue(packet);
				}
			}
		}
		finally
		{
			connection.ExitProcessing();
		}
	}

	public void Update(float elapseSeconds, float realElapseSeconds)
	{
		ConnectionState current = Current;
		if (!TryEnter(current))
		{
			return;
		}
		try
		{
			if (!current.Active)
			{
				return;
			}
			ProcessSend(current);
			if (!IsCurrent(current) || !current.Active || m_HeartBeatInterval <= 0f)
			{
				return;
			}
			bool flag = false;
			int num = 0;
			lock (current.HeartBeat)
			{
				current.HeartBeat.HeartBeatElapseSeconds += realElapseSeconds;
				if (current.HeartBeat.HeartBeatElapseSeconds >= m_HeartBeatInterval)
				{
					current.HeartBeat.HeartBeatElapseSeconds = 0f;
					num = current.HeartBeat.MissHeartBeatCount++;
					flag = true;
				}
			}
			if (flag && IsCurrent(current) && m_NetworkChannelHelper.SendHeartBeat(this) && IsCurrent(current) && num > 0)
			{
				NetworkChannelMissHeartBeat?.Invoke(this, num);
			}
		}
		finally
		{
			current.ExitProcessing();
		}
	}

	private void ReportError(ConnectionState connection, NetworkErrorCode code, Exception exception, bool deactivate = true)
	{
		if (IsCurrent(connection))
		{
			if (deactivate)
			{
				connection.Active = false;
			}
			if (NetworkChannelError == null)
			{
				throw exception;
			}
			NetworkChannelError(this, connection.Generation, code, (exception is SocketException ex) ? ex.SocketErrorCode : SocketError.Success, exception.ToString(), null);
		}
	}

	private void ProcessSend(ConnectionState connection)
	{
		lock (connection.Send)
		{
			if (connection.Send.Stream.Length != 0L)
			{
				return;
			}
			while (IsCurrent(connection))
			{
				BasePacket basePacket;
				lock (connection.Packets)
				{
					if (connection.Packets.Count == 0)
					{
						break;
					}
					basePacket = connection.Packets.Dequeue();
					goto IL_0069;
				}
				IL_0069:
				bool flag;
				try
				{
					flag = m_NetworkChannelHelper.Serialize(this, basePacket, connection.Send.Stream);
				}
				catch (Exception exception)
				{
					ReportError(connection, NetworkErrorCode.SerializeError, exception);
					return;
				}
				finally
				{
					basePacket.Active = false;
				}
				if (!flag)
				{
					ReportError(connection, NetworkErrorCode.SerializeError, new FrameworkException("Serialized packet failure."), deactivate: false);
					return;
				}
			}
			if (IsCurrent(connection) && connection.Send.Stream.Length != 0L)
			{
				connection.Send.Stream.Position = 0L;
				Send(connection);
			}
		}
	}

	private void Send(ConnectionState connection)
	{
		if (!IsCurrent(connection))
		{
			return;
		}
		connection.EnterIO();
		try
		{
			MemoryStream stream = connection.Send.Stream;
			connection.Socket.BeginSend(stream.GetBuffer(), (int)stream.Position, (int)(stream.Length - stream.Position), SocketFlags.None, SendCallback, connection);
		}
		catch (Exception exception)
		{
			connection.ExitIO();
			ReportError(connection, NetworkErrorCode.SendError, exception);
		}
	}

	private void Receive(ConnectionState connection)
	{
		if (!IsCurrent(connection))
		{
			return;
		}
		connection.EnterIO();
		try
		{
			MemoryStream stream = connection.Receive.Stream;
			connection.Socket.BeginReceive(stream.GetBuffer(), (int)stream.Position, (int)(stream.Length - stream.Position), SocketFlags.None, ReceiveCallback, connection);
		}
		catch (Exception exception)
		{
			connection.ExitIO();
			ReportError(connection, NetworkErrorCode.ReceiveError, exception);
		}
	}

	private void SendCallback(IAsyncResult result)
	{
		ConnectionState connectionState = (ConnectionState)result.AsyncState;
		try
		{
			int num;
			try
			{
				num = connectionState.Socket.EndSend(result);
			}
			catch (Exception exception)
			{
				if (!TryEnter(connectionState))
				{
					return;
				}
				try
				{
					ReportError(connectionState, NetworkErrorCode.SendError, exception);
					return;
				}
				finally
				{
					connectionState.ExitProcessing();
				}
			}
			if (!TryEnter(connectionState))
			{
				return;
			}
			try
			{
				lock (connectionState.Send)
				{
					if (num <= 0)
					{
						Close(connectionState);
						return;
					}
					connectionState.Send.Stream.Position += num;
					if (connectionState.Send.Stream.Position < connectionState.Send.Stream.Length)
					{
						Send(connectionState);
						return;
					}
					connectionState.SentCount++;
					connectionState.Send.Reset();
				}
			}
			finally
			{
				connectionState.ExitProcessing();
			}
		}
		finally
		{
			connectionState.ExitIO();
		}
	}

	private void ReceiveCallback(IAsyncResult result)
	{
		ConnectionState connectionState = (ConnectionState)result.AsyncState;
		try
		{
			int num;
			try
			{
				num = connectionState.Socket.EndReceive(result);
			}
			catch (Exception exception)
			{
				if (!TryEnter(connectionState))
				{
					return;
				}
				try
				{
					ReportError(connectionState, NetworkErrorCode.ReceiveError, exception);
					return;
				}
				finally
				{
					connectionState.ExitProcessing();
				}
			}
			if (!TryEnter(connectionState))
			{
				return;
			}
			try
			{
				if (num <= 0)
				{
					Close(connectionState);
					return;
				}
				MemoryStream stream = connectionState.Receive.Stream;
				stream.Position += num;
				if (stream.Position < stream.Length)
				{
					Receive(connectionState);
					return;
				}
				stream.Position = 0L;
				if ((connectionState.Receive.PacketHeader == null) ? ProcessPacketHeader(connectionState) : ProcessPacket(connectionState))
				{
					Receive(connectionState);
				}
			}
			finally
			{
				connectionState.ExitProcessing();
			}
		}
		finally
		{
			connectionState.ExitIO();
		}
	}

	private bool ProcessPacketHeader(ConnectionState connection)
	{
		PacketHeader packetHeader = null;
		try
		{
			packetHeader = m_NetworkChannelHelper.DeserializePacketHeader(this, connection.Receive.Stream, out var customErrorData);
			if (!IsCurrent(connection))
			{
				return false;
			}
			if (customErrorData != null)
			{
				NetworkChannelCustomError?.Invoke(this, customErrorData);
			}
			if (!IsCurrent(connection))
			{
				return false;
			}
			if (packetHeader == null)
			{
				ReportError(connection, NetworkErrorCode.DeserializePacketHeaderError, new FrameworkException("Packet header is invalid."), deactivate: false);
				return false;
			}
			connection.Receive.PrepareForPacket(packetHeader);
			packetHeader = null;
			return connection.Receive.PacketHeader.PacketLength > 0 || ProcessPacket(connection);
		}
		catch (Exception exception)
		{
			ReportError(connection, NetworkErrorCode.DeserializePacketHeaderError, exception);
			return false;
		}
		finally
		{
			if (packetHeader != null)
			{
				ConcurrentClassPool<PacketHeader>.Put(packetHeader);
			}
		}
	}

	private bool ProcessPacket(ConnectionState connection)
	{
		BasePacket basePacket = null;
		try
		{
			if (!IsCurrent(connection))
			{
				return false;
			}
			lock (connection.HeartBeat)
			{
				connection.HeartBeat.Reset(m_ResetHeartBeatElapseSecondsWhenReceivePacket);
			}
			basePacket = m_NetworkChannelHelper.DeserializePacket(this, connection.Receive.PacketHeader, connection.Receive.Stream, out var customErrorData);
			if (!IsCurrent(connection))
			{
				return false;
			}
			if (customErrorData != null)
			{
				NetworkChannelCustomError?.Invoke(this, customErrorData);
			}
			Action<BasePacket, INetworkChannel, long> action = receivePacketEvent;
			if (!IsCurrent(connection))
			{
				return false;
			}
			if (basePacket != null && action != null)
			{
				BasePacket arg = basePacket;
				basePacket = null;
				action(arg, this, connection.Generation);
			}
			connection.ReceivedCount++;
			connection.Receive.PrepareForPacketHeader(m_NetworkChannelHelper.PacketHeaderLength);
			return IsCurrent(connection);
		}
		catch (Exception exception)
		{
			ReportError(connection, NetworkErrorCode.DeserializePacketError, exception);
			return false;
		}
		finally
		{
			if (basePacket is IConcurrentReusableClass data)
			{
				ConcurrentClassPool.PutAutoType(data);
			}
			else if (basePacket is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
	}
}
