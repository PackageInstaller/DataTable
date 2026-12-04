using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.Game;

public class NetSession : ISession
{
	private readonly INetworkChannel m_channel;

	private bool m_IsDisposed;

	private volatile int m_readMsgCount;

	private int m_msgOrder;

	private Queue<SendPackage> m_sendMsgCaches;

	public static readonly int CACHE_MESSAGE_COUNT = 10;

	private string m_host;

	private int m_port;

	internal bool IsReconnecting;

	private Queue<SendPackage> m_waitProtocolReconnectCache;

	private float m_lastHeartBeatTime;

	private long m_serverTime;

	private float m_lastSyncClientTime;

	private CNetHandler m_cNetHandler;

	private long m_operation;

	private object m_recoveryOperation;

	private bool m_protocolBusy;

	private bool m_sendingHandshake;

	private bool m_waitReconnect;

	public INetSessionConnector SessionConnector { get; private set; }

	public bool closed { get; private set; }

	internal int ReconnectCount { get; private set; }

	public string ConnectId { get; private set; }

	public string ReconnectToken { get; private set; }

	public int LastReadMsgCount { get; private set; }

	public bool WaitProtocolConnectResult { get; internal set; }

	public int ServerTimeRawOffset { get; private set; }

	private long SessionGeneration => Interlocked.Read(ref m_operation);

	public long ConnectionGeneration => m_channel.ConnectionGeneration;

	public string ChannelName => m_channel.Name;

	public bool IsAvailable
	{
		get
		{
			if (!closed)
			{
				return m_channel.IsAvailable;
			}
			return false;
		}
	}

	public bool Connected
	{
		get
		{
			if (!closed)
			{
				return m_channel.Connected;
			}
			return false;
		}
	}

	internal bool OwnsChannel(INetworkChannel channel)
	{
		return m_channel == channel;
	}

	internal bool IsCurrentGeneration(long generation)
	{
		if (!m_IsDisposed && !closed)
		{
			return generation == ConnectionGeneration;
		}
		return false;
	}

	internal NetSession(INetworkChannel channel)
	{
		m_sendMsgCaches = new Queue<SendPackage>();
		m_waitProtocolReconnectCache = new Queue<SendPackage>();
		m_channel = channel;
		closed = true;
		FrameworkEntry.MonoDriver.updateEvent += OnUpdate;
	}

	internal async Task<bool> Connect(CNetHandler handler, INetSessionConnector connector, string host, int port)
	{
		if (m_IsDisposed)
		{
			return false;
		}
		Close(active: true);
		long operation = Interlocked.Increment(ref m_operation);
		long generation = m_channel.BeginConnection();
		await m_channel.WaitForPendingCallbacks();
		if (m_IsDisposed || operation != m_operation || generation != ConnectionGeneration)
		{
			return false;
		}
		ResetSessionData();
		m_cNetHandler = handler;
		SessionConnector = connector;
		m_host = host;
		m_port = port;
		closed = false;
		try
		{
			bool flag = await Singleton<NetManager>.Instance.ConnectToChannel(m_channel, generation, host, port);
			if (!IsCurrentGeneration(generation) || operation != m_operation)
			{
				return false;
			}
			if (!flag)
			{
				Close(active: true);
			}
			return flag;
		}
		catch (Exception message)
		{
			if (IsCurrentGeneration(generation) && operation == m_operation)
			{
				Debug.LogError(message);
				Close(active: true);
			}
			return false;
		}
	}

