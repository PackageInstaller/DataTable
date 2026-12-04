using System.Collections.Generic;
using System.Text;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Client;

public interface CNetOpEventVote : INetClientModule
{
	public struct VoteResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public int eventId;

		public int voteId;

		public List<ItemShowPOD> getItems;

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
			eventId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			voteId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			getItems = (inputStream.HasRemaining() ? inputStream.Read_list_pod(ItemShowPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 10103;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("OpEventVote.voteResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", eventId=");
			stringBuilder.Append(eventId);
			stringBuilder.Append(", voteId=");
			stringBuilder.Append(voteId);
			stringBuilder.Append(", getItems=");
			stringBuilder.Append(ListExtensions.ToString(getItems));
			return stringBuilder.ToString();
		}
	}

	ISession GetSession();

	Dictionary<int, Package2MessageWrapper> INetClientModule.GetModuleFunction()
	{
		MessageWrapper.MessageFunction voteResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<VoteResultData> messageWrapper = (MessageWrapper<VoteResultData>)wrapper;
			SC_voteResult(session, ref messageWrapper.message);
			MessageWrapperPool<VoteResultData>.Put(messageWrapper);
		};
		return new Dictionary<int, Package2MessageWrapper> { 
		{
			10103,
			(ISession session, ReceivePackage package) =>
			{
				MessageWrapper<VoteResultData> messageWrapper = MessageWrapperPool<VoteResultData>.Get();
				messageWrapper.Init(session, voteResult_Delegate);
				messageWrapper.FromPackage(package);
				return messageWrapper;
			}
		} };
	}

	void SC_voteResult(ISession session, ref VoteResultData message)
	{
		_SC_voteResult(session, ref message);
	}

	void _SC_voteResult(ISession session, ref VoteResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(10103, message.code);
		Singleton<MsgAsyncAwaiter<VoteResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	UniTask<VoteResultData> CS_vote(int eventId, int voteId)
	{
		return _CS_vote(eventId, voteId);
	}

	UniTask<VoteResultData> _CS_vote(int eventId, int voteId)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<VoteResultData>(default);
		}
		UniTask<VoteResultData> result = Singleton<MsgAsyncAwaiter<VoteResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_vote(eventId, voteId));
			NetProtocolHelper.beginCallRequest?.Invoke(10103);
		}
		return result;
	}

	static SendPackage Pack_for_vote(int eventId, int voteId)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 10102;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(eventId);
		outputStream.Write_int(voteId);
		return sendPackage;
	}
}
