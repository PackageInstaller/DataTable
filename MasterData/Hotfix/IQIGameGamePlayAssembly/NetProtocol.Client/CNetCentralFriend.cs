using System.Collections.Generic;
using System.Text;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Client;

public interface CNetCentralFriend : INetClientModule
{
	public struct RemoveFriendsResultData : IReceiveMessage, IMessage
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
			return 100110;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralFriend.removeFriendsResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct ApplyFriendsResultData : IReceiveMessage, IMessage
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
			return 100111;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralFriend.applyFriendsResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct DealWithApplyResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public List<long> successIds;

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
			successIds = (inputStream.HasRemaining() ? inputStream.Read_list_long() : null);
		}

		public int GetMessageId()
		{
			return 100112;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralFriend.dealWithApplyResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", successIds=");
			stringBuilder.Append(ListExtensions.ToString(successIds));
			return stringBuilder.ToString();
		}
	}

	public struct AddBlacklistResultData : IReceiveMessage, IMessage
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
			return 100113;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralFriend.addBlacklistResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct RemoveBlacklistResultData : IReceiveMessage, IMessage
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
			return 100114;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralFriend.removeBlacklistResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct SearchPlayerResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public FriendPOD friend;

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
			friend = (inputStream.HasRemaining() ? inputStream.Read_pod(FriendPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 100115;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralFriend.searchPlayerResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", friend=");
			stringBuilder.Append(friend);
			return stringBuilder.ToString();
		}
	}

	public struct SetRemarkResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public FriendPOD friend;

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
			friend = (inputStream.HasRemaining() ? inputStream.Read_pod(FriendPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 100116;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralFriend.setRemarkResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", friend=");
			stringBuilder.Append(friend);
			return stringBuilder.ToString();
		}
	}

	public struct RecommendResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public List<FriendPOD> friends;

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
			friends = (inputStream.HasRemaining() ? inputStream.Read_list_pod(FriendPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 100117;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralFriend.recommendResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", friends=");
			stringBuilder.Append(ListExtensions.ToString(friends));
			return stringBuilder.ToString();
		}
	}

	public struct NotifyAddFriendData : IReceiveMessage, IMessage
	{
		public List<FriendPOD> friends;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			friends = (inputStream.HasRemaining() ? inputStream.Read_list_pod(FriendPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 100118;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralFriend.notifyAddFriend");
			stringBuilder.Append(", friends=");
			stringBuilder.Append(ListExtensions.ToString(friends));
			return stringBuilder.ToString();
		}
	}

	public struct NotifyDeleteFriendData : IReceiveMessage, IMessage
	{
		public List<long> ids;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			ids = (inputStream.HasRemaining() ? inputStream.Read_list_long() : null);
		}

		public int GetMessageId()
		{
			return 100119;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralFriend.notifyDeleteFriend");
			stringBuilder.Append(", ids=");
			stringBuilder.Append(ListExtensions.ToString(ids));
			return stringBuilder.ToString();
		}
	}

	public struct NotifyUpdateFriendData : IReceiveMessage, IMessage
	{
		public List<FriendPOD> friends;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			friends = (inputStream.HasRemaining() ? inputStream.Read_list_pod(FriendPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 100120;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralFriend.notifyUpdateFriend");
			stringBuilder.Append(", friends=");
			stringBuilder.Append(ListExtensions.ToString(friends));
			return stringBuilder.ToString();
		}
	}

	ISession GetSession();

	Dictionary<int, Package2MessageWrapper> INetClientModule.GetModuleFunction()
	{
		MessageWrapper.MessageFunction removeFriendsResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<RemoveFriendsResultData> messageWrapper = (MessageWrapper<RemoveFriendsResultData>)wrapper;
			SC_removeFriendsResult(session, ref messageWrapper.message);
			MessageWrapperPool<RemoveFriendsResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction applyFriendsResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<ApplyFriendsResultData> messageWrapper = (MessageWrapper<ApplyFriendsResultData>)wrapper;
			SC_applyFriendsResult(session, ref messageWrapper.message);
			MessageWrapperPool<ApplyFriendsResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction dealWithApplyResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<DealWithApplyResultData> messageWrapper = (MessageWrapper<DealWithApplyResultData>)wrapper;
			SC_dealWithApplyResult(session, ref messageWrapper.message);
			MessageWrapperPool<DealWithApplyResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction addBlacklistResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<AddBlacklistResultData> messageWrapper = (MessageWrapper<AddBlacklistResultData>)wrapper;
			SC_addBlacklistResult(session, ref messageWrapper.message);
			MessageWrapperPool<AddBlacklistResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction removeBlacklistResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<RemoveBlacklistResultData> messageWrapper = (MessageWrapper<RemoveBlacklistResultData>)wrapper;
			SC_removeBlacklistResult(session, ref messageWrapper.message);
			MessageWrapperPool<RemoveBlacklistResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction searchPlayerResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<SearchPlayerResultData> messageWrapper = (MessageWrapper<SearchPlayerResultData>)wrapper;
			SC_searchPlayerResult(session, ref messageWrapper.message);
			MessageWrapperPool<SearchPlayerResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction setRemarkResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<SetRemarkResultData> messageWrapper = (MessageWrapper<SetRemarkResultData>)wrapper;
			SC_setRemarkResult(session, ref messageWrapper.message);
			MessageWrapperPool<SetRemarkResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction recommendResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<RecommendResultData> messageWrapper = (MessageWrapper<RecommendResultData>)wrapper;
			SC_recommendResult(session, ref messageWrapper.message);
			MessageWrapperPool<RecommendResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyAddFriend_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyAddFriendData> messageWrapper = (MessageWrapper<NotifyAddFriendData>)wrapper;
			SC_notifyAddFriend(session, messageWrapper.message.friends);
			MessageWrapperPool<NotifyAddFriendData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyDeleteFriend_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyDeleteFriendData> messageWrapper = (MessageWrapper<NotifyDeleteFriendData>)wrapper;
			SC_notifyDeleteFriend(session, messageWrapper.message.ids);
			MessageWrapperPool<NotifyDeleteFriendData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyUpdateFriend_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyUpdateFriendData> messageWrapper = (MessageWrapper<NotifyUpdateFriendData>)wrapper;
			SC_notifyUpdateFriend(session, messageWrapper.message.friends);
			MessageWrapperPool<NotifyUpdateFriendData>.Put(messageWrapper);
		};
		return new Dictionary<int, Package2MessageWrapper>
		{
			{
				100110,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<RemoveFriendsResultData> messageWrapper = MessageWrapperPool<RemoveFriendsResultData>.Get();
					messageWrapper.Init(session, removeFriendsResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				100111,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<ApplyFriendsResultData> messageWrapper = MessageWrapperPool<ApplyFriendsResultData>.Get();
					messageWrapper.Init(session, applyFriendsResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				100112,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<DealWithApplyResultData> messageWrapper = MessageWrapperPool<DealWithApplyResultData>.Get();
					messageWrapper.Init(session, dealWithApplyResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				100113,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<AddBlacklistResultData> messageWrapper = MessageWrapperPool<AddBlacklistResultData>.Get();
					messageWrapper.Init(session, addBlacklistResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				100114,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<RemoveBlacklistResultData> messageWrapper = MessageWrapperPool<RemoveBlacklistResultData>.Get();
					messageWrapper.Init(session, removeBlacklistResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				100115,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<SearchPlayerResultData> messageWrapper = MessageWrapperPool<SearchPlayerResultData>.Get();
					messageWrapper.Init(session, searchPlayerResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				100116,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<SetRemarkResultData> messageWrapper = MessageWrapperPool<SetRemarkResultData>.Get();
					messageWrapper.Init(session, setRemarkResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				100117,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<RecommendResultData> messageWrapper = MessageWrapperPool<RecommendResultData>.Get();
					messageWrapper.Init(session, recommendResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				100118,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyAddFriendData> messageWrapper = MessageWrapperPool<NotifyAddFriendData>.Get();
					messageWrapper.Init(session, notifyAddFriend_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				100119,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyDeleteFriendData> messageWrapper = MessageWrapperPool<NotifyDeleteFriendData>.Get();
					messageWrapper.Init(session, notifyDeleteFriend_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				100120,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyUpdateFriendData> messageWrapper = MessageWrapperPool<NotifyUpdateFriendData>.Get();
					messageWrapper.Init(session, notifyUpdateFriend_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			}
		};
	}

	void SC_removeFriendsResult(ISession session, ref RemoveFriendsResultData message)
	{
		_SC_removeFriendsResult(session, ref message);
	}

	void _SC_removeFriendsResult(ISession session, ref RemoveFriendsResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(100110, message.code);
		Singleton<MsgAsyncAwaiter<RemoveFriendsResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_applyFriendsResult(ISession session, ref ApplyFriendsResultData message)
	{
		_SC_applyFriendsResult(session, ref message);
	}

	void _SC_applyFriendsResult(ISession session, ref ApplyFriendsResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(100111, message.code);
		Singleton<MsgAsyncAwaiter<ApplyFriendsResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_dealWithApplyResult(ISession session, ref DealWithApplyResultData message)
	{
		_SC_dealWithApplyResult(session, ref message);
	}

	void _SC_dealWithApplyResult(ISession session, ref DealWithApplyResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(100112, message.code);
		Singleton<MsgAsyncAwaiter<DealWithApplyResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_addBlacklistResult(ISession session, ref AddBlacklistResultData message)
	{
		_SC_addBlacklistResult(session, ref message);
	}

	void _SC_addBlacklistResult(ISession session, ref AddBlacklistResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(100113, message.code);
		Singleton<MsgAsyncAwaiter<AddBlacklistResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_removeBlacklistResult(ISession session, ref RemoveBlacklistResultData message)
	{
		_SC_removeBlacklistResult(session, ref message);
	}

	void _SC_removeBlacklistResult(ISession session, ref RemoveBlacklistResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(100114, message.code);
		Singleton<MsgAsyncAwaiter<RemoveBlacklistResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_searchPlayerResult(ISession session, ref SearchPlayerResultData message)
	{
		_SC_searchPlayerResult(session, ref message);
	}

	void _SC_searchPlayerResult(ISession session, ref SearchPlayerResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(100115, message.code);
		Singleton<MsgAsyncAwaiter<SearchPlayerResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_setRemarkResult(ISession session, ref SetRemarkResultData message)
	{
		_SC_setRemarkResult(session, ref message);
	}

	void _SC_setRemarkResult(ISession session, ref SetRemarkResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(100116, message.code);
		Singleton<MsgAsyncAwaiter<SetRemarkResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_recommendResult(ISession session, ref RecommendResultData message)
	{
		_SC_recommendResult(session, ref message);
	}

	void _SC_recommendResult(ISession session, ref RecommendResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(100117, message.code);
		Singleton<MsgAsyncAwaiter<RecommendResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	protected void SC_notifyAddFriend(ISession session, List<FriendPOD> friends);

	protected void SC_notifyDeleteFriend(ISession session, List<long> ids);

	protected void SC_notifyUpdateFriend(ISession session, List<FriendPOD> friends);

	UniTask<RemoveFriendsResultData> CS_removeFriends(List<long> ids)
	{
		return _CS_removeFriends(ids);
	}

	UniTask<RemoveFriendsResultData> _CS_removeFriends(List<long> ids)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<RemoveFriendsResultData>(default);
		}
		UniTask<RemoveFriendsResultData> result = Singleton<MsgAsyncAwaiter<RemoveFriendsResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_removeFriends(ids));
			NetProtocolHelper.beginCallRequest?.Invoke(100110);
		}
		return result;
	}

	static SendPackage Pack_for_removeFriends(List<long> ids)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 100102;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_list_long(ids);
		return sendPackage;
	}

	UniTask<ApplyFriendsResultData> CS_applyFriends(List<long> ids)
	{
		return _CS_applyFriends(ids);
	}

	UniTask<ApplyFriendsResultData> _CS_applyFriends(List<long> ids)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<ApplyFriendsResultData>(default);
		}
		UniTask<ApplyFriendsResultData> result = Singleton<MsgAsyncAwaiter<ApplyFriendsResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_applyFriends(ids));
			NetProtocolHelper.beginCallRequest?.Invoke(100111);
		}
		return result;
	}

	static SendPackage Pack_for_applyFriends(List<long> ids)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 100103;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_list_long(ids);
		return sendPackage;
	}

	UniTask<DealWithApplyResultData> CS_dealWithApply(List<long> ids, bool allow)
	{
		return _CS_dealWithApply(ids, allow);
	}

	UniTask<DealWithApplyResultData> _CS_dealWithApply(List<long> ids, bool allow)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<DealWithApplyResultData>(default);
		}
		UniTask<DealWithApplyResultData> result = Singleton<MsgAsyncAwaiter<DealWithApplyResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_dealWithApply(ids, allow));
			NetProtocolHelper.beginCallRequest?.Invoke(100112);
		}
		return result;
	}

	static SendPackage Pack_for_dealWithApply(List<long> ids, bool allow)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 100104;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_list_long(ids);
		outputStream.Write_boolean(allow);
		return sendPackage;
	}

	UniTask<AddBlacklistResultData> CS_addBlacklist(long pid)
	{
		return _CS_addBlacklist(pid);
	}

	UniTask<AddBlacklistResultData> _CS_addBlacklist(long pid)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<AddBlacklistResultData>(default);
		}
		UniTask<AddBlacklistResultData> result = Singleton<MsgAsyncAwaiter<AddBlacklistResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_addBlacklist(pid));
			NetProtocolHelper.beginCallRequest?.Invoke(100113);
		}
		return result;
	}

	static SendPackage Pack_for_addBlacklist(long pid)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 100105;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_long(pid);
		return sendPackage;
	}

	UniTask<RemoveBlacklistResultData> CS_removeBlacklist(List<long> ids)
	{
		return _CS_removeBlacklist(ids);
	}

	UniTask<RemoveBlacklistResultData> _CS_removeBlacklist(List<long> ids)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<RemoveBlacklistResultData>(default);
		}
		UniTask<RemoveBlacklistResultData> result = Singleton<MsgAsyncAwaiter<RemoveBlacklistResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_removeBlacklist(ids));
			NetProtocolHelper.beginCallRequest?.Invoke(100114);
		}
		return result;
	}

	static SendPackage Pack_for_removeBlacklist(List<long> ids)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 100106;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_list_long(ids);
		return sendPackage;
	}

	UniTask<SearchPlayerResultData> CS_searchPlayer(string guid)
	{
		return _CS_searchPlayer(guid);
	}

	UniTask<SearchPlayerResultData> _CS_searchPlayer(string guid)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<SearchPlayerResultData>(default);
		}
		UniTask<SearchPlayerResultData> result = Singleton<MsgAsyncAwaiter<SearchPlayerResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_searchPlayer(guid));
			NetProtocolHelper.beginCallRequest?.Invoke(100115);
		}
		return result;
	}

	static SendPackage Pack_for_searchPlayer(string guid)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 100107;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_string(guid);
		return sendPackage;
	}

	UniTask<SetRemarkResultData> CS_setRemark(long friendId, string remark)
	{
		return _CS_setRemark(friendId, remark);
	}

	UniTask<SetRemarkResultData> _CS_setRemark(long friendId, string remark)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<SetRemarkResultData>(default);
		}
		UniTask<SetRemarkResultData> result = Singleton<MsgAsyncAwaiter<SetRemarkResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_setRemark(friendId, remark));
			NetProtocolHelper.beginCallRequest?.Invoke(100116);
		}
		return result;
	}

	static SendPackage Pack_for_setRemark(long friendId, string remark)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 100108;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_long(friendId);
		outputStream.Write_string(remark);
		return sendPackage;
	}

	UniTask<RecommendResultData> CS_recommend()
	{
		return _CS_recommend();
	}

	UniTask<RecommendResultData> _CS_recommend()
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<RecommendResultData>(default);
		}
		UniTask<RecommendResultData> result = Singleton<MsgAsyncAwaiter<RecommendResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_recommend());
			NetProtocolHelper.beginCallRequest?.Invoke(100117);
		}
		return result;
	}

	static SendPackage Pack_for_recommend()
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 100109;
		sendPackage.StartWrite();
		return sendPackage;
	}
}
