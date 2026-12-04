using System.Collections.Generic;
using System.Text;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Client;

public interface CNetLottery : INetClientModule
{
	public struct LotteryResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public LotteryPOD lotteryPOD;

		public List<LotteryCardPOD> cards;

		public Dictionary<int, int> lotteryInsureCount;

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
			lotteryPOD = (inputStream.HasRemaining() ? inputStream.Read_pod(LotteryPOD.DynamicFactory) : null);
			cards = (inputStream.HasRemaining() ? inputStream.Read_list_pod(LotteryCardPOD.DynamicFactory) : null);
			lotteryInsureCount = (inputStream.HasRemaining() ? inputStream.Read_map_int_int() : null);
		}

		public int GetMessageId()
		{
			return 3604;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Lottery.lotteryResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", lotteryPOD=");
			stringBuilder.Append(lotteryPOD);
			stringBuilder.Append(", cards=");
			stringBuilder.Append(ListExtensions.ToString(cards));
			stringBuilder.Append(", lotteryInsureCount=");
			stringBuilder.Append(DictionaryExtensions.ToString(lotteryInsureCount));
			return stringBuilder.ToString();
		}
	}

	public struct GetLotteryHistoryResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public List<LotteryHistoryPOD> historys;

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
			historys = (inputStream.HasRemaining() ? inputStream.Read_list_pod(LotteryHistoryPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 3605;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Lottery.getLotteryHistoryResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", historys=");
			stringBuilder.Append(ListExtensions.ToString(historys));
			return stringBuilder.ToString();
		}
	}

	public struct NotifyLotteryUpdateData : IReceiveMessage, IMessage
	{
		public LotteryPOD lottery;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			lottery = (inputStream.HasRemaining() ? inputStream.Read_pod(LotteryPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 3606;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Lottery.notifyLotteryUpdate");
			stringBuilder.Append(", lottery=");
			stringBuilder.Append(lottery);
			return stringBuilder.ToString();
		}
	}

	ISession GetSession();

	Dictionary<int, Package2MessageWrapper> INetClientModule.GetModuleFunction()
	{
		MessageWrapper.MessageFunction lotteryResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<LotteryResultData> messageWrapper = (MessageWrapper<LotteryResultData>)wrapper;
			SC_lotteryResult(session, ref messageWrapper.message);
			MessageWrapperPool<LotteryResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction getLotteryHistoryResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<GetLotteryHistoryResultData> messageWrapper = (MessageWrapper<GetLotteryHistoryResultData>)wrapper;
			SC_getLotteryHistoryResult(session, ref messageWrapper.message);
			MessageWrapperPool<GetLotteryHistoryResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyLotteryUpdate_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyLotteryUpdateData> messageWrapper = (MessageWrapper<NotifyLotteryUpdateData>)wrapper;
			SC_notifyLotteryUpdate(session, messageWrapper.message.lottery);
			MessageWrapperPool<NotifyLotteryUpdateData>.Put(messageWrapper);
		};
		return new Dictionary<int, Package2MessageWrapper>
		{
			{
				3604,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<LotteryResultData> messageWrapper = MessageWrapperPool<LotteryResultData>.Get();
					messageWrapper.Init(session, lotteryResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				3605,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<GetLotteryHistoryResultData> messageWrapper = MessageWrapperPool<GetLotteryHistoryResultData>.Get();
					messageWrapper.Init(session, getLotteryHistoryResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				3606,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyLotteryUpdateData> messageWrapper = MessageWrapperPool<NotifyLotteryUpdateData>.Get();
					messageWrapper.Init(session, notifyLotteryUpdate_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			}
		};
	}

	void SC_lotteryResult(ISession session, ref LotteryResultData message)
	{
		_SC_lotteryResult(session, ref message);
	}

	void _SC_lotteryResult(ISession session, ref LotteryResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(3604, message.code);
		Singleton<MsgAsyncAwaiter<LotteryResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_getLotteryHistoryResult(ISession session, ref GetLotteryHistoryResultData message)
	{
		_SC_getLotteryHistoryResult(session, ref message);
	}

	void _SC_getLotteryHistoryResult(ISession session, ref GetLotteryHistoryResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(3605, message.code);
		Singleton<MsgAsyncAwaiter<GetLotteryHistoryResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	protected void SC_notifyLotteryUpdate(ISession session, LotteryPOD lottery);

	UniTask<LotteryResultData> CS_lottery(int lotteryCid, int count)
	{
		return _CS_lottery(lotteryCid, count);
	}

	UniTask<LotteryResultData> _CS_lottery(int lotteryCid, int count)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<LotteryResultData>(default);
		}
		UniTask<LotteryResultData> result = Singleton<MsgAsyncAwaiter<LotteryResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_lottery(lotteryCid, count));
			NetProtocolHelper.beginCallRequest?.Invoke(3604);
		}
		return result;
	}

	static SendPackage Pack_for_lottery(int lotteryCid, int count)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 3602;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(lotteryCid);
		outputStream.Write_int(count);
		return sendPackage;
	}

	UniTask<GetLotteryHistoryResultData> CS_getLotteryHistory(int insureId)
	{
		return _CS_getLotteryHistory(insureId);
	}

	UniTask<GetLotteryHistoryResultData> _CS_getLotteryHistory(int insureId)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<GetLotteryHistoryResultData>(default);
		}
		UniTask<GetLotteryHistoryResultData> result = Singleton<MsgAsyncAwaiter<GetLotteryHistoryResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_getLotteryHistory(insureId));
			NetProtocolHelper.beginCallRequest?.Invoke(3605);
		}
		return result;
	}

	static SendPackage Pack_for_getLotteryHistory(int insureId)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 3603;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(insureId);
		return sendPackage;
	}
}
