using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Server;

public interface SNetCentralRank : INetServerModule
{
	public class GetRankResult : MessageResult
	{
		private int rankId;

		private bool isOpen;

		private List<RankingPOD> rankings;

		private List<RankingPOD> lastRankings;

		private int myRanking;

		private long myScore;

		private string customData;

		private int rankType;

		public GetRankResult(Task<GetRankResult> future)
			: base(future)
		{
		}

		public GetRankResult(int code)
			: base(code)
		{
		}

		public new GetRankResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal GetRankResult(int code, int rankId, bool isOpen, List<RankingPOD> rankings, List<RankingPOD> lastRankings, int myRanking, long myScore, string customData, int rankType)
		{
			base.code = code;
			this.rankId = rankId;
			this.isOpen = isOpen;
			this.rankings = ((rankings == null) ? null : new List<RankingPOD>(rankings));
			this.lastRankings = ((lastRankings == null) ? null : new List<RankingPOD>(lastRankings));
			this.myRanking = myRanking;
			this.myScore = myScore;
			this.customData = customData;
			this.rankType = rankType;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<GetRankResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 100203;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 100203;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_int(rankId);
			outputStream.Write_boolean(isOpen);
			outputStream.Write_list_pod(rankings);
			outputStream.Write_list_pod(lastRankings);
			outputStream.Write_int(myRanking);
			outputStream.Write_long(myScore);
			outputStream.Write_string(customData);
			outputStream.Write_int(rankType);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralRank.SC_getRankResult { ");
			stringBuilder.Append("code=");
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
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class GetRankUserDataResult : MessageResult
	{
		private string userData;

		public GetRankUserDataResult(Task<GetRankUserDataResult> future)
			: base(future)
		{
		}

		public GetRankUserDataResult(int code)
			: base(code)
		{
		}

		public new GetRankUserDataResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal GetRankUserDataResult(int code, string userData)
		{
			base.code = code;
			this.userData = userData;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<GetRankUserDataResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 100205;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 100205;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_string(userData);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralRank.SC_getRankUserDataResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", userData=");
			stringBuilder.Append(userData);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class GetRankGoalieResult : MessageResult
	{
		private RankingPOD rankingPOD;

		private int ranking;

		private int rankType;

		public GetRankGoalieResult(Task<GetRankGoalieResult> future)
			: base(future)
		{
		}

		public GetRankGoalieResult(int code)
			: base(code)
		{
		}

		public new GetRankGoalieResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal GetRankGoalieResult(int code, RankingPOD rankingPOD, int ranking, int rankType)
		{
			base.code = code;
			this.rankingPOD = rankingPOD;
			this.ranking = ranking;
			this.rankType = rankType;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<GetRankGoalieResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 100207;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 100207;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_pod(rankingPOD);
			outputStream.Write_int(ranking);
			outputStream.Write_int(rankType);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralRank.SC_getRankGoalieResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", rankingPOD=");
			stringBuilder.Append(rankingPOD);
			stringBuilder.Append(", ranking=");
			stringBuilder.Append(ranking);
			stringBuilder.Append(", rankType=");
			stringBuilder.Append(rankType);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	private class GetRankRequest : IReceiveMessage, IMessage
	{
		internal int rankId;

		internal int count;

		internal bool needUserData;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			rankId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			count = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			needUserData = inputStream.HasRemaining() && inputStream.Read_boolean();
		}

		public int GetMessageId()
		{
			return 100202;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralRank.getRank");
			stringBuilder.Append(", rankId=");
			stringBuilder.Append(rankId);
			stringBuilder.Append(", count=");
			stringBuilder.Append(count);
			stringBuilder.Append(", needUserData=");
			stringBuilder.Append(needUserData);
			return stringBuilder.ToString();
		}
	}

	private class GetRankUserDataRequest : IReceiveMessage, IMessage
	{
		internal int rankId;

		internal bool lastRanking;

		internal int rank;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			rankId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			lastRanking = inputStream.HasRemaining() && inputStream.Read_boolean();
			rank = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 100204;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralRank.getRankUserData");
			stringBuilder.Append(", rankId=");
			stringBuilder.Append(rankId);
			stringBuilder.Append(", lastRanking=");
			stringBuilder.Append(lastRanking);
			stringBuilder.Append(", rank=");
			stringBuilder.Append(rank);
			return stringBuilder.ToString();
		}
	}

	private class GetRankGoalieRequest : IReceiveMessage, IMessage
	{
		internal int rankId;

		internal int rankType;

		internal int ranking;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			rankId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			rankType = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			ranking = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 100206;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralRank.getRankGoalie");
			stringBuilder.Append(", rankId=");
			stringBuilder.Append(rankId);
			stringBuilder.Append(", rankType=");
			stringBuilder.Append(rankType);
			stringBuilder.Append(", ranking=");
			stringBuilder.Append(ranking);
			return stringBuilder.ToString();
		}
	}

	Dictionary<int, MessageHandler> INetServerModule.GetModuleFunction()
	{
		return new Dictionary<int, MessageHandler>
		{
			{
				100202,
				(ISession session, IReceiveMessage data) =>
				{
					GetRankRequest getRankRequest = (GetRankRequest)data;
					return CS_getRank(session, getRankRequest.rankId, getRankRequest.count, getRankRequest.needUserData);
				}
			},
			{
				100204,
				(ISession session, IReceiveMessage data) =>
				{
					GetRankUserDataRequest getRankUserDataRequest = (GetRankUserDataRequest)data;
					return CS_getRankUserData(session, getRankUserDataRequest.rankId, getRankUserDataRequest.lastRanking, getRankUserDataRequest.rank);
				}
			},
			{
				100206,
				(ISession session, IReceiveMessage data) =>
				{
					GetRankGoalieRequest getRankGoalieRequest = (GetRankGoalieRequest)data;
					return CS_getRankGoalie(session, getRankGoalieRequest.rankId, getRankGoalieRequest.rankType, getRankGoalieRequest.ranking);
				}
			}
		};
	}

	Dictionary<int, Func<IReceiveMessage>> INetServerModule.GetModuleRequest()
	{
		return new Dictionary<int, Func<IReceiveMessage>>
		{
			{
				100202,
				() => new GetRankRequest()
			},
			{
				100204,
				() => new GetRankUserDataRequest()
			},
			{
				100206,
				() => new GetRankGoalieRequest()
			}
		};
	}

	protected GetRankResult CS_getRank(ISession session, int rankId, int count, bool needUserData);

	protected GetRankUserDataResult CS_getRankUserData(ISession session, int rankId, bool lastRanking, int rank);

	protected GetRankGoalieResult CS_getRankGoalie(ISession session, int rankId, int rankType, int ranking);

	GetRankResult SC_getRankResult(Task<GetRankResult> future)
	{
		return new GetRankResult(future);
	}

	GetRankResult SC_getRankResult(int code, int rankId, bool isOpen, List<RankingPOD> rankings, List<RankingPOD> lastRankings, int myRanking, long myScore, string customData, int rankType)
	{
		return new GetRankResult(code, rankId, isOpen, rankings, lastRankings, myRanking, myScore, customData, rankType);
	}

	GetRankResult SC_getRankResult(int code)
	{
		return new GetRankResult(code);
	}

	GetRankUserDataResult SC_getRankUserDataResult(Task<GetRankUserDataResult> future)
	{
		return new GetRankUserDataResult(future);
	}

	GetRankUserDataResult SC_getRankUserDataResult(int code, string userData)
	{
		return new GetRankUserDataResult(code, userData);
	}

	GetRankUserDataResult SC_getRankUserDataResult(int code)
	{
		return new GetRankUserDataResult(code);
	}

	GetRankGoalieResult SC_getRankGoalieResult(Task<GetRankGoalieResult> future)
	{
		return new GetRankGoalieResult(future);
	}

	GetRankGoalieResult SC_getRankGoalieResult(int code, RankingPOD rankingPOD, int ranking, int rankType)
	{
		return new GetRankGoalieResult(code, rankingPOD, ranking, rankType);
	}

	GetRankGoalieResult SC_getRankGoalieResult(int code)
	{
		return new GetRankGoalieResult(code);
	}
}
