using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.Enum;
using NetProtocol.POD;

namespace NetProtocol.Client;

public interface CNetGameServer : INetClientModule
{
	public struct ConnectResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public string reconnectToken;

		public string connectId;

		public int code
		{
			get
			{
				if (_code.HasValue)
				{
					return _code.Value;
				}
				return -1;
			}
			private set
			{
				_code = value;
			}
		}

		public bool IsFail
		{
			get
			{
				if (_code.HasValue)
				{
					return _code != 0;
				}
				return false;
			}
		}

		public bool IsSuccess
		{
			get
			{
				if (_code.HasValue)
				{
					return _code == 0;
				}
				return false;
			}
		}

		public bool IsCanceled => !_code.HasValue;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			code = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			reconnectToken = (inputStream.HasRemaining() ? inputStream.Read_string() : null);
			connectId = (inputStream.HasRemaining() ? inputStream.Read_string() : null);
		}

		public int GetMessageId()
		{
			return 1006;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("GameServer.connectResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", reconnectToken=");
			stringBuilder.Append(reconnectToken);
			stringBuilder.Append(", connectId=");
			stringBuilder.Append(connectId);
			return stringBuilder.ToString();
		}
	}

	public struct ReconnectResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public int lastMsgOrder;

		public string reconnectToken;

		public string connectId;

		public int code
		{
			get
			{
				if (_code.HasValue)
				{
					return _code.Value;
				}
				return -1;
			}
			private set
			{
				_code = value;
			}
		}

		public bool IsFail
		{
			get
			{
				if (_code.HasValue)
				{
					return _code != 0;
				}
				return false;
			}
		}

		public bool IsSuccess
		{
			get
			{
				if (_code.HasValue)
				{
					return _code == 0;
				}
				return false;
			}
		}

		public bool IsCanceled => !_code.HasValue;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			code = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			lastMsgOrder = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			reconnectToken = (inputStream.HasRemaining() ? inputStream.Read_string() : null);
			connectId = (inputStream.HasRemaining() ? inputStream.Read_string() : null);
		}

		public int GetMessageId()
		{
			return 1007;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("GameServer.reconnectResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", lastMsgOrder=");
			stringBuilder.Append(lastMsgOrder);
			stringBuilder.Append(", reconnectToken=");
			stringBuilder.Append(reconnectToken);
			stringBuilder.Append(", connectId=");
			stringBuilder.Append(connectId);
			return stringBuilder.ToString();
		}
	}

	public struct PangData : IReceiveMessage, IMessage
	{
		public long serverTime;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			serverTime = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
		}

		public int GetMessageId()
		{
			return 1008;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("GameServer.pang");
			stringBuilder.Append(", serverTime=");
			stringBuilder.Append(serverTime);
			return stringBuilder.ToString();
		}
	}

	public struct LogoutResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public int code
		{
			get
			{
				if (_code.HasValue)
				{
					return _code.Value;
				}
				return -1;
			}
			private set
			{
				_code = value;
			}
		}

		public bool IsFail
		{
			get
			{
				if (_code.HasValue)
				{
					return _code != 0;
				}
				return false;
			}
		}

		public bool IsSuccess
		{
			get
			{
				if (_code.HasValue)
				{
					return _code == 0;
				}
				return false;
			}
		}

		public bool IsCanceled => !_code.HasValue;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			code = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1009;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("GameServer.logoutResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyServerStatusData : IReceiveMessage, IMessage
	{
		public long time;

		public int rawOffset;

		public bool testMode;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			time = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
			rawOffset = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			testMode = inputStream.HasRemaining() && inputStream.Read_boolean();
		}

		public int GetMessageId()
		{
			return 1010;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("GameServer.notifyServerStatus");
			stringBuilder.Append(", time=");
			stringBuilder.Append(time);
			stringBuilder.Append(", rawOffset=");
			stringBuilder.Append(rawOffset);
			stringBuilder.Append(", testMode=");
			stringBuilder.Append(testMode);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyErrorData : IReceiveMessage, IMessage
	{
		public int code;

		public string msg;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			code = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			msg = (inputStream.HasRemaining() ? inputStream.Read_string() : null);
		}

		public int GetMessageId()
		{
			return 1011;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("GameServer.notifyError");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", msg=");
			stringBuilder.Append(msg);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyConnectLogicData : IReceiveMessage, IMessage
	{
		public ConnectLogicPOD param;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			param = (inputStream.HasRemaining() ? inputStream.Read_pod(ConnectLogicPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 1012;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("GameServer.notifyConnectLogic");
			stringBuilder.Append(", param=");
			stringBuilder.Append(param);
			return stringBuilder.ToString();
		}
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct NotifyOfflineData : IReceiveMessage, IMessage
	{
		public void FromPackage(ReceivePackage _package)
		{
			_ = _package.InputStream;
		}

		public int GetMessageId()
		{
			return 1013;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("GameServer.notifyOffline");
			return stringBuilder.ToString();
		}
	}

	ISession GetSession();

	Dictionary<int, Package2MessageWrapper> INetClientModule.GetModuleFunction()
	{
		MessageWrapper.MessageFunction connectResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<ConnectResultData> messageWrapper = (MessageWrapper<ConnectResultData>)wrapper;
			SC_connectResult(session, ref messageWrapper.message);
			MessageWrapperPool<ConnectResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction reconnectResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<ReconnectResultData> messageWrapper = (MessageWrapper<ReconnectResultData>)wrapper;
			SC_reconnectResult(session, ref messageWrapper.message);
			MessageWrapperPool<ReconnectResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction pang_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<PangData> messageWrapper = (MessageWrapper<PangData>)wrapper;
			SC_pang(session, messageWrapper.message.serverTime);
			MessageWrapperPool<PangData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction logoutResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<LogoutResultData> messageWrapper = (MessageWrapper<LogoutResultData>)wrapper;
			SC_logoutResult(session, ref messageWrapper.message);
			MessageWrapperPool<LogoutResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyServerStatus_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyServerStatusData> messageWrapper = (MessageWrapper<NotifyServerStatusData>)wrapper;
			SC_notifyServerStatus(session, messageWrapper.message.time, messageWrapper.message.rawOffset, messageWrapper.message.testMode);
			MessageWrapperPool<NotifyServerStatusData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyError_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyErrorData> messageWrapper = (MessageWrapper<NotifyErrorData>)wrapper;
			SC_notifyError(session, messageWrapper.message.code, messageWrapper.message.msg);
			MessageWrapperPool<NotifyErrorData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyConnectLogic_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyConnectLogicData> messageWrapper = (MessageWrapper<NotifyConnectLogicData>)wrapper;
			SC_notifyConnectLogic(session, messageWrapper.message.param);
			MessageWrapperPool<NotifyConnectLogicData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyOffline_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyOfflineData> messageWrapper = (MessageWrapper<NotifyOfflineData>)wrapper;
			SC_notifyOffline(session);
			MessageWrapperPool<NotifyOfflineData>.Put(messageWrapper);
		};
		return new Dictionary<int, Package2MessageWrapper>
		{
			{
				1006,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<ConnectResultData> messageWrapper = MessageWrapperPool<ConnectResultData>.Get();
					messageWrapper.Init(session, connectResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1007,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<ReconnectResultData> messageWrapper = MessageWrapperPool<ReconnectResultData>.Get();
					messageWrapper.Init(session, reconnectResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1008,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<PangData> messageWrapper = MessageWrapperPool<PangData>.Get();
					messageWrapper.Init(session, pang_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1009,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<LogoutResultData> messageWrapper = MessageWrapperPool<LogoutResultData>.Get();
					messageWrapper.Init(session, logoutResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1010,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyServerStatusData> messageWrapper = MessageWrapperPool<NotifyServerStatusData>.Get();
					messageWrapper.Init(session, notifyServerStatus_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1011,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyErrorData> messageWrapper = MessageWrapperPool<NotifyErrorData>.Get();
					messageWrapper.Init(session, notifyError_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1012,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyConnectLogicData> messageWrapper = MessageWrapperPool<NotifyConnectLogicData>.Get();
					messageWrapper.Init(session, notifyConnectLogic_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1013,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyOfflineData> messageWrapper = MessageWrapperPool<NotifyOfflineData>.Get();
					messageWrapper.Init(session, notifyOffline_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			}
		};
	}

	void SC_connectResult(ISession session, ref ConnectResultData message)
	{
		_SC_connectResult(session, ref message);
	}

	void _SC_connectResult(ISession session, ref ConnectResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1006, message.code);
		Singleton<MsgAsyncAwaiter<ConnectResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_reconnectResult(ISession session, ref ReconnectResultData message)
	{
		_SC_reconnectResult(session, ref message);
	}

	void _SC_reconnectResult(ISession session, ref ReconnectResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1007, message.code);
		Singleton<MsgAsyncAwaiter<ReconnectResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	protected void SC_pang(ISession session, long serverTime);

	void SC_logoutResult(ISession session, ref LogoutResultData message)
	{
		_SC_logoutResult(session, ref message);
	}

	void _SC_logoutResult(ISession session, ref LogoutResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1009, message.code);
		Singleton<MsgAsyncAwaiter<LogoutResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	protected void SC_notifyServerStatus(ISession session, long time, int rawOffset, bool testMode);

	protected void SC_notifyError(ISession session, int code, string msg);

	protected void SC_notifyConnectLogic(ISession session, ConnectLogicPOD param);

	protected void SC_notifyOffline(ISession session);

	UniTask<ConnectResultData> CS_connect(string token, string gameServerId, string accountServerId, ClientType clientType)
	{
		return _CS_connect(token, gameServerId, accountServerId, clientType);
	}

	UniTask<ConnectResultData> _CS_connect(string token, string gameServerId, string accountServerId, ClientType clientType)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<ConnectResultData>(default);
		}
		UniTask<ConnectResultData> result = Singleton<MsgAsyncAwaiter<ConnectResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_connect(token, gameServerId, accountServerId, clientType));
			NetProtocolHelper.beginCallRequest?.Invoke(1006);
		}
		return result;
	}

	static SendPackage Pack_for_connect(string token, string gameServerId, string accountServerId, ClientType clientType)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1002;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_string(token);
		outputStream.Write_string(gameServerId);
		outputStream.Write_string(accountServerId);
		outputStream.Write_byte((sbyte)clientType);
		return sendPackage;
	}

	UniTask<ReconnectResultData> CS_reconnect(string reconnectToken, int readMsgCount, string connectId)
	{
		return _CS_reconnect(reconnectToken, readMsgCount, connectId);
	}

	UniTask<ReconnectResultData> _CS_reconnect(string reconnectToken, int readMsgCount, string connectId)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<ReconnectResultData>(default);
		}
		UniTask<ReconnectResultData> result = Singleton<MsgAsyncAwaiter<ReconnectResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_reconnect(reconnectToken, readMsgCount, connectId));
			NetProtocolHelper.beginCallRequest?.Invoke(1007);
		}
		return result;
	}

	static SendPackage Pack_for_reconnect(string reconnectToken, int readMsgCount, string connectId)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1003;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_string(reconnectToken);
		outputStream.Write_int(readMsgCount);
		outputStream.Write_string(connectId);
		return sendPackage;
	}

	bool CS_ping()
	{
		return _CS_ping();
	}

	bool _CS_ping()
	{
		return GetSession()?.SendPack(Pack_for_ping()) ?? false;
	}

	static SendPackage Pack_for_ping()
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1004;
		sendPackage.StartWrite();
		return sendPackage;
	}

	UniTask<LogoutResultData> CS_logout()
	{
		return _CS_logout();
	}

	UniTask<LogoutResultData> _CS_logout()
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<LogoutResultData>(default);
		}
		UniTask<LogoutResultData> result = Singleton<MsgAsyncAwaiter<LogoutResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_logout());
			NetProtocolHelper.beginCallRequest?.Invoke(1009);
		}
		return result;
	}

	static SendPackage Pack_for_logout()
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1005;
		sendPackage.StartWrite();
		return sendPackage;
	}
}
