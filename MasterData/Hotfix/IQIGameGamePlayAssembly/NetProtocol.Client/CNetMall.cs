using System.Collections.Generic;
using System.Text;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Client;

public interface CNetMall : INetClientModule
{
	public struct BuyResultData : IReceiveMessage, IMessage
	{
		private int? _code;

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
			getItems = (inputStream.HasRemaining() ? inputStream.Read_list_pod(ItemShowPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 1803;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Mall.buyResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", getItems=");
			stringBuilder.Append(ListExtensions.ToString(getItems));
			return stringBuilder.ToString();
		}
	}

	public struct NotifyMallRefreshData : IReceiveMessage, IMessage
	{
		public Dictionary<int, int> mallBuyCountRecords;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			mallBuyCountRecords = (inputStream.HasRemaining() ? inputStream.Read_map_int_int() : null);
		}

		public int GetMessageId()
		{
			return 1804;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Mall.notifyMallRefresh");
			stringBuilder.Append(", mallBuyCountRecords=");
			stringBuilder.Append(DictionaryExtensions.ToString(mallBuyCountRecords));
			return stringBuilder.ToString();
		}
	}

	public struct NotifyMallStartSellTimeData : IReceiveMessage, IMessage
	{
		public Dictionary<int, int> mallStartSellTime;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			mallStartSellTime = (inputStream.HasRemaining() ? inputStream.Read_map_int_int() : null);
		}

		public int GetMessageId()
		{
			return 1805;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Mall.notifyMallStartSellTime");
			stringBuilder.Append(", mallStartSellTime=");
			stringBuilder.Append(DictionaryExtensions.ToString(mallStartSellTime));
			return stringBuilder.ToString();
		}
	}

	public struct NotifyPayInfoData : IReceiveMessage, IMessage
	{
		public Dictionary<int, int> payCount;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			payCount = (inputStream.HasRemaining() ? inputStream.Read_map_int_int() : null);
		}

		public int GetMessageId()
		{
			return 1806;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Mall.notifyPayInfo");
			stringBuilder.Append(", payCount=");
			stringBuilder.Append(DictionaryExtensions.ToString(payCount));
			return stringBuilder.ToString();
		}
	}

	public struct NotifyMonthCardData : IReceiveMessage, IMessage
	{
		public Dictionary<int, int> monthCard;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			monthCard = (inputStream.HasRemaining() ? inputStream.Read_map_int_int() : null);
		}

		public int GetMessageId()
		{
			return 1807;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Mall.notifyMonthCard");
			stringBuilder.Append(", monthCard=");
			stringBuilder.Append(DictionaryExtensions.ToString(monthCard));
			return stringBuilder.ToString();
		}
	}

	public struct NotifyRechargeData : IReceiveMessage, IMessage
	{
		public NotifyRechargePOD notifyRechargePOD;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			notifyRechargePOD = (inputStream.HasRemaining() ? inputStream.Read_pod(NotifyRechargePOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 1808;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Mall.notifyRecharge");
			stringBuilder.Append(", notifyRechargePOD=");
			stringBuilder.Append(notifyRechargePOD);
			return stringBuilder.ToString();
		}
	}

	ISession GetSession();

	Dictionary<int, Package2MessageWrapper> INetClientModule.GetModuleFunction()
	{
		MessageWrapper.MessageFunction buyResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<BuyResultData> messageWrapper = (MessageWrapper<BuyResultData>)wrapper;
			SC_buyResult(session, ref messageWrapper.message);
			MessageWrapperPool<BuyResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyMallRefresh_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyMallRefreshData> messageWrapper = (MessageWrapper<NotifyMallRefreshData>)wrapper;
			SC_notifyMallRefresh(session, messageWrapper.message.mallBuyCountRecords);
			MessageWrapperPool<NotifyMallRefreshData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyMallStartSellTime_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyMallStartSellTimeData> messageWrapper = (MessageWrapper<NotifyMallStartSellTimeData>)wrapper;
			SC_notifyMallStartSellTime(session, messageWrapper.message.mallStartSellTime);
			MessageWrapperPool<NotifyMallStartSellTimeData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyPayInfo_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyPayInfoData> messageWrapper = (MessageWrapper<NotifyPayInfoData>)wrapper;
			SC_notifyPayInfo(session, messageWrapper.message.payCount);
			MessageWrapperPool<NotifyPayInfoData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyMonthCard_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyMonthCardData> messageWrapper = (MessageWrapper<NotifyMonthCardData>)wrapper;
			SC_notifyMonthCard(session, messageWrapper.message.monthCard);
			MessageWrapperPool<NotifyMonthCardData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyRecharge_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyRechargeData> messageWrapper = (MessageWrapper<NotifyRechargeData>)wrapper;
			SC_notifyRecharge(session, messageWrapper.message.notifyRechargePOD);
			MessageWrapperPool<NotifyRechargeData>.Put(messageWrapper);
		};
		return new Dictionary<int, Package2MessageWrapper>
		{
			{
				1803,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<BuyResultData> messageWrapper = MessageWrapperPool<BuyResultData>.Get();
					messageWrapper.Init(session, buyResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1804,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyMallRefreshData> messageWrapper = MessageWrapperPool<NotifyMallRefreshData>.Get();
					messageWrapper.Init(session, notifyMallRefresh_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1805,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyMallStartSellTimeData> messageWrapper = MessageWrapperPool<NotifyMallStartSellTimeData>.Get();
					messageWrapper.Init(session, notifyMallStartSellTime_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1806,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyPayInfoData> messageWrapper = MessageWrapperPool<NotifyPayInfoData>.Get();
					messageWrapper.Init(session, notifyPayInfo_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1807,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyMonthCardData> messageWrapper = MessageWrapperPool<NotifyMonthCardData>.Get();
					messageWrapper.Init(session, notifyMonthCard_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1808,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyRechargeData> messageWrapper = MessageWrapperPool<NotifyRechargeData>.Get();
					messageWrapper.Init(session, notifyRecharge_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			}
		};
	}

	void SC_buyResult(ISession session, ref BuyResultData message)
	{
		_SC_buyResult(session, ref message);
	}

	void _SC_buyResult(ISession session, ref BuyResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1803, message.code);
		Singleton<MsgAsyncAwaiter<BuyResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	protected void SC_notifyMallRefresh(ISession session, Dictionary<int, int> mallBuyCountRecords);

	protected void SC_notifyMallStartSellTime(ISession session, Dictionary<int, int> mallStartSellTime);

	protected void SC_notifyPayInfo(ISession session, Dictionary<int, int> payCount);

	protected void SC_notifyMonthCard(ISession session, Dictionary<int, int> monthCard);

	protected void SC_notifyRecharge(ISession session, NotifyRechargePOD notifyRechargePOD);

	UniTask<BuyResultData> CS_buy(int mallItemCid, int num)
	{
		return _CS_buy(mallItemCid, num);
	}

	UniTask<BuyResultData> _CS_buy(int mallItemCid, int num)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<BuyResultData>(default);
		}
		UniTask<BuyResultData> result = Singleton<MsgAsyncAwaiter<BuyResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_buy(mallItemCid, num));
			NetProtocolHelper.beginCallRequest?.Invoke(1803);
		}
		return result;
	}

	static SendPackage Pack_for_buy(int mallItemCid, int num)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1802;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(mallItemCid);
		outputStream.Write_int(num);
		return sendPackage;
	}
}
