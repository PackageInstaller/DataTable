using System.Collections.Generic;
using System.Text;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Client;

public interface CNetCentralOpEventVote : INetClientModule
{
	public struct GetVoteInfoResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public CentralVoteDataPOD centralVoteDataPOD;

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
			centralVoteDataPOD = (inputStream.HasRemaining() ? inputStream.Read_pod(CentralVoteDataPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 100303;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralOpEventVote.getVoteInfoResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", centralVoteDataPOD=");
			stringBuilder.Append(centralVoteDataPOD);
			return stringBuilder.ToString();
		}
	}

	ISession GetSession();

	Dictionary<int, Package2MessageWrapper> INetClientModule.GetModuleFunction()
	{
		MessageWrapper.MessageFunction getVoteInfoResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<GetVoteInfoResultData> messageWrapper = (MessageWrapper<GetVoteInfoResultData>)wrapper;
			SC_getVoteInfoResult(session, ref messageWrapper.message);
			MessageWrapperPool<GetVoteInfoResultData>.Put(messageWrapper);
		};
		return new Dictionary<int, Package2MessageWrapper> { 
		{
			100303,
			(ISession session, ReceivePackage package) =>
			{
				MessageWrapper<GetVoteInfoResultData> messageWrapper = MessageWrapperPool<GetVoteInfoResultData>.Get();
				messageWrapper.Init(session, getVoteInfoResult_Delegate);
				messageWrapper.FromPackage(package);
				return messageWrapper;
			}
		} };
	}

	void SC_getVoteInfoResult(ISession session, ref GetVoteInfoResultData message)
	{
		_SC_getVoteInfoResult(session, ref message);
	}

	void _SC_getVoteInfoResult(ISession session, ref GetVoteInfoResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(100303, message.code);
		Singleton<MsgAsyncAwaiter<GetVoteInfoResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	UniTask<GetVoteInfoResultData> CS_getVoteInfo(int eventId)
	{
		return _CS_getVoteInfo(eventId);
	}

	UniTask<GetVoteInfoResultData> _CS_getVoteInfo(int eventId)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<GetVoteInfoResultData>(default);
		}
		UniTask<GetVoteInfoResultData> result = Singleton<MsgAsyncAwaiter<GetVoteInfoResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_getVoteInfo(eventId));
			NetProtocolHelper.beginCallRequest?.Invoke(100303);
		}
		return result;
	}

	static SendPackage Pack_for_getVoteInfo(int eventId)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 100302;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(eventId);
		return sendPackage;
	}
}
