using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.Enum;
using NetProtocol.POD;

namespace NetProtocol.Server;

public interface SNetQuest : INetServerModule
{
	public class AcceptQuestResult : MessageResult
	{
		public AcceptQuestResult(Task<AcceptQuestResult> future)
			: base(future)
		{
		}

		public AcceptQuestResult(int code)
			: base(code)
		{
		}

		public new AcceptQuestResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<AcceptQuestResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 2007;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2007;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Quest.SC_acceptQuestResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class CommitQuestResult : MessageResult
	{
		public CommitQuestResult(Task<CommitQuestResult> future)
			: base(future)
		{
		}

		public CommitQuestResult(int code)
			: base(code)
		{
		}

		public new CommitQuestResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<CommitQuestResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 2008;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2008;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Quest.SC_commitQuestResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class GiveUpQuestResult : MessageResult
	{
		public GiveUpQuestResult(Task<GiveUpQuestResult> future)
			: base(future)
		{
		}

		public GiveUpQuestResult(int code)
			: base(code)
		{
		}

		public new GiveUpQuestResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<GiveUpQuestResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 2009;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2009;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Quest.SC_giveUpQuestResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class GetPhaseRewardResult : MessageResult
	{
		private Dictionary<int, int> successPhasess;

		private List<ItemShowPOD> awards;

		public GetPhaseRewardResult(Task<GetPhaseRewardResult> future)
			: base(future)
		{
		}

		public GetPhaseRewardResult(int code)
			: base(code)
		{
		}

		public new GetPhaseRewardResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal GetPhaseRewardResult(int code, Dictionary<int, int> successPhasess, List<ItemShowPOD> awards)
		{
			base.code = code;
			this.successPhasess = ((successPhasess == null) ? null : new Dictionary<int, int>(successPhasess));
			this.awards = ((awards == null) ? null : new List<ItemShowPOD>(awards));
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<GetPhaseRewardResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 2010;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2010;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_map_int_int(successPhasess);
			outputStream.Write_list_pod(awards);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Quest.SC_getPhaseRewardResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", successPhasess=");
			stringBuilder.Append(DictionaryExtensions.ToString(successPhasess));
			stringBuilder.Append(", awards=");
			stringBuilder.Append(ListExtensions.ToString(awards));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class SetTrackQuestResult : MessageResult
	{
		public SetTrackQuestResult(Task<SetTrackQuestResult> future)
			: base(future)
		{
		}

		public SetTrackQuestResult(int code)
			: base(code)
		{
		}

		public new SetTrackQuestResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<SetTrackQuestResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 2011;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2011;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Quest.SC_setTrackQuestResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyAcceptQuest : MessageNotify
	{
		private List<QuestPOD> quests;

		public NotifyAcceptQuest(List<QuestPOD> quests)
		{
			this.quests = ((quests == null) ? null : new List<QuestPOD>(quests));
		}

		public override int GetMessageId()
		{
			return 2012;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2012;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_list_pod(quests);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Quest.SC_notifyAcceptQuest { ");
			stringBuilder.Append("quests=");
			stringBuilder.Append(ListExtensions.ToString(quests));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyUpdateQuest : MessageNotify
	{
		private QuestPOD questPOD;

		public NotifyUpdateQuest(QuestPOD questPOD)
		{
			this.questPOD = questPOD;
		}

		public override int GetMessageId()
		{
			return 2013;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2013;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_pod(questPOD);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Quest.SC_notifyUpdateQuest { ");
			stringBuilder.Append("questPOD=");
			stringBuilder.Append(questPOD);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyRemoveQuest : MessageNotify
	{
		private List<int> cids;

		public NotifyRemoveQuest(List<int> cids)
		{
			this.cids = ((cids == null) ? null : new List<int>(cids));
		}

		public override int GetMessageId()
		{
			return 2014;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2014;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_list_int(cids);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Quest.SC_notifyRemoveQuest { ");
			stringBuilder.Append("cids=");
			stringBuilder.Append(ListExtensions.ToString(cids));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyCommitQuest : MessageNotify
	{
		private List<int> cids;

		private List<ItemShowPOD> awards;

		private QuestCommitOp op;

		public NotifyCommitQuest(List<int> cids, List<ItemShowPOD> awards, QuestCommitOp op)
		{
			this.cids = ((cids == null) ? null : new List<int>(cids));
			this.awards = ((awards == null) ? null : new List<ItemShowPOD>(awards));
			this.op = op;
		}

		public override int GetMessageId()
		{
			return 2015;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2015;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_list_int(cids);
			outputStream.Write_list_pod(awards);
			outputStream.Write_byte((sbyte)op);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Quest.SC_notifyCommitQuest { ");
			stringBuilder.Append("cids=");
			stringBuilder.Append(ListExtensions.ToString(cids));
			stringBuilder.Append(", awards=");
			stringBuilder.Append(ListExtensions.ToString(awards));
			stringBuilder.Append(", op=");
			stringBuilder.Append(op);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyCommittedQuestList : MessageNotify
	{
		private List<int> cids;

		private bool remove;

		public NotifyCommittedQuestList(List<int> cids, bool remove)
		{
			this.cids = ((cids == null) ? null : new List<int>(cids));
			this.remove = remove;
		}

		public override int GetMessageId()
		{
			return 2016;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2016;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_list_int(cids);
			outputStream.Write_boolean(remove);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Quest.SC_notifyCommittedQuestList { ");
			stringBuilder.Append("cids=");
			stringBuilder.Append(ListExtensions.ToString(cids));
			stringBuilder.Append(", remove=");
			stringBuilder.Append(remove);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyGivenUpQuestList : MessageNotify
	{
		private List<int> cids;

		private bool remove;

		public NotifyGivenUpQuestList(List<int> cids, bool remove)
		{
			this.cids = ((cids == null) ? null : new List<int>(cids));
			this.remove = remove;
		}

		public override int GetMessageId()
		{
			return 2017;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2017;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_list_int(cids);
			outputStream.Write_boolean(remove);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Quest.SC_notifyGivenUpQuestList { ");
			stringBuilder.Append("cids=");
			stringBuilder.Append(ListExtensions.ToString(cids));
			stringBuilder.Append(", remove=");
			stringBuilder.Append(remove);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyTrackQuest : MessageNotify
	{
		private int cid;

		private bool add;

		public NotifyTrackQuest(int cid, bool add)
		{
			this.cid = cid;
			this.add = add;
		}

		public override int GetMessageId()
		{
			return 2018;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2018;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(cid);
			outputStream.Write_boolean(add);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Quest.SC_notifyTrackQuest { ");
			stringBuilder.Append("cid=");
			stringBuilder.Append(cid);
			stringBuilder.Append(", add=");
			stringBuilder.Append(add);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class RetryQuestResult : MessageResult
	{
		public RetryQuestResult(Task<RetryQuestResult> future)
			: base(future)
		{
		}

		public RetryQuestResult(int code)
			: base(code)
		{
		}

		public new RetryQuestResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<RetryQuestResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 2020;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2020;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Quest.SC_retryQuestResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	private class AcceptQuestRequest : IReceiveMessage, IMessage
	{
		internal int cid;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			cid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 2002;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Quest.acceptQuest");
			stringBuilder.Append(", cid=");
			stringBuilder.Append(cid);
			return stringBuilder.ToString();
		}
	}

	private class CommitQuestRequest : IReceiveMessage, IMessage
	{
		internal List<int> cids;

		internal bool batch;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			cids = (inputStream.HasRemaining() ? inputStream.Read_list_int() : null);
			batch = inputStream.HasRemaining() && inputStream.Read_boolean();
		}

		public int GetMessageId()
		{
			return 2003;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Quest.commitQuest");
			stringBuilder.Append(", cids=");
			stringBuilder.Append(ListExtensions.ToString(cids));
			stringBuilder.Append(", batch=");
			stringBuilder.Append(batch);
			return stringBuilder.ToString();
		}
	}

	private class GiveUpQuestRequest : IReceiveMessage, IMessage
	{
		internal int cid;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			cid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 2004;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Quest.giveUpQuest");
			stringBuilder.Append(", cid=");
			stringBuilder.Append(cid);
			return stringBuilder.ToString();
		}
	}

	private class GetPhaseRewardRequest : IReceiveMessage, IMessage
	{
		internal Dictionary<int, int> phases;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			phases = (inputStream.HasRemaining() ? inputStream.Read_map_int_int() : null);
		}

		public int GetMessageId()
		{
			return 2005;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Quest.getPhaseReward");
			stringBuilder.Append(", phases=");
			stringBuilder.Append(DictionaryExtensions.ToString(phases));
			return stringBuilder.ToString();
		}
	}

	private class SetTrackQuestRequest : IReceiveMessage, IMessage
	{
		internal int cid;

		internal bool add;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			cid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			add = inputStream.HasRemaining() && inputStream.Read_boolean();
		}

		public int GetMessageId()
		{
			return 2006;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Quest.setTrackQuest");
			stringBuilder.Append(", cid=");
			stringBuilder.Append(cid);
			stringBuilder.Append(", add=");
			stringBuilder.Append(add);
			return stringBuilder.ToString();
		}
	}

	private class RetryQuestRequest : IReceiveMessage, IMessage
	{
		internal int cid;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			cid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 2019;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Quest.retryQuest");
			stringBuilder.Append(", cid=");
			stringBuilder.Append(cid);
			return stringBuilder.ToString();
		}
	}

	Dictionary<int, MessageHandler> INetServerModule.GetModuleFunction()
	{
		return new Dictionary<int, MessageHandler>
		{
			{
				2002,
				(ISession session, IReceiveMessage data) =>
				{
					AcceptQuestRequest acceptQuestRequest = (AcceptQuestRequest)data;
					return CS_acceptQuest(session, acceptQuestRequest.cid);
				}
			},
			{
				2003,
				(ISession session, IReceiveMessage data) =>
				{
					CommitQuestRequest commitQuestRequest = (CommitQuestRequest)data;
					return CS_commitQuest(session, commitQuestRequest.cids, commitQuestRequest.batch);
				}
			},
			{
				2004,
				(ISession session, IReceiveMessage data) =>
				{
					GiveUpQuestRequest giveUpQuestRequest = (GiveUpQuestRequest)data;
					return CS_giveUpQuest(session, giveUpQuestRequest.cid);
				}
			},
			{
				2005,
				(ISession session, IReceiveMessage data) =>
				{
					GetPhaseRewardRequest getPhaseRewardRequest = (GetPhaseRewardRequest)data;
					return CS_getPhaseReward(session, getPhaseRewardRequest.phases);
				}
			},
			{
				2006,
				(ISession session, IReceiveMessage data) =>
				{
					SetTrackQuestRequest setTrackQuestRequest = (SetTrackQuestRequest)data;
					return CS_setTrackQuest(session, setTrackQuestRequest.cid, setTrackQuestRequest.add);
				}
			},
			{
				2019,
				(ISession session, IReceiveMessage data) =>
				{
					RetryQuestRequest retryQuestRequest = (RetryQuestRequest)data;
					return CS_retryQuest(session, retryQuestRequest.cid);
				}
			}
		};
	}

	Dictionary<int, Func<IReceiveMessage>> INetServerModule.GetModuleRequest()
	{
		return new Dictionary<int, Func<IReceiveMessage>>
		{
			{
				2002,
				() => new AcceptQuestRequest()
			},
			{
				2003,
				() => new CommitQuestRequest()
			},
			{
				2004,
				() => new GiveUpQuestRequest()
			},
			{
				2005,
				() => new GetPhaseRewardRequest()
			},
			{
				2006,
				() => new SetTrackQuestRequest()
			},
			{
				2019,
				() => new RetryQuestRequest()
			}
		};
	}

	protected AcceptQuestResult CS_acceptQuest(ISession session, int cid);

	protected CommitQuestResult CS_commitQuest(ISession session, List<int> cids, bool batch);

	protected GiveUpQuestResult CS_giveUpQuest(ISession session, int cid);

	protected GetPhaseRewardResult CS_getPhaseReward(ISession session, Dictionary<int, int> phases);

	protected SetTrackQuestResult CS_setTrackQuest(ISession session, int cid, bool add);

	protected RetryQuestResult CS_retryQuest(ISession session, int cid);

	AcceptQuestResult SC_acceptQuestResult(Task<AcceptQuestResult> future)
	{
		return new AcceptQuestResult(future);
	}

	AcceptQuestResult SC_acceptQuestResult(int code)
	{
		return new AcceptQuestResult(code);
	}

	CommitQuestResult SC_commitQuestResult(Task<CommitQuestResult> future)
	{
		return new CommitQuestResult(future);
	}

	CommitQuestResult SC_commitQuestResult(int code)
	{
		return new CommitQuestResult(code);
	}

	GiveUpQuestResult SC_giveUpQuestResult(Task<GiveUpQuestResult> future)
	{
		return new GiveUpQuestResult(future);
	}

	GiveUpQuestResult SC_giveUpQuestResult(int code)
	{
		return new GiveUpQuestResult(code);
	}

	GetPhaseRewardResult SC_getPhaseRewardResult(Task<GetPhaseRewardResult> future)
	{
		return new GetPhaseRewardResult(future);
	}

	GetPhaseRewardResult SC_getPhaseRewardResult(int code, Dictionary<int, int> successPhasess, List<ItemShowPOD> awards)
	{
		return new GetPhaseRewardResult(code, successPhasess, awards);
	}

	GetPhaseRewardResult SC_getPhaseRewardResult(int code)
	{
		return new GetPhaseRewardResult(code);
	}

	SetTrackQuestResult SC_setTrackQuestResult(Task<SetTrackQuestResult> future)
	{
		return new SetTrackQuestResult(future);
	}

	SetTrackQuestResult SC_setTrackQuestResult(int code)
	{
		return new SetTrackQuestResult(code);
	}

	bool SC_notifyAcceptQuest(ISession session, List<QuestPOD> quests)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyAcceptQuest(quests));
	}

	void SC_notifyAcceptQuest_Broadcast(List<ISession> sessions, List<QuestPOD> quests)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyAcceptQuest(quests));
	}

	bool SC_notifyUpdateQuest(ISession session, QuestPOD questPOD)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyUpdateQuest(questPOD));
	}

	void SC_notifyUpdateQuest_Broadcast(List<ISession> sessions, QuestPOD questPOD)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyUpdateQuest(questPOD));
	}

	bool SC_notifyRemoveQuest(ISession session, List<int> cids)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyRemoveQuest(cids));
	}

	void SC_notifyRemoveQuest_Broadcast(List<ISession> sessions, List<int> cids)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyRemoveQuest(cids));
	}

	bool SC_notifyCommitQuest(ISession session, List<int> cids, List<ItemShowPOD> awards, QuestCommitOp op)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyCommitQuest(cids, awards, op));
	}

	void SC_notifyCommitQuest_Broadcast(List<ISession> sessions, List<int> cids, List<ItemShowPOD> awards, QuestCommitOp op)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyCommitQuest(cids, awards, op));
	}

	bool SC_notifyCommittedQuestList(ISession session, List<int> cids, bool remove)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyCommittedQuestList(cids, remove));
	}

	void SC_notifyCommittedQuestList_Broadcast(List<ISession> sessions, List<int> cids, bool remove)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyCommittedQuestList(cids, remove));
	}

	bool SC_notifyGivenUpQuestList(ISession session, List<int> cids, bool remove)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyGivenUpQuestList(cids, remove));
	}

	void SC_notifyGivenUpQuestList_Broadcast(List<ISession> sessions, List<int> cids, bool remove)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyGivenUpQuestList(cids, remove));
	}

	bool SC_notifyTrackQuest(ISession session, int cid, bool add)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyTrackQuest(cid, add));
	}

	void SC_notifyTrackQuest_Broadcast(List<ISession> sessions, int cid, bool add)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyTrackQuest(cid, add));
	}

	RetryQuestResult SC_retryQuestResult(Task<RetryQuestResult> future)
	{
		return new RetryQuestResult(future);
	}

	RetryQuestResult SC_retryQuestResult(int code)
	{
		return new RetryQuestResult(code);
	}
}
