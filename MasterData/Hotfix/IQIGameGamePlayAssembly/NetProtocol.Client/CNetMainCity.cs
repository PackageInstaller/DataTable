using System.Collections.Generic;
using System.Text;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Client;

public interface CNetMainCity : INetClientModule
{
	public struct NotifyWeatherData : IReceiveMessage, IMessage
	{
		public int weatherCid;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			weatherCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 2103;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("MainCity.notifyWeather");
			stringBuilder.Append(", weatherCid=");
			stringBuilder.Append(weatherCid);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyNpcUpdateData : IReceiveMessage, IMessage
	{
		public int regionCid;

		public MainCityNpcPOD npcData;

		public int excutionId;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			regionCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			npcData = (inputStream.HasRemaining() ? inputStream.Read_pod(MainCityNpcPOD.DynamicFactory) : null);
			excutionId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 2105;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("MainCity.notifyNpcUpdate");
			stringBuilder.Append(", regionCid=");
			stringBuilder.Append(regionCid);
			stringBuilder.Append(", npcData=");
			stringBuilder.Append(npcData);
			stringBuilder.Append(", excutionId=");
			stringBuilder.Append(excutionId);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyNpcDropData : IReceiveMessage, IMessage
	{
		public int regionCid;

		public int npcId;

		public List<ItemShowPOD> awards;

		public int excutionId;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			regionCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			npcId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			awards = (inputStream.HasRemaining() ? inputStream.Read_list_pod(ItemShowPOD.DynamicFactory) : null);
			excutionId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 2106;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("MainCity.notifyNpcDrop");
			stringBuilder.Append(", regionCid=");
			stringBuilder.Append(regionCid);
			stringBuilder.Append(", npcId=");
			stringBuilder.Append(npcId);
			stringBuilder.Append(", awards=");
			stringBuilder.Append(ListExtensions.ToString(awards));
			stringBuilder.Append(", excutionId=");
			stringBuilder.Append(excutionId);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyExecutionData : IReceiveMessage, IMessage
	{
		public int regionCid;

		public int triggerNpcId;

		public int excutionId;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			regionCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			triggerNpcId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			excutionId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 2107;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("MainCity.notifyExecution");
			stringBuilder.Append(", regionCid=");
			stringBuilder.Append(regionCid);
			stringBuilder.Append(", triggerNpcId=");
			stringBuilder.Append(triggerNpcId);
			stringBuilder.Append(", excutionId=");
			stringBuilder.Append(excutionId);
			return stringBuilder.ToString();
		}
	}

	public struct UploadMainCityHourResultData : IReceiveMessage, IMessage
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
			return 2109;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("MainCity.uploadMainCityHourResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	ISession GetSession();

	Dictionary<int, Package2MessageWrapper> INetClientModule.GetModuleFunction()
	{
		MessageWrapper.MessageFunction notifyWeather_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyWeatherData> messageWrapper = (MessageWrapper<NotifyWeatherData>)wrapper;
			SC_notifyWeather(session, messageWrapper.message.weatherCid);
			MessageWrapperPool<NotifyWeatherData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyNpcUpdate_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyNpcUpdateData> messageWrapper = (MessageWrapper<NotifyNpcUpdateData>)wrapper;
			SC_notifyNpcUpdate(session, messageWrapper.message.regionCid, messageWrapper.message.npcData, messageWrapper.message.excutionId);
			MessageWrapperPool<NotifyNpcUpdateData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyNpcDrop_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyNpcDropData> messageWrapper = (MessageWrapper<NotifyNpcDropData>)wrapper;
			SC_notifyNpcDrop(session, messageWrapper.message.regionCid, messageWrapper.message.npcId, messageWrapper.message.awards, messageWrapper.message.excutionId);
			MessageWrapperPool<NotifyNpcDropData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyExecution_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyExecutionData> messageWrapper = (MessageWrapper<NotifyExecutionData>)wrapper;
			SC_notifyExecution(session, messageWrapper.message.regionCid, messageWrapper.message.triggerNpcId, messageWrapper.message.excutionId);
			MessageWrapperPool<NotifyExecutionData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction uploadMainCityHourResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<UploadMainCityHourResultData> messageWrapper = (MessageWrapper<UploadMainCityHourResultData>)wrapper;
			SC_uploadMainCityHourResult(session, ref messageWrapper.message);
			MessageWrapperPool<UploadMainCityHourResultData>.Put(messageWrapper);
		};
		return new Dictionary<int, Package2MessageWrapper>
		{
			{
				2103,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyWeatherData> messageWrapper = MessageWrapperPool<NotifyWeatherData>.Get();
					messageWrapper.Init(session, notifyWeather_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2105,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyNpcUpdateData> messageWrapper = MessageWrapperPool<NotifyNpcUpdateData>.Get();
					messageWrapper.Init(session, notifyNpcUpdate_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2106,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyNpcDropData> messageWrapper = MessageWrapperPool<NotifyNpcDropData>.Get();
					messageWrapper.Init(session, notifyNpcDrop_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2107,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyExecutionData> messageWrapper = MessageWrapperPool<NotifyExecutionData>.Get();
					messageWrapper.Init(session, notifyExecution_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2109,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<UploadMainCityHourResultData> messageWrapper = MessageWrapperPool<UploadMainCityHourResultData>.Get();
					messageWrapper.Init(session, uploadMainCityHourResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			}
		};
	}

	protected void SC_notifyWeather(ISession session, int weatherCid);

	protected void SC_notifyNpcUpdate(ISession session, int regionCid, MainCityNpcPOD npcData, int excutionId);

	protected void SC_notifyNpcDrop(ISession session, int regionCid, int npcId, List<ItemShowPOD> awards, int excutionId);

	protected void SC_notifyExecution(ISession session, int regionCid, int triggerNpcId, int excutionId);

	void SC_uploadMainCityHourResult(ISession session, ref UploadMainCityHourResultData message)
	{
		_SC_uploadMainCityHourResult(session, ref message);
	}

	void _SC_uploadMainCityHourResult(ISession session, ref UploadMainCityHourResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(2109, message.code);
		Singleton<MsgAsyncAwaiter<UploadMainCityHourResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	bool CS_uploadPlayerPos(int regionCid, float x, float y, float z)
	{
		return _CS_uploadPlayerPos(regionCid, x, y, z);
	}

	bool _CS_uploadPlayerPos(int regionCid, float x, float y, float z)
	{
		return GetSession()?.SendPack(Pack_for_uploadPlayerPos(regionCid, x, y, z)) ?? false;
	}

	static SendPackage Pack_for_uploadPlayerPos(int regionCid, float x, float y, float z)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2102;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(regionCid);
		outputStream.Write_float(x);
		outputStream.Write_float(y);
		outputStream.Write_float(z);
		return sendPackage;
	}

	bool CS_requestExeService(int npcId, int index)
	{
		return _CS_requestExeService(npcId, index);
	}

	bool _CS_requestExeService(int npcId, int index)
	{
		return GetSession()?.SendPack(Pack_for_requestExeService(npcId, index)) ?? false;
	}

	static SendPackage Pack_for_requestExeService(int npcId, int index)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2104;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(npcId);
		outputStream.Write_int(index);
		return sendPackage;
	}

	UniTask<UploadMainCityHourResultData> CS_uploadMainCityHour(int mainCityHour)
	{
		return _CS_uploadMainCityHour(mainCityHour);
	}

	UniTask<UploadMainCityHourResultData> _CS_uploadMainCityHour(int mainCityHour)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<UploadMainCityHourResultData>(default);
		}
		UniTask<UploadMainCityHourResultData> result = Singleton<MsgAsyncAwaiter<UploadMainCityHourResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_uploadMainCityHour(mainCityHour));
			NetProtocolHelper.beginCallRequest?.Invoke(2109);
		}
		return result;
	}

	static SendPackage Pack_for_uploadMainCityHour(int mainCityHour)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2108;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(mainCityHour);
		return sendPackage;
	}
}
