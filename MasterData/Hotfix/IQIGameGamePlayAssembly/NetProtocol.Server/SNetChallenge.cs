using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Server;

public interface SNetChallenge : INetServerModule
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
			return 3504;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 3504;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Challenge.SC_challengeResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class MopupResult : MessageResult
	{
		private List<ItemShowPOD> rewards;

		public MopupResult(Task<MopupResult> future)
			: base(future)
		{
		}

		public MopupResult(int code)
			: base(code)
		{
		}

		public new MopupResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal MopupResult(int code, List<ItemShowPOD> rewards)
		{
			base.code = code;
			this.rewards = ((rewards == null) ? null : new List<ItemShowPOD>(rewards));
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<MopupResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 3505;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 3505;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_list_pod(rewards);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Challenge.SC_mopupResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", rewards=");
			stringBuilder.Append(ListExtensions.ToString(rewards));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	private class ChallengeRequest : IReceiveMessage, IMessage
	{
		internal int levelCid;

		internal int formId;

		internal int count;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			levelCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			formId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			count = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 3502;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Challenge.challenge");
			stringBuilder.Append(", levelCid=");
			stringBuilder.Append(levelCid);
			stringBuilder.Append(", formId=");
			stringBuilder.Append(formId);
			stringBuilder.Append(", count=");
			stringBuilder.Append(count);
			return stringBuilder.ToString();
		}
	}

	private class MopupRequest : IReceiveMessage, IMessage
	{
		internal int levelCid;

		internal int count;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			levelCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			count = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 3503;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Challenge.mopup");
			stringBuilder.Append(", levelCid=");
			stringBuilder.Append(levelCid);
			stringBuilder.Append(", count=");
			stringBuilder.Append(count);
			return stringBuilder.ToString();
		}
	}

	Dictionary<int, MessageHandler> INetServerModule.GetModuleFunction()
	{
		return new Dictionary<int, MessageHandler>
		{
			{
				3502,
				(ISession session, IReceiveMessage data) =>
				{
					ChallengeRequest challengeRequest = (ChallengeRequest)data;
					return CS_challenge(session, challengeRequest.levelCid, challengeRequest.formId, challengeRequest.count);
				}
			},
			{
				3503,
				(ISession session, IReceiveMessage data) =>
				{
					MopupRequest mopupRequest = (MopupRequest)data;
					return CS_mopup(session, mopupRequest.levelCid, mopupRequest.count);
				}
			}
		};
	}

	Dictionary<int, Func<IReceiveMessage>> INetServerModule.GetModuleRequest()
	{
		return new Dictionary<int, Func<IReceiveMessage>>
		{
			{
				3502,
				() => new ChallengeRequest()
			},
			{
				3503,
				() => new MopupRequest()
			}
		};
	}

	protected ChallengeResult CS_challenge(ISession session, int levelCid, int formId, int count);

	protected MopupResult CS_mopup(ISession session, int levelCid, int count);

	ChallengeResult SC_challengeResult(Task<ChallengeResult> future)
	{
		return new ChallengeResult(future);
	}

	ChallengeResult SC_challengeResult(int code)
	{
		return new ChallengeResult(code);
	}

	MopupResult SC_mopupResult(Task<MopupResult> future)
	{
		return new MopupResult(future);
	}

	MopupResult SC_mopupResult(int code, List<ItemShowPOD> rewards)
	{
		return new MopupResult(code, rewards);
	}

	MopupResult SC_mopupResult(int code)
	{
		return new MopupResult(code);
	}
}
