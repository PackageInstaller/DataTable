using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;

namespace NetProtocol.Server;

public interface SNetOpEventWorldBoss : INetServerModule
{
	public class ChallengeResult : MessageResult
	{
		public ChallengeResult(Task<ChallengeResult> future)
			: base(future)
		{
		}

		public ChallengeResult(int code)
			: base(code)
		{
		}

		public new ChallengeResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<ChallengeResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 10303;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 10303;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("OpEventWorldBoss.SC_challengeResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	private class ChallengeRequest : IReceiveMessage, IMessage
	{
		internal int eventId;

		internal int formId;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			eventId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			formId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 10302;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("OpEventWorldBoss.challenge");
			stringBuilder.Append(", eventId=");
			stringBuilder.Append(eventId);
			stringBuilder.Append(", formId=");
			stringBuilder.Append(formId);
			return stringBuilder.ToString();
		}
	}

	Dictionary<int, MessageHandler> INetServerModule.GetModuleFunction()
	{
		return new Dictionary<int, MessageHandler> { 
		{
			10302,
			(ISession session, IReceiveMessage data) =>
			{
				ChallengeRequest challengeRequest = (ChallengeRequest)data;
				return CS_challenge(session, challengeRequest.eventId, challengeRequest.formId);
			}
		} };
	}

	Dictionary<int, Func<IReceiveMessage>> INetServerModule.GetModuleRequest()
	{
		return new Dictionary<int, Func<IReceiveMessage>> { 
		{
			10302,
			() => new ChallengeRequest()
		} };
	}

	protected ChallengeResult CS_challenge(ISession session, int eventId, int formId);

	ChallengeResult SC_challengeResult(Task<ChallengeResult> future)
	{
		return new ChallengeResult(future);
	}

	ChallengeResult SC_challengeResult(int code)
	{
		return new ChallengeResult(code);
	}
}
