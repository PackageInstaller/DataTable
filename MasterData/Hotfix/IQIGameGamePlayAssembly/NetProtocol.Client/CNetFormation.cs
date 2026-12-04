using System.Collections.Generic;
using System.Text;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Client;

public interface CNetFormation : INetClientModule
{
	public struct NotifyFormationData : IReceiveMessage, IMessage
	{
		public FormationPOD formationPOD;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			formationPOD = (inputStream.HasRemaining() ? inputStream.Read_pod(FormationPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 3006;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Formation.notifyFormation");
			stringBuilder.Append(", formationPOD=");
			stringBuilder.Append(formationPOD);
			return stringBuilder.ToString();
		}
	}

	public struct SetHeroResultData : IReceiveMessage, IMessage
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
			return 3007;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Formation.setHeroResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct SetFormNameResultData : IReceiveMessage, IMessage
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
			return 3008;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Formation.setFormNameResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct SetDefaultResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public int formId;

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
			formId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 3009;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Formation.setDefaultResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", formId=");
			stringBuilder.Append(formId);
			return stringBuilder.ToString();
		}
	}

	public struct SaveFormationResultData : IReceiveMessage, IMessage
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
			return 3011;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Formation.saveFormationResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	ISession GetSession();

	Dictionary<int, Package2MessageWrapper> INetClientModule.GetModuleFunction()
	{
		MessageWrapper.MessageFunction notifyFormation_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyFormationData> messageWrapper = (MessageWrapper<NotifyFormationData>)wrapper;
			SC_notifyFormation(session, messageWrapper.message.formationPOD);
			MessageWrapperPool<NotifyFormationData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction setHeroResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<SetHeroResultData> messageWrapper = (MessageWrapper<SetHeroResultData>)wrapper;
			SC_setHeroResult(session, ref messageWrapper.message);
			MessageWrapperPool<SetHeroResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction setFormNameResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<SetFormNameResultData> messageWrapper = (MessageWrapper<SetFormNameResultData>)wrapper;
			SC_setFormNameResult(session, ref messageWrapper.message);
			MessageWrapperPool<SetFormNameResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction setDefaultResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<SetDefaultResultData> messageWrapper = (MessageWrapper<SetDefaultResultData>)wrapper;
			SC_setDefaultResult(session, ref messageWrapper.message);
			MessageWrapperPool<SetDefaultResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction saveFormationResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<SaveFormationResultData> messageWrapper = (MessageWrapper<SaveFormationResultData>)wrapper;
			SC_saveFormationResult(session, ref messageWrapper.message);
			MessageWrapperPool<SaveFormationResultData>.Put(messageWrapper);
		};
		return new Dictionary<int, Package2MessageWrapper>
		{
			{
				3006,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyFormationData> messageWrapper = MessageWrapperPool<NotifyFormationData>.Get();
					messageWrapper.Init(session, notifyFormation_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				3007,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<SetHeroResultData> messageWrapper = MessageWrapperPool<SetHeroResultData>.Get();
					messageWrapper.Init(session, setHeroResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				3008,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<SetFormNameResultData> messageWrapper = MessageWrapperPool<SetFormNameResultData>.Get();
					messageWrapper.Init(session, setFormNameResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				3009,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<SetDefaultResultData> messageWrapper = MessageWrapperPool<SetDefaultResultData>.Get();
					messageWrapper.Init(session, setDefaultResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				3011,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<SaveFormationResultData> messageWrapper = MessageWrapperPool<SaveFormationResultData>.Get();
					messageWrapper.Init(session, saveFormationResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			}
		};
	}

	protected void SC_notifyFormation(ISession session, FormationPOD formationPOD);

	void SC_setHeroResult(ISession session, ref SetHeroResultData message)
	{
		_SC_setHeroResult(session, ref message);
	}

	void _SC_setHeroResult(ISession session, ref SetHeroResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(3007, message.code);
		Singleton<MsgAsyncAwaiter<SetHeroResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_setFormNameResult(ISession session, ref SetFormNameResultData message)
	{
		_SC_setFormNameResult(session, ref message);
	}

	void _SC_setFormNameResult(ISession session, ref SetFormNameResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(3008, message.code);
		Singleton<MsgAsyncAwaiter<SetFormNameResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_setDefaultResult(ISession session, ref SetDefaultResultData message)
	{
		_SC_setDefaultResult(session, ref message);
	}

	void _SC_setDefaultResult(ISession session, ref SetDefaultResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(3009, message.code);
		Singleton<MsgAsyncAwaiter<SetDefaultResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_saveFormationResult(ISession session, ref SaveFormationResultData message)
	{
		_SC_saveFormationResult(session, ref message);
	}

	void _SC_saveFormationResult(ISession session, ref SaveFormationResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(3011, message.code);
		Singleton<MsgAsyncAwaiter<SaveFormationResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	bool CS_setCaptain(int formId, int heroCid)
	{
		return _CS_setCaptain(formId, heroCid);
	}

	bool _CS_setCaptain(int formId, int heroCid)
	{
		return GetSession()?.SendPack(Pack_for_setCaptain(formId, heroCid)) ?? false;
	}

	static SendPackage Pack_for_setCaptain(int formId, int heroCid)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 3002;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(formId);
		outputStream.Write_int(heroCid);
		return sendPackage;
	}

	UniTask<SetHeroResultData> CS_setHero(int formId, int pos, int heroCid)
	{
		return _CS_setHero(formId, pos, heroCid);
	}

	UniTask<SetHeroResultData> _CS_setHero(int formId, int pos, int heroCid)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<SetHeroResultData>(default);
		}
		UniTask<SetHeroResultData> result = Singleton<MsgAsyncAwaiter<SetHeroResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_setHero(formId, pos, heroCid));
			NetProtocolHelper.beginCallRequest?.Invoke(3007);
		}
		return result;
	}

	static SendPackage Pack_for_setHero(int formId, int pos, int heroCid)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 3003;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(formId);
		outputStream.Write_int(pos);
		outputStream.Write_int(heroCid);
		return sendPackage;
	}

	UniTask<SetFormNameResultData> CS_setFormName(int formId, string name)
	{
		return _CS_setFormName(formId, name);
	}

	UniTask<SetFormNameResultData> _CS_setFormName(int formId, string name)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<SetFormNameResultData>(default);
		}
		UniTask<SetFormNameResultData> result = Singleton<MsgAsyncAwaiter<SetFormNameResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_setFormName(formId, name));
			NetProtocolHelper.beginCallRequest?.Invoke(3008);
		}
		return result;
	}

	static SendPackage Pack_for_setFormName(int formId, string name)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 3004;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(formId);
		outputStream.Write_string(name);
		return sendPackage;
	}

	UniTask<SetDefaultResultData> CS_setDefault(int formId)
	{
		return _CS_setDefault(formId);
	}

	UniTask<SetDefaultResultData> _CS_setDefault(int formId)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<SetDefaultResultData>(default);
		}
		UniTask<SetDefaultResultData> result = Singleton<MsgAsyncAwaiter<SetDefaultResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_setDefault(formId));
			NetProtocolHelper.beginCallRequest?.Invoke(3009);
		}
		return result;
	}

	static SendPackage Pack_for_setDefault(int formId)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 3005;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(formId);
		return sendPackage;
	}

	UniTask<SaveFormationResultData> CS_saveFormation(FormationPOD formationPOD)
	{
		return _CS_saveFormation(formationPOD);
	}

	UniTask<SaveFormationResultData> _CS_saveFormation(FormationPOD formationPOD)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<SaveFormationResultData>(default);
		}
		UniTask<SaveFormationResultData> result = Singleton<MsgAsyncAwaiter<SaveFormationResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_saveFormation(formationPOD));
			NetProtocolHelper.beginCallRequest?.Invoke(3011);
		}
		return result;
	}

	static SendPackage Pack_for_saveFormation(FormationPOD formationPOD)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 3010;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_pod(formationPOD);
		return sendPackage;
	}
}
