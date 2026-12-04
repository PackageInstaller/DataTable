using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Server;

public interface SNetLevel : INetServerModule
{
	public class RequestEnterResult : MessageResult
	{
		public RequestEnterResult(Task<RequestEnterResult> future)
			: base(future)
		{
		}

		public RequestEnterResult(int code)
			: base(code)
		{
		}

		public new RequestEnterResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<RequestEnterResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 3107;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 3107;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Level.SC_requestEnterResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class LocalNotifyCreateLevel : MessageNotify
	{
		private LogicPlayerPOD playerPOD;

		private CreateLevelPOD createLevelPOD;

		public LocalNotifyCreateLevel(LogicPlayerPOD playerPOD, CreateLevelPOD createLevelPOD)
		{
			this.playerPOD = playerPOD;
			this.createLevelPOD = createLevelPOD;
		}

		public override int GetMessageId()
		{
			return 3108;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 3108;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_pod(playerPOD);
			outputStream.Write_pod(createLevelPOD);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Level.SC_localNotifyCreateLevel { ");
			stringBuilder.Append("playerPOD=");
			stringBuilder.Append(playerPOD);
			stringBuilder.Append(", createLevelPOD=");
			stringBuilder.Append(createLevelPOD);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class LocalNotifyShutdownLevel : MessageNotify
	{
		private long levelId;

		public LocalNotifyShutdownLevel(long levelId)
		{
			this.levelId = levelId;
		}

		public override int GetMessageId()
		{
			return 3109;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 3109;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_long(levelId);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Level.SC_localNotifyShutdownLevel { ");
			stringBuilder.Append("levelId=");
			stringBuilder.Append(levelId);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class LocalS2CNotifyDataSyncEvent : MessageNotify
	{
		private DataSyncEventPOD eventPOD;

		public LocalS2CNotifyDataSyncEvent(DataSyncEventPOD eventPOD)
		{
			this.eventPOD = eventPOD;
		}

		public override int GetMessageId()
		{
			return 3110;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 3110;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_pod(eventPOD);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Level.SC_localS2CNotifyDataSyncEvent { ");
			stringBuilder.Append("eventPOD=");
			stringBuilder.Append(eventPOD);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class GetLevelSaveDataResult : MessageResult
	{
		private GetLevelSavePOD saveData;

		public GetLevelSaveDataResult(Task<GetLevelSaveDataResult> future)
			: base(future)
		{
		}

		public GetLevelSaveDataResult(int code)
			: base(code)
		{
		}

		public new GetLevelSaveDataResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal GetLevelSaveDataResult(int code, GetLevelSavePOD saveData)
		{
			base.code = code;
			this.saveData = saveData;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<GetLevelSaveDataResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 3112;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 3112;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_pod(saveData);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Level.SC_getLevelSaveDataResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", saveData=");
			stringBuilder.Append(saveData);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	private class RequestEnterRequest : IReceiveMessage, IMessage
	{
		internal RequestEnterLevelPOD requestPOD;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			requestPOD = (inputStream.HasRemaining() ? inputStream.Read_pod(RequestEnterLevelPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 3102;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Level.requestEnter");
			stringBuilder.Append(", requestPOD=");
			stringBuilder.Append(requestPOD);
			return stringBuilder.ToString();
		}
	}

	private class LocalRequestSaveRequest : IReceiveMessage, IMessage
	{
		internal RequestSaveLevelPOD requestSaveLevelPOD;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			requestSaveLevelPOD = (inputStream.HasRemaining() ? inputStream.Read_pod(RequestSaveLevelPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 3103;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Level.localRequestSave");
			stringBuilder.Append(", requestSaveLevelPOD=");
			stringBuilder.Append(requestSaveLevelPOD);
			return stringBuilder.ToString();
		}
	}

	private class LocalNotifyEnterLevelRequest : IReceiveMessage, IMessage
	{
		internal long levelId;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			levelId = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
		}

		public int GetMessageId()
		{
			return 3104;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Level.localNotifyEnterLevel");
			stringBuilder.Append(", levelId=");
			stringBuilder.Append(levelId);
			return stringBuilder.ToString();
		}
	}

	private class LocalNotifyExitLevelRequest : IReceiveMessage, IMessage
	{
		internal long levelId;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			levelId = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
		}

		public int GetMessageId()
		{
			return 3105;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Level.localNotifyExitLevel");
			stringBuilder.Append(", levelId=");
			stringBuilder.Append(levelId);
			return stringBuilder.ToString();
		}
	}

	private class LocalC2SNotifyDataSyncEventRequest : IReceiveMessage, IMessage
	{
		internal DataSyncEventPOD eventPOD;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			eventPOD = (inputStream.HasRemaining() ? inputStream.Read_pod(DataSyncEventPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 3106;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Level.localC2SNotifyDataSyncEvent");
			stringBuilder.Append(", eventPOD=");
			stringBuilder.Append(eventPOD);
			return stringBuilder.ToString();
		}
	}

	private class GetLevelSaveDataRequest : IReceiveMessage, IMessage
	{
		internal int levelCid;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			levelCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 3111;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Level.getLevelSaveData");
			stringBuilder.Append(", levelCid=");
			stringBuilder.Append(levelCid);
			return stringBuilder.ToString();
		}
	}

	Dictionary<int, MessageHandler> INetServerModule.GetModuleFunction()
	{
		return new Dictionary<int, MessageHandler>
		{
			{
				3102,
				(ISession session, IReceiveMessage data) =>
				{
					RequestEnterRequest requestEnterRequest = (RequestEnterRequest)data;
					return CS_requestEnter(session, requestEnterRequest.requestPOD);
				}
			},
			{
				3103,
				(ISession session, IReceiveMessage data) =>
				{
					LocalRequestSaveRequest localRequestSaveRequest = (LocalRequestSaveRequest)data;
					CS_localRequestSave(session, localRequestSaveRequest.requestSaveLevelPOD);
					return VoidMessageResult.Instance;
				}
			},
			{
				3104,
				(ISession session, IReceiveMessage data) =>
				{
					LocalNotifyEnterLevelRequest localNotifyEnterLevelRequest = (LocalNotifyEnterLevelRequest)data;
					CS_localNotifyEnterLevel(session, localNotifyEnterLevelRequest.levelId);
					return VoidMessageResult.Instance;
				}
			},
			{
				3105,
				(ISession session, IReceiveMessage data) =>
				{
					LocalNotifyExitLevelRequest localNotifyExitLevelRequest = (LocalNotifyExitLevelRequest)data;
					CS_localNotifyExitLevel(session, localNotifyExitLevelRequest.levelId);
					return VoidMessageResult.Instance;
				}
			},
			{
				3106,
				(ISession session, IReceiveMessage data) =>
				{
					LocalC2SNotifyDataSyncEventRequest localC2SNotifyDataSyncEventRequest = (LocalC2SNotifyDataSyncEventRequest)data;
					CS_localC2SNotifyDataSyncEvent(session, localC2SNotifyDataSyncEventRequest.eventPOD);
					return VoidMessageResult.Instance;
				}
			},
			{
				3111,
				(ISession session, IReceiveMessage data) =>
				{
					GetLevelSaveDataRequest getLevelSaveDataRequest = (GetLevelSaveDataRequest)data;
					return CS_getLevelSaveData(session, getLevelSaveDataRequest.levelCid);
				}
			}
		};
	}

	Dictionary<int, Func<IReceiveMessage>> INetServerModule.GetModuleRequest()
	{
		return new Dictionary<int, Func<IReceiveMessage>>
		{
			{
				3102,
				() => new RequestEnterRequest()
			},
			{
				3103,
				() => new LocalRequestSaveRequest()
			},
			{
				3104,
				() => new LocalNotifyEnterLevelRequest()
			},
			{
				3105,
				() => new LocalNotifyExitLevelRequest()
			},
			{
				3106,
				() => new LocalC2SNotifyDataSyncEventRequest()
			},
			{
				3111,
				() => new GetLevelSaveDataRequest()
			}
		};
	}

	protected RequestEnterResult CS_requestEnter(ISession session, RequestEnterLevelPOD requestPOD);

	protected bool CS_localRequestSave(ISession session, RequestSaveLevelPOD requestSaveLevelPOD);

	protected bool CS_localNotifyEnterLevel(ISession session, long levelId);

	protected bool CS_localNotifyExitLevel(ISession session, long levelId);

	protected bool CS_localC2SNotifyDataSyncEvent(ISession session, DataSyncEventPOD eventPOD);

	protected GetLevelSaveDataResult CS_getLevelSaveData(ISession session, int levelCid);

	RequestEnterResult SC_requestEnterResult(Task<RequestEnterResult> future)
	{
		return new RequestEnterResult(future);
	}

	RequestEnterResult SC_requestEnterResult(int code)
	{
		return new RequestEnterResult(code);
	}

	bool SC_localNotifyCreateLevel(ISession session, LogicPlayerPOD playerPOD, CreateLevelPOD createLevelPOD)
	{
		return NetProtocolHelper.SendMessage(session, new LocalNotifyCreateLevel(playerPOD, createLevelPOD));
	}

	void SC_localNotifyCreateLevel_Broadcast(List<ISession> sessions, LogicPlayerPOD playerPOD, CreateLevelPOD createLevelPOD)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new LocalNotifyCreateLevel(playerPOD, createLevelPOD));
	}

	bool SC_localNotifyShutdownLevel(ISession session, long levelId)
	{
		return NetProtocolHelper.SendMessage(session, new LocalNotifyShutdownLevel(levelId));
	}

	void SC_localNotifyShutdownLevel_Broadcast(List<ISession> sessions, long levelId)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new LocalNotifyShutdownLevel(levelId));
	}

	bool SC_localS2CNotifyDataSyncEvent(ISession session, DataSyncEventPOD eventPOD)
	{
		return NetProtocolHelper.SendMessage(session, new LocalS2CNotifyDataSyncEvent(eventPOD));
	}

	void SC_localS2CNotifyDataSyncEvent_Broadcast(List<ISession> sessions, DataSyncEventPOD eventPOD)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new LocalS2CNotifyDataSyncEvent(eventPOD));
	}

	GetLevelSaveDataResult SC_getLevelSaveDataResult(Task<GetLevelSaveDataResult> future)
	{
		return new GetLevelSaveDataResult(future);
	}

	GetLevelSaveDataResult SC_getLevelSaveDataResult(int code, GetLevelSavePOD saveData)
	{
		return new GetLevelSaveDataResult(code, saveData);
	}

	GetLevelSaveDataResult SC_getLevelSaveDataResult(int code)
	{
		return new GetLevelSaveDataResult(code);
	}
}
