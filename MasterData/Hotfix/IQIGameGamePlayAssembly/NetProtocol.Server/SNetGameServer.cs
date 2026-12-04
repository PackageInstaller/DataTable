using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.Enum;
using NetProtocol.POD;

namespace NetProtocol.Server;

public interface SNetGameServer : INetServerModule
{
	public class ConnectResult : MessageResult
	{
		private string reconnectToken;

		private string connectId;

		public ConnectResult(Task<ConnectResult> future)
			: base(future)
		{
		}

		public ConnectResult(int code)
			: base(code)
		{
		}

		public new ConnectResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal ConnectResult(int code, string reconnectToken, string connectId)
		{
			base.code = code;
			this.reconnectToken = reconnectToken;
			this.connectId = connectId;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<ConnectResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1006;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1006;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_string(reconnectToken);
			outputStream.Write_string(connectId);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("GameServer.SC_connectResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", reconnectToken=");
			stringBuilder.Append(reconnectToken);
			stringBuilder.Append(", connectId=");
			stringBuilder.Append(connectId);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class ReconnectResult : MessageResult
	{
		private int lastMsgOrder;

		private string reconnectToken;

		private string connectId;

		public ReconnectResult(Task<ReconnectResult> future)
			: base(future)
		{
		}

		public ReconnectResult(int code)
			: base(code)
		{
		}

		public new ReconnectResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal ReconnectResult(int code, int lastMsgOrder, string reconnectToken, string connectId)
		{
			base.code = code;
			this.lastMsgOrder = lastMsgOrder;
			this.reconnectToken = reconnectToken;
			this.connectId = connectId;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<ReconnectResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1007;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1007;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_int(lastMsgOrder);
			outputStream.Write_string(reconnectToken);
			outputStream.Write_string(connectId);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("GameServer.SC_reconnectResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", lastMsgOrder=");
			stringBuilder.Append(lastMsgOrder);
			stringBuilder.Append(", reconnectToken=");
			stringBuilder.Append(reconnectToken);
			stringBuilder.Append(", connectId=");
			stringBuilder.Append(connectId);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class Pang : MessageNotify
	{
		private long serverTime;

		public Pang(long serverTime)
		{
			this.serverTime = serverTime;
		}

		public override int GetMessageId()
		{
			return 1008;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1008;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_long(serverTime);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("GameServer.SC_pang { ");
			stringBuilder.Append("serverTime=");
			stringBuilder.Append(serverTime);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class LogoutResult : MessageResult
	{
		public LogoutResult(Task<LogoutResult> future)
			: base(future)
		{
		}

		public LogoutResult(int code)
			: base(code)
		{
		}

		public new LogoutResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<LogoutResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1009;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1009;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("GameServer.SC_logoutResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyServerStatus : MessageNotify
	{
		private long time;

		private int rawOffset;

		private bool testMode;

		public NotifyServerStatus(long time, int rawOffset, bool testMode)
		{
			this.time = time;
			this.rawOffset = rawOffset;
			this.testMode = testMode;
		}

		public override int GetMessageId()
		{
			return 1010;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1010;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_long(time);
			outputStream.Write_int(rawOffset);
			outputStream.Write_boolean(testMode);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("GameServer.SC_notifyServerStatus { ");
			stringBuilder.Append("time=");
			stringBuilder.Append(time);
			stringBuilder.Append(", rawOffset=");
			stringBuilder.Append(rawOffset);
			stringBuilder.Append(", testMode=");
			stringBuilder.Append(testMode);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyError : MessageNotify
	{
		private int code;

		private string msg;

		public NotifyError(int code, string msg)
		{
			this.code = code;
			this.msg = msg;
		}

		public override int GetMessageId()
		{
			return 1011;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1011;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_string(msg);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("GameServer.SC_notifyError { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", msg=");
			stringBuilder.Append(msg);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyConnectLogic : MessageNotify
	{
		private ConnectLogicPOD param;

		public NotifyConnectLogic(ConnectLogicPOD param)
		{
			this.param = param;
		}

		public override int GetMessageId()
		{
			return 1012;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1012;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_pod(param);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("GameServer.SC_notifyConnectLogic { ");
			stringBuilder.Append("param=");
			stringBuilder.Append(param);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyOffline : MessageNotify
	{
		public override int GetMessageId()
		{
			return 1013;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1013;
			sendPackage.StartWrite();
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("GameServer.SC_notifyOffline { ");
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	private class ConnectRequest : IReceiveMessage, IMessage
	{
		internal string token;

		internal string gameServerId;

		internal string accountServerId;

		internal ClientType clientType;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			token = (inputStream.HasRemaining() ? inputStream.Read_string() : null);
			gameServerId = (inputStream.HasRemaining() ? inputStream.Read_string() : null);
			accountServerId = (inputStream.HasRemaining() ? inputStream.Read_string() : null);
			clientType = (ClientType)(inputStream.HasRemaining() ? inputStream.Read_byte() : 0);
		}

		public int GetMessageId()
		{
			return 1002;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("GameServer.connect");
			stringBuilder.Append(", token=");
			stringBuilder.Append(token);
			stringBuilder.Append(", gameServerId=");
			stringBuilder.Append(gameServerId);
			stringBuilder.Append(", accountServerId=");
			stringBuilder.Append(accountServerId);
			stringBuilder.Append(", clientType=");
			stringBuilder.Append(clientType);
			return stringBuilder.ToString();
		}
	}

	private class ReconnectRequest : IReceiveMessage, IMessage
	{
		internal string reconnectToken;

		internal int readMsgCount;

		internal string connectId;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			reconnectToken = (inputStream.HasRemaining() ? inputStream.Read_string() : null);
			readMsgCount = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			connectId = (inputStream.HasRemaining() ? inputStream.Read_string() : null);
		}

		public int GetMessageId()
		{
			return 1003;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("GameServer.reconnect");
			stringBuilder.Append(", reconnectToken=");
			stringBuilder.Append(reconnectToken);
			stringBuilder.Append(", readMsgCount=");
			stringBuilder.Append(readMsgCount);
			stringBuilder.Append(", connectId=");
			stringBuilder.Append(connectId);
			return stringBuilder.ToString();
		}
	}

	private class PingRequest : IReceiveMessage, IMessage
	{
		public void FromPackage(ReceivePackage package)
		{
			_ = package.InputStream;
		}

		public int GetMessageId()
		{
			return 1004;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("GameServer.ping");
			return stringBuilder.ToString();
		}
	}

	private class LogoutRequest : IReceiveMessage, IMessage
	{
		public void FromPackage(ReceivePackage package)
		{
			_ = package.InputStream;
		}

		public int GetMessageId()
		{
			return 1005;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("GameServer.logout");
			return stringBuilder.ToString();
		}
	}

	Dictionary<int, MessageHandler> INetServerModule.GetModuleFunction()
	{
		return new Dictionary<int, MessageHandler>
		{
			{
				1002,
				(ISession session, IReceiveMessage data) =>
				{
					ConnectRequest connectRequest = (ConnectRequest)data;
					return CS_connect(session, connectRequest.token, connectRequest.gameServerId, connectRequest.accountServerId, connectRequest.clientType);
				}
			},
			{
				1003,
				(ISession session, IReceiveMessage data) =>
				{
					ReconnectRequest reconnectRequest = (ReconnectRequest)data;
					return CS_reconnect(session, reconnectRequest.reconnectToken, reconnectRequest.readMsgCount, reconnectRequest.connectId);
				}
			},
			{
				1004,
				(ISession session, IReceiveMessage data) =>
				{
					_ = (PingRequest)data;
					CS_ping(session);
					return VoidMessageResult.Instance;
				}
			},
			{
				1005,
				(ISession session, IReceiveMessage data) =>
				{
					_ = (LogoutRequest)data;
					return CS_logout(session);
				}
			}
		};
	}

	Dictionary<int, Func<IReceiveMessage>> INetServerModule.GetModuleRequest()
	{
		return new Dictionary<int, Func<IReceiveMessage>>
		{
			{
				1002,
				() => new ConnectRequest()
			},
			{
				1003,
				() => new ReconnectRequest()
			},
			{
				1004,
				() => new PingRequest()
			},
			{
				1005,
				() => new LogoutRequest()
			}
		};
	}

	protected ConnectResult CS_connect(ISession session, string token, string gameServerId, string accountServerId, ClientType clientType);

	protected ReconnectResult CS_reconnect(ISession session, string reconnectToken, int readMsgCount, string connectId);

	protected bool CS_ping(ISession session);

	protected LogoutResult CS_logout(ISession session);

	ConnectResult SC_connectResult(Task<ConnectResult> future)
	{
		return new ConnectResult(future);
	}

	ConnectResult SC_connectResult(int code, string reconnectToken, string connectId)
	{
		return new ConnectResult(code, reconnectToken, connectId);
	}

	ConnectResult SC_connectResult(int code)
	{
		return new ConnectResult(code);
	}

	ReconnectResult SC_reconnectResult(Task<ReconnectResult> future)
	{
		return new ReconnectResult(future);
	}

	ReconnectResult SC_reconnectResult(int code, int lastMsgOrder, string reconnectToken, string connectId)
	{
		return new ReconnectResult(code, lastMsgOrder, reconnectToken, connectId);
	}

	ReconnectResult SC_reconnectResult(int code)
	{
		return new ReconnectResult(code);
	}

	bool SC_pang(ISession session, long serverTime)
	{
		return NetProtocolHelper.SendMessage(session, new Pang(serverTime));
	}

	void SC_pang_Broadcast(List<ISession> sessions, long serverTime)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new Pang(serverTime));
	}

	LogoutResult SC_logoutResult(Task<LogoutResult> future)
	{
		return new LogoutResult(future);
	}

	LogoutResult SC_logoutResult(int code)
	{
		return new LogoutResult(code);
	}

	bool SC_notifyServerStatus(ISession session, long time, int rawOffset, bool testMode)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyServerStatus(time, rawOffset, testMode));
	}

	void SC_notifyServerStatus_Broadcast(List<ISession> sessions, long time, int rawOffset, bool testMode)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyServerStatus(time, rawOffset, testMode));
	}

	bool SC_notifyError(ISession session, int code, string msg)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyError(code, msg));
	}

	void SC_notifyError_Broadcast(List<ISession> sessions, int code, string msg)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyError(code, msg));
	}

	bool SC_notifyConnectLogic(ISession session, ConnectLogicPOD param)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyConnectLogic(param));
	}

	void SC_notifyConnectLogic_Broadcast(List<ISession> sessions, ConnectLogicPOD param)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyConnectLogic(param));
	}

	bool SC_notifyOffline(ISession session)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyOffline());
	}

	void SC_notifyOffline_Broadcast(List<ISession> sessions)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyOffline());
	}
}
