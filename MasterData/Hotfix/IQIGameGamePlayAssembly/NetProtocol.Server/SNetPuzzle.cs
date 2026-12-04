using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Server;

public interface SNetPuzzle : INetServerModule
{
	public class PuzzleEndResult : MessageResult
	{
		private List<ItemShowPOD> awards;

		private List<ItemShowPOD> clueItems;

		public PuzzleEndResult(Task<PuzzleEndResult> future)
			: base(future)
		{
		}

		public PuzzleEndResult(int code)
			: base(code)
		{
		}

		public new PuzzleEndResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal PuzzleEndResult(int code, List<ItemShowPOD> awards, List<ItemShowPOD> clueItems)
		{
			base.code = code;
			this.awards = ((awards == null) ? null : new List<ItemShowPOD>(awards));
			this.clueItems = ((clueItems == null) ? null : new List<ItemShowPOD>(clueItems));
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<PuzzleEndResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 3703;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 3703;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_list_pod(awards);
			outputStream.Write_list_pod(clueItems);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Puzzle.SC_puzzleEndResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", awards=");
			stringBuilder.Append(ListExtensions.ToString(awards));
			stringBuilder.Append(", clueItems=");
			stringBuilder.Append(ListExtensions.ToString(clueItems));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyStartPuzzle : MessageNotify
	{
		private int cid;

		public NotifyStartPuzzle(int cid)
		{
			this.cid = cid;
		}

		public override int GetMessageId()
		{
			return 3704;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 3704;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(cid);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Puzzle.SC_notifyStartPuzzle { ");
			stringBuilder.Append("cid=");
			stringBuilder.Append(cid);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	private class PuzzleEndRequest : IReceiveMessage, IMessage
	{
		internal int cid;

		internal bool complete;

		internal List<int> clues;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			cid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			complete = inputStream.HasRemaining() && inputStream.Read_boolean();
			clues = (inputStream.HasRemaining() ? inputStream.Read_list_int() : null);
		}

		public int GetMessageId()
		{
			return 3702;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Puzzle.puzzleEnd");
			stringBuilder.Append(", cid=");
			stringBuilder.Append(cid);
			stringBuilder.Append(", complete=");
			stringBuilder.Append(complete);
			stringBuilder.Append(", clues=");
			stringBuilder.Append(ListExtensions.ToString(clues));
			return stringBuilder.ToString();
		}
	}

	Dictionary<int, MessageHandler> INetServerModule.GetModuleFunction()
	{
		return new Dictionary<int, MessageHandler> { 
		{
			3702,
			(ISession session, IReceiveMessage data) =>
			{
				PuzzleEndRequest puzzleEndRequest = (PuzzleEndRequest)data;
				return CS_puzzleEnd(session, puzzleEndRequest.cid, puzzleEndRequest.complete, puzzleEndRequest.clues);
			}
		} };
	}

	Dictionary<int, Func<IReceiveMessage>> INetServerModule.GetModuleRequest()
	{
		return new Dictionary<int, Func<IReceiveMessage>> { 
		{
			3702,
			() => new PuzzleEndRequest()
		} };
	}

	protected PuzzleEndResult CS_puzzleEnd(ISession session, int cid, bool complete, List<int> clues);

	PuzzleEndResult SC_puzzleEndResult(Task<PuzzleEndResult> future)
	{
		return new PuzzleEndResult(future);
	}

	PuzzleEndResult SC_puzzleEndResult(int code, List<ItemShowPOD> awards, List<ItemShowPOD> clueItems)
	{
		return new PuzzleEndResult(code, awards, clueItems);
	}

	PuzzleEndResult SC_puzzleEndResult(int code)
	{
		return new PuzzleEndResult(code);
	}

	bool SC_notifyStartPuzzle(ISession session, int cid)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyStartPuzzle(cid));
	}

	void SC_notifyStartPuzzle_Broadcast(List<ISession> sessions, int cid)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyStartPuzzle(cid));
	}
}
