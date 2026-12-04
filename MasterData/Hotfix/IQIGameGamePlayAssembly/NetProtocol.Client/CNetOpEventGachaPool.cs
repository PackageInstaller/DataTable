using System.Collections.Generic;
using System.Text;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Client;

public interface CNetOpEventGachaPool : INetClientModule
{
	public struct DrawResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public int awardsId;

		public List<ItemShowPOD> list;

		public OperationEventDataPOD pod;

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
			awardsId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			list = (inputStream.HasRemaining() ? inputStream.Read_list_pod(ItemShowPOD.DynamicFactory) : null);
			pod = (inputStream.HasRemaining() ? inputStream.Read_pod(OperationEventDataPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 10203;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("OpEventGachaPool.drawResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", awardsId=");
			stringBuilder.Append(awardsId);
			stringBuilder.Append(", list=");
			stringBuilder.Append(ListExtensions.ToString(list));
			stringBuilder.Append(", pod=");
			stringBuilder.Append(pod);
			return stringBuilder.ToString();
		}
	}

	public struct RefreshResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public OperationEventDataPOD pod;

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
			pod = (inputStream.HasRemaining() ? inputStream.Read_pod(OperationEventDataPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 10205;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("OpEventGachaPool.refreshResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", pod=");
			stringBuilder.Append(pod);
			return stringBuilder.ToString();
		}
	}

	ISession GetSession();

	Dictionary<int, Package2MessageWrapper> INetClientModule.GetModuleFunction()
	{
		MessageWrapper.MessageFunction drawResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<DrawResultData> messageWrapper = (MessageWrapper<DrawResultData>)wrapper;
			SC_drawResult(session, ref messageWrapper.message);
			MessageWrapperPool<DrawResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction refreshResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<RefreshResultData> messageWrapper = (MessageWrapper<RefreshResultData>)wrapper;
			SC_refreshResult(session, ref messageWrapper.message);
			MessageWrapperPool<RefreshResultData>.Put(messageWrapper);
		};
		return new Dictionary<int, Package2MessageWrapper>
		{
			{
				10203,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<DrawResultData> messageWrapper = MessageWrapperPool<DrawResultData>.Get();
					messageWrapper.Init(session, drawResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				10205,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<RefreshResultData> messageWrapper = MessageWrapperPool<RefreshResultData>.Get();
					messageWrapper.Init(session, refreshResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			}
		};
	}

	void SC_drawResult(ISession session, ref DrawResultData message)
	{
		_SC_drawResult(session, ref message);
	}

	void _SC_drawResult(ISession session, ref DrawResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(10203, message.code);
		Singleton<MsgAsyncAwaiter<DrawResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_refreshResult(ISession session, ref RefreshResultData message)
	{
		_SC_refreshResult(session, ref message);
	}

	void _SC_refreshResult(ISession session, ref RefreshResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(10205, message.code);
		Singleton<MsgAsyncAwaiter<RefreshResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	UniTask<DrawResultData> CS_draw(int eventId)
	{
		return _CS_draw(eventId);
	}

	UniTask<DrawResultData> _CS_draw(int eventId)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<DrawResultData>(default);
		}
		UniTask<DrawResultData> result = Singleton<MsgAsyncAwaiter<DrawResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_draw(eventId));
			NetProtocolHelper.beginCallRequest?.Invoke(10203);
		}
		return result;
	}

	static SendPackage Pack_for_draw(int eventId)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 10202;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(eventId);
		return sendPackage;
	}

	UniTask<RefreshResultData> CS_refresh(int eventId)
	{
		return _CS_refresh(eventId);
	}

	UniTask<RefreshResultData> _CS_refresh(int eventId)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<RefreshResultData>(default);
		}
		UniTask<RefreshResultData> result = Singleton<MsgAsyncAwaiter<RefreshResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_refresh(eventId));
			NetProtocolHelper.beginCallRequest?.Invoke(10205);
		}
		return result;
	}

	static SendPackage Pack_for_refresh(int eventId)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 10204;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(eventId);
		return sendPackage;
	}
}
