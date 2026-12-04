using System.Collections.Generic;
using System.Text;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;

namespace NetProtocol.Client;

public interface CNetGameCmd : INetClientModule
{
	public struct ExecResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public string result;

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
			result = (inputStream.HasRemaining() ? inputStream.Read_string() : null);
		}

		public int GetMessageId()
		{
			return 1403;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("GameCmd.execResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", result=");
			stringBuilder.Append(result);
			return stringBuilder.ToString();
		}
	}

	ISession GetSession();

	Dictionary<int, Package2MessageWrapper> INetClientModule.GetModuleFunction()
	{
		MessageWrapper.MessageFunction execResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<ExecResultData> messageWrapper = (MessageWrapper<ExecResultData>)wrapper;
			SC_execResult(session, ref messageWrapper.message);
			MessageWrapperPool<ExecResultData>.Put(messageWrapper);
		};
		return new Dictionary<int, Package2MessageWrapper> { 
		{
			1403,
			(ISession session, ReceivePackage package) =>
			{
				MessageWrapper<ExecResultData> messageWrapper = MessageWrapperPool<ExecResultData>.Get();
				messageWrapper.Init(session, execResult_Delegate);
				messageWrapper.FromPackage(package);
				return messageWrapper;
			}
		} };
	}

	void SC_execResult(ISession session, ref ExecResultData message)
	{
		_SC_execResult(session, ref message);
	}

	void _SC_execResult(ISession session, ref ExecResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1403, message.code);
		Singleton<MsgAsyncAwaiter<ExecResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	UniTask<ExecResultData> CS_exec(string cmd, string args)
	{
		return _CS_exec(cmd, args);
	}

	UniTask<ExecResultData> _CS_exec(string cmd, string args)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<ExecResultData>(default);
		}
		UniTask<ExecResultData> result = Singleton<MsgAsyncAwaiter<ExecResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_exec(cmd, args));
			NetProtocolHelper.beginCallRequest?.Invoke(1403);
		}
		return result;
	}

	static SendPackage Pack_for_exec(string cmd, string args)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1402;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_string(cmd);
		outputStream.Write_string(args);
		return sendPackage;
	}
}
