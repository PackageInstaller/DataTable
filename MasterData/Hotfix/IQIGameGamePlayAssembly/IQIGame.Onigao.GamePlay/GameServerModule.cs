using System;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using NetProtocol.Enum;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class GameServerModule : Singleton<GameServerModule>, CNetGameServer, INetClientModule, INetSessionConnector
{
	public bool IsTestMode;

	private bool isLogicConnectting;

	private static CNetGameServer NetCore => Singleton<GameServerModule>.Instance;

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

	private GameServerModule()
	{
	}

	async Task<SessionConnectResult> INetSessionConnector.ConnectServer(NetSession session, string token, string gameServerId, string accountServerId)
	{
		CurrSession = session;
		ClientType clientType = DeviceInfoUtil.GetClientType();
		if (clientType == ClientType.Editor && ProcedureGame.forceLogicServer)
		{
			clientType = ClientType.None;
		}
		CNetGameServer.ConnectResultData connectResultData = await NetCore.CS_connect(token, gameServerId, accountServerId, clientType);
		if (connectResultData.IsSuccess)
		{
			return new SessionConnectResult(connectResultData.reconnectToken, connectResultData.connectId);
		}
		if (connectResultData.code == 120005)
		{
			LogGame.LogWarning($"GameServer SC_connectResult client version is low, code = {connectResultData.code}");
			NoticeModule.ShowNotice(NoticeConstant.ID_CLIENT_VERSION_LOW, Application.Quit);
			return SessionConnectResult.HandledFailure;
		}
		LogGame.LogError($"GameServer SC_connectResult is fail code = {connectResultData.code}");
		return default;
	}

	async Task<SessionConnectResult> INetSessionConnector.ReconnectServer(NetSession session, string reconnectToken, int lastReadMsgCount, string connectId)
	{
		LogGame.LogWarning("GameServer OnSessionReconnected channelName = " + session.ChannelName);
		CurrSession = session;
		CNetGameServer.ReconnectResultData reconnectResultData = await NetCore.CS_reconnect(reconnectToken, lastReadMsgCount, connectId);
		if (reconnectResultData.IsSuccess)
		{
			return new SessionConnectResult(reconnectResultData.reconnectToken, reconnectResultData.connectId, reconnectResultData.lastMsgOrder);
		}
		if (reconnectResultData.IsFail)
		{
			LogGame.LogWarning($"GameServer SC_reconnectResult is fail code = {reconnectResultData.code}");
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
		Singleton<NetTipController>.Instance.UpdateStatus(NetTipStatus.GameSessionReconnectSuccess);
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
			Singleton<NetTipController>.Instance.UpdateStatus(NetTipStatus.GameSessionClosed);
		}
		Debug.LogWarning("GameServer OnSessionClosed channelName = " + session.ChannelName);
	}

	public void OnSessionDisconnected(NetSession session)
	{
		Singleton<NetLockModule>.Instance.ClearLock();
		Singleton<NetTipController>.Instance.UpdateStatus(NetTipStatus.GameSessionDisconnected);
	}

	void CNetGameServer.SC_notifyError(ISession session, int code, string msg)
	{
		Debug.LogError($"GameServer Error code = {code}, msg = {msg}");
	}

	void CNetGameServer.SC_notifyServerStatus(ISession session, long time, int rawOffset, bool testMode)
	{
		IsTestMode = testMode;
		((NetSession)session).SyncServerTime(time, rawOffset);
	}

	void CNetGameServer.SC_pang(ISession session, long serverTime)
	{
		NetSession netSession = (NetSession)session;
		netSession.ReceiveHeartBeat();
		netSession.SyncServerTime(serverTime);
	}

	void CNetGameServer.SC_notifyConnectLogic(ISession session, ConnectLogicPOD connectLogicPOD)
	{
		ConnectLogicServer(connectLogicPOD).Forget();
	}

	private async UniTask ConnectLogicServer(ConnectLogicPOD connectLogicPOD)
	{
		if (isLogicConnectting)
		{
			return;
		}
		isLogicConnectting = true;
		ManagerCenter.UI.LockUIInput(1);
		try
		{
			if (connectLogicPOD.reason == ConnectLogicReason.TryEnterLevel)
			{
				await Singleton<GameplayAreaManager>.Instance.SwitchAwait(GameplayAreaType.Level, (connectLogicPOD.levelCid, connectLogicPOD.regionCid, false));
			}
			NetSession netSession = await Singleton<NetManager>.Instance.ConnectToChannel("Logic", CGameNetHandler.Instance, Singleton<LogicServerModule>.Instance, connectLogicPOD.host, connectLogicPOD.port);
			if (netSession == null)
			{
				await Singleton<GameplayAreaManager>.Instance.SwitchToMainCityDefaultRegion();
				NoticeModule.ShowNoticeNoCall(NoticeConstant.ID_NET_ERROR_ON_CONNECT_LOGIC_SERVER);
			}
			else if (!(await netSession.ConnectServer(connectLogicPOD.token, connectLogicPOD.logicServerId, connectLogicPOD.gameServerId)))
			{
				Singleton<LoadingModule>.Instance.EndLoading();
			}
		}
		finally
		{
			ManagerCenter.UI.UnlockUIInput(1);
			isLogicConnectting = false;
		}
	}

	ISession CNetGameServer.GetSession()
	{
		return CurrSession;
	}

	void CNetGameServer.SC_notifyOffline(ISession session)
	{
	}

	public UniTask Logout()
	{
		Singleton<GameplayAreaManager>.Instance.BeforeLogout();
		return NetCore.CS_logout();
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
