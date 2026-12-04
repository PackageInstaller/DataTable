using System.Collections.Generic;
using System.Text;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.Enum;
using NetProtocol.POD;

namespace NetProtocol.Client;

public interface CNetRoom : INetClientModule
{
	public struct NotifyRoomInfoData : IReceiveMessage, IMessage
	{
		public RoomPOD roomPod;

		public RoomActionReason reason;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			roomPod = (inputStream.HasRemaining() ? inputStream.Read_pod(RoomPOD.DynamicFactory) : null);
			reason = (RoomActionReason)(inputStream.HasRemaining() ? inputStream.Read_byte() : 0);
		}

		public int GetMessageId()
		{
			return 2612;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Room.notifyRoomInfo");
			stringBuilder.Append(", roomPod=");
			stringBuilder.Append(roomPod);
			stringBuilder.Append(", reason=");
			stringBuilder.Append(reason);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyRoomSimpleInfoData : IReceiveMessage, IMessage
	{
		public RoomPOD roomPod;

		public RoomActionReason reason;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			roomPod = (inputStream.HasRemaining() ? inputStream.Read_pod(RoomPOD.DynamicFactory) : null);
			reason = (RoomActionReason)(inputStream.HasRemaining() ? inputStream.Read_byte() : 0);
		}

		public int GetMessageId()
		{
			return 2613;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Room.notifyRoomSimpleInfo");
			stringBuilder.Append(", roomPod=");
			stringBuilder.Append(roomPod);
			stringBuilder.Append(", reason=");
			stringBuilder.Append(reason);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyMatchStateData : IReceiveMessage, IMessage
	{
		public MatchStatePOD matchStatePOD;

		public RoomMatchReason reason;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			matchStatePOD = (inputStream.HasRemaining() ? inputStream.Read_pod(MatchStatePOD.DynamicFactory) : null);
			reason = (RoomMatchReason)(inputStream.HasRemaining() ? inputStream.Read_byte() : 0);
		}

		public int GetMessageId()
		{
			return 2614;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Room.notifyMatchState");
			stringBuilder.Append(", matchStatePOD=");
			stringBuilder.Append(matchStatePOD);
			stringBuilder.Append(", reason=");
			stringBuilder.Append(reason);
			return stringBuilder.ToString();
		}
	}

	public struct CreateRoomResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public long roomId;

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
			roomId = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
		}

