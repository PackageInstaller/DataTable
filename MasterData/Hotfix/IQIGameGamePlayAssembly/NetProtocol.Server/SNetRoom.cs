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

public interface SNetRoom : INetServerModule
{
	public class NotifyRoomInfo : MessageNotify
	{
		private RoomPOD roomPod;

		private RoomActionReason reason;

		public NotifyRoomInfo(RoomPOD roomPod, RoomActionReason reason)
		{
			this.roomPod = roomPod;
			this.reason = reason;
		}

		public override int GetMessageId()
		{
			return 2612;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2612;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_pod(roomPod);
			outputStream.Write_byte((sbyte)reason);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Room.SC_notifyRoomInfo { ");
			stringBuilder.Append("roomPod=");
			stringBuilder.Append(roomPod);
			stringBuilder.Append(", reason=");
			stringBuilder.Append(reason);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyRoomSimpleInfo : MessageNotify
	{
		private RoomPOD roomPod;

		private RoomActionReason reason;

		public NotifyRoomSimpleInfo(RoomPOD roomPod, RoomActionReason reason)
		{
			this.roomPod = roomPod;
			this.reason = reason;
		}

		public override int GetMessageId()
		{
			return 2613;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2613;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_pod(roomPod);
			outputStream.Write_byte((sbyte)reason);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Room.SC_notifyRoomSimpleInfo { ");
			stringBuilder.Append("roomPod=");
			stringBuilder.Append(roomPod);
			stringBuilder.Append(", reason=");
			stringBuilder.Append(reason);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyMatchState : MessageNotify
	{
		private MatchStatePOD matchStatePOD;

		private RoomMatchReason reason;

		public NotifyMatchState(MatchStatePOD matchStatePOD, RoomMatchReason reason)
		{
			this.matchStatePOD = matchStatePOD;
			this.reason = reason;
		}

		public override int GetMessageId()
		{
			return 2614;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2614;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_pod(matchStatePOD);
			outputStream.Write_byte((sbyte)reason);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Room.SC_notifyMatchState { ");
			stringBuilder.Append("matchStatePOD=");
			stringBuilder.Append(matchStatePOD);
			stringBuilder.Append(", reason=");
			stringBuilder.Append(reason);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class CreateRoomResult : MessageResult
	{
		private long roomId;

		public CreateRoomResult(Task<CreateRoomResult> future)
			: base(future)
		{
		}

		public CreateRoomResult(int code)
			: base(code)
		{
		}

		public new CreateRoomResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal CreateRoomResult(int code, long roomId)
		{
			base.code = code;
			this.roomId = roomId;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<CreateRoomResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 2615;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2615;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_long(roomId);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Room.SC_createRoomResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", roomId=");
			stringBuilder.Append(roomId);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class LeaveRoomResult : MessageResult
	{
		public LeaveRoomResult(Task<LeaveRoomResult> future)
			: base(future)
		{
		}

		public LeaveRoomResult(int code)
			: base(code)
		{
		}

		public new LeaveRoomResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<LeaveRoomResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 2616;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2616;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Room.SC_leaveRoomResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class JoinRoomResult : MessageResult
	{
		public JoinRoomResult(Task<JoinRoomResult> future)
			: base(future)
		{
		}

		public JoinRoomResult(int code)
			: base(code)
		{
		}

		public new JoinRoomResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<JoinRoomResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 2617;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2617;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Room.SC_joinRoomResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class RequestMatchResult : MessageResult
	{
		public RequestMatchResult(Task<RequestMatchResult> future)
			: base(future)
		{
		}

		public RequestMatchResult(int code)
			: base(code)
		{
		}

		public new RequestMatchResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<RequestMatchResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 2618;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2618;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Room.SC_requestMatchResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class CancelMatchResult : MessageResult
	{
		public CancelMatchResult(Task<CancelMatchResult> future)
			: base(future)
		{
		}

		public CancelMatchResult(int code)
			: base(code)
		{
		}

		public new CancelMatchResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<CancelMatchResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 2619;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2619;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Room.SC_cancelMatchResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	private class CreateRoomRequest : IReceiveMessage, IMessage
	{
		public void FromPackage(ReceivePackage package)
		{
			_ = package.InputStream;
		}

		public int GetMessageId()
		{
			return 2602;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Room.createRoom");
			return stringBuilder.ToString();
		}
	}

	private class LeaveRoomRequest : IReceiveMessage, IMessage
	{
		internal long roomId;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			roomId = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
		}

		public int GetMessageId()
		{
			return 2603;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Room.leaveRoom");
			stringBuilder.Append(", roomId=");
			stringBuilder.Append(roomId);
			return stringBuilder.ToString();
		}
	}

	private class JoinRoomRequest : IReceiveMessage, IMessage
	{
		internal long roomId;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			roomId = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
		}

		public int GetMessageId()
		{
			return 2604;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Room.joinRoom");
			stringBuilder.Append(", roomId=");
			stringBuilder.Append(roomId);
			return stringBuilder.ToString();
		}
	}

	private class RequestMatchRequest : IReceiveMessage, IMessage
	{
		internal MatchRequestPOD requestPod;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			requestPod = (inputStream.HasRemaining() ? inputStream.Read_pod(MatchRequestPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 2605;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Room.requestMatch");
			stringBuilder.Append(", requestPod=");
			stringBuilder.Append(requestPod);
			return stringBuilder.ToString();
		}
	}

	private class CancelMatchRequest : IReceiveMessage, IMessage
	{
		public void FromPackage(ReceivePackage package)
		{
			_ = package.InputStream;
		}

		public int GetMessageId()
		{
			return 2606;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Room.cancelMatch");
			return stringBuilder.ToString();
		}
	}

	private class ChangeLevelRequest : IReceiveMessage, IMessage
	{
		internal int levelCid;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			levelCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 2607;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Room.changeLevel");
			stringBuilder.Append(", levelCid=");
			stringBuilder.Append(levelCid);
			return stringBuilder.ToString();
		}
	}

	private class RequestEnterRequest : IReceiveMessage, IMessage
	{
		internal int levelCid;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			levelCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 2608;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Room.requestEnter");
			stringBuilder.Append(", levelCid=");
			stringBuilder.Append(levelCid);
			return stringBuilder.ToString();
		}
	}

	private class KickoutPlayerRequest : IReceiveMessage, IMessage
	{
		internal long targetPid;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			targetPid = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
		}

		public int GetMessageId()
		{
			return 2609;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Room.kickoutPlayer");
			stringBuilder.Append(", targetPid=");
			stringBuilder.Append(targetPid);
			return stringBuilder.ToString();
		}
	}

	private class CloseSeatRequest : IReceiveMessage, IMessage
	{
		internal int seatNum;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			seatNum = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 2610;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Room.closeSeat");
			stringBuilder.Append(", seatNum=");
			stringBuilder.Append(seatNum);
			return stringBuilder.ToString();
		}
	}

	private class OpenSeatRequest : IReceiveMessage, IMessage
	{
		internal int seatNum;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			seatNum = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 2611;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Room.openSeat");
			stringBuilder.Append(", seatNum=");
			stringBuilder.Append(seatNum);
			return stringBuilder.ToString();
		}
	}

	Dictionary<int, MessageHandler> INetServerModule.GetModuleFunction()
	{
		return new Dictionary<int, MessageHandler>
		{
			{
				2602,
				(ISession session, IReceiveMessage data) =>
				{
					_ = (CreateRoomRequest)data;
					return CS_createRoom(session);
				}
			},
			{
				2603,
				(ISession session, IReceiveMessage data) =>
				{
					LeaveRoomRequest leaveRoomRequest = (LeaveRoomRequest)data;
					return CS_leaveRoom(session, leaveRoomRequest.roomId);
				}
			},
			{
				2604,
				(ISession session, IReceiveMessage data) =>
				{
					JoinRoomRequest joinRoomRequest = (JoinRoomRequest)data;
					return CS_joinRoom(session, joinRoomRequest.roomId);
				}
			},
			{
				2605,
				(ISession session, IReceiveMessage data) =>
				{
					RequestMatchRequest requestMatchRequest = (RequestMatchRequest)data;
					return CS_requestMatch(session, requestMatchRequest.requestPod);
				}
			},
			{
				2606,
				(ISession session, IReceiveMessage data) =>
				{
					_ = (CancelMatchRequest)data;
					return CS_cancelMatch(session);
				}
			},
			{
				2607,
				(ISession session, IReceiveMessage data) =>
				{
					ChangeLevelRequest changeLevelRequest = (ChangeLevelRequest)data;
					CS_changeLevel(session, changeLevelRequest.levelCid);
					return VoidMessageResult.Instance;
				}
			},
			{
				2608,
				(ISession session, IReceiveMessage data) =>
				{
					RequestEnterRequest requestEnterRequest = (RequestEnterRequest)data;
					CS_requestEnter(session, requestEnterRequest.levelCid);
					return VoidMessageResult.Instance;
				}
			},
			{
				2609,
				(ISession session, IReceiveMessage data) =>
				{
					KickoutPlayerRequest kickoutPlayerRequest = (KickoutPlayerRequest)data;
					CS_kickoutPlayer(session, kickoutPlayerRequest.targetPid);
					return VoidMessageResult.Instance;
				}
			},
			{
				2610,
				(ISession session, IReceiveMessage data) =>
				{
					CloseSeatRequest closeSeatRequest = (CloseSeatRequest)data;
					CS_closeSeat(session, closeSeatRequest.seatNum);
					return VoidMessageResult.Instance;
				}
			},
			{
				2611,
				(ISession session, IReceiveMessage data) =>
				{
					OpenSeatRequest openSeatRequest = (OpenSeatRequest)data;
					CS_openSeat(session, openSeatRequest.seatNum);
					return VoidMessageResult.Instance;
				}
			}
		};
	}

	Dictionary<int, Func<IReceiveMessage>> INetServerModule.GetModuleRequest()
	{
		return new Dictionary<int, Func<IReceiveMessage>>
		{
			{
				2602,
				() => new CreateRoomRequest()
			},
			{
				2603,
				() => new LeaveRoomRequest()
			},
			{
				2604,
				() => new JoinRoomRequest()
			},
			{
				2605,
				() => new RequestMatchRequest()
			},
			{
				2606,
				() => new CancelMatchRequest()
			},
			{
				2607,
				() => new ChangeLevelRequest()
			},
			{
				2608,
				() => new RequestEnterRequest()
			},
			{
				2609,
				() => new KickoutPlayerRequest()
			},
			{
				2610,
				() => new CloseSeatRequest()
			},
			{
				2611,
				() => new OpenSeatRequest()
			}
		};
	}

	protected CreateRoomResult CS_createRoom(ISession session);

	protected LeaveRoomResult CS_leaveRoom(ISession session, long roomId);

	protected JoinRoomResult CS_joinRoom(ISession session, long roomId);

	protected RequestMatchResult CS_requestMatch(ISession session, MatchRequestPOD requestPod);

	protected CancelMatchResult CS_cancelMatch(ISession session);

	protected bool CS_changeLevel(ISession session, int levelCid);

	protected bool CS_requestEnter(ISession session, int levelCid);

	protected bool CS_kickoutPlayer(ISession session, long targetPid);

	protected bool CS_closeSeat(ISession session, int seatNum);

	protected bool CS_openSeat(ISession session, int seatNum);

	bool SC_notifyRoomInfo(ISession session, RoomPOD roomPod, RoomActionReason reason)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyRoomInfo(roomPod, reason));
	}

	void SC_notifyRoomInfo_Broadcast(List<ISession> sessions, RoomPOD roomPod, RoomActionReason reason)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyRoomInfo(roomPod, reason));
	}

	bool SC_notifyRoomSimpleInfo(ISession session, RoomPOD roomPod, RoomActionReason reason)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyRoomSimpleInfo(roomPod, reason));
	}

	void SC_notifyRoomSimpleInfo_Broadcast(List<ISession> sessions, RoomPOD roomPod, RoomActionReason reason)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyRoomSimpleInfo(roomPod, reason));
	}

