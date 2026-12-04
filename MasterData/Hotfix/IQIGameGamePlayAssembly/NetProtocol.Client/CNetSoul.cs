using System.Collections.Generic;
using System.Text;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Client;

public interface CNetSoul : INetClientModule
{
	public struct NotifySoulActiveData : IReceiveMessage, IMessage
	{
		public SoulPOD soulPOD;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			soulPOD = (inputStream.HasRemaining() ? inputStream.Read_pod(SoulPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 2802;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Soul.notifySoulActive");
			stringBuilder.Append(", soulPOD=");
			stringBuilder.Append(soulPOD);
			return stringBuilder.ToString();
		}
	}

	public struct NotifySoulFavorChangeData : IReceiveMessage, IMessage
	{
		public int soulCid;

		public int favor;

		public int favorLevel;

		public int favorMaxLv;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			soulCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			favor = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			favorLevel = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			favorMaxLv = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 2803;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Soul.notifySoulFavorChange");
			stringBuilder.Append(", soulCid=");
			stringBuilder.Append(soulCid);
			stringBuilder.Append(", favor=");
			stringBuilder.Append(favor);
			stringBuilder.Append(", favorLevel=");
			stringBuilder.Append(favorLevel);
			stringBuilder.Append(", favorMaxLv=");
			stringBuilder.Append(favorMaxLv);
			return stringBuilder.ToString();
		}
	}

	public struct SetSoulBackgroundResultData : IReceiveMessage, IMessage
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
			return 2805;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Soul.setSoulBackgroundResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct GiveGiftResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public bool spAddition;