		public int GetMessageId()
		{
			return 2615;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Room.createRoomResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", roomId=");
			stringBuilder.Append(roomId);
			return stringBuilder.ToString();
		}
	}

	public struct LeaveRoomResultData : IReceiveMessage, IMessage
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
			return 2616;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Room.leaveRoomResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct JoinRoomResultData : IReceiveMessage, IMessage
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
			return 2617;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Room.joinRoomResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct RequestMatchResultData : IReceiveMessage, IMessage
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
			return 2618;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Room.requestMatchResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct CancelMatchResultData : IReceiveMessage, IMessage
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
			return 2619;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Room.cancelMatchResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	ISession GetSession();

	Dictionary<int, Package2MessageWrapper> INetClientModule.GetModuleFunction()
	{
		MessageWrapper.MessageFunction notifyRoomInfo_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyRoomInfoData> messageWrapper = (MessageWrapper<NotifyRoomInfoData>)wrapper;
			SC_notifyRoomInfo(session, messageWrapper.message.roomPod, messageWrapper.message.reason);
			MessageWrapperPool<NotifyRoomInfoData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyRoomSimpleInfo_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyRoomSimpleInfoData> messageWrapper = (MessageWrapper<NotifyRoomSimpleInfoData>)wrapper;
			SC_notifyRoomSimpleInfo(session, messageWrapper.message.roomPod, messageWrapper.message.reason);
			MessageWrapperPool<NotifyRoomSimpleInfoData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyMatchState_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyMatchStateData> messageWrapper = (MessageWrapper<NotifyMatchStateData>)wrapper;
			SC_notifyMatchState(session, messageWrapper.message.matchStatePOD, messageWrapper.message.reason);
			MessageWrapperPool<NotifyMatchStateData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction createRoomResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<CreateRoomResultData> messageWrapper = (MessageWrapper<CreateRoomResultData>)wrapper;
			SC_createRoomResult(session, ref messageWrapper.message);
			MessageWrapperPool<CreateRoomResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction leaveRoomResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<LeaveRoomResultData> messageWrapper = (MessageWrapper<LeaveRoomResultData>)wrapper;
			SC_leaveRoomResult(session, ref messageWrapper.message);
			MessageWrapperPool<LeaveRoomResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction joinRoomResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<JoinRoomResultData> messageWrapper = (MessageWrapper<JoinRoomResultData>)wrapper;
			SC_joinRoomResult(session, ref messageWrapper.message);
			MessageWrapperPool<JoinRoomResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction requestMatchResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<RequestMatchResultData> messageWrapper = (MessageWrapper<RequestMatchResultData>)wrapper;
			SC_requestMatchResult(session, ref messageWrapper.message);
			MessageWrapperPool<RequestMatchResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction cancelMatchResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<CancelMatchResultData> messageWrapper = (MessageWrapper<CancelMatchResultData>)wrapper;
			SC_cancelMatchResult(session, ref messageWrapper.message);
			MessageWrapperPool<CancelMatchResultData>.Put(messageWrapper);
		};
		return new Dictionary<int, Package2MessageWrapper>
		{
			{
				2612,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyRoomInfoData> messageWrapper = MessageWrapperPool<NotifyRoomInfoData>.Get();
					messageWrapper.Init(session, notifyRoomInfo_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2613,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyRoomSimpleInfoData> messageWrapper = MessageWrapperPool<NotifyRoomSimpleInfoData>.Get();
					messageWrapper.Init(session, notifyRoomSimpleInfo_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2614,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyMatchStateData> messageWrapper = MessageWrapperPool<NotifyMatchStateData>.Get();
					messageWrapper.Init(session, notifyMatchState_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2615,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<CreateRoomResultData> messageWrapper = MessageWrapperPool<CreateRoomResultData>.Get();
					messageWrapper.Init(session, createRoomResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2616,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<LeaveRoomResultData> messageWrapper = MessageWrapperPool<LeaveRoomResultData>.Get();
					messageWrapper.Init(session, leaveRoomResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2617,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<JoinRoomResultData> messageWrapper = MessageWrapperPool<JoinRoomResultData>.Get();
					messageWrapper.Init(session, joinRoomResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2618,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<RequestMatchResultData> messageWrapper = MessageWrapperPool<RequestMatchResultData>.Get();
					messageWrapper.Init(session, requestMatchResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2619,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<CancelMatchResultData> messageWrapper = MessageWrapperPool<CancelMatchResultData>.Get();
					messageWrapper.Init(session, cancelMatchResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			}
		};
	}

	protected void SC_notifyRoomInfo(ISession session, RoomPOD roomPod, RoomActionReason reason);

	protected void SC_notifyRoomSimpleInfo(ISession session, RoomPOD roomPod, RoomActionReason reason);

	protected void SC_notifyMatchState(ISession session, MatchStatePOD matchStatePOD, RoomMatchReason reason);

	void SC_createRoomResult(ISession session, ref CreateRoomResultData message)
	{
		_SC_createRoomResult(session, ref message);
	}

	void _SC_createRoomResult(ISession session, ref CreateRoomResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(2615, message.code);
		Singleton<MsgAsyncAwaiter<CreateRoomResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_leaveRoomResult(ISession session, ref LeaveRoomResultData message)
	{
		_SC_leaveRoomResult(session, ref message);
	}

	void _SC_leaveRoomResult(ISession session, ref LeaveRoomResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(2616, message.code);
		Singleton<MsgAsyncAwaiter<LeaveRoomResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_joinRoomResult(ISession session, ref JoinRoomResultData message)
	{
		_SC_joinRoomResult(session, ref message);
	}

	void _SC_joinRoomResult(ISession session, ref JoinRoomResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(2617, message.code);
		Singleton<MsgAsyncAwaiter<JoinRoomResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_requestMatchResult(ISession session, ref RequestMatchResultData message)
	{
		_SC_requestMatchResult(session, ref message);
	}

	void _SC_requestMatchResult(ISession session, ref RequestMatchResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(2618, message.code);
		Singleton<MsgAsyncAwaiter<RequestMatchResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_cancelMatchResult(ISession session, ref CancelMatchResultData message)
	{
		_SC_cancelMatchResult(session, ref message);
	}

	void _SC_cancelMatchResult(ISession session, ref CancelMatchResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(2619, message.code);
		Singleton<MsgAsyncAwaiter<CancelMatchResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	UniTask<CreateRoomResultData> CS_createRoom()
	{
		return _CS_createRoom();
	}

	UniTask<CreateRoomResultData> _CS_createRoom()
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<CreateRoomResultData>(default);
		}
		UniTask<CreateRoomResultData> result = Singleton<MsgAsyncAwaiter<CreateRoomResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_createRoom());
			NetProtocolHelper.beginCallRequest?.Invoke(2615);
		}
		return result;
	}

	static SendPackage Pack_for_createRoom()
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2602;
		sendPackage.StartWrite();
		return sendPackage;
	}

	UniTask<LeaveRoomResultData> CS_leaveRoom(long roomId)
	{
		return _CS_leaveRoom(roomId);
	}

	UniTask<LeaveRoomResultData> _CS_leaveRoom(long roomId)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<LeaveRoomResultData>(default);
		}
		UniTask<LeaveRoomResultData> result = Singleton<MsgAsyncAwaiter<LeaveRoomResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_leaveRoom(roomId));
			NetProtocolHelper.beginCallRequest?.Invoke(2616);
		}
		return result;
	}

	static SendPackage Pack_for_leaveRoom(long roomId)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2603;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_long(roomId);
		return sendPackage;
	}

	UniTask<JoinRoomResultData> CS_joinRoom(long roomId)
	{
		return _CS_joinRoom(roomId);
	}

	UniTask<JoinRoomResultData> _CS_joinRoom(long roomId)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<JoinRoomResultData>(default);
		}
		UniTask<JoinRoomResultData> result = Singleton<MsgAsyncAwaiter<JoinRoomResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_joinRoom(roomId));
			NetProtocolHelper.beginCallRequest?.Invoke(2617);
		}
		return result;
	}

	static SendPackage Pack_for_joinRoom(long roomId)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2604;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_long(roomId);
		return sendPackage;
	}

	UniTask<RequestMatchResultData> CS_requestMatch(MatchRequestPOD requestPod)
	{
		return _CS_requestMatch(requestPod);
	}

	UniTask<RequestMatchResultData> _CS_requestMatch(MatchRequestPOD requestPod)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<RequestMatchResultData>(default);
		}
		UniTask<RequestMatchResultData> result = Singleton<MsgAsyncAwaiter<RequestMatchResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_requestMatch(requestPod));
			NetProtocolHelper.beginCallRequest?.Invoke(2618);
		}
		return result;
	}

	static SendPackage Pack_for_requestMatch(MatchRequestPOD requestPod)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2605;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_pod(requestPod);
		return sendPackage;
	}

	UniTask<CancelMatchResultData> CS_cancelMatch()
	{
		return _CS_cancelMatch();
	}

	UniTask<CancelMatchResultData> _CS_cancelMatch()
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<CancelMatchResultData>(default);
		}
		UniTask<CancelMatchResultData> result = Singleton<MsgAsyncAwaiter<CancelMatchResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_cancelMatch());
			NetProtocolHelper.beginCallRequest?.Invoke(2619);
		}
		return result;
	}

	static SendPackage Pack_for_cancelMatch()
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2606;
		sendPackage.StartWrite();
		return sendPackage;
	}

	bool CS_changeLevel(int levelCid)
	{
		return _CS_changeLevel(levelCid);
	}

	bool _CS_changeLevel(int levelCid)
	{
		return GetSession()?.SendPack(Pack_for_changeLevel(levelCid)) ?? false;
	}

	static SendPackage Pack_for_changeLevel(int levelCid)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2607;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(levelCid);
		return sendPackage;
	}

	bool CS_requestEnter(int levelCid)
	{
		return _CS_requestEnter(levelCid);
	}

	bool _CS_requestEnter(int levelCid)
	{
		return GetSession()?.SendPack(Pack_for_requestEnter(levelCid)) ?? false;
	}

	static SendPackage Pack_for_requestEnter(int levelCid)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2608;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(levelCid);
		return sendPackage;
	}

	bool CS_kickoutPlayer(long targetPid)
	{
		return _CS_kickoutPlayer(targetPid);
	}

	bool _CS_kickoutPlayer(long targetPid)
	{
		return GetSession()?.SendPack(Pack_for_kickoutPlayer(targetPid)) ?? false;
	}

	static SendPackage Pack_for_kickoutPlayer(long targetPid)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2609;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_long(targetPid);
		return sendPackage;
	}

	bool CS_closeSeat(int seatNum)
	{
		return _CS_closeSeat(seatNum);
	}

	bool _CS_closeSeat(int seatNum)
	{
		return GetSession()?.SendPack(Pack_for_closeSeat(seatNum)) ?? false;
	}

	static SendPackage Pack_for_closeSeat(int seatNum)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2610;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(seatNum);
		return sendPackage;
	}

	bool CS_openSeat(int seatNum)
	{
		return _CS_openSeat(seatNum);
	}

	bool _CS_openSeat(int seatNum)
	{
		return GetSession()?.SendPack(Pack_for_openSeat(seatNum)) ?? false;
	}

	static SendPackage Pack_for_openSeat(int seatNum)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2611;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(seatNum);
		return sendPackage;
	}
}
