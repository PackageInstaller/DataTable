using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Server;

public interface SNetLottery : INetServerModule
{
	public class LotteryResult : MessageResult
	{
		private LotteryPOD lotteryPOD;

		private List<LotteryCardPOD> cards;

		private Dictionary<int, int> lotteryInsureCount;

		public LotteryResult(Task<LotteryResult> future)
			: base(future)
		{
		}

		public LotteryResult(int code)
			: base(code)
		{
		}

		public new LotteryResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal LotteryResult(int code, LotteryPOD lotteryPOD, List<LotteryCardPOD> cards, Dictionary<int, int> lotteryInsureCount)
		{
			base.code = code;
			this.lotteryPOD = lotteryPOD;
			this.cards = ((cards == null) ? null : new List<LotteryCardPOD>(cards));
			this.lotteryInsureCount = ((lotteryInsureCount == null) ? null : new Dictionary<int, int>(lotteryInsureCount));
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<LotteryResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 3604;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 3604;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_pod(lotteryPOD);
			outputStream.Write_list_pod(cards);
			outputStream.Write_map_int_int(lotteryInsureCount);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Lottery.SC_lotteryResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", lotteryPOD=");
			stringBuilder.Append(lotteryPOD);
			stringBuilder.Append(", cards=");
			stringBuilder.Append(ListExtensions.ToString(cards));
			stringBuilder.Append(", lotteryInsureCount=");
			stringBuilder.Append(DictionaryExtensions.ToString(lotteryInsureCount));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class GetLotteryHistoryResult : MessageResult
	{
		private List<LotteryHistoryPOD> historys;

		public GetLotteryHistoryResult(Task<GetLotteryHistoryResult> future)
			: base(future)
		{
		}

		public GetLotteryHistoryResult(int code)
			: base(code)
		{
		}

		public new GetLotteryHistoryResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal GetLotteryHistoryResult(int code, List<LotteryHistoryPOD> historys)
		{
			base.code = code;
			this.historys = ((historys == null) ? null : new List<LotteryHistoryPOD>(historys));
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<GetLotteryHistoryResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 3605;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 3605;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_list_pod(historys);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Lottery.SC_getLotteryHistoryResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", historys=");
			stringBuilder.Append(ListExtensions.ToString(historys));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyLotteryUpdate : MessageNotify
	{
		private LotteryPOD lottery;

		public NotifyLotteryUpdate(LotteryPOD lottery)
		{
			this.lottery = lottery;
		}

		public override int GetMessageId()
		{
			return 3606;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 3606;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_pod(lottery);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Lottery.SC_notifyLotteryUpdate { ");
			stringBuilder.Append("lottery=");
			stringBuilder.Append(lottery);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	private class LotteryRequest : IReceiveMessage, IMessage
	{
		internal int lotteryCid;

		internal int count;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			lotteryCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			count = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 3602;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Lottery.lottery");
			stringBuilder.Append(", lotteryCid=");
			stringBuilder.Append(lotteryCid);
			stringBuilder.Append(", count=");
			stringBuilder.Append(count);
			return stringBuilder.ToString();
		}
	}

	private class GetLotteryHistoryRequest : IReceiveMessage, IMessage
	{
		internal int insureId;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			insureId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 3603;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Lottery.getLotteryHistory");
			stringBuilder.Append(", insureId=");
			stringBuilder.Append(insureId);
			return stringBuilder.ToString();
		}
	}

	Dictionary<int, MessageHandler> INetServerModule.GetModuleFunction()
	{
		return new Dictionary<int, MessageHandler>
		{
			{
				3602,
				(ISession session, IReceiveMessage data) =>
				{
					LotteryRequest lotteryRequest = (LotteryRequest)data;
					return CS_lottery(session, lotteryRequest.lotteryCid, lotteryRequest.count);
				}
			},
			{
				3603,
				(ISession session, IReceiveMessage data) =>
				{
					GetLotteryHistoryRequest getLotteryHistoryRequest = (GetLotteryHistoryRequest)data;
					return CS_getLotteryHistory(session, getLotteryHistoryRequest.insureId);
				}
			}
		};
	}

	Dictionary<int, Func<IReceiveMessage>> INetServerModule.GetModuleRequest()
	{
		return new Dictionary<int, Func<IReceiveMessage>>
		{
			{
				3602,
				() => new LotteryRequest()
			},
			{
				3603,
				() => new GetLotteryHistoryRequest()
			}
		};
	}

	protected LotteryResult CS_lottery(ISession session, int lotteryCid, int count);

	protected GetLotteryHistoryResult CS_getLotteryHistory(ISession session, int insureId);

	LotteryResult SC_lotteryResult(Task<LotteryResult> future)
	{
		return new LotteryResult(future);
	}

	LotteryResult SC_lotteryResult(int code, LotteryPOD lotteryPOD, List<LotteryCardPOD> cards, Dictionary<int, int> lotteryInsureCount)
	{
		return new LotteryResult(code, lotteryPOD, cards, lotteryInsureCount);
	}

	LotteryResult SC_lotteryResult(int code)
	{
		return new LotteryResult(code);
	}

	GetLotteryHistoryResult SC_getLotteryHistoryResult(Task<GetLotteryHistoryResult> future)
	{
		return new GetLotteryHistoryResult(future);
	}

	GetLotteryHistoryResult SC_getLotteryHistoryResult(int code, List<LotteryHistoryPOD> historys)
	{
		return new GetLotteryHistoryResult(code, historys);
	}

	GetLotteryHistoryResult SC_getLotteryHistoryResult(int code)
	{
		return new GetLotteryHistoryResult(code);
	}

	bool SC_notifyLotteryUpdate(ISession session, LotteryPOD lottery)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyLotteryUpdate(lottery));
	}

	void SC_notifyLotteryUpdate_Broadcast(List<ISession> sessions, LotteryPOD lottery)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyLotteryUpdate(lottery));
	}
}
