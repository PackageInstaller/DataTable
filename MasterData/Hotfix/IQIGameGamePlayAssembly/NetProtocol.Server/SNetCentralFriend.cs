using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Server;

public interface SNetCentralFriend : INetServerModule
{
	public class RemoveFriendsResult : MessageResult
	{
		public RemoveFriendsResult(Task<RemoveFriendsResult> future)
			: base(future)
		{
		}

		public RemoveFriendsResult(int code)
			: base(code)
		{
		}

		public new RemoveFriendsResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<RemoveFriendsResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 100110;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 100110;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralFriend.SC_removeFriendsResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class ApplyFriendsResult : MessageResult
	{
		public ApplyFriendsResult(Task<ApplyFriendsResult> future)
			: base(future)
		{
		}

		public ApplyFriendsResult(int code)
			: base(code)
		{
		}

		public new ApplyFriendsResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<ApplyFriendsResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 100111;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 100111;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralFriend.SC_applyFriendsResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class DealWithApplyResult : MessageResult
	{
		private List<long> successIds;

		public DealWithApplyResult(Task<DealWithApplyResult> future)
			: base(future)
		{
		}

		public DealWithApplyResult(int code)
			: base(code)
		{
		}

		public new DealWithApplyResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal DealWithApplyResult(int code, List<long> successIds)
		{
			base.code = code;
			this.successIds = ((successIds == null) ? null : new List<long>(successIds));
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<DealWithApplyResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 100112;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 100112;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_list_long(successIds);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralFriend.SC_dealWithApplyResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", successIds=");
			stringBuilder.Append(ListExtensions.ToString(successIds));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class AddBlacklistResult : MessageResult
	{
		public AddBlacklistResult(Task<AddBlacklistResult> future)
			: base(future)
		{
		}

		public AddBlacklistResult(int code)
			: base(code)
		{
		}

		public new AddBlacklistResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<AddBlacklistResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 100113;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 100113;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralFriend.SC_addBlacklistResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class RemoveBlacklistResult : MessageResult
	{
		public RemoveBlacklistResult(Task<RemoveBlacklistResult> future)
			: base(future)
		{
		}

		public RemoveBlacklistResult(int code)
			: base(code)
		{
		}

		public new RemoveBlacklistResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<RemoveBlacklistResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 100114;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 100114;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralFriend.SC_removeBlacklistResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class SearchPlayerResult : MessageResult
	{
		private FriendPOD friend;

		public SearchPlayerResult(Task<SearchPlayerResult> future)
			: base(future)
		{
		}

		public SearchPlayerResult(int code)
			: base(code)
		{
		}

		public new SearchPlayerResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal SearchPlayerResult(int code, FriendPOD friend)
		{
			base.code = code;
			this.friend = friend;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<SearchPlayerResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 100115;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 100115;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_pod(friend);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralFriend.SC_searchPlayerResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", friend=");
			stringBuilder.Append(friend);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class SetRemarkResult : MessageResult
	{
		private FriendPOD friend;

		public SetRemarkResult(Task<SetRemarkResult> future)
			: base(future)
		{
		}

		public SetRemarkResult(int code)
			: base(code)
		{
		}

		public new SetRemarkResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal SetRemarkResult(int code, FriendPOD friend)
		{
			base.code = code;
			this.friend = friend;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<SetRemarkResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 100116;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 100116;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_pod(friend);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralFriend.SC_setRemarkResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", friend=");
			stringBuilder.Append(friend);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class RecommendResult : MessageResult
	{
		private List<FriendPOD> friends;

		public RecommendResult(Task<RecommendResult> future)
			: base(future)
		{
		}

		public RecommendResult(int code)
			: base(code)
		{
		}

		public new RecommendResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal RecommendResult(int code, List<FriendPOD> friends)
		{
			base.code = code;
			this.friends = ((friends == null) ? null : new List<FriendPOD>(friends));
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<RecommendResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 100117;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 100117;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_list_pod(friends);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralFriend.SC_recommendResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", friends=");
			stringBuilder.Append(ListExtensions.ToString(friends));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyAddFriend : MessageNotify
	{
		private List<FriendPOD> friends;

		public NotifyAddFriend(List<FriendPOD> friends)
		{
			this.friends = ((friends == null) ? null : new List<FriendPOD>(friends));
		}

		public override int GetMessageId()
		{
			return 100118;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 100118;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_list_pod(friends);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralFriend.SC_notifyAddFriend { ");
			stringBuilder.Append("friends=");
			stringBuilder.Append(ListExtensions.ToString(friends));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyDeleteFriend : MessageNotify
	{
		private List<long> ids;

		public NotifyDeleteFriend(List<long> ids)
		{
			this.ids = ((ids == null) ? null : new List<long>(ids));
		}

		public override int GetMessageId()
		{
			return 100119;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 100119;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_list_long(ids);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralFriend.SC_notifyDeleteFriend { ");
			stringBuilder.Append("ids=");
			stringBuilder.Append(ListExtensions.ToString(ids));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyUpdateFriend : MessageNotify
	{
		private List<FriendPOD> friends;

		public NotifyUpdateFriend(List<FriendPOD> friends)
		{
			this.friends = ((friends == null) ? null : new List<FriendPOD>(friends));
		}

		public override int GetMessageId()
		{
			return 100120;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 100120;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_list_pod(friends);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralFriend.SC_notifyUpdateFriend { ");
			stringBuilder.Append("friends=");
			stringBuilder.Append(ListExtensions.ToString(friends));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	private class RemoveFriendsRequest : IReceiveMessage, IMessage
	{
		internal List<long> ids;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			ids = (inputStream.HasRemaining() ? inputStream.Read_list_long() : null);
		}

		public int GetMessageId()
		{
			return 100102;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralFriend.removeFriends");
			stringBuilder.Append(", ids=");
			stringBuilder.Append(ListExtensions.ToString(ids));
			return stringBuilder.ToString();
		}
	}

	private class ApplyFriendsRequest : IReceiveMessage, IMessage
	{
		internal List<long> ids;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			ids = (inputStream.HasRemaining() ? inputStream.Read_list_long() : null);
		}

		public int GetMessageId()
		{
			return 100103;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralFriend.applyFriends");
			stringBuilder.Append(", ids=");
			stringBuilder.Append(ListExtensions.ToString(ids));
			return stringBuilder.ToString();
		}
	}

	private class DealWithApplyRequest : IReceiveMessage, IMessage
	{
		internal List<long> ids;

		internal bool allow;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			ids = (inputStream.HasRemaining() ? inputStream.Read_list_long() : null);
			allow = inputStream.HasRemaining() && inputStream.Read_boolean();
		}

		public int GetMessageId()
		{
			return 100104;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralFriend.dealWithApply");
			stringBuilder.Append(", ids=");
			stringBuilder.Append(ListExtensions.ToString(ids));
			stringBuilder.Append(", allow=");
			stringBuilder.Append(allow);
			return stringBuilder.ToString();
		}
	}

	private class AddBlacklistRequest : IReceiveMessage, IMessage
	{
		internal long pid;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			pid = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
		}

		public int GetMessageId()
		{
			return 100105;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralFriend.addBlacklist");
			stringBuilder.Append(", pid=");
			stringBuilder.Append(pid);
			return stringBuilder.ToString();
		}
	}

	private class RemoveBlacklistRequest : IReceiveMessage, IMessage
	{
		internal List<long> ids;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			ids = (inputStream.HasRemaining() ? inputStream.Read_list_long() : null);
		}

		public int GetMessageId()
		{
			return 100106;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralFriend.removeBlacklist");
			stringBuilder.Append(", ids=");
			stringBuilder.Append(ListExtensions.ToString(ids));
			return stringBuilder.ToString();
		}
	}

	private class SearchPlayerRequest : IReceiveMessage, IMessage
	{
		internal string guid;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			guid = (inputStream.HasRemaining() ? inputStream.Read_string() : null);
		}

		public int GetMessageId()
		{
			return 100107;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralFriend.searchPlayer");
			stringBuilder.Append(", guid=");
			stringBuilder.Append(guid);
			return stringBuilder.ToString();
		}
	}

	private class SetRemarkRequest : IReceiveMessage, IMessage
	{
		internal long friendId;

		internal string remark;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			friendId = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
			remark = (inputStream.HasRemaining() ? inputStream.Read_string() : null);
		}

		public int GetMessageId()
		{
			return 100108;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralFriend.setRemark");
			stringBuilder.Append(", friendId=");
			stringBuilder.Append(friendId);
			stringBuilder.Append(", remark=");
			stringBuilder.Append(remark);
			return stringBuilder.ToString();
		}
	}

	private class RecommendRequest : IReceiveMessage, IMessage
	{
		public void FromPackage(ReceivePackage package)
		{
			_ = package.InputStream;
		}

		public int GetMessageId()
		{
			return 100109;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralFriend.recommend");
			return stringBuilder.ToString();
		}
	}

	Dictionary<int, MessageHandler> INetServerModule.GetModuleFunction()
	{
		return new Dictionary<int, MessageHandler>
		{
			{
				100102,
				(ISession session, IReceiveMessage data) =>
				{
					RemoveFriendsRequest removeFriendsRequest = (RemoveFriendsRequest)data;
					return CS_removeFriends(session, removeFriendsRequest.ids);
				}
			},
			{
				100103,
				(ISession session, IReceiveMessage data) =>
				{
					ApplyFriendsRequest applyFriendsRequest = (ApplyFriendsRequest)data;
					return CS_applyFriends(session, applyFriendsRequest.ids);
				}
			},
			{
				100104,
				(ISession session, IReceiveMessage data) =>
				{
					DealWithApplyRequest dealWithApplyRequest = (DealWithApplyRequest)data;
					return CS_dealWithApply(session, dealWithApplyRequest.ids, dealWithApplyRequest.allow);
				}
			},
			{
				100105,
				(ISession session, IReceiveMessage data) =>
				{
					AddBlacklistRequest addBlacklistRequest = (AddBlacklistRequest)data;
					return CS_addBlacklist(session, addBlacklistRequest.pid);
				}
			},
			{
				100106,
				(ISession session, IReceiveMessage data) =>
				{
					RemoveBlacklistRequest removeBlacklistRequest = (RemoveBlacklistRequest)data;
					return CS_removeBlacklist(session, removeBlacklistRequest.ids);
				}
			},
			{
				100107,
				(ISession session, IReceiveMessage data) =>
				{
					SearchPlayerRequest searchPlayerRequest = (SearchPlayerRequest)data;
					return CS_searchPlayer(session, searchPlayerRequest.guid);
				}
			},
			{
				100108,
				(ISession session, IReceiveMessage data) =>
				{
					SetRemarkRequest setRemarkRequest = (SetRemarkRequest)data;
					return CS_setRemark(session, setRemarkRequest.friendId, setRemarkRequest.remark);
				}
			},
			{
				100109,
				(ISession session, IReceiveMessage data) =>
				{
					_ = (RecommendRequest)data;
					return CS_recommend(session);
				}
			}
		};
	}

	Dictionary<int, Func<IReceiveMessage>> INetServerModule.GetModuleRequest()
	{
		return new Dictionary<int, Func<IReceiveMessage>>
		{
			{
				100102,
				() => new RemoveFriendsRequest()
			},
			{
				100103,
				() => new ApplyFriendsRequest()
			},
			{
				100104,
				() => new DealWithApplyRequest()
			},
			{
				100105,
				() => new AddBlacklistRequest()
			},
			{
				100106,
				() => new RemoveBlacklistRequest()
			},
			{
				100107,
				() => new SearchPlayerRequest()
			},
			{
				100108,
				() => new SetRemarkRequest()
			},
			{
				100109,
				() => new RecommendRequest()
			}
		};
	}

	protected RemoveFriendsResult CS_removeFriends(ISession session, List<long> ids);

	protected ApplyFriendsResult CS_applyFriends(ISession session, List<long> ids);

	protected DealWithApplyResult CS_dealWithApply(ISession session, List<long> ids, bool allow);

	protected AddBlacklistResult CS_addBlacklist(ISession session, long pid);

	protected RemoveBlacklistResult CS_removeBlacklist(ISession session, List<long> ids);

	protected SearchPlayerResult CS_searchPlayer(ISession session, string guid);

	protected SetRemarkResult CS_setRemark(ISession session, long friendId, string remark);

	protected RecommendResult CS_recommend(ISession session);

	RemoveFriendsResult SC_removeFriendsResult(Task<RemoveFriendsResult> future)
	{
		return new RemoveFriendsResult(future);
	}

	RemoveFriendsResult SC_removeFriendsResult(int code)
	{
		return new RemoveFriendsResult(code);
	}

	ApplyFriendsResult SC_applyFriendsResult(Task<ApplyFriendsResult> future)
	{
		return new ApplyFriendsResult(future);
	}

	ApplyFriendsResult SC_applyFriendsResult(int code)
	{
		return new ApplyFriendsResult(code);
	}

	DealWithApplyResult SC_dealWithApplyResult(Task<DealWithApplyResult> future)
	{
		return new DealWithApplyResult(future);
	}

	DealWithApplyResult SC_dealWithApplyResult(int code, List<long> successIds)
	{
		return new DealWithApplyResult(code, successIds);
	}

	DealWithApplyResult SC_dealWithApplyResult(int code)
	{
		return new DealWithApplyResult(code);
	}

	AddBlacklistResult SC_addBlacklistResult(Task<AddBlacklistResult> future)
	{
		return new AddBlacklistResult(future);
	}

	AddBlacklistResult SC_addBlacklistResult(int code)
	{
		return new AddBlacklistResult(code);
	}

	RemoveBlacklistResult SC_removeBlacklistResult(Task<RemoveBlacklistResult> future)
	{
		return new RemoveBlacklistResult(future);
	}

	RemoveBlacklistResult SC_removeBlacklistResult(int code)
	{
		return new RemoveBlacklistResult(code);
	}

	SearchPlayerResult SC_searchPlayerResult(Task<SearchPlayerResult> future)
	{
		return new SearchPlayerResult(future);
	}

	SearchPlayerResult SC_searchPlayerResult(int code, FriendPOD friend)
	{
		return new SearchPlayerResult(code, friend);
	}

	SearchPlayerResult SC_searchPlayerResult(int code)
	{
		return new SearchPlayerResult(code);
	}

	SetRemarkResult SC_setRemarkResult(Task<SetRemarkResult> future)
	{
		return new SetRemarkResult(future);
	}

	SetRemarkResult SC_setRemarkResult(int code, FriendPOD friend)
	{
		return new SetRemarkResult(code, friend);
	}

	SetRemarkResult SC_setRemarkResult(int code)
	{
		return new SetRemarkResult(code);
	}

	RecommendResult SC_recommendResult(Task<RecommendResult> future)
	{
		return new RecommendResult(future);
	}

	RecommendResult SC_recommendResult(int code, List<FriendPOD> friends)
	{
		return new RecommendResult(code, friends);
	}

	RecommendResult SC_recommendResult(int code)
	{
		return new RecommendResult(code);
	}

	bool SC_notifyAddFriend(ISession session, List<FriendPOD> friends)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyAddFriend(friends));
	}

	void SC_notifyAddFriend_Broadcast(List<ISession> sessions, List<FriendPOD> friends)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyAddFriend(friends));
	}

	bool SC_notifyDeleteFriend(ISession session, List<long> ids)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyDeleteFriend(ids));
	}

	void SC_notifyDeleteFriend_Broadcast(List<ISession> sessions, List<long> ids)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyDeleteFriend(ids));
	}

	bool SC_notifyUpdateFriend(ISession session, List<FriendPOD> friends)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyUpdateFriend(friends));
	}

	void SC_notifyUpdateFriend_Broadcast(List<ISession> sessions, List<FriendPOD> friends)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyUpdateFriend(friends));
	}
}
