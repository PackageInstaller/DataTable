using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Server;

public interface SNetOpEventVote : INetServerModule
{
	public class VoteResult : MessageResult
	{
		private int eventId;

		private int voteId;

		private List<ItemShowPOD> getItems;

		public VoteResult(Task<VoteResult> future)
			: base(future)
		{
		}

		public VoteResult(int code)
			: base(code)
		{
		}

		public new VoteResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal VoteResult(int code, int eventId, int voteId, List<ItemShowPOD> getItems)
		{
			base.code = code;
			this.eventId = eventId;
			this.voteId = voteId;
			this.getItems = ((getItems == null) ? null : new List<ItemShowPOD>(getItems));
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<VoteResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 10103;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 10103;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_int(eventId);
			outputStream.Write_int(voteId);
			outputStream.Write_list_pod(getItems);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("OpEventVote.SC_voteResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", eventId=");
			stringBuilder.Append(eventId);
			stringBuilder.Append(", voteId=");
			stringBuilder.Append(voteId);
			stringBuilder.Append(", getItems=");
			stringBuilder.Append(ListExtensions.ToString(getItems));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	private class VoteRequest : IReceiveMessage, IMessage
	{
		internal int eventId;

		internal int voteId;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			eventId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			voteId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 10102;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("OpEventVote.vote");
			stringBuilder.Append(", eventId=");
			stringBuilder.Append(eventId);
			stringBuilder.Append(", voteId=");
			stringBuilder.Append(voteId);
			return stringBuilder.ToString();
		}
	}

	Dictionary<int, MessageHandler> INetServerModule.GetModuleFunction()
	{
		return new Dictionary<int, MessageHandler> { 
		{
			10102,
			(ISession session, IReceiveMessage data) =>
			{
				VoteRequest voteRequest = (VoteRequest)data;
				return CS_vote(session, voteRequest.eventId, voteRequest.voteId);
			}
		} };
	}

	Dictionary<int, Func<IReceiveMessage>> INetServerModule.GetModuleRequest()
	{
		return new Dictionary<int, Func<IReceiveMessage>> { 
		{
			10102,
			() => new VoteRequest()
		} };
	}

	protected VoteResult CS_vote(ISession session, int eventId, int voteId);

	VoteResult SC_voteResult(Task<VoteResult> future)
	{
		return new VoteResult(future);
	}

	VoteResult SC_voteResult(int code, int eventId, int voteId, List<ItemShowPOD> getItems)
	{
		return new VoteResult(code, eventId, voteId, getItems);
	}

	VoteResult SC_voteResult(int code)
	{
		return new VoteResult(code);
	}
}