	bool SC_notifyMatchState(ISession session, MatchStatePOD matchStatePOD, RoomMatchReason reason)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyMatchState(matchStatePOD, reason));
	}

	void SC_notifyMatchState_Broadcast(List<ISession> sessions, MatchStatePOD matchStatePOD, RoomMatchReason reason)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyMatchState(matchStatePOD, reason));
	}

	CreateRoomResult SC_createRoomResult(Task<CreateRoomResult> future)
	{
		return new CreateRoomResult(future);
	}

	CreateRoomResult SC_createRoomResult(int code, long roomId)
	{
		return new CreateRoomResult(code, roomId);
	}

	CreateRoomResult SC_createRoomResult(int code)
	{
		return new CreateRoomResult(code);
	}

	LeaveRoomResult SC_leaveRoomResult(Task<LeaveRoomResult> future)
	{
		return new LeaveRoomResult(future);
	}

	LeaveRoomResult SC_leaveRoomResult(int code)
	{
		return new LeaveRoomResult(code);
	}

	JoinRoomResult SC_joinRoomResult(Task<JoinRoomResult> future)
	{
		return new JoinRoomResult(future);
	}

	JoinRoomResult SC_joinRoomResult(int code)
	{
		return new JoinRoomResult(code);
	}

	RequestMatchResult SC_requestMatchResult(Task<RequestMatchResult> future)
	{
		return new RequestMatchResult(future);
	}

	RequestMatchResult SC_requestMatchResult(int code)
	{
		return new RequestMatchResult(code);
	}

	CancelMatchResult SC_cancelMatchResult(Task<CancelMatchResult> future)
	{
		return new CancelMatchResult(future);
	}

	CancelMatchResult SC_cancelMatchResult(int code)
	{
		return new CancelMatchResult(code);
	}
}
