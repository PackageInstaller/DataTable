using System.Collections.Generic;
using System.Text;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Client;

public interface CNetActivity : INetClientModule
{
	public struct SignInResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public int signInfo;

		public int signInTotalCount;

		public List<ItemShowPOD> shows;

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
			signInfo = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			signInTotalCount = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			shows = (inputStream.HasRemaining() ? inputStream.Read_list_pod(ItemShowPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 3304;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Activity.signInResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", signInfo=");
			stringBuilder.Append(signInfo);
			stringBuilder.Append(", signInTotalCount=");
			stringBuilder.Append(signInTotalCount);
			stringBuilder.Append(", shows=");
			stringBuilder.Append(ListExtensions.ToString(shows));
			return stringBuilder.ToString();
		}
	}

	public struct ReSignInResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public int signInfo;

		public int signInTotalCount;

		public List<ItemShowPOD> shows;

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
			signInfo = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			signInTotalCount = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			shows = (inputStream.HasRemaining() ? inputStream.Read_list_pod(ItemShowPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 3305;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Activity.reSignInResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", signInfo=");
			stringBuilder.Append(signInfo);
			stringBuilder.Append(", signInTotalCount=");
			stringBuilder.Append(signInTotalCount);
			stringBuilder.Append(", shows=");
			stringBuilder.Append(ListExtensions.ToString(shows));
			return stringBuilder.ToString();
		}
	}

	public struct NotifySignInfoData : IReceiveMessage, IMessage
	{
		public int signInfo;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			signInfo = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 3306;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Activity.notifySignInfo");
			stringBuilder.Append(", signInfo=");
			stringBuilder.Append(signInfo);
			return stringBuilder.ToString();
		}
	}

	ISession GetSession();

	Dictionary<int, Package2MessageWrapper> INetClientModule.GetModuleFunction()
	{
		MessageWrapper.MessageFunction signInResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<SignInResultData> messageWrapper = (MessageWrapper<SignInResultData>)wrapper;
			SC_signInResult(session, ref messageWrapper.message);
			MessageWrapperPool<SignInResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction reSignInResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<ReSignInResultData> messageWrapper = (MessageWrapper<ReSignInResultData>)wrapper;
			SC_reSignInResult(session, ref messageWrapper.message);
			MessageWrapperPool<ReSignInResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifySignInfo_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifySignInfoData> messageWrapper = (MessageWrapper<NotifySignInfoData>)wrapper;
			SC_notifySignInfo(session, messageWrapper.message.signInfo);
			MessageWrapperPool<NotifySignInfoData>.Put(messageWrapper);
		};
		return new Dictionary<int, Package2MessageWrapper>
		{
			{
				3304,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<SignInResultData> messageWrapper = MessageWrapperPool<SignInResultData>.Get();
					messageWrapper.Init(session, signInResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				3305,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<ReSignInResultData> messageWrapper = MessageWrapperPool<ReSignInResultData>.Get();
					messageWrapper.Init(session, reSignInResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				3306,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifySignInfoData> messageWrapper = MessageWrapperPool<NotifySignInfoData>.Get();
					messageWrapper.Init(session, notifySignInfo_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			}
		};
	}

	void SC_signInResult(ISession session, ref SignInResultData message)
	{
		_SC_signInResult(session, ref message);
	}

	void _SC_signInResult(ISession session, ref SignInResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(3304, message.code);
		Singleton<MsgAsyncAwaiter<SignInResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_reSignInResult(ISession session, ref ReSignInResultData message)
	{
		_SC_reSignInResult(session, ref message);
	}

	void _SC_reSignInResult(ISession session, ref ReSignInResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(3305, message.code);
		Singleton<MsgAsyncAwaiter<ReSignInResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	protected void SC_notifySignInfo(ISession session, int signInfo);

	UniTask<SignInResultData> CS_signIn()
	{
		return _CS_signIn();
	}

	UniTask<SignInResultData> _CS_signIn()
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<SignInResultData>(default);
		}
		UniTask<SignInResultData> result = Singleton<MsgAsyncAwaiter<SignInResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_signIn());
			NetProtocolHelper.beginCallRequest?.Invoke(3304);
		}
		return result;
	}

	static SendPackage Pack_for_signIn()
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 3302;
		sendPackage.StartWrite();
		return sendPackage;
	}

	UniTask<ReSignInResultData> CS_reSignIn(int dayOfMonth)
	{
		return _CS_reSignIn(dayOfMonth);
	}

	UniTask<ReSignInResultData> _CS_reSignIn(int dayOfMonth)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<ReSignInResultData>(default);
		}
		UniTask<ReSignInResultData> result = Singleton<MsgAsyncAwaiter<ReSignInResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_reSignIn(dayOfMonth));
			NetProtocolHelper.beginCallRequest?.Invoke(3305);
		}
		return result;
	}

	static SendPackage Pack_for_reSignIn(int dayOfMonth)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 3303;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(dayOfMonth);
		return sendPackage;
	}
}
