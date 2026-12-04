using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Server;

public interface SNetMall : INetServerModule
{
	public class BuyResult : MessageResult
	{
		private List<ItemShowPOD> getItems;

		public BuyResult(Task<BuyResult> future)
			: base(future)
		{
		}

		public BuyResult(int code)
			: base(code)
		{
		}

		public new BuyResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal BuyResult(int code, List<ItemShowPOD> getItems)
		{
			base.code = code;
			this.getItems = ((getItems == null) ? null : new List<ItemShowPOD>(getItems));
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<BuyResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1803;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1803;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_list_pod(getItems);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Mall.SC_buyResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", getItems=");
			stringBuilder.Append(ListExtensions.ToString(getItems));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyMallRefresh : MessageNotify
	{
		private Dictionary<int, int> mallBuyCountRecords;

		public NotifyMallRefresh(Dictionary<int, int> mallBuyCountRecords)
		{
			this.mallBuyCountRecords = ((mallBuyCountRecords == null) ? null : new Dictionary<int, int>(mallBuyCountRecords));
		}

		public override int GetMessageId()
		{
			return 1804;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1804;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_map_int_int(mallBuyCountRecords);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Mall.SC_notifyMallRefresh { ");
			stringBuilder.Append("mallBuyCountRecords=");
			stringBuilder.Append(DictionaryExtensions.ToString(mallBuyCountRecords));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyMallStartSellTime : MessageNotify
	{
		private Dictionary<int, int> mallStartSellTime;

		public NotifyMallStartSellTime(Dictionary<int, int> mallStartSellTime)
		{
			this.mallStartSellTime = ((mallStartSellTime == null) ? null : new Dictionary<int, int>(mallStartSellTime));
		}

		public override int GetMessageId()
		{
			return 1805;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1805;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_map_int_int(mallStartSellTime);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Mall.SC_notifyMallStartSellTime { ");
			stringBuilder.Append("mallStartSellTime=");
			stringBuilder.Append(DictionaryExtensions.ToString(mallStartSellTime));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyPayInfo : MessageNotify
	{
		private Dictionary<int, int> payCount;

		public NotifyPayInfo(Dictionary<int, int> payCount)
		{
			this.payCount = ((payCount == null) ? null : new Dictionary<int, int>(payCount));
		}

		public override int GetMessageId()
		{
			return 1806;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1806;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_map_int_int(payCount);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Mall.SC_notifyPayInfo { ");
			stringBuilder.Append("payCount=");
			stringBuilder.Append(DictionaryExtensions.ToString(payCount));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyMonthCard : MessageNotify
	{
		private Dictionary<int, int> monthCard;

		public NotifyMonthCard(Dictionary<int, int> monthCard)
		{
			this.monthCard = ((monthCard == null) ? null : new Dictionary<int, int>(monthCard));
		}

		public override int GetMessageId()
		{
			return 1807;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1807;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_map_int_int(monthCard);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Mall.SC_notifyMonthCard { ");
			stringBuilder.Append("monthCard=");
			stringBuilder.Append(DictionaryExtensions.ToString(monthCard));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyRecharge : MessageNotify
	{
		private NotifyRechargePOD notifyRechargePOD;

		public NotifyRecharge(NotifyRechargePOD notifyRechargePOD)
		{
			this.notifyRechargePOD = notifyRechargePOD;
		}

		public override int GetMessageId()
		{
			return 1808;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1808;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_pod(notifyRechargePOD);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Mall.SC_notifyRecharge { ");
			stringBuilder.Append("notifyRechargePOD=");
			stringBuilder.Append(notifyRechargePOD);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	private class BuyRequest : IReceiveMessage, IMessage
	{
		internal int mallItemCid;

		internal int num;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			mallItemCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			num = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1802;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Mall.buy");
			stringBuilder.Append(", mallItemCid=");
			stringBuilder.Append(mallItemCid);
			stringBuilder.Append(", num=");
			stringBuilder.Append(num);
			return stringBuilder.ToString();
		}
	}

	Dictionary<int, MessageHandler> INetServerModule.GetModuleFunction()
	{
		return new Dictionary<int, MessageHandler> { 
		{
			1802,
			(ISession session, IReceiveMessage data) =>
			{
				BuyRequest buyRequest = (BuyRequest)data;
				return CS_buy(session, buyRequest.mallItemCid, buyRequest.num);
			}
		} };
	}

	Dictionary<int, Func<IReceiveMessage>> INetServerModule.GetModuleRequest()
	{
		return new Dictionary<int, Func<IReceiveMessage>> { 
		{
			1802,
			() => new BuyRequest()
		} };
	}

	protected BuyResult CS_buy(ISession session, int mallItemCid, int num);

	BuyResult SC_buyResult(Task<BuyResult> future)
	{
		return new BuyResult(future);
	}

	BuyResult SC_buyResult(int code, List<ItemShowPOD> getItems)
	{
		return new BuyResult(code, getItems);
	}

	BuyResult SC_buyResult(int code)
	{
		return new BuyResult(code);
	}

	bool SC_notifyMallRefresh(ISession session, Dictionary<int, int> mallBuyCountRecords)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyMallRefresh(mallBuyCountRecords));
	}

	void SC_notifyMallRefresh_Broadcast(List<ISession> sessions, Dictionary<int, int> mallBuyCountRecords)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyMallRefresh(mallBuyCountRecords));
	}

	bool SC_notifyMallStartSellTime(ISession session, Dictionary<int, int> mallStartSellTime)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyMallStartSellTime(mallStartSellTime));
	}

	void SC_notifyMallStartSellTime_Broadcast(List<ISession> sessions, Dictionary<int, int> mallStartSellTime)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyMallStartSellTime(mallStartSellTime));
	}

	bool SC_notifyPayInfo(ISession session, Dictionary<int, int> payCount)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyPayInfo(payCount));
	}

	void SC_notifyPayInfo_Broadcast(List<ISession> sessions, Dictionary<int, int> payCount)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyPayInfo(payCount));
	}

	bool SC_notifyMonthCard(ISession session, Dictionary<int, int> monthCard)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyMonthCard(monthCard));
	}

	void SC_notifyMonthCard_Broadcast(List<ISession> sessions, Dictionary<int, int> monthCard)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyMonthCard(monthCard));
	}

	bool SC_notifyRecharge(ISession session, NotifyRechargePOD notifyRechargePOD)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyRecharge(notifyRechargePOD));
	}

	void SC_notifyRecharge_Broadcast(List<ISession> sessions, NotifyRechargePOD notifyRechargePOD)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyRecharge(notifyRechargePOD));
	}
}
