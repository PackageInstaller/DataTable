using System.Collections.Generic;
using System.Text;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Client;

public interface CNetSkin : INetClientModule
{
	public struct SetKanbanListResultData : IReceiveMessage, IMessage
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
			return 1507;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Skin.setKanbanListResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct SetHeroSkinResultData : IReceiveMessage, IMessage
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
			return 1508;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Skin.setHeroSkinResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct SetSoulSkinResultData : IReceiveMessage, IMessage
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
			return 1509;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Skin.setSoulSkinResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct SetSoulHomeSkinResultData : IReceiveMessage, IMessage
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
			return 1510;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Skin.setSoulHomeSkinResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct ViewSkinResultData : IReceiveMessage, IMessage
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
			return 1511;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Skin.viewSkinResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyUpdateSkinData : IReceiveMessage, IMessage
	{
		public int type;

		public SkinPOD skin;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			type = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			skin = (inputStream.HasRemaining() ? inputStream.Read_pod(SkinPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 1512;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Skin.notifyUpdateSkin");
			stringBuilder.Append(", type=");
			stringBuilder.Append(type);
			stringBuilder.Append(", skin=");
			stringBuilder.Append(skin);
			return stringBuilder.ToString();
		}
	}

	ISession GetSession();

	Dictionary<int, Package2MessageWrapper> INetClientModule.GetModuleFunction()
	{
		MessageWrapper.MessageFunction setKanbanListResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<SetKanbanListResultData> messageWrapper = (MessageWrapper<SetKanbanListResultData>)wrapper;
			SC_setKanbanListResult(session, ref messageWrapper.message);
			MessageWrapperPool<SetKanbanListResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction setHeroSkinResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<SetHeroSkinResultData> messageWrapper = (MessageWrapper<SetHeroSkinResultData>)wrapper;
			SC_setHeroSkinResult(session, ref messageWrapper.message);
			MessageWrapperPool<SetHeroSkinResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction setSoulSkinResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<SetSoulSkinResultData> messageWrapper = (MessageWrapper<SetSoulSkinResultData>)wrapper;
			SC_setSoulSkinResult(session, ref messageWrapper.message);
			MessageWrapperPool<SetSoulSkinResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction setSoulHomeSkinResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<SetSoulHomeSkinResultData> messageWrapper = (MessageWrapper<SetSoulHomeSkinResultData>)wrapper;
			SC_setSoulHomeSkinResult(session, ref messageWrapper.message);
			MessageWrapperPool<SetSoulHomeSkinResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction viewSkinResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<ViewSkinResultData> messageWrapper = (MessageWrapper<ViewSkinResultData>)wrapper;
			SC_viewSkinResult(session, ref messageWrapper.message);
			MessageWrapperPool<ViewSkinResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyUpdateSkin_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyUpdateSkinData> messageWrapper = (MessageWrapper<NotifyUpdateSkinData>)wrapper;
			SC_notifyUpdateSkin(session, messageWrapper.message.type, messageWrapper.message.skin);
			MessageWrapperPool<NotifyUpdateSkinData>.Put(messageWrapper);
		};
		return new Dictionary<int, Package2MessageWrapper>
		{
			{
				1507,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<SetKanbanListResultData> messageWrapper = MessageWrapperPool<SetKanbanListResultData>.Get();
					messageWrapper.Init(session, setKanbanListResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1508,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<SetHeroSkinResultData> messageWrapper = MessageWrapperPool<SetHeroSkinResultData>.Get();
					messageWrapper.Init(session, setHeroSkinResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1509,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<SetSoulSkinResultData> messageWrapper = MessageWrapperPool<SetSoulSkinResultData>.Get();
					messageWrapper.Init(session, setSoulSkinResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1510,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<SetSoulHomeSkinResultData> messageWrapper = MessageWrapperPool<SetSoulHomeSkinResultData>.Get();
					messageWrapper.Init(session, setSoulHomeSkinResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1511,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<ViewSkinResultData> messageWrapper = MessageWrapperPool<ViewSkinResultData>.Get();
					messageWrapper.Init(session, viewSkinResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1512,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyUpdateSkinData> messageWrapper = MessageWrapperPool<NotifyUpdateSkinData>.Get();
					messageWrapper.Init(session, notifyUpdateSkin_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			}
		};
	}

	void SC_setKanbanListResult(ISession session, ref SetKanbanListResultData message)
	{
		_SC_setKanbanListResult(session, ref message);
	}

	void _SC_setKanbanListResult(ISession session, ref SetKanbanListResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1507, message.code);
		Singleton<MsgAsyncAwaiter<SetKanbanListResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_setHeroSkinResult(ISession session, ref SetHeroSkinResultData message)
	{
		_SC_setHeroSkinResult(session, ref message);
	}

	void _SC_setHeroSkinResult(ISession session, ref SetHeroSkinResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1508, message.code);
		Singleton<MsgAsyncAwaiter<SetHeroSkinResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_setSoulSkinResult(ISession session, ref SetSoulSkinResultData message)
	{
		_SC_setSoulSkinResult(session, ref message);
	}

	void _SC_setSoulSkinResult(ISession session, ref SetSoulSkinResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1509, message.code);
		Singleton<MsgAsyncAwaiter<SetSoulSkinResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_setSoulHomeSkinResult(ISession session, ref SetSoulHomeSkinResultData message)
	{
		_SC_setSoulHomeSkinResult(session, ref message);
	}

	void _SC_setSoulHomeSkinResult(ISession session, ref SetSoulHomeSkinResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1510, message.code);
		Singleton<MsgAsyncAwaiter<SetSoulHomeSkinResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_viewSkinResult(ISession session, ref ViewSkinResultData message)
	{
		_SC_viewSkinResult(session, ref message);
	}

	void _SC_viewSkinResult(ISession session, ref ViewSkinResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1511, message.code);
		Singleton<MsgAsyncAwaiter<ViewSkinResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	protected void SC_notifyUpdateSkin(ISession session, int type, SkinPOD skin);

	UniTask<SetKanbanListResultData> CS_setKanbanList(List<int> skinCids)
	{
		return _CS_setKanbanList(skinCids);
	}

	UniTask<SetKanbanListResultData> _CS_setKanbanList(List<int> skinCids)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<SetKanbanListResultData>(default);
		}
		UniTask<SetKanbanListResultData> result = Singleton<MsgAsyncAwaiter<SetKanbanListResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_setKanbanList(skinCids));
			NetProtocolHelper.beginCallRequest?.Invoke(1507);
		}
		return result;
	}

	static SendPackage Pack_for_setKanbanList(List<int> skinCids)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1502;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_list_int(skinCids);
		return sendPackage;
	}

	UniTask<SetHeroSkinResultData> CS_setHeroSkin(int heroCid, int skinCid)
	{
		return _CS_setHeroSkin(heroCid, skinCid);
	}

	UniTask<SetHeroSkinResultData> _CS_setHeroSkin(int heroCid, int skinCid)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<SetHeroSkinResultData>(default);
		}
		UniTask<SetHeroSkinResultData> result = Singleton<MsgAsyncAwaiter<SetHeroSkinResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_setHeroSkin(heroCid, skinCid));
			NetProtocolHelper.beginCallRequest?.Invoke(1508);
		}
		return result;
	}

	static SendPackage Pack_for_setHeroSkin(int heroCid, int skinCid)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1503;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(heroCid);
		outputStream.Write_int(skinCid);
		return sendPackage;
	}

	UniTask<SetSoulSkinResultData> CS_setSoulSkin(int soulCid, int skinCid)
	{
		return _CS_setSoulSkin(soulCid, skinCid);
	}

	UniTask<SetSoulSkinResultData> _CS_setSoulSkin(int soulCid, int skinCid)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<SetSoulSkinResultData>(default);
		}
		UniTask<SetSoulSkinResultData> result = Singleton<MsgAsyncAwaiter<SetSoulSkinResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_setSoulSkin(soulCid, skinCid));
			NetProtocolHelper.beginCallRequest?.Invoke(1509);
		}
		return result;
	}

	static SendPackage Pack_for_setSoulSkin(int soulCid, int skinCid)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1504;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(soulCid);
		outputStream.Write_int(skinCid);
		return sendPackage;
	}

	UniTask<SetSoulHomeSkinResultData> CS_setSoulHomeSkin(int soulCid, int skinCid)
	{
		return _CS_setSoulHomeSkin(soulCid, skinCid);
	}

	UniTask<SetSoulHomeSkinResultData> _CS_setSoulHomeSkin(int soulCid, int skinCid)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<SetSoulHomeSkinResultData>(default);
		}
		UniTask<SetSoulHomeSkinResultData> result = Singleton<MsgAsyncAwaiter<SetSoulHomeSkinResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_setSoulHomeSkin(soulCid, skinCid));
			NetProtocolHelper.beginCallRequest?.Invoke(1510);
		}
		return result;
	}

	static SendPackage Pack_for_setSoulHomeSkin(int soulCid, int skinCid)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1505;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(soulCid);
		outputStream.Write_int(skinCid);
		return sendPackage;
	}

	UniTask<ViewSkinResultData> CS_viewSkin(int skinCid)
	{
		return _CS_viewSkin(skinCid);
	}

	UniTask<ViewSkinResultData> _CS_viewSkin(int skinCid)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<ViewSkinResultData>(default);
		}
		UniTask<ViewSkinResultData> result = Singleton<MsgAsyncAwaiter<ViewSkinResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_viewSkin(skinCid));
			NetProtocolHelper.beginCallRequest?.Invoke(1511);
		}
		return result;
	}

	static SendPackage Pack_for_viewSkin(int skinCid)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1506;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(skinCid);
		return sendPackage;
	}
}
