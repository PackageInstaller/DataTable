using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Server;

public interface SNetCentralChat : INetServerModule
{
	public class SendChatResult : MessageResult
	{
		public SendChatResult(Task<SendChatResult> future)
			: base(future)
		{
		}

		public SendChatResult(int code)
			: base(code)
		{
		}

		public new SendChatResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<SendChatResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 100005;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 100005;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralChat.SC_sendChatResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class SwitchRoomResult : MessageResult
	{
		private ChatRoomPOD chatRoom;

		public SwitchRoomResult(Task<SwitchRoomResult> future)
			: base(future)
		{
		}

		public SwitchRoomResult(int code)
			: base(code)
		{
		}

		public new SwitchRoomResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal SwitchRoomResult(int code, ChatRoomPOD chatRoom)
		{
			base.code = code;
			this.chatRoom = chatRoom;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<SwitchRoomResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 100006;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 100006;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_pod(chatRoom);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralChat.SC_switchRoomResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", chatRoom=");
			stringBuilder.Append(chatRoom);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class GetMessagesResult : MessageResult
	{
		private List<SChatPOD> messages;

		public GetMessagesResult(Task<GetMessagesResult> future)
			: base(future)
		{
		}

		public GetMessagesResult(int code)
			: base(code)
		{
		}

		public new GetMessagesResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal GetMessagesResult(int code, List<SChatPOD> messages)
		{
			base.code = code;
			this.messages = ((messages == null) ? null : new List<SChatPOD>(messages));
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<GetMessagesResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 100007;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 100007;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_list_pod(messages);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralChat.SC_getMessagesResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", messages=");
			stringBuilder.Append(ListExtensions.ToString(messages));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyChat : MessageNotify
	{
		private SChatPOD chat;

		public NotifyChat(SChatPOD chat)
		{
			this.chat = chat;
		}

		public override int GetMessageId()
		{
			return 100008;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 100008;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_pod(chat);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralChat.SC_notifyChat { ");
			stringBuilder.Append("chat=");
			stringBuilder.Append(chat);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyChatRoom : MessageNotify
	{
		private int roomNumber;

		private int onlineCount;

		public NotifyChatRoom(int roomNumber, int onlineCount)
		{
			this.roomNumber = roomNumber;
			this.onlineCount = onlineCount;
		}

		public override int GetMessageId()
		{
			return 100009;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 100009;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(roomNumber);
			outputStream.Write_int(onlineCount);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralChat.SC_notifyChatRoom { ");
			stringBuilder.Append("roomNumber=");
			stringBuilder.Append(roomNumber);
			stringBuilder.Append(", onlineCount=");
			stringBuilder.Append(onlineCount);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class ReportPlayerResult : MessageResult
	{
		public ReportPlayerResult(Task<ReportPlayerResult> future)
			: base(future)
		{
		}

		public ReportPlayerResult(int code)
			: base(code)
		{
		}

		public new ReportPlayerResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<ReportPlayerResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 100011;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 100011;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralChat.SC_reportPlayerResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	private class SendChatRequest : IReceiveMessage, IMessage
	{
		internal CChatPOD chat;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			chat = (inputStream.HasRemaining() ? inputStream.Read_pod(CChatPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 100002;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralChat.sendChat");
			stringBuilder.Append(", chat=");
			stringBuilder.Append(chat);
			return stringBuilder.ToString();
		}
	}

	private class SwitchRoomRequest : IReceiveMessage, IMessage
	{
		internal int roomId;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			roomId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 100003;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralChat.switchRoom");
			stringBuilder.Append(", roomId=");
			stringBuilder.Append(roomId);
			return stringBuilder.ToString();
		}
	}

	private class GetMessagesRequest : IReceiveMessage, IMessage
	{
		public void FromPackage(ReceivePackage package)
		{
			_ = package.InputStream;
		}

		public int GetMessageId()
		{
			return 100004;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralChat.getMessages");
			return stringBuilder.ToString();
		}
	}

	private class ReportPlayerRequest : IReceiveMessage, IMessage
	{
		internal long pid;

		internal int type;

		internal string text;

		internal string reason;

		internal string remark;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			pid = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
			type = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			text = (inputStream.HasRemaining() ? inputStream.Read_string() : null);
			reason = (inputStream.HasRemaining() ? inputStream.Read_string() : null);
			remark = (inputStream.HasRemaining() ? inputStream.Read_string() : null);
		}

		public int GetMessageId()
		{
			return 100010;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralChat.reportPlayer");
			stringBuilder.Append(", pid=");
			stringBuilder.Append(pid);
			stringBuilder.Append(", type=");
			stringBuilder.Append(type);
			stringBuilder.Append(", text=");
			stringBuilder.Append(text);
			stringBuilder.Append(", reason=");
			stringBuilder.Append(reason);
			stringBuilder.Append(", remark=");
			stringBuilder.Append(remark);
			return stringBuilder.ToString();
		}
	}

	Dictionary<int, MessageHandler> INetServerModule.GetModuleFunction()
	{
		return new Dictionary<int, MessageHandler>
		{
			{
				100002,
				(ISession session, IReceiveMessage data) =>
				{
					SendChatRequest sendChatRequest = (SendChatRequest)data;
					return CS_sendChat(session, sendChatRequest.chat);
				}
			},
			{
				100003,
				(ISession session, IReceiveMessage data) =>
				{
					SwitchRoomRequest switchRoomRequest = (SwitchRoomRequest)data;
					return CS_switchRoom(session, switchRoomRequest.roomId);
				}
			},
			{
				100004,
				(ISession session, IReceiveMessage data) =>
				{
					_ = (GetMessagesRequest)data;
					return CS_getMessages(session);
				}
			},
			{
				100010,
				(ISession session, IReceiveMessage data) =>
				{
					ReportPlayerRequest reportPlayerRequest = (ReportPlayerRequest)data;
					return CS_reportPlayer(session, reportPlayerRequest.pid, reportPlayerRequest.type, reportPlayerRequest.text, reportPlayerRequest.reason, reportPlayerRequest.remark);
				}
			}
		};
	}

	Dictionary<int, Func<IReceiveMessage>> INetServerModule.GetModuleRequest()
	{
		return new Dictionary<int, Func<IReceiveMessage>>
		{
			{
				100002,
				() => new SendChatRequest()
			},
			{
				100003,
				() => new SwitchRoomRequest()
			},
			{
				100004,
				() => new GetMessagesRequest()
			},
			{
				100010,
				() => new ReportPlayerRequest()
			}
		};
	}

	protected SendChatResult CS_sendChat(ISession session, CChatPOD chat);

	protected SwitchRoomResult CS_switchRoom(ISession session, int roomId);

	protected GetMessagesResult CS_getMessages(ISession session);

	protected ReportPlayerResult CS_reportPlayer(ISession session, long pid, int type, string text, string reason, string remark);

	SendChatResult SC_sendChatResult(Task<SendChatResult> future)
	{
		return new SendChatResult(future);
	}

	SendChatResult SC_sendChatResult(int code)
	{
		return new SendChatResult(code);
	}

	SwitchRoomResult SC_switchRoomResult(Task<SwitchRoomResult> future)
	{
		return new SwitchRoomResult(future);
	}

	SwitchRoomResult SC_switchRoomResult(int code, ChatRoomPOD chatRoom)
	{
		return new SwitchRoomResult(code, chatRoom);
	}

	SwitchRoomResult SC_switchRoomResult(int code)
	{
		return new SwitchRoomResult(code);
	}

	GetMessagesResult SC_getMessagesResult(Task<GetMessagesResult> future)
	{
		return new GetMessagesResult(future);
	}

	GetMessagesResult SC_getMessagesResult(int code, List<SChatPOD> messages)
	{
		return new GetMessagesResult(code, messages);
	}

	GetMessagesResult SC_getMessagesResult(int code)
	{
		return new GetMessagesResult(code);
	}

	bool SC_notifyChat(ISession session, SChatPOD chat)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyChat(chat));
	}

	void SC_notifyChat_Broadcast(List<ISession> sessions, SChatPOD chat)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyChat(chat));
	}

	bool SC_notifyChatRoom(ISession session, int roomNumber, int onlineCount)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyChatRoom(roomNumber, onlineCount));
	}

	void SC_notifyChatRoom_Broadcast(List<ISession> sessions, int roomNumber, int onlineCount)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyChatRoom(roomNumber, onlineCount));
	}

	ReportPlayerResult SC_reportPlayerResult(Task<ReportPlayerResult> future)
	{
		return new ReportPlayerResult(future);
	}

	ReportPlayerResult SC_reportPlayerResult(int code)
	{
		return new ReportPlayerResult(code);
	}
}
