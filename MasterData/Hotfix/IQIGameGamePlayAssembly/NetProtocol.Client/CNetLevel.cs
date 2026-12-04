using System.Collections.Generic;
using System.Text;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Client;

public interface CNetLevel : INetClientModule
{
	public struct RequestEnterResultData : IReceiveMessage, IMessage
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
			return 3107;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Level.requestEnterResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct LocalNotifyCreateLevelData : IReceiveMessage, IMessage
	{
		public LogicPlayerPOD playerPOD;

		public CreateLevelPOD createLevelPOD;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			playerPOD = (inputStream.HasRemaining() ? inputStream.Read_pod(LogicPlayerPOD.DynamicFactory) : null);
			createLevelPOD = (inputStream.HasRemaining() ? inputStream.Read_pod(CreateLevelPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 3108;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Level.localNotifyCreateLevel");
			stringBuilder.Append(", playerPOD=");
			stringBuilder.Append(playerPOD);
			stringBuilder.Append(", createLevelPOD=");
			stringBuilder.Append(createLevelPOD);
			return stringBuilder.ToString();
		}
	}

	public struct LocalNotifyShutdownLevelData : IReceiveMessage, IMessage
	{
		public long levelId;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			levelId = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
		}

		public int GetMessageId()
		{
			return 3109;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Level.localNotifyShutdownLevel");
			stringBuilder.Append(", levelId=");
			stringBuilder.Append(levelId);
			return stringBuilder.ToString();
		}
	}

	public struct LocalS2CNotifyDataSyncEventData : IReceiveMessage, IMessage
	{
		public DataSyncEventPOD eventPOD;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			eventPOD = (inputStream.HasRemaining() ? inputStream.Read_pod(DataSyncEventPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 3110;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Level.localS2CNotifyDataSyncEvent");
			stringBuilder.Append(", eventPOD=");
			stringBuilder.Append(eventPOD);
			return stringBuilder.ToString();
		}
	}

	public struct GetLevelSaveDataResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public GetLevelSavePOD saveData;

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
			saveData = (inputStream.HasRemaining() ? inputStream.Read_pod(GetLevelSavePOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 3112;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Level.getLevelSaveDataResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", saveData=");
			stringBuilder.Append(saveData);
			return stringBuilder.ToString();
		}
	}

	ISession GetSession();

