using System.Collections.Generic;
using System.Text;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Client;

public interface CNetCentralChat : INetClientModule
{
	public struct SendChatResultData : IReceiveMessage, IMessage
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
			return 100005;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralChat.sendChatResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct SwitchRoomResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public ChatRoomPOD chatRoom;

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
			chatRoom = (inputStream.HasRemaining() ? inputStream.Read_pod(ChatRoomPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 100006;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralChat.switchRoomResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", chatRoom=");
			stringBuilder.Append(chatRoom);
			return stringBuilder.ToString();
		}
	}

	public struct GetMessagesResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public List<SChatPOD> messages;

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
			messages = (inputStream.HasRemaining() ? inputStream.Read_list_pod(SChatPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 100007;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralChat.getMessagesResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", messages=");
			stringBuilder.Append(ListExtensions.ToString(messages));
			return stringBuilder.ToString();
		}
	}

	public struct NotifyChatData : IReceiveMessage, IMessage
	{
		public SChatPOD chat;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			chat = (inputStream.HasRemaining() ? inputStream.Read_pod(SChatPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 100008;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralChat.notifyChat");
			stringBuilder.Append(", chat=");
			stringBuilder.Append(chat);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyChatRoomData : IReceiveMessage, IMessage
	{
		public int roomNumber;

		public int onlineCount;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			roomNumber = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			onlineCount = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 100009;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralChat.notifyChatRoom");
			stringBuilder.Append(", roomNumber=");
			stringBuilder.Append(roomNumber);
			stringBuilder.Append(", onlineCount=");
			stringBuilder.Append(onlineCount);
			return stringBuilder.ToString();
		}
	}

	public struct ReportPlayerResultData : IReceiveMessage, IMessage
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
			return 100011;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralChat.reportPlayerResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	ISession GetSession();

	Dictionary<int, Package2MessageWrapper> INetClientModule.GetModuleFunction()
	{
		MessageWrapper.MessageFunction sendChatResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<SendChatResultData> messageWrapper = (MessageWrapper<SendChatResultData>)wrapper;
			SC_sendChatResult(session, ref messageWrapper.message);
			MessageWrapperPool<SendChatResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction switchRoomResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<SwitchRoomResultData> messageWrapper = (MessageWrapper<SwitchRoomResultData>)wrapper;
			SC_switchRoomResult(session, ref messageWrapper.message);
			MessageWrapperPool<SwitchRoomResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction getMessagesResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<GetMessagesResultData> messageWrapper = (MessageWrapper<GetMessagesResultData>)wrapper;
			SC_getMessagesResult(session, ref messageWrapper.message);
			MessageWrapperPool<GetMessagesResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyChat_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyChatData> messageWrapper = (MessageWrapper<NotifyChatData>)wrapper;
			SC_notifyChat(session, messageWrapper.message.chat);
			MessageWrapperPool<NotifyChatData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyChatRoom_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyChatRoomData> messageWrapper = (MessageWrapper<NotifyChatRoomData>)wrapper;
			SC_notifyChatRoom(session, messageWrapper.message.roomNumber, messageWrapper.message.onlineCount);
			MessageWrapperPool<NotifyChatRoomData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction reportPlayerResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<ReportPlayerResultData> messageWrapper = (MessageWrapper<ReportPlayerResultData>)wrapper;
			SC_reportPlayerResult(session, ref messageWrapper.message);
			MessageWrapperPool<ReportPlayerResultData>.Put(messageWrapper);
		};
		return new Dictionary<int, Package2MessageWrapper>
		{
			{
				100005,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<SendChatResultData> messageWrapper = MessageWrapperPool<SendChatResultData>.Get();
					messageWrapper.Init(session, sendChatResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				100006,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<SwitchRoomResultData> messageWrapper = MessageWrapperPool<SwitchRoomResultData>.Get();
					messageWrapper.Init(session, switchRoomResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				100007,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<GetMessagesResultData> messageWrapper = MessageWrapperPool<GetMessagesResultData>.Get();
					messageWrapper.Init(session, getMessagesResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				100008,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyChatData> messageWrapper = MessageWrapperPool<NotifyChatData>.Get();
					messageWrapper.Init(session, notifyChat_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				100009,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyChatRoomData> messageWrapper = MessageWrapperPool<NotifyChatRoomData>.Get();
					messageWrapper.Init(session, notifyChatRoom_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				100011,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<ReportPlayerResultData> messageWrapper = MessageWrapperPool<ReportPlayerResultData>.Get();
					messageWrapper.Init(session, reportPlayerResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			}
		};
	}

	void SC_sendChatResult(ISession session, ref SendChatResultData message)
	{
		_SC_sendChatResult(session, ref message);
	}

	void _SC_sendChatResult(ISession session, ref SendChatResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(100005, message.code);
		Singleton<MsgAsyncAwaiter<SendChatResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_switchRoomResult(ISession session, ref SwitchRoomResultData message)
	{
		_SC_switchRoomResult(session, ref message);
	}

	void _SC_switchRoomResult(ISession session, ref SwitchRoomResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(100006, message.code);
		Singleton<MsgAsyncAwaiter<SwitchRoomResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_getMessagesResult(ISession session, ref GetMessagesResultData message)
	{
		_SC_getMessagesResult(session, ref message);
	}

	void _SC_getMessagesResult(ISession session, ref GetMessagesResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(100007, message.code);
		Singleton<MsgAsyncAwaiter<GetMessagesResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	protected void SC_notifyChat(ISession session, SChatPOD chat);

	protected void SC_notifyChatRoom(ISession session, int roomNumber, int onlineCount);

	void SC_reportPlayerResult(ISession session, ref ReportPlayerResultData message)
	{
		_SC_reportPlayerResult(session, ref message);
	}

	void _SC_reportPlayerResult(ISession session, ref ReportPlayerResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(100011, message.code);
		Singleton<MsgAsyncAwaiter<ReportPlayerResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	UniTask<SendChatResultData> CS_sendChat(CChatPOD chat)
	{
		return _CS_sendChat(chat);
	}

	UniTask<SendChatResultData> _CS_sendChat(CChatPOD chat)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<SendChatResultData>(default);
		}
		UniTask<SendChatResultData> result = Singleton<MsgAsyncAwaiter<SendChatResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_sendChat(chat));
			NetProtocolHelper.beginCallRequest?.Invoke(100005);
		}
		return result;
	}

	static SendPackage Pack_for_sendChat(CChatPOD chat)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 100002;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_pod(chat);
		return sendPackage;
	}

	UniTask<SwitchRoomResultData> CS_switchRoom(int roomId)
	{
		return _CS_switchRoom(roomId);
	}

	UniTask<SwitchRoomResultData> _CS_switchRoom(int roomId)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<SwitchRoomResultData>(default);
		}
		UniTask<SwitchRoomResultData> result = Singleton<MsgAsyncAwaiter<SwitchRoomResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_switchRoom(roomId));
			NetProtocolHelper.beginCallRequest?.Invoke(100006);
		}
		return result;
	}

	static SendPackage Pack_for_switchRoom(int roomId)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 100003;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(roomId);
		return sendPackage;
	}

	UniTask<GetMessagesResultData> CS_getMessages()
	{
		return _CS_getMessages();
	}

	UniTask<GetMessagesResultData> _CS_getMessages()
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<GetMessagesResultData>(default);
		}
		UniTask<GetMessagesResultData> result = Singleton<MsgAsyncAwaiter<GetMessagesResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_getMessages());
			NetProtocolHelper.beginCallRequest?.Invoke(100007);
		}
		return result;
	}

	static SendPackage Pack_for_getMessages()
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 100004;
		sendPackage.StartWrite();
		return sendPackage;
	}

	UniTask<ReportPlayerResultData> CS_reportPlayer(long pid, int type, string text, string reason, string remark)
	{
		return _CS_reportPlayer(pid, type, text, reason, remark);
	}

	UniTask<ReportPlayerResultData> _CS_reportPlayer(long pid, int type, string text, string reason, string remark)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<ReportPlayerResultData>(default);
		}
		UniTask<ReportPlayerResultData> result = Singleton<MsgAsyncAwaiter<ReportPlayerResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_reportPlayer(pid, type, text, reason, remark));
			NetProtocolHelper.beginCallRequest?.Invoke(100011);
		}
		return result;
	}

	static SendPackage Pack_for_reportPlayer(long pid, int type, string text, string reason, string remark)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 100010;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_long(pid);
		outputStream.Write_int(type);
		outputStream.Write_string(text);
		outputStream.Write_string(reason);
		outputStream.Write_string(remark);
		return sendPackage;
	}
}
