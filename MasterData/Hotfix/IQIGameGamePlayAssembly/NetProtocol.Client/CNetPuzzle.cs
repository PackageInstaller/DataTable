using System.Collections.Generic;
using System.Text;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Client;

public interface CNetPuzzle : INetClientModule
{
	public struct PuzzleEndResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public List<ItemShowPOD> awards;

		public List<ItemShowPOD> clueItems;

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
			awards = (inputStream.HasRemaining() ? inputStream.Read_list_pod(ItemShowPOD.DynamicFactory) : null);
			clueItems = (inputStream.HasRemaining() ? inputStream.Read_list_pod(ItemShowPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 3703;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Puzzle.puzzleEndResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", awards=");
			stringBuilder.Append(ListExtensions.ToString(awards));
			stringBuilder.Append(", clueItems=");
			stringBuilder.Append(ListExtensions.ToString(clueItems));
			return stringBuilder.ToString();
		}
	}

	public struct NotifyStartPuzzleData : IReceiveMessage, IMessage
	{
		public int cid;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			cid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 3704;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Puzzle.notifyStartPuzzle");
			stringBuilder.Append(", cid=");
			stringBuilder.Append(cid);
			return stringBuilder.ToString();
		}
	}

	ISession GetSession();

	Dictionary<int, Package2MessageWrapper> INetClientModule.GetModuleFunction()
	{
		MessageWrapper.MessageFunction puzzleEndResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<PuzzleEndResultData> messageWrapper = (MessageWrapper<PuzzleEndResultData>)wrapper;
			SC_puzzleEndResult(session, ref messageWrapper.message);
			MessageWrapperPool<PuzzleEndResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyStartPuzzle_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyStartPuzzleData> messageWrapper = (MessageWrapper<NotifyStartPuzzleData>)wrapper;
			SC_notifyStartPuzzle(session, messageWrapper.message.cid);
			MessageWrapperPool<NotifyStartPuzzleData>.Put(messageWrapper);
		};
		return new Dictionary<int, Package2MessageWrapper>
		{
			{
				3703,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<PuzzleEndResultData> messageWrapper = MessageWrapperPool<PuzzleEndResultData>.Get();
					messageWrapper.Init(session, puzzleEndResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				3704,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyStartPuzzleData> messageWrapper = MessageWrapperPool<NotifyStartPuzzleData>.Get();
					messageWrapper.Init(session, notifyStartPuzzle_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			}
		};
	}

	void SC_puzzleEndResult(ISession session, ref PuzzleEndResultData message)
	{
		_SC_puzzleEndResult(session, ref message);
	}

	void _SC_puzzleEndResult(ISession session, ref PuzzleEndResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(3703, message.code);
		Singleton<MsgAsyncAwaiter<PuzzleEndResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	protected void SC_notifyStartPuzzle(ISession session, int cid);

	UniTask<PuzzleEndResultData> CS_puzzleEnd(int cid, bool complete, List<int> clues)
	{
		return _CS_puzzleEnd(cid, complete, clues);
	}

	UniTask<PuzzleEndResultData> _CS_puzzleEnd(int cid, bool complete, List<int> clues)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<PuzzleEndResultData>(default);
		}
		UniTask<PuzzleEndResultData> result = Singleton<MsgAsyncAwaiter<PuzzleEndResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_puzzleEnd(cid, complete, clues));
			NetProtocolHelper.beginCallRequest?.Invoke(3703);
		}
		return result;
	}

	static SendPackage Pack_for_puzzleEnd(int cid, bool complete, List<int> clues)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 3702;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(cid);
		outputStream.Write_boolean(complete);
		outputStream.Write_list_int(clues);
		return sendPackage;
	}
}