	private void ReleaseCachedPackages()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		Enumerator<SendPackage> enumerator = m_sendMsgCaches.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				enumerator.Current.CacheCount--;
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		m_sendMsgCaches.Clear();
		enumerator = m_waitProtocolReconnectCache.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				enumerator.Current.CacheCount--;
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		m_waitProtocolReconnectCache.Clear();
	}

	private void ResetSessionData()
	{
		ReleaseCachedPackages();
		ReconnectToken = null;
		ConnectId = null;
		ReconnectCount = 0;
		LastReadMsgCount = 0;
		m_readMsgCount = 0;
		m_msgOrder = 0;
		m_lastHeartBeatTime = 0f;
		WaitProtocolConnectResult = false;
		IsReconnecting = false;
		m_protocolBusy = false;
		m_waitReconnect = false;
		ServerTimeRawOffset = 0;
		m_serverTime = 0L;
		m_lastSyncClientTime = 0f;
	}

	public Task<bool> ConnectServer(string token, string serverId, string accountServerId)
	{
		return RunProtocolConnect(reconnect: false, token, serverId, accountServerId);
	}

	private async Task<bool> RunProtocolConnect(bool reconnect, string token = null, string serverId = null, string accountServerId = null)
	{
		if (!Connected || m_protocolBusy)
		{
			return false;
		}
		long generation = ConnectionGeneration;
		long operation = m_operation;
		m_protocolBusy = true;
		try
		{
			m_sendingHandshake = true;
			Task<SessionConnectResult> task;
			try
			{
				task = (reconnect ? SessionConnector.ReconnectServer(this, ReconnectToken, LastReadMsgCount, ConnectId) : SessionConnector.ConnectServer(this, token, serverId, accountServerId));
			}
			finally
			{
				m_sendingHandshake = false;
			}
			if (!IsCurrentGeneration(generation) || operation != m_operation)
			{
				return false;
			}
			WaitProtocolConnectResult = true;
			SessionConnectResult sessionConnectResult = await task;
			if (!IsCurrentGeneration(generation) || operation != m_operation)
			{
				return false;
			}
			WaitProtocolConnectResult = false;
			if (sessionConnectResult.IsCanceled)
			{
				m_waitReconnect = false;
				return false;
			}
			if (!sessionConnectResult.IsSuccess)
			{
				OnProtocolConnectFail(generation, sessionConnectResult.IsFailureHandled);
				return false;
			}
			OnProtocolConnectSuccess(generation, sessionConnectResult.ReconnectToken, sessionConnectResult.ConnectId, sessionConnectResult.LastMsgOrder);
			if (!IsCurrentGeneration(generation))
			{
				return false;
			}
			if (reconnect)
			{
				SessionConnector.OnSessionReconnected(this);
			}
			return true;
		}
		catch (Exception message)
		{
			if (IsCurrentGeneration(generation) && operation == m_operation)
			{
				Debug.LogError(message);
				OnProtocolConnectFail(generation);
			}
			return false;
		}
		finally
		{
			if (IsCurrentGeneration(generation) && operation == m_operation)
			{
				m_protocolBusy = false;
				WaitProtocolConnectResult = false;
			}
		}
	}

	private void OnUpdate(float deltaTime, float unscaledDeltaTime)
	{
		if (IsAvailable && m_lastHeartBeatTime != 0f && m_lastHeartBeatTime + 5f < Time.realtimeSinceStartup)
		{
			Debug.LogWarningFormat("Send HeartBeat Timeout, Channel = " + ChannelName);
			Disconnect();
		}
	}

	public void SyncServerTime(long time, int? rawOffset = null)
	{
		if (rawOffset.HasValue)
		{
			ServerTimeRawOffset = rawOffset.Value;
		}
		m_serverTime = time;
		m_lastSyncClientTime = Time.realtimeSinceStartup;
	}

	public long GetServerTimestampMillis()
	{
		return m_serverTime + (long)((Time.realtimeSinceStartup - m_lastSyncClientTime) * 1000f);
	}

	public int GetServerTimestampSec()
	{
		return (int)(GetServerTimestampMillis() / 1000);
	}

	public DateTime GetServerDateTime()
	{
		return DateTimeUtil.GetDateTime(GetServerTimestampMillis(), ServerTimeRawOffset);
	}

	internal void SendHeartBeat()
	{
		if (IsAvailable && Connected)
		{
			SessionConnector.SendHeartBeat();
			m_lastHeartBeatTime = Time.realtimeSinceStartup;
		}
	}

	public void ReceiveHeartBeat()
	{
		m_lastHeartBeatTime = 0f;
	}

	private void CachePackage(SendPackage package)
	{
		m_sendMsgCaches.Enqueue(package);
		package.CacheCount++;
		while (m_sendMsgCaches.Count > CACHE_MESSAGE_COUNT)
		{
			m_sendMsgCaches.Dequeue().CacheCount--;
		}
	}

	public bool SendPack(SendPackage pack)
	{
		if (closed || m_IsDisposed)
		{
			if (pack != null && pack.CacheCount == 0 && !pack.Active)
			{
				pack.Active = false;
			}
			return false;
		}
		if ((WaitProtocolConnectResult || m_waitReconnect) && !m_sendingHandshake)
		{
			pack.CacheCount++;
			m_waitProtocolReconnectCache.Enqueue(pack);
			return false;
		}
		pack.Header.Order = ++m_msgOrder;
		CachePackage(pack);
		if (m_channel.IsAvailable && m_channel.Connected)
		{
			if (m_channel.Active)
			{
				m_channel.Send(pack);
				return true;
			}
			Debug.LogWarning("SendPack m_channel is not Active");
		}
		return false;
	}

	public bool SendAllCachePackage(int lastMsgOrder)
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		bool flag = true;
		Enumerator<SendPackage> enumerator;
		if (lastMsgOrder != -1)
		{
			if (m_sendMsgCaches.Count > 0 && m_sendMsgCaches.Peek().Header.Order > lastMsgOrder + 1)
			{
				Debug.LogWarning(ChannelName + " SendAllFailPackage sendMsgCaches is small");
				return false;
			}
			Queue<SendPackage> val = new Queue<SendPackage>((IEnumerable<SendPackage>)m_sendMsgCaches);
			m_sendMsgCaches.Clear();
			enumerator = val.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					SendPackage current = enumerator.Current;
					if (current.Header.Order > lastMsgOrder)
					{
						flag &= SendPack(current);
					}
					current.CacheCount--;
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
		}
		enumerator = m_waitProtocolReconnectCache.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				SendPackage current2 = enumerator.Current;
				flag &= SendPack(current2);
				current2.CacheCount--;
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		m_waitProtocolReconnectCache.Clear();
		return flag;
	}

	internal void OnProtocolConnectFail(long generation, bool isFailureHandled = false)
	{
		if (IsCurrentGeneration(generation))
		{
			Debug.LogWarning("Session OnProtocolConnectFail channel = " + ChannelName);
			ReconnectToken = null;
			ConnectId = null;
			Close(isFailureHandled);
		}
	}

	internal void OnProtocolConnectSuccess(long generation, string reconnectToken, string connectId, int lastMsgOrder = -1)
	{
		if (IsCurrentGeneration(generation))
		{
			WaitProtocolConnectResult = false;
			m_waitReconnect = false;
			if (reconnectToken == null)
			{
				throw new Exception(ChannelName + " OnProtocolConnectSuccess can not set token = null");
			}
			ReconnectCount = 0;
			ReconnectToken = reconnectToken;
			ConnectId = connectId;
			Debug.LogWarning("Session OnProtocolConnectSuccess channel = " + ChannelName);
			if (!SendAllCachePackage(lastMsgOrder))
			{
				Debug.LogWarning("SendAllCachePackage fail, channel = " + ChannelName);
				Close();
			}
		}
	}

	public bool CanReconnect()
	{
		if (IsAvailable)
		{
			return false;
		}
		if (closed)
		{
			return false;
		}
		if (ReconnectToken == null || ConnectId == null)
		{
			return false;
		}
		if (ReconnectCount > 10)
		{
			return false;
		}
		return true;
	}

	public Task<bool> Reconnect()
	{
		if (m_recoveryOperation != null)
		{
			return Task.FromResult(result: false);
		}
		return ReconnectCore();
	}

	private async Task<bool> ReconnectCore()
	{
		if (IsReconnecting || !CanReconnect())
		{
			return false;
		}
		long operation = m_operation;
		bool firstReconnect = ReconnectCount++ == 0;
		Debug.LogWarning("Reconnect Channel = " + ChannelName);
		m_waitReconnect = true;
		IsReconnecting = true;
		long generation = m_channel.BeginConnection();
		try
		{
			await m_channel.WaitForPendingCallbacks();
			if (!IsCurrentGeneration(generation) || operation != m_operation)
			{
				return false;
			}
			if (firstReconnect)
			{
				LastReadMsgCount = m_readMsgCount;
				Debug.LogWarning($"Record LastReadMsgCount = {LastReadMsgCount}, Channel = {ChannelName}");
			}
			m_readMsgCount = 0;
			m_lastHeartBeatTime = 0f;
			WaitProtocolConnectResult = false;
			m_protocolBusy = false;
			bool flag = await Singleton<NetManager>.Instance.ConnectToChannel(m_channel, generation, m_host, m_port);
			if (!IsCurrentGeneration(generation) || operation != m_operation)
			{
				return false;
			}
			Debug.LogWarning($"EndReconnect Channel = {ChannelName}, NetResult = {flag}");
			if (flag)
			{
				m_msgOrder = 0;
				RunProtocolConnect(reconnect: true);
			}
			return flag;
		}
		catch (Exception message)
		{
			if (IsCurrentGeneration(generation) && operation == m_operation)
			{
				Debug.LogError(message);
			}
			return false;
		}
		finally
		{
			if (IsCurrentGeneration(generation) && operation == m_operation)
			{
				IsReconnecting = false;
			}
		}
	}

	internal async Task HandleDisconnected(long generation)
	{
		if (IsCurrentGeneration(generation) && m_recoveryOperation == null)
		{
			Debug.LogWarning("OnServerConnectionClosed channel = " + ChannelName);
			if (WaitProtocolConnectResult)
			{
				Debug.LogWarning("channel be closed in WaitProtocolConnectResult, channel = " + ChannelName);
				Close();
			}
			else if (IsReconnecting)
			{
				Debug.LogWarning("channel be closed in Connecting, channel = " + ChannelName);
			}
			else
			{
				await RecoverAutomatically();
			}
		}
	}

	public async Task ReconnectManually(Action<bool> refreshStatus)
	{
		if (refreshStatus == null)
		{
			throw new ArgumentNullException("refreshStatus");
		}
		if (m_IsDisposed || IsAvailable || m_recoveryOperation != null || IsReconnecting)
		{
			return;
		}
		if (closed)
		{
			refreshStatus(obj: true);
			return;
		}
		if (!CanReconnect())
		{
			Close();
			return;
		}
		object owner = (m_recoveryOperation = new object());
		long operation = m_operation;
		try
		{
			Task<bool> task = ReconnectCore();
			long generation = ConnectionGeneration;
			bool flag = await task;
			if (!((!IsCurrentGeneration(generation) || operation != m_operation) | flag))
			{
				await UniTask.Delay(1000);
				if (IsCurrentGeneration(generation) && operation == m_operation && !IsAvailable)
				{
					refreshStatus(obj: false);
				}
			}
		}
		finally
		{
			if (m_recoveryOperation == owner)
			{
				m_recoveryOperation = null;
			}
		}
	}

	private async Task RecoverAutomatically()
	{
		object owner = (m_recoveryOperation = new object());
		long operation = m_operation;
		long generation = ConnectionGeneration;
		try
		{
			for (int i = 0; i < 3; i++)
			{
				if (!CanReconnect())
				{
					break;
				}
				Task<bool> task = ReconnectCore();
				generation = ConnectionGeneration;
				bool flag = await task;
				if ((!IsCurrentGeneration(generation) || operation != m_operation) | flag)
				{
					return;
				}
			}
			Debug.LogWarning("can not autoReconnect to channel = " + ChannelName);
			await Task.Delay(100);
			if (IsCurrentGeneration(generation) && operation == m_operation && !IsAvailable)
			{
				if (CanReconnect())
				{
					SessionConnector.OnSessionDisconnected(this);
				}
				else
				{
					Close();
				}
			}
		}
		finally
		{
			if (m_recoveryOperation == owner)
			{
				m_recoveryOperation = null;
			}
		}
	}

	public void Disconnect()
	{
		m_channel.Close();
	}

	public bool IsClosed()
	{
		return closed;
	}

	public void Close(bool active = false)
	{
		if (!m_IsDisposed)
		{
			bool flag = !closed;
			closed = true;
			long num = Interlocked.Increment(ref m_operation);
			m_recoveryOperation = null;
			m_channel.Close(!active);
			ResetSessionData();
			CleanMsgAwait();
			if (flag && num == m_operation)
			{
				SessionConnector?.OnSessionClosed(this, active);
			}
		}
	}

	public void CleanMsgAwait()
	{
		(int, int) channelMsgIdRange = Singleton<NetManager>.Instance.GetChannelMsgIdRange(ChannelName);
		MsgAsyncAwaiterAll.ClearMsgAwait(channelMsgIdRange.Item1, channelMsgIdRange.Item2);
	}

	public IExecutor GetExecutor()
	{
		return Singleton<DefaultSessionExecutor>.Instance;
	}

	public bool ProcessReceivePackage(ReceivePackage package, long generation)
	{
		long sessionGeneration = SessionGeneration;
		if (!IsCurrentGeneration(generation))
		{
			return false;
		}
		m_readMsgCount++;
		return m_cNetHandler.ProcessPackage(this, package, sessionGeneration);
	}

	internal bool IsCurrentSession(long sessionGeneration)
	{
		if (!m_IsDisposed && !closed)
		{
			return sessionGeneration == SessionGeneration;
		}
		return false;
	}

	internal void Dispose()
	{
		if (!m_IsDisposed)
		{
			Close(active: true);
			m_IsDisposed = true;
			Interlocked.Increment(ref m_operation);
			FrameworkEntry.MonoDriver.updateEvent -= OnUpdate;
			FinishDispose();
		}
	}

	private async Task FinishDispose()
	{
		await m_channel.WaitForPendingCallbacks();
		m_cNetHandler = null;
		SessionConnector = null;
	}
}
