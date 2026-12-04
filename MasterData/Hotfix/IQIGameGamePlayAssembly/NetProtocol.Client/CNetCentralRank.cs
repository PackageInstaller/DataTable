using System.Collections.Generic;
using System.Text;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Client;

public interface CNetCentralRank : INetClientModule
{
	public struct GetRankResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public int rankId;

		public bool isOpen;

		public List<RankingPOD> rankings;

		public List<RankingPOD> lastRankings;

		public int myRanking;

		public long myScore;

		public string customData;

		public int rankType;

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
			rankId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			isOpen = inputStream.HasRemaining() && inputStream.Read_boolean();
			rankings = (inputStream.HasRemaining() ? inputStream.Read_list_pod(RankingPOD.DynamicFactory) : null);
			lastRankings = (inputStream.HasRemaining() ? inputStream.Read_list_pod(RankingPOD.DynamicFactory) : null);
			myRanking = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			myScore = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
			customData = (inputStream.HasRemaining() ? inputStream.Read_string() : null);
			rankType = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 100203;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralRank.getRankResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", rankId=");
			stringBuilder.Append(rankId);
			stringBuilder.Append(", isOpen=");
			stringBuilder.Append(isOpen);
			stringBuilder.Append(", rankings=");
			stringBuilder.Append(ListExtensions.ToString(rankings));
			stringBuilder.Append(", lastRankings=");
			stringBuilder.Append(ListExtensions.ToString(lastRankings));
			stringBuilder.Append(", myRanking=");
			stringBuilder.Append(myRanking);
			stringBuilder.Append(", myScore=");
			stringBuilder.Append(myScore);
			stringBuilder.Append(", customData=");
			stringBuilder.Append(customData);
			stringBuilder.Append(", rankType=");
			stringBuilder.Append(rankType);
			return stringBuilder.ToString();
		}
	}

	public struct GetRankUserDataResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public string userData;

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
			userData = (inputStream.HasRemaining() ? inputStream.Read_string() : null);
		}

		public int GetMessageId()
		{
			return 100205;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralRank.getRankUserDataResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", userData=");
			stringBuilder.Append(userData);
			return stringBuilder.ToString();
		}
	}

	public struct GetRankGoalieResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public RankingPOD rankingPOD;

		public int ranking;

		public int rankType;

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
			rankingPOD = (inputStream.HasRemaining() ? inputStream.Read_pod(RankingPOD.DynamicFactory) : null);
			ranking = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			rankType = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 100207;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralRank.getRankGoalieResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", rankingPOD=");
			stringBuilder.Append(rankingPOD);
			stringBuilder.Append(", ranking=");
			stringBuilder.Append(ranking);
			stringBuilder.Append(", rankType=");
			stringBuilder.Append(rankType);
			return stringBuilder.ToString();
		}
	}

	ISession GetSession();

	Dictionary<int, Package2MessageWrapper> INetClientModule.GetModuleFunction()
	{
		MessageWrapper.MessageFunction getRankResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<GetRankResultData> messageWrapper = (MessageWrapper<GetRankResultData>)wrapper;
			SC_getRankResult(session, ref messageWrapper.message);
			MessageWrapperPool<GetRankResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction getRankUserDataResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<GetRankUserDataResultData> messageWrapper = (MessageWrapper<GetRankUserDataResultData>)wrapper;
			SC_getRankUserDataResult(session, ref messageWrapper.message);
			MessageWrapperPool<GetRankUserDataResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction getRankGoalieResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<GetRankGoalieResultData> messageWrapper = (MessageWrapper<GetRankGoalieResultData>)wrapper;
			SC_getRankGoalieResult(session, ref messageWrapper.message);
			MessageWrapperPool<GetRankGoalieResultData>.Put(messageWrapper);
		};
		return new Dictionary<int, Package2MessageWrapper>
		{
			{
				100203,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<GetRankResultData> messageWrapper = MessageWrapperPool<GetRankResultData>.Get();
					messageWrapper.Init(session, getRankResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				100205,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<GetRankUserDataResultData> messageWrapper = MessageWrapperPool<GetRankUserDataResultData>.Get();
					messageWrapper.Init(session, getRankUserDataResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				100207,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<GetRankGoalieResultData> messageWrapper = MessageWrapperPool<GetRankGoalieResultData>.Get();
					messageWrapper.Init(session, getRankGoalieResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			}
		};
	}

	void SC_getRankResult(ISession session, ref GetRankResultData message)
	{
		_SC_getRankResult(session, ref message);
	}

	void _SC_getRankResult(ISession session, ref GetRankResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(100203, message.code);
		Singleton<MsgAsyncAwaiter<GetRankResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_getRankUserDataResult(ISession session, ref GetRankUserDataResultData message)
	{
		_SC_getRankUserDataResult(session, ref message);
	}

	void _SC_getRankUserDataResult(ISession session, ref GetRankUserDataResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(100205, message.code);
		Singleton<MsgAsyncAwaiter<GetRankUserDataResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_getRankGoalieResult(ISession session, ref GetRankGoalieResultData message)
	{
		_SC_getRankGoalieResult(session, ref message);
	}

	void _SC_getRankGoalieResult(ISession session, ref GetRankGoalieResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(100207, message.code);
		Singleton<MsgAsyncAwaiter<GetRankGoalieResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	UniTask<GetRankResultData> CS_getRank(int rankId, int count, bool needUserData)
	{
		return _CS_getRank(rankId, count, needUserData);
	}

	UniTask<GetRankResultData> _CS_getRank(int rankId, int count, bool needUserData)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<GetRankResultData>(default);
		}
		UniTask<GetRankResultData> result = Singleton<MsgAsyncAwaiter<GetRankResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_getRank(rankId, count, needUserData));
			NetProtocolHelper.beginCallRequest?.Invoke(100203);
		}
		return result;
	}

	static SendPackage Pack_for_getRank(int rankId, int count, bool needUserData)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 100202;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(rankId);
		outputStream.Write_int(count);
		outputStream.Write_boolean(needUserData);
		return sendPackage;
	}

	UniTask<GetRankUserDataResultData> CS_getRankUserData(int rankId, bool lastRanking, int rank)
	{
		return _CS_getRankUserData(rankId, lastRanking, rank);
	}

	UniTask<GetRankUserDataResultData> _CS_getRankUserData(int rankId, bool lastRanking, int rank)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<GetRankUserDataResultData>(default);
		}
		UniTask<GetRankUserDataResultData> result = Singleton<MsgAsyncAwaiter<GetRankUserDataResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_getRankUserData(rankId, lastRanking, rank));
			NetProtocolHelper.beginCallRequest?.Invoke(100205);
		}
		return result;
	}

	static SendPackage Pack_for_getRankUserData(int rankId, bool lastRanking, int rank)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 100204;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(rankId);
		outputStream.Write_boolean(lastRanking);
		outputStream.Write_int(rank);
		return sendPackage;
	}

	UniTask<GetRankGoalieResultData> CS_getRankGoalie(int rankId, int rankType, int ranking)
	{
		return _CS_getRankGoalie(rankId, rankType, ranking);
	}

	UniTask<GetRankGoalieResultData> _CS_getRankGoalie(int rankId, int rankType, int ranking)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<GetRankGoalieResultData>(default);
		}
		UniTask<GetRankGoalieResultData> result = Singleton<MsgAsyncAwaiter<GetRankGoalieResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_getRankGoalie(rankId, rankType, ranking));
			NetProtocolHelper.beginCallRequest?.Invoke(100207);
		}
		return result;
	}

	static SendPackage Pack_for_getRankGoalie(int rankId, int rankType, int ranking)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 100206;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(rankId);
		outputStream.Write_int(rankType);
		outputStream.Write_int(ranking);
		return sendPackage;
	}
}
