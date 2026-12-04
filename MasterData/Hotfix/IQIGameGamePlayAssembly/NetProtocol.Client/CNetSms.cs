using System.Collections.Generic;
using System.Text;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Client;

public interface CNetSms : INetClientModule
{
	public struct ActiveSMSResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public SMSPOD smsPOD;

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
			smsPOD = (inputStream.HasRemaining() ? inputStream.Read_pod(SMSPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 4007;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Sms.activeSMSResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", smsPOD=");
			stringBuilder.Append(smsPOD);
			return stringBuilder.ToString();
		}
	}

	public struct ReadResultData : IReceiveMessage, IMessage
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
			return 4008;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Sms.readResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct SendResultData : IReceiveMessage, IMessage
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
			return 4009;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Sms.sendResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct CompleteResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public List<ItemShowPOD> showItems;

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
			showItems = (inputStream.HasRemaining() ? inputStream.Read_list_pod(ItemShowPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 4010;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Sms.completeResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", showItems=");
			stringBuilder.Append(ListExtensions.ToString(showItems));
			return stringBuilder.ToString();
		}
	}

	public struct NotifySMSUpdateData : IReceiveMessage, IMessage
	{
		public SMSPOD smsPOD;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			smsPOD = (inputStream.HasRemaining() ? inputStream.Read_pod(SMSPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 4011;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Sms.notifySMSUpdate");
			stringBuilder.Append(", smsPOD=");
			stringBuilder.Append(smsPOD);
			return stringBuilder.ToString();
		}
	}

	public struct CareSoulResultData : IReceiveMessage, IMessage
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
			return 4012;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Sms.careSoulResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	ISession GetSession();

	Dictionary<int, Package2MessageWrapper> INetClientModule.GetModuleFunction()
	{
		MessageWrapper.MessageFunction activeSMSResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<ActiveSMSResultData> messageWrapper = (MessageWrapper<ActiveSMSResultData>)wrapper;
			SC_activeSMSResult(session, ref messageWrapper.message);
			MessageWrapperPool<ActiveSMSResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction readResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<ReadResultData> messageWrapper = (MessageWrapper<ReadResultData>)wrapper;
			SC_readResult(session, ref messageWrapper.message);
			MessageWrapperPool<ReadResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction sendResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<SendResultData> messageWrapper = (MessageWrapper<SendResultData>)wrapper;
			SC_sendResult(session, ref messageWrapper.message);
			MessageWrapperPool<SendResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction completeResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<CompleteResultData> messageWrapper = (MessageWrapper<CompleteResultData>)wrapper;
			SC_completeResult(session, ref messageWrapper.message);
			MessageWrapperPool<CompleteResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifySMSUpdate_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifySMSUpdateData> messageWrapper = (MessageWrapper<NotifySMSUpdateData>)wrapper;
			SC_notifySMSUpdate(session, messageWrapper.message.smsPOD);
			MessageWrapperPool<NotifySMSUpdateData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction careSoulResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<CareSoulResultData> messageWrapper = (MessageWrapper<CareSoulResultData>)wrapper;
			SC_careSoulResult(session, ref messageWrapper.message);
			MessageWrapperPool<CareSoulResultData>.Put(messageWrapper);
		};
		return new Dictionary<int, Package2MessageWrapper>
		{
			{
				4007,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<ActiveSMSResultData> messageWrapper = MessageWrapperPool<ActiveSMSResultData>.Get();
					messageWrapper.Init(session, activeSMSResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				4008,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<ReadResultData> messageWrapper = MessageWrapperPool<ReadResultData>.Get();
					messageWrapper.Init(session, readResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				4009,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<SendResultData> messageWrapper = MessageWrapperPool<SendResultData>.Get();
					messageWrapper.Init(session, sendResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				4010,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<CompleteResultData> messageWrapper = MessageWrapperPool<CompleteResultData>.Get();
					messageWrapper.Init(session, completeResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				4011,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifySMSUpdateData> messageWrapper = MessageWrapperPool<NotifySMSUpdateData>.Get();
					messageWrapper.Init(session, notifySMSUpdate_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				4012,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<CareSoulResultData> messageWrapper = MessageWrapperPool<CareSoulResultData>.Get();
					messageWrapper.Init(session, careSoulResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			}
		};
	}

	void SC_activeSMSResult(ISession session, ref ActiveSMSResultData message)
	{
		_SC_activeSMSResult(session, ref message);
	}

	void _SC_activeSMSResult(ISession session, ref ActiveSMSResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(4007, message.code);
		Singleton<MsgAsyncAwaiter<ActiveSMSResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_readResult(ISession session, ref ReadResultData message)
	{
		_SC_readResult(session, ref message);
	}

	void _SC_readResult(ISession session, ref ReadResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(4008, message.code);
		Singleton<MsgAsyncAwaiter<ReadResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_sendResult(ISession session, ref SendResultData message)
	{
		_SC_sendResult(session, ref message);
	}

	void _SC_sendResult(ISession session, ref SendResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(4009, message.code);
		Singleton<MsgAsyncAwaiter<SendResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_completeResult(ISession session, ref CompleteResultData message)
	{
		_SC_completeResult(session, ref message);
	}

	void _SC_completeResult(ISession session, ref CompleteResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(4010, message.code);
		Singleton<MsgAsyncAwaiter<CompleteResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	protected void SC_notifySMSUpdate(ISession session, SMSPOD smsPOD);

	void SC_careSoulResult(ISession session, ref CareSoulResultData message)
	{
		_SC_careSoulResult(session, ref message);
	}

	void _SC_careSoulResult(ISession session, ref CareSoulResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(4012, message.code);
		Singleton<MsgAsyncAwaiter<CareSoulResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	UniTask<ActiveSMSResultData> CS_activeSMS(int cid)
	{
		return _CS_activeSMS(cid);
	}

	UniTask<ActiveSMSResultData> _CS_activeSMS(int cid)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<ActiveSMSResultData>(default);
		}
		UniTask<ActiveSMSResultData> result = Singleton<MsgAsyncAwaiter<ActiveSMSResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_activeSMS(cid));
			NetProtocolHelper.beginCallRequest?.Invoke(4007);
		}
		return result;
	}

	static SendPackage Pack_for_activeSMS(int cid)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 4002;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(cid);
		return sendPackage;
	}

	UniTask<ReadResultData> CS_read(int cid)
	{
		return _CS_read(cid);
	}

	UniTask<ReadResultData> _CS_read(int cid)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<ReadResultData>(default);
		}
		UniTask<ReadResultData> result = Singleton<MsgAsyncAwaiter<ReadResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_read(cid));
			NetProtocolHelper.beginCallRequest?.Invoke(4008);
		}
		return result;
	}

	static SendPackage Pack_for_read(int cid)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 4003;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(cid);
		return sendPackage;
	}

	UniTask<SendResultData> CS_send(int cid, int count, int index)
	{
		return _CS_send(cid, count, index);
	}

	UniTask<SendResultData> _CS_send(int cid, int count, int index)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<SendResultData>(default);
		}
		UniTask<SendResultData> result = Singleton<MsgAsyncAwaiter<SendResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_send(cid, count, index));
			NetProtocolHelper.beginCallRequest?.Invoke(4009);
		}
		return result;
	}

	static SendPackage Pack_for_send(int cid, int count, int index)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 4004;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(cid);
		outputStream.Write_int(count);
		outputStream.Write_int(index);
		return sendPackage;
	}

	UniTask<CompleteResultData> CS_complete(int cid)
	{
		return _CS_complete(cid);
	}

	UniTask<CompleteResultData> _CS_complete(int cid)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<CompleteResultData>(default);
		}
		UniTask<CompleteResultData> result = Singleton<MsgAsyncAwaiter<CompleteResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_complete(cid));
			NetProtocolHelper.beginCallRequest?.Invoke(4010);
		}
		return result;
	}

	static SendPackage Pack_for_complete(int cid)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 4005;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(cid);
		return sendPackage;
	}

	UniTask<CareSoulResultData> CS_careSoul(int soulCid, bool enable)
	{
		return _CS_careSoul(soulCid, enable);
	}

	UniTask<CareSoulResultData> _CS_careSoul(int soulCid, bool enable)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<CareSoulResultData>(default);
		}
		UniTask<CareSoulResultData> result = Singleton<MsgAsyncAwaiter<CareSoulResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_careSoul(soulCid, enable));
			NetProtocolHelper.beginCallRequest?.Invoke(4012);
		}
		return result;
	}

	static SendPackage Pack_for_careSoul(int soulCid, bool enable)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 4006;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(soulCid);
		outputStream.Write_boolean(enable);
		return sendPackage;
	}
}