	Dictionary<int, Package2MessageWrapper> INetClientModule.GetModuleFunction()
	{
		MessageWrapper.MessageFunction requestEnterResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<RequestEnterResultData> messageWrapper = (MessageWrapper<RequestEnterResultData>)wrapper;
			SC_requestEnterResult(session, ref messageWrapper.message);
			MessageWrapperPool<RequestEnterResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction localNotifyCreateLevel_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<LocalNotifyCreateLevelData> messageWrapper = (MessageWrapper<LocalNotifyCreateLevelData>)wrapper;
			SC_localNotifyCreateLevel(session, messageWrapper.message.playerPOD, messageWrapper.message.createLevelPOD);
			MessageWrapperPool<LocalNotifyCreateLevelData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction localNotifyShutdownLevel_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<LocalNotifyShutdownLevelData> messageWrapper = (MessageWrapper<LocalNotifyShutdownLevelData>)wrapper;
			SC_localNotifyShutdownLevel(session, messageWrapper.message.levelId);
			MessageWrapperPool<LocalNotifyShutdownLevelData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction localS2CNotifyDataSyncEvent_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<LocalS2CNotifyDataSyncEventData> messageWrapper = (MessageWrapper<LocalS2CNotifyDataSyncEventData>)wrapper;
			SC_localS2CNotifyDataSyncEvent(session, messageWrapper.message.eventPOD);
			MessageWrapperPool<LocalS2CNotifyDataSyncEventData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction getLevelSaveDataResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<GetLevelSaveDataResultData> messageWrapper = (MessageWrapper<GetLevelSaveDataResultData>)wrapper;
			SC_getLevelSaveDataResult(session, ref messageWrapper.message);
			MessageWrapperPool<GetLevelSaveDataResultData>.Put(messageWrapper);
		};
		return new Dictionary<int, Package2MessageWrapper>
		{
			{
				3107,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<RequestEnterResultData> messageWrapper = MessageWrapperPool<RequestEnterResultData>.Get();
					messageWrapper.Init(session, requestEnterResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				3108,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<LocalNotifyCreateLevelData> messageWrapper = MessageWrapperPool<LocalNotifyCreateLevelData>.Get();
					messageWrapper.Init(session, localNotifyCreateLevel_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				3109,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<LocalNotifyShutdownLevelData> messageWrapper = MessageWrapperPool<LocalNotifyShutdownLevelData>.Get();
					messageWrapper.Init(session, localNotifyShutdownLevel_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				3110,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<LocalS2CNotifyDataSyncEventData> messageWrapper = MessageWrapperPool<LocalS2CNotifyDataSyncEventData>.Get();
					messageWrapper.Init(session, localS2CNotifyDataSyncEvent_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				3112,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<GetLevelSaveDataResultData> messageWrapper = MessageWrapperPool<GetLevelSaveDataResultData>.Get();
					messageWrapper.Init(session, getLevelSaveDataResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			}
		};
	}

	void SC_requestEnterResult(ISession session, ref RequestEnterResultData message)
	{
		_SC_requestEnterResult(session, ref message);
	}

	void _SC_requestEnterResult(ISession session, ref RequestEnterResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(3107, message.code);
		Singleton<MsgAsyncAwaiter<RequestEnterResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	protected void SC_localNotifyCreateLevel(ISession session, LogicPlayerPOD playerPOD, CreateLevelPOD createLevelPOD);

	protected void SC_localNotifyShutdownLevel(ISession session, long levelId);

	protected void SC_localS2CNotifyDataSyncEvent(ISession session, DataSyncEventPOD eventPOD);

	void SC_getLevelSaveDataResult(ISession session, ref GetLevelSaveDataResultData message)
	{
		_SC_getLevelSaveDataResult(session, ref message);
	}

	void _SC_getLevelSaveDataResult(ISession session, ref GetLevelSaveDataResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(3112, message.code);
		Singleton<MsgAsyncAwaiter<GetLevelSaveDataResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	UniTask<RequestEnterResultData> CS_requestEnter(RequestEnterLevelPOD requestPOD)
	{
		return _CS_requestEnter(requestPOD);
	}

	UniTask<RequestEnterResultData> _CS_requestEnter(RequestEnterLevelPOD requestPOD)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<RequestEnterResultData>(default);
		}
		UniTask<RequestEnterResultData> result = Singleton<MsgAsyncAwaiter<RequestEnterResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_requestEnter(requestPOD));
			NetProtocolHelper.beginCallRequest?.Invoke(3107);
		}
		return result;
	}

	static SendPackage Pack_for_requestEnter(RequestEnterLevelPOD requestPOD)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 3102;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_pod(requestPOD);
		return sendPackage;
	}

	bool CS_localRequestSave(RequestSaveLevelPOD requestSaveLevelPOD)
	{
		return _CS_localRequestSave(requestSaveLevelPOD);
	}

	bool _CS_localRequestSave(RequestSaveLevelPOD requestSaveLevelPOD)
	{
		return GetSession()?.SendPack(Pack_for_localRequestSave(requestSaveLevelPOD)) ?? false;
	}

	static SendPackage Pack_for_localRequestSave(RequestSaveLevelPOD requestSaveLevelPOD)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 3103;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_pod(requestSaveLevelPOD);
		return sendPackage;
	}

	bool CS_localNotifyEnterLevel(long levelId)
	{
		return _CS_localNotifyEnterLevel(levelId);
	}

	bool _CS_localNotifyEnterLevel(long levelId)
	{
		return GetSession()?.SendPack(Pack_for_localNotifyEnterLevel(levelId)) ?? false;
	}

	static SendPackage Pack_for_localNotifyEnterLevel(long levelId)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 3104;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_long(levelId);
		return sendPackage;
	}

	bool CS_localNotifyExitLevel(long levelId)
	{
		return _CS_localNotifyExitLevel(levelId);
	}

	bool _CS_localNotifyExitLevel(long levelId)
	{
		return GetSession()?.SendPack(Pack_for_localNotifyExitLevel(levelId)) ?? false;
	}

	static SendPackage Pack_for_localNotifyExitLevel(long levelId)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 3105;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_long(levelId);
		return sendPackage;
	}

	bool CS_localC2SNotifyDataSyncEvent(DataSyncEventPOD eventPOD)
	{
		return _CS_localC2SNotifyDataSyncEvent(eventPOD);
	}

	bool _CS_localC2SNotifyDataSyncEvent(DataSyncEventPOD eventPOD)
	{
		return GetSession()?.SendPack(Pack_for_localC2SNotifyDataSyncEvent(eventPOD)) ?? false;
	}

	static SendPackage Pack_for_localC2SNotifyDataSyncEvent(DataSyncEventPOD eventPOD)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 3106;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_pod(eventPOD);
		return sendPackage;
	}

	UniTask<GetLevelSaveDataResultData> CS_getLevelSaveData(int levelCid)
	{
		return _CS_getLevelSaveData(levelCid);
	}

	UniTask<GetLevelSaveDataResultData> _CS_getLevelSaveData(int levelCid)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<GetLevelSaveDataResultData>(default);
		}
		UniTask<GetLevelSaveDataResultData> result = Singleton<MsgAsyncAwaiter<GetLevelSaveDataResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_getLevelSaveData(levelCid));
			NetProtocolHelper.beginCallRequest?.Invoke(3112);
		}
		return result;
	}

	static SendPackage Pack_for_getLevelSaveData(int levelCid)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 3111;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(levelCid);
		return sendPackage;
	}
}
