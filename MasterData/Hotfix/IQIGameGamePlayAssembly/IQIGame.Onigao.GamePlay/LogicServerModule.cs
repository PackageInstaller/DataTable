using System;
using System.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class LogicServerModule : Singleton<LogicServerModule>, CNetLogicServer, INetClientModule, INetSessionConnector
{
	public bool IsTestMode;

	private static CNetLogicServer NetCore => Singleton<LogicServerModule>.Instance;

	public NetSession CurrSession { get; private set; }

	public DateTime ServerTime
	{
		get
		{
			if (CurrSession != null)
			{
				return CurrSession.GetServerDateTime();
			}
			return default;
		}
	}

	public long ServerTimeMillis
	{
		get
		{
			if (CurrSession != null)
			{
				return CurrSession.GetServerTimestampMillis();
			}
			return 0L;
		}
	}

	public int ServerTimestampSec
	{
		get
		{
			if (CurrSession != null)
			{
				return CurrSession.GetServerTimestampSec();
			}
			return 0;
		}
	}

	public int TimeOffset
	{
		get
		{
			if (CurrSession != null)
			{
				return CurrSession.ServerTimeRawOffset;
			}
			return 0;
		}
	}

	private LogicServerModule()
	{
	}

	async Task<SessionConnectResult> INetSessionConnector.ConnectServer(NetSession session, string token, string gameServerId, string accountServerId)
	{
		CurrSession = session;
		CNetLogicServer.ConnectResultData connectResultData = await NetCore.CS_connect(token, gameServerId, accountServerId);
		if (connectResultData.IsSuccess)
		{
			return new SessionConnectResult(connectResultData.reconnectToken, connectResultData.connectId);
		}
		LogGame.LogError($"LogicServer SC_connectResult is fail code = {connectResultData.code}");
		return default;
	}

	async Task<SessionConnectResult> INetSessionConnector.ReconnectServer(NetSession session, string reconnectToken, int lastReadMsgCount, string connectId)
	{
		LogGame.LogWarning("LogicServer OnSessionReconnected channelName = " + session.ChannelName);
		CurrSession = session;
		CNetLogicServer.ReconnectResultData reconnectResultData = await NetCore.CS_reconnect(reconnectToken, lastReadMsgCount, connectId);
		if (reconnectResultData.IsSuccess)
		{
			return new SessionConnectResult(reconnectResultData.reconnectToken, reconnectResultData.connectId, reconnectResultData.lastMsgOrder);
		}
		if (reconnectResultData.IsFail)
		{
			Debug.LogWarning($"LogicServer SC_reconnectResult is fail code = {reconnectResultData.code}");
			return default;
		}
		if (reconnectResultData.IsCanceled)
		{
			return SessionConnectResult.Canceled;
		}
		return default;
	}

	void INetSessionConnector.OnSessionReconnected(NetSession session)
	{
		Singleton<NetTipController>.Instance.UpdateStatus(NetTipStatus.LogicSessionReconnectSuccess);
	}

	void INetSessionConnector.SendHeartBeat()
	{
		NetCore.CS_ping();
	}

	void INetSessionConnector.OnSessionClosed(NetSession session, bool active)
	{
		CurrSession = null;
		Singleton<NetLockModule>.Instance.ClearLock();
		if (!active)
		{
			Singleton<NetTipController>.Instance.UpdateStatus(NetTipStatus.LogicSessionClosed);
		}
		Debug.LogWarning("LogicServer OnSessionClosed channelName = " + session.ChannelName);
	}

	public void OnSessionDisconnected(NetSession session)
	{
		Singleton<NetLockModule>.Instance.ClearLock();
		Singleton<NetTipController>.Instance.UpdateStatus(NetTipStatus.LogicSessionDisconnected);
	}

	void CNetLogicServer.SC_notifyError(ISession session, int code, string msg)
	{
		Debug.LogError($"LogicServer Error code = {code}, msg = {msg}");
	}

	void CNetLogicServer.SC_notifyServerStatus(ISession session, long time, int rawOffset, bool testMode)
	{
		IsTestMode = testMode;
		((NetSession)session).SyncServerTime(time, rawOffset);
	}

	void CNetLogicServer.SC_pang(ISession session, long serverTime)
	{
		NetSession netSession = (NetSession)session;
		netSession.ReceiveHeartBeat();
		netSession.SyncServerTime(serverTime);
	}

	ISession CNetLogicServer.GetSession()
	{
		return CurrSession;
	}

	void CNetLogicServer.SC_notifyOffline(ISession session)
	{
	}

	public long GetDiffTime(long timeMillis)
	{
		return timeMillis - ServerTimeMillis;
	}

	public DateTime GetDateTime(long timeMillis)
	{
		int timeRawOffset = ((CurrSession != null) ? CurrSession.ServerTimeRawOffset : 0);
		return DateTimeUtil.GetDateTime(timeMillis, timeRawOffset);
	}

	public DateTime ConvertToUTC()
	{
		return ServerTime.ConvertToUTC(TimeOffset);
	}

	public bool TryParseServerDateStr(string dateTimeFormat, out DateTime outTime)
	{
		return DateTimeUtil.TryParseDateStr(dateTimeFormat, out outTime);
	}
}
