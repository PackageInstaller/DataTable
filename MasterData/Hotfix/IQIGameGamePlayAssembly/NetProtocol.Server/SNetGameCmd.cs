using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;

namespace NetProtocol.Server;

public interface SNetGameCmd : INetServerModule
{
	public class ExecResult : MessageResult
	{
		private string result;

		public ExecResult(Task<ExecResult> future)
			: base(future)
		{
		}

		public ExecResult(int code)
			: base(code)
		{
		}

		public new ExecResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal ExecResult(int code, string result)
		{
			base.code = code;
			this.result = result;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<ExecResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1403;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1403;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_string(result);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("GameCmd.SC_execResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", result=");
			stringBuilder.Append(result);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	private class ExecRequest : IReceiveMessage, IMessage
	{
		internal string cmd;

		internal string args;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			cmd = (inputStream.HasRemaining() ? inputStream.Read_string() : null);
			args = (inputStream.HasRemaining() ? inputStream.Read_string() : null);
		}

		public int GetMessageId()
		{
			return 1402;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("GameCmd.exec");
			stringBuilder.Append(", cmd=");
			stringBuilder.Append(cmd);
			stringBuilder.Append(", args=");
			stringBuilder.Append(args);
			return stringBuilder.ToString();
		}
	}

	Dictionary<int, MessageHandler> INetServerModule.GetModuleFunction()
	{
		return new Dictionary<int, MessageHandler> { 
		{
			1402,
			(ISession session, IReceiveMessage data) =>
			{
				ExecRequest execRequest = (ExecRequest)data;
				return CS_exec(session, execRequest.cmd, execRequest.args);
			}
		} };
	}

	Dictionary<int, Func<IReceiveMessage>> INetServerModule.GetModuleRequest()
	{
		return new Dictionary<int, Func<IReceiveMessage>> { 
		{
			1402,
			() => new ExecRequest()
		} };
	}

	protected ExecResult CS_exec(ISession session, string cmd, string args);

	ExecResult SC_execResult(Task<ExecResult> future)
	{
		return new ExecResult(future);
	}

	ExecResult SC_execResult(int code, string result)
	{
		return new ExecResult(code, result);
	}

	ExecResult SC_execResult(int code)
	{
		return new ExecResult(code);
	}
}
