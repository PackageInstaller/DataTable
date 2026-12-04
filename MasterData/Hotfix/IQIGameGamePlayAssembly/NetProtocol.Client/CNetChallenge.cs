using System.Collections.Generic;
using System.Text;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Client;

public interface CNetChallenge : INetClientModule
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
			return 3504;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Challenge.challengeResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct MopupResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public List<ItemShowPOD> rewards;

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
			rewards = (inputStream.HasRemaining() ? inputStream.Read_list_pod(ItemShowPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 3505;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Challenge.mopupResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", rewards=");
			stringBuilder.Append(ListExtensions.ToString(rewards));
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
		MessageWrapper.MessageFunction mopupResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<MopupResultData> messageWrapper = (MessageWrapper<MopupResultData>)wrapper;
			SC_mopupResult(session, ref messageWrapper.message);
			MessageWrapperPool<MopupResultData>.Put(messageWrapper);
		};
		return new Dictionary<int, Package2MessageWrapper>
		{
			{
				3504,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<ChallengeResultData> messageWrapper = MessageWrapperPool<ChallengeResultData>.Get();
					messageWrapper.Init(session, challengeResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				3505,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<MopupResultData> messageWrapper = MessageWrapperPool<MopupResultData>.Get();
					messageWrapper.Init(session, mopupResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			}
		};
	}

	void SC_challengeResult(ISession session, ref ChallengeResultData message)
	{
		_SC_challengeResult(session, ref message);
	}

	void _SC_challengeResult(ISession session, ref ChallengeResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(3504, message.code);
		Singleton<MsgAsyncAwaiter<ChallengeResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_mopupResult(ISession session, ref MopupResultData message)
	{
		_SC_mopupResult(session, ref message);
	}

	void _SC_mopupResult(ISession session, ref MopupResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(3505, message.code);
		Singleton<MsgAsyncAwaiter<MopupResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	UniTask<ChallengeResultData> CS_challenge(int levelCid, int formId, int count)
	{
		return _CS_challenge(levelCid, formId, count);
	}

	UniTask<ChallengeResultData> _CS_challenge(int levelCid, int formId, int count)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<ChallengeResultData>(default);
		}
		UniTask<ChallengeResultData> result = Singleton<MsgAsyncAwaiter<ChallengeResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_challenge(levelCid, formId, count));
			NetProtocolHelper.beginCallRequest?.Invoke(3504);
		}
		return result;
	}

	static SendPackage Pack_for_challenge(int levelCid, int formId, int count)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 3502;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(levelCid);
		outputStream.Write_int(formId);
		outputStream.Write_int(count);
		return sendPackage;
	}

	UniTask<MopupResultData> CS_mopup(int levelCid, int count)
	{
		return _CS_mopup(levelCid, count);
	}

	UniTask<MopupResultData> _CS_mopup(int levelCid, int count)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<MopupResultData>(default);
		}
		UniTask<MopupResultData> result = Singleton<MsgAsyncAwaiter<MopupResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_mopup(levelCid, count));
			NetProtocolHelper.beginCallRequest?.Invoke(3505);
		}
		return result;
	}

	static SendPackage Pack_for_mopup(int levelCid, int count)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 3503;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(levelCid);
		outputStream.Write_int(count);
		return sendPackage;
	}
}
