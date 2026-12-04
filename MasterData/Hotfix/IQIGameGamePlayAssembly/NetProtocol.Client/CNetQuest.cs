using System.Collections.Generic;
using System.Text;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.Enum;
using NetProtocol.POD;

namespace NetProtocol.Client;

public interface CNetQuest : INetClientModule
{
	public struct AcceptQuestResultData : IReceiveMessage, IMessage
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
			return 2007;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Quest.acceptQuestResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct CommitQuestResultData : IReceiveMessage, IMessage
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
			return 2008;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Quest.commitQuestResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct GiveUpQuestResultData : IReceiveMessage, IMessage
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
			return 2009;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Quest.giveUpQuestResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct GetPhaseRewardResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public Dictionary<int, int> successPhasess;

		public List<ItemShowPOD> awards;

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
			successPhasess = (inputStream.HasRemaining() ? inputStream.Read_map_int_int() : null);
			awards = (inputStream.HasRemaining() ? inputStream.Read_list_pod(ItemShowPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 2010;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Quest.getPhaseRewardResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", successPhasess=");
			stringBuilder.Append(DictionaryExtensions.ToString(successPhasess));
			stringBuilder.Append(", awards=");
			stringBuilder.Append(ListExtensions.ToString(awards));
			return stringBuilder.ToString();
		}
	}

	public struct SetTrackQuestResultData : IReceiveMessage, IMessage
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
			return 2011;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Quest.setTrackQuestResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyAcceptQuestData : IReceiveMessage, IMessage
	{
		public List<QuestPOD> quests;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			quests = (inputStream.HasRemaining() ? inputStream.Read_list_pod(QuestPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 2012;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Quest.notifyAcceptQuest");
			stringBuilder.Append(", quests=");
			stringBuilder.Append(ListExtensions.ToString(quests));
			return stringBuilder.ToString();
		}
	}

	public struct NotifyUpdateQuestData : IReceiveMessage, IMessage
	{
		public QuestPOD questPOD;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			questPOD = (inputStream.HasRemaining() ? inputStream.Read_pod(QuestPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 2013;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Quest.notifyUpdateQuest");
			stringBuilder.Append(", questPOD=");
			stringBuilder.Append(questPOD);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyRemoveQuestData : IReceiveMessage, IMessage
	{
		public List<int> cids;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			cids = (inputStream.HasRemaining() ? inputStream.Read_list_int() : null);
		}

		public int GetMessageId()
		{
			return 2014;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Quest.notifyRemoveQuest");
			stringBuilder.Append(", cids=");
			stringBuilder.Append(ListExtensions.ToString(cids));
			return stringBuilder.ToString();
		}
	}

	public struct NotifyCommitQuestData : IReceiveMessage, IMessage
	{
		public List<int> cids;

		public List<ItemShowPOD> awards;

		public QuestCommitOp op;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			cids = (inputStream.HasRemaining() ? inputStream.Read_list_int() : null);
			awards = (inputStream.HasRemaining() ? inputStream.Read_list_pod(ItemShowPOD.DynamicFactory) : null);
			op = (QuestCommitOp)(inputStream.HasRemaining() ? inputStream.Read_byte() : 0);
		}

		public int GetMessageId()
		{
			return 2015;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Quest.notifyCommitQuest");
			stringBuilder.Append(", cids=");
			stringBuilder.Append(ListExtensions.ToString(cids));
			stringBuilder.Append(", awards=");
			stringBuilder.Append(ListExtensions.ToString(awards));
			stringBuilder.Append(", op=");
			stringBuilder.Append(op);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyCommittedQuestListData : IReceiveMessage, IMessage
	{
		public List<int> cids;

		public bool remove;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			cids = (inputStream.HasRemaining() ? inputStream.Read_list_int() : null);
			remove = inputStream.HasRemaining() && inputStream.Read_boolean();
		}

		public int GetMessageId()
		{
			return 2016;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Quest.notifyCommittedQuestList");
			stringBuilder.Append(", cids=");
			stringBuilder.Append(ListExtensions.ToString(cids));
			stringBuilder.Append(", remove=");
			stringBuilder.Append(remove);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyGivenUpQuestListData : IReceiveMessage, IMessage
	{
		public List<int> cids;

		public bool remove;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			cids = (inputStream.HasRemaining() ? inputStream.Read_list_int() : null);
			remove = inputStream.HasRemaining() && inputStream.Read_boolean();
		}

		public int GetMessageId()
		{
			return 2017;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Quest.notifyGivenUpQuestList");
			stringBuilder.Append(", cids=");
			stringBuilder.Append(ListExtensions.ToString(cids));
			stringBuilder.Append(", remove=");
			stringBuilder.Append(remove);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyTrackQuestData : IReceiveMessage, IMessage
	{
		public int cid;

		public bool add;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			cid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			add = inputStream.HasRemaining() && inputStream.Read_boolean();
		}

		public int GetMessageId()
		{
			return 2018;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Quest.notifyTrackQuest");
			stringBuilder.Append(", cid=");
			stringBuilder.Append(cid);
			stringBuilder.Append(", add=");
			stringBuilder.Append(add);
			return stringBuilder.ToString();
		}
	}

	public struct RetryQuestResultData : IReceiveMessage, IMessage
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
			return 2020;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Quest.retryQuestResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	ISession GetSession();

	Dictionary<int, Package2MessageWrapper> INetClientModule.GetModuleFunction()
	{
		MessageWrapper.MessageFunction acceptQuestResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<AcceptQuestResultData> messageWrapper = (MessageWrapper<AcceptQuestResultData>)wrapper;
			SC_acceptQuestResult(session, ref messageWrapper.message);
			MessageWrapperPool<AcceptQuestResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction commitQuestResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<CommitQuestResultData> messageWrapper = (MessageWrapper<CommitQuestResultData>)wrapper;
			SC_commitQuestResult(session, ref messageWrapper.message);
			MessageWrapperPool<CommitQuestResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction giveUpQuestResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<GiveUpQuestResultData> messageWrapper = (MessageWrapper<GiveUpQuestResultData>)wrapper;
			SC_giveUpQuestResult(session, ref messageWrapper.message);
			MessageWrapperPool<GiveUpQuestResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction getPhaseRewardResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<GetPhaseRewardResultData> messageWrapper = (MessageWrapper<GetPhaseRewardResultData>)wrapper;
			SC_getPhaseRewardResult(session, ref messageWrapper.message);
			MessageWrapperPool<GetPhaseRewardResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction setTrackQuestResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<SetTrackQuestResultData> messageWrapper = (MessageWrapper<SetTrackQuestResultData>)wrapper;
			SC_setTrackQuestResult(session, ref messageWrapper.message);
			MessageWrapperPool<SetTrackQuestResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyAcceptQuest_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyAcceptQuestData> messageWrapper = (MessageWrapper<NotifyAcceptQuestData>)wrapper;
			SC_notifyAcceptQuest(session, messageWrapper.message.quests);
			MessageWrapperPool<NotifyAcceptQuestData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyUpdateQuest_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyUpdateQuestData> messageWrapper = (MessageWrapper<NotifyUpdateQuestData>)wrapper;
			SC_notifyUpdateQuest(session, messageWrapper.message.questPOD);
			MessageWrapperPool<NotifyUpdateQuestData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyRemoveQuest_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyRemoveQuestData> messageWrapper = (MessageWrapper<NotifyRemoveQuestData>)wrapper;
			SC_notifyRemoveQuest(session, messageWrapper.message.cids);
			MessageWrapperPool<NotifyRemoveQuestData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyCommitQuest_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyCommitQuestData> messageWrapper = (MessageWrapper<NotifyCommitQuestData>)wrapper;
			SC_notifyCommitQuest(session, messageWrapper.message.cids, messageWrapper.message.awards, messageWrapper.message.op);
			MessageWrapperPool<NotifyCommitQuestData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyCommittedQuestList_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyCommittedQuestListData> messageWrapper = (MessageWrapper<NotifyCommittedQuestListData>)wrapper;
			SC_notifyCommittedQuestList(session, messageWrapper.message.cids, messageWrapper.message.remove);
			MessageWrapperPool<NotifyCommittedQuestListData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyGivenUpQuestList_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyGivenUpQuestListData> messageWrapper = (MessageWrapper<NotifyGivenUpQuestListData>)wrapper;
			SC_notifyGivenUpQuestList(session, messageWrapper.message.cids, messageWrapper.message.remove);
			MessageWrapperPool<NotifyGivenUpQuestListData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyTrackQuest_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyTrackQuestData> messageWrapper = (MessageWrapper<NotifyTrackQuestData>)wrapper;
			SC_notifyTrackQuest(session, messageWrapper.message.cid, messageWrapper.message.add);
			MessageWrapperPool<NotifyTrackQuestData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction retryQuestResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<RetryQuestResultData> messageWrapper = (MessageWrapper<RetryQuestResultData>)wrapper;
			SC_retryQuestResult(session, ref messageWrapper.message);
			MessageWrapperPool<RetryQuestResultData>.Put(messageWrapper);
		};
		return new Dictionary<int, Package2MessageWrapper>
		{
			{
				2007,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<AcceptQuestResultData> messageWrapper = MessageWrapperPool<AcceptQuestResultData>.Get();
					messageWrapper.Init(session, acceptQuestResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2008,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<CommitQuestResultData> messageWrapper = MessageWrapperPool<CommitQuestResultData>.Get();
					messageWrapper.Init(session, commitQuestResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2009,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<GiveUpQuestResultData> messageWrapper = MessageWrapperPool<GiveUpQuestResultData>.Get();
					messageWrapper.Init(session, giveUpQuestResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2010,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<GetPhaseRewardResultData> messageWrapper = MessageWrapperPool<GetPhaseRewardResultData>.Get();
					messageWrapper.Init(session, getPhaseRewardResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2011,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<SetTrackQuestResultData> messageWrapper = MessageWrapperPool<SetTrackQuestResultData>.Get();
					messageWrapper.Init(session, setTrackQuestResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2012,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyAcceptQuestData> messageWrapper = MessageWrapperPool<NotifyAcceptQuestData>.Get();
					messageWrapper.Init(session, notifyAcceptQuest_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2013,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyUpdateQuestData> messageWrapper = MessageWrapperPool<NotifyUpdateQuestData>.Get();
					messageWrapper.Init(session, notifyUpdateQuest_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2014,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyRemoveQuestData> messageWrapper = MessageWrapperPool<NotifyRemoveQuestData>.Get();
					messageWrapper.Init(session, notifyRemoveQuest_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2015,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyCommitQuestData> messageWrapper = MessageWrapperPool<NotifyCommitQuestData>.Get();
					messageWrapper.Init(session, notifyCommitQuest_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2016,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyCommittedQuestListData> messageWrapper = MessageWrapperPool<NotifyCommittedQuestListData>.Get();
					messageWrapper.Init(session, notifyCommittedQuestList_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2017,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyGivenUpQuestListData> messageWrapper = MessageWrapperPool<NotifyGivenUpQuestListData>.Get();
					messageWrapper.Init(session, notifyGivenUpQuestList_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2018,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyTrackQuestData> messageWrapper = MessageWrapperPool<NotifyTrackQuestData>.Get();
					messageWrapper.Init(session, notifyTrackQuest_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2020,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<RetryQuestResultData> messageWrapper = MessageWrapperPool<RetryQuestResultData>.Get();
					messageWrapper.Init(session, retryQuestResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			}
		};
	}

	void SC_acceptQuestResult(ISession session, ref AcceptQuestResultData message)
	{
		_SC_acceptQuestResult(session, ref message);
	}

	void _SC_acceptQuestResult(ISession session, ref AcceptQuestResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(2007, message.code);
		Singleton<MsgAsyncAwaiter<AcceptQuestResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_commitQuestResult(ISession session, ref CommitQuestResultData message)
	{
		_SC_commitQuestResult(session, ref message);
	}

	void _SC_commitQuestResult(ISession session, ref CommitQuestResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(2008, message.code);
		Singleton<MsgAsyncAwaiter<CommitQuestResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_giveUpQuestResult(ISession session, ref GiveUpQuestResultData message)
	{
		_SC_giveUpQuestResult(session, ref message);
	}

	void _SC_giveUpQuestResult(ISession session, ref GiveUpQuestResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(2009, message.code);
		Singleton<MsgAsyncAwaiter<GiveUpQuestResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_getPhaseRewardResult(ISession session, ref GetPhaseRewardResultData message)
	{
		_SC_getPhaseRewardResult(session, ref message);
	}

	void _SC_getPhaseRewardResult(ISession session, ref GetPhaseRewardResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(2010, message.code);
		Singleton<MsgAsyncAwaiter<GetPhaseRewardResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_setTrackQuestResult(ISession session, ref SetTrackQuestResultData message)
	{
		_SC_setTrackQuestResult(session, ref message);
	}

	void _SC_setTrackQuestResult(ISession session, ref SetTrackQuestResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(2011, message.code);
		Singleton<MsgAsyncAwaiter<SetTrackQuestResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	protected void SC_notifyAcceptQuest(ISession session, List<QuestPOD> quests);

	protected void SC_notifyUpdateQuest(ISession session, QuestPOD questPOD);

	protected void SC_notifyRemoveQuest(ISession session, List<int> cids);

	protected void SC_notifyCommitQuest(ISession session, List<int> cids, List<ItemShowPOD> awards, QuestCommitOp op);

	protected void SC_notifyCommittedQuestList(ISession session, List<int> cids, bool remove);

	protected void SC_notifyGivenUpQuestList(ISession session, List<int> cids, bool remove);

	protected void SC_notifyTrackQuest(ISession session, int cid, bool add);

	void SC_retryQuestResult(ISession session, ref RetryQuestResultData message)
	{
		_SC_retryQuestResult(session, ref message);
	}

	void _SC_retryQuestResult(ISession session, ref RetryQuestResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(2020, message.code);
		Singleton<MsgAsyncAwaiter<RetryQuestResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	UniTask<AcceptQuestResultData> CS_acceptQuest(int cid)
	{
		return _CS_acceptQuest(cid);
	}

	UniTask<AcceptQuestResultData> _CS_acceptQuest(int cid)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<AcceptQuestResultData>(default);
		}
		UniTask<AcceptQuestResultData> result = Singleton<MsgAsyncAwaiter<AcceptQuestResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_acceptQuest(cid));
			NetProtocolHelper.beginCallRequest?.Invoke(2007);
		}
		return result;
	}

	static SendPackage Pack_for_acceptQuest(int cid)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2002;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(cid);
		return sendPackage;
	}

	UniTask<CommitQuestResultData> CS_commitQuest(List<int> cids, bool batch)
	{
		return _CS_commitQuest(cids, batch);
	}

	UniTask<CommitQuestResultData> _CS_commitQuest(List<int> cids, bool batch)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<CommitQuestResultData>(default);
		}
		UniTask<CommitQuestResultData> result = Singleton<MsgAsyncAwaiter<CommitQuestResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_commitQuest(cids, batch));
			NetProtocolHelper.beginCallRequest?.Invoke(2008);
		}
		return result;
	}

	static SendPackage Pack_for_commitQuest(List<int> cids, bool batch)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2003;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_list_int(cids);
		outputStream.Write_boolean(batch);
		return sendPackage;
	}

	UniTask<GiveUpQuestResultData> CS_giveUpQuest(int cid)
	{
		return _CS_giveUpQuest(cid);
	}

	UniTask<GiveUpQuestResultData> _CS_giveUpQuest(int cid)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<GiveUpQuestResultData>(default);
		}
		UniTask<GiveUpQuestResultData> result = Singleton<MsgAsyncAwaiter<GiveUpQuestResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_giveUpQuest(cid));
			NetProtocolHelper.beginCallRequest?.Invoke(2009);
		}
		return result;
	}

	static SendPackage Pack_for_giveUpQuest(int cid)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2004;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(cid);
		return sendPackage;
	}

	UniTask<GetPhaseRewardResultData> CS_getPhaseReward(Dictionary<int, int> phases)
	{
		return _CS_getPhaseReward(phases);
	}

	UniTask<GetPhaseRewardResultData> _CS_getPhaseReward(Dictionary<int, int> phases)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<GetPhaseRewardResultData>(default);
		}
		UniTask<GetPhaseRewardResultData> result = Singleton<MsgAsyncAwaiter<GetPhaseRewardResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_getPhaseReward(phases));
			NetProtocolHelper.beginCallRequest?.Invoke(2010);
		}
		return result;
	}

	static SendPackage Pack_for_getPhaseReward(Dictionary<int, int> phases)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2005;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_map_int_int(phases);
		return sendPackage;
	}

	UniTask<SetTrackQuestResultData> CS_setTrackQuest(int cid, bool add)
	{
		return _CS_setTrackQuest(cid, add);
	}

	UniTask<SetTrackQuestResultData> _CS_setTrackQuest(int cid, bool add)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<SetTrackQuestResultData>(default);
		}
		UniTask<SetTrackQuestResultData> result = Singleton<MsgAsyncAwaiter<SetTrackQuestResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_setTrackQuest(cid, add));
			NetProtocolHelper.beginCallRequest?.Invoke(2011);
		}
		return result;
	}

	static SendPackage Pack_for_setTrackQuest(int cid, bool add)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2006;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(cid);
		outputStream.Write_boolean(add);
		return sendPackage;
	}

	UniTask<RetryQuestResultData> CS_retryQuest(int cid)
	{
		return _CS_retryQuest(cid);
	}

	UniTask<RetryQuestResultData> _CS_retryQuest(int cid)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<RetryQuestResultData>(default);
		}
		UniTask<RetryQuestResultData> result = Singleton<MsgAsyncAwaiter<RetryQuestResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_retryQuest(cid));
			NetProtocolHelper.beginCallRequest?.Invoke(2020);
		}
		return result;
	}

	static SendPackage Pack_for_retryQuest(int cid)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2019;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(cid);
		return sendPackage;
	}
}