		public int addFavor;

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
			spAddition = inputStream.HasRemaining() && inputStream.Read_boolean();
			addFavor = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 2807;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Soul.giveGiftResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", spAddition=");
			stringBuilder.Append(spAddition);
			stringBuilder.Append(", addFavor=");
			stringBuilder.Append(addFavor);
			return stringBuilder.ToString();
		}
	}

	public struct ActiveMemoryResultData : IReceiveMessage, IMessage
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
			return 2810;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Soul.activeMemoryResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct GetMemoryRewardsResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public List<ItemShowPOD> showRewards;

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
			showRewards = (inputStream.HasRemaining() ? inputStream.Read_list_pod(ItemShowPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 2811;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Soul.getMemoryRewardsResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", showRewards=");
			stringBuilder.Append(ListExtensions.ToString(showRewards));
			return stringBuilder.ToString();
		}
	}

	public struct ActivePlotGroupResultData : IReceiveMessage, IMessage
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
			return 2815;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Soul.activePlotGroupResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct AcceptPlotChapterQuestResultData : IReceiveMessage, IMessage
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
			return 2816;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Soul.acceptPlotChapterQuestResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct CompletedPlotChapterResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public List<ItemShowPOD> showRewards;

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
			showRewards = (inputStream.HasRemaining() ? inputStream.Read_list_pod(ItemShowPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 2817;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Soul.completedPlotChapterResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", showRewards=");
			stringBuilder.Append(ListExtensions.ToString(showRewards));
			return stringBuilder.ToString();
		}
	}

	public struct DatingResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public int datingCid;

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
			datingCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 2819;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Soul.datingResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", datingCid=");
			stringBuilder.Append(datingCid);
			return stringBuilder.ToString();
		}
	}

	ISession GetSession();

	Dictionary<int, Package2MessageWrapper> INetClientModule.GetModuleFunction()
	{
		MessageWrapper.MessageFunction notifySoulActive_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifySoulActiveData> messageWrapper = (MessageWrapper<NotifySoulActiveData>)wrapper;
			SC_notifySoulActive(session, messageWrapper.message.soulPOD);
			MessageWrapperPool<NotifySoulActiveData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifySoulFavorChange_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifySoulFavorChangeData> messageWrapper = (MessageWrapper<NotifySoulFavorChangeData>)wrapper;
			SC_notifySoulFavorChange(session, messageWrapper.message.soulCid, messageWrapper.message.favor, messageWrapper.message.favorLevel, messageWrapper.message.favorMaxLv);
			MessageWrapperPool<NotifySoulFavorChangeData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction setSoulBackgroundResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<SetSoulBackgroundResultData> messageWrapper = (MessageWrapper<SetSoulBackgroundResultData>)wrapper;
			SC_setSoulBackgroundResult(session, ref messageWrapper.message);
			MessageWrapperPool<SetSoulBackgroundResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction giveGiftResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<GiveGiftResultData> messageWrapper = (MessageWrapper<GiveGiftResultData>)wrapper;
			SC_giveGiftResult(session, ref messageWrapper.message);
			MessageWrapperPool<GiveGiftResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction activeMemoryResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<ActiveMemoryResultData> messageWrapper = (MessageWrapper<ActiveMemoryResultData>)wrapper;
			SC_activeMemoryResult(session, ref messageWrapper.message);
			MessageWrapperPool<ActiveMemoryResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction getMemoryRewardsResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<GetMemoryRewardsResultData> messageWrapper = (MessageWrapper<GetMemoryRewardsResultData>)wrapper;
			SC_getMemoryRewardsResult(session, ref messageWrapper.message);
			MessageWrapperPool<GetMemoryRewardsResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction activePlotGroupResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<ActivePlotGroupResultData> messageWrapper = (MessageWrapper<ActivePlotGroupResultData>)wrapper;
			SC_activePlotGroupResult(session, ref messageWrapper.message);
			MessageWrapperPool<ActivePlotGroupResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction acceptPlotChapterQuestResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<AcceptPlotChapterQuestResultData> messageWrapper = (MessageWrapper<AcceptPlotChapterQuestResultData>)wrapper;
			SC_acceptPlotChapterQuestResult(session, ref messageWrapper.message);
			MessageWrapperPool<AcceptPlotChapterQuestResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction completedPlotChapterResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<CompletedPlotChapterResultData> messageWrapper = (MessageWrapper<CompletedPlotChapterResultData>)wrapper;
			SC_completedPlotChapterResult(session, ref messageWrapper.message);
			MessageWrapperPool<CompletedPlotChapterResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction datingResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<DatingResultData> messageWrapper = (MessageWrapper<DatingResultData>)wrapper;
			SC_datingResult(session, ref messageWrapper.message);
			MessageWrapperPool<DatingResultData>.Put(messageWrapper);
		};
		return new Dictionary<int, Package2MessageWrapper>
		{
			{
				2802,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifySoulActiveData> messageWrapper = MessageWrapperPool<NotifySoulActiveData>.Get();
					messageWrapper.Init(session, notifySoulActive_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2803,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifySoulFavorChangeData> messageWrapper = MessageWrapperPool<NotifySoulFavorChangeData>.Get();
					messageWrapper.Init(session, notifySoulFavorChange_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2805,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<SetSoulBackgroundResultData> messageWrapper = MessageWrapperPool<SetSoulBackgroundResultData>.Get();
					messageWrapper.Init(session, setSoulBackgroundResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2807,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<GiveGiftResultData> messageWrapper = MessageWrapperPool<GiveGiftResultData>.Get();
					messageWrapper.Init(session, giveGiftResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2810,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<ActiveMemoryResultData> messageWrapper = MessageWrapperPool<ActiveMemoryResultData>.Get();
					messageWrapper.Init(session, activeMemoryResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2811,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<GetMemoryRewardsResultData> messageWrapper = MessageWrapperPool<GetMemoryRewardsResultData>.Get();
					messageWrapper.Init(session, getMemoryRewardsResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2815,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<ActivePlotGroupResultData> messageWrapper = MessageWrapperPool<ActivePlotGroupResultData>.Get();
					messageWrapper.Init(session, activePlotGroupResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2816,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<AcceptPlotChapterQuestResultData> messageWrapper = MessageWrapperPool<AcceptPlotChapterQuestResultData>.Get();
					messageWrapper.Init(session, acceptPlotChapterQuestResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2817,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<CompletedPlotChapterResultData> messageWrapper = MessageWrapperPool<CompletedPlotChapterResultData>.Get();
					messageWrapper.Init(session, completedPlotChapterResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2819,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<DatingResultData> messageWrapper = MessageWrapperPool<DatingResultData>.Get();
					messageWrapper.Init(session, datingResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			}
		};
	}

	protected void SC_notifySoulActive(ISession session, SoulPOD soulPOD);

	protected void SC_notifySoulFavorChange(ISession session, int soulCid, int favor, int favorLevel, int favorMaxLv);

	void SC_setSoulBackgroundResult(ISession session, ref SetSoulBackgroundResultData message)
	{
		_SC_setSoulBackgroundResult(session, ref message);
	}

	void _SC_setSoulBackgroundResult(ISession session, ref SetSoulBackgroundResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(2805, message.code);
		Singleton<MsgAsyncAwaiter<SetSoulBackgroundResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_giveGiftResult(ISession session, ref GiveGiftResultData message)
	{
		_SC_giveGiftResult(session, ref message);
	}

	void _SC_giveGiftResult(ISession session, ref GiveGiftResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(2807, message.code);
		Singleton<MsgAsyncAwaiter<GiveGiftResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_activeMemoryResult(ISession session, ref ActiveMemoryResultData message)
	{
		_SC_activeMemoryResult(session, ref message);
	}

	void _SC_activeMemoryResult(ISession session, ref ActiveMemoryResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(2810, message.code);
		Singleton<MsgAsyncAwaiter<ActiveMemoryResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_getMemoryRewardsResult(ISession session, ref GetMemoryRewardsResultData message)
	{
		_SC_getMemoryRewardsResult(session, ref message);
	}

	void _SC_getMemoryRewardsResult(ISession session, ref GetMemoryRewardsResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(2811, message.code);
		Singleton<MsgAsyncAwaiter<GetMemoryRewardsResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_activePlotGroupResult(ISession session, ref ActivePlotGroupResultData message)
	{
		_SC_activePlotGroupResult(session, ref message);
	}

	void _SC_activePlotGroupResult(ISession session, ref ActivePlotGroupResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(2815, message.code);
		Singleton<MsgAsyncAwaiter<ActivePlotGroupResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_acceptPlotChapterQuestResult(ISession session, ref AcceptPlotChapterQuestResultData message)
	{
		_SC_acceptPlotChapterQuestResult(session, ref message);
	}

	void _SC_acceptPlotChapterQuestResult(ISession session, ref AcceptPlotChapterQuestResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(2816, message.code);
		Singleton<MsgAsyncAwaiter<AcceptPlotChapterQuestResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_completedPlotChapterResult(ISession session, ref CompletedPlotChapterResultData message)
	{
		_SC_completedPlotChapterResult(session, ref message);
	}

	void _SC_completedPlotChapterResult(ISession session, ref CompletedPlotChapterResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(2817, message.code);
		Singleton<MsgAsyncAwaiter<CompletedPlotChapterResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_datingResult(ISession session, ref DatingResultData message)
	{
		_SC_datingResult(session, ref message);
	}

	void _SC_datingResult(ISession session, ref DatingResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(2819, message.code);
		Singleton<MsgAsyncAwaiter<DatingResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	UniTask<SetSoulBackgroundResultData> CS_setSoulBackground(int cid)
	{
		return _CS_setSoulBackground(cid);
	}

	UniTask<SetSoulBackgroundResultData> _CS_setSoulBackground(int cid)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<SetSoulBackgroundResultData>(default);
		}
		UniTask<SetSoulBackgroundResultData> result = Singleton<MsgAsyncAwaiter<SetSoulBackgroundResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_setSoulBackground(cid));
			NetProtocolHelper.beginCallRequest?.Invoke(2805);
		}
		return result;
	}

	static SendPackage Pack_for_setSoulBackground(int cid)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2804;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(cid);
		return sendPackage;
	}

	UniTask<GiveGiftResultData> CS_giveGift(int soulCid, int giftCid, int count)
	{
		return _CS_giveGift(soulCid, giftCid, count);
	}

	UniTask<GiveGiftResultData> _CS_giveGift(int soulCid, int giftCid, int count)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<GiveGiftResultData>(default);
		}
		UniTask<GiveGiftResultData> result = Singleton<MsgAsyncAwaiter<GiveGiftResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_giveGift(soulCid, giftCid, count));
			NetProtocolHelper.beginCallRequest?.Invoke(2807);
		}
		return result;
	}

	static SendPackage Pack_for_giveGift(int soulCid, int giftCid, int count)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2806;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(soulCid);
		outputStream.Write_int(giftCid);
		outputStream.Write_int(count);
		return sendPackage;
	}

	UniTask<ActiveMemoryResultData> CS_activeMemory(int chapterCid)
	{
		return _CS_activeMemory(chapterCid);
	}

	UniTask<ActiveMemoryResultData> _CS_activeMemory(int chapterCid)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<ActiveMemoryResultData>(default);
		}
		UniTask<ActiveMemoryResultData> result = Singleton<MsgAsyncAwaiter<ActiveMemoryResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_activeMemory(chapterCid));
			NetProtocolHelper.beginCallRequest?.Invoke(2810);
		}
		return result;
	}

	static SendPackage Pack_for_activeMemory(int chapterCid)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2808;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(chapterCid);
		return sendPackage;
	}

	UniTask<GetMemoryRewardsResultData> CS_getMemoryRewards(int chapterCid)
	{
		return _CS_getMemoryRewards(chapterCid);
	}

	UniTask<GetMemoryRewardsResultData> _CS_getMemoryRewards(int chapterCid)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<GetMemoryRewardsResultData>(default);
		}
		UniTask<GetMemoryRewardsResultData> result = Singleton<MsgAsyncAwaiter<GetMemoryRewardsResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_getMemoryRewards(chapterCid));
			NetProtocolHelper.beginCallRequest?.Invoke(2811);
		}
		return result;
	}

	static SendPackage Pack_for_getMemoryRewards(int chapterCid)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2809;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(chapterCid);
		return sendPackage;
	}

	UniTask<ActivePlotGroupResultData> CS_activePlotGroup(int groupCid)
	{
		return _CS_activePlotGroup(groupCid);
	}

	UniTask<ActivePlotGroupResultData> _CS_activePlotGroup(int groupCid)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<ActivePlotGroupResultData>(default);
		}
		UniTask<ActivePlotGroupResultData> result = Singleton<MsgAsyncAwaiter<ActivePlotGroupResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_activePlotGroup(groupCid));
			NetProtocolHelper.beginCallRequest?.Invoke(2815);
		}
		return result;
	}

	static SendPackage Pack_for_activePlotGroup(int groupCid)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2812;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(groupCid);
		return sendPackage;
	}

	UniTask<AcceptPlotChapterQuestResultData> CS_acceptPlotChapterQuest(int plotCid)
	{
		return _CS_acceptPlotChapterQuest(plotCid);
	}

	UniTask<AcceptPlotChapterQuestResultData> _CS_acceptPlotChapterQuest(int plotCid)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<AcceptPlotChapterQuestResultData>(default);
		}
		UniTask<AcceptPlotChapterQuestResultData> result = Singleton<MsgAsyncAwaiter<AcceptPlotChapterQuestResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_acceptPlotChapterQuest(plotCid));
			NetProtocolHelper.beginCallRequest?.Invoke(2816);
		}
		return result;
	}

	static SendPackage Pack_for_acceptPlotChapterQuest(int plotCid)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2813;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(plotCid);
		return sendPackage;
	}

	UniTask<CompletedPlotChapterResultData> CS_completedPlotChapter(int plotCid)
	{
		return _CS_completedPlotChapter(plotCid);
	}

	UniTask<CompletedPlotChapterResultData> _CS_completedPlotChapter(int plotCid)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<CompletedPlotChapterResultData>(default);
		}
		UniTask<CompletedPlotChapterResultData> result = Singleton<MsgAsyncAwaiter<CompletedPlotChapterResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_completedPlotChapter(plotCid));
			NetProtocolHelper.beginCallRequest?.Invoke(2817);
		}
		return result;
	}

	static SendPackage Pack_for_completedPlotChapter(int plotCid)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2814;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(plotCid);
		return sendPackage;
	}

	UniTask<DatingResultData> CS_dating(int soulCid, int placeCid)
	{
		return _CS_dating(soulCid, placeCid);
	}

	UniTask<DatingResultData> _CS_dating(int soulCid, int placeCid)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<DatingResultData>(default);
		}
		UniTask<DatingResultData> result = Singleton<MsgAsyncAwaiter<DatingResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_dating(soulCid, placeCid));
			NetProtocolHelper.beginCallRequest?.Invoke(2819);
		}
		return result;
	}

	static SendPackage Pack_for_dating(int soulCid, int placeCid)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2818;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(soulCid);
		outputStream.Write_int(placeCid);
		return sendPackage;
	}
}
