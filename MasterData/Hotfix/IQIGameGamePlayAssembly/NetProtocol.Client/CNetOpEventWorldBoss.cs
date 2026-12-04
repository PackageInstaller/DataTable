using System.Collections.Generic;
using System.Text;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;

namespace NetProtocol.Client;

public interface CNetOpEventWorldBoss : INetClientModule
{
	public struct ChallengeResultData : IReceiveMessage, IMessage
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
			return 10303;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("OpEventWorldBoss.challengeResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	ISession GetSession();

	Dictionary<int, Package2MessageWrapper> INetClientModule.GetModuleFunction()
	{
		MessageWrapper.MessageFunction challengeResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<ChallengeResultData> messageWrapper = (MessageWrapper<ChallengeResultData>)wrapper;
			SC_challengeResult(session, ref messageWrapper.message);
			MessageWrapperPool<ChallengeResultData>.Put(messageWrapper);
		};
		return new Dictionary<int, Package2MessageWrapper> { 
		{
			10303,
			(ISession session, ReceivePackage package) =>
			{
				MessageWrapper<ChallengeResultData> messageWrapper = MessageWrapperPool<ChallengeResultData>.Get();
				messageWrapper.Init(session, challengeResult_Delegate);
				messageWrapper.FromPackage(package);
				return messageWrapper;
			}
		} };
	}

	void SC_challengeResult(ISession session, ref ChallengeResultData message)
	{
		_SC_challengeResult(session, ref message);
	}

	void _SC_challengeResult(ISession session, ref ChallengeResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(10303, message.code);
		Singleton<MsgAsyncAwaiter<ChallengeResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	UniTask<ChallengeResultData> CS_challenge(int eventId, int formId)
	{
		return _CS_challenge(eventId, formId);
	}

	UniTask<ChallengeResultData> _CS_challenge(int eventId, int formId)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<ChallengeResultData>(default);
		}
		UniTask<ChallengeResultData> result = Singleton<MsgAsyncAwaiter<ChallengeResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_challenge(eventId, formId));
			NetProtocolHelper.beginCallRequest?.Invoke(10303);
		}
		return result;
	}

	static SendPackage Pack_for_challenge(int eventId, int formId)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 10302;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(eventId);
		outputStream.Write_int(formId);
		return sendPackage;
	}
}
