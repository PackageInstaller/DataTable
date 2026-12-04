using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Server;

public interface SNetActivity : INetServerModule
{
	public class SignInResult : MessageResult
	{
		private int signInfo;

		private int signInTotalCount;

		private List<ItemShowPOD> shows;

		public SignInResult(Task<SignInResult> future)
			: base(future)
		{
		}

		public SignInResult(int code)
			: base(code)
		{
		}

		public new SignInResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal SignInResult(int code, int signInfo, int signInTotalCount, List<ItemShowPOD> shows)
		{
			base.code = code;
			this.signInfo = signInfo;
			this.signInTotalCount = signInTotalCount;
			this.shows = ((shows == null) ? null : new List<ItemShowPOD>(shows));
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<SignInResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 3304;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 3304;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_int(signInfo);
			outputStream.Write_int(signInTotalCount);
			outputStream.Write_list_pod(shows);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Activity.SC_signInResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", signInfo=");
			stringBuilder.Append(signInfo);
			stringBuilder.Append(", signInTotalCount=");
			stringBuilder.Append(signInTotalCount);
			stringBuilder.Append(", shows=");
			stringBuilder.Append(ListExtensions.ToString(shows));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class ReSignInResult : MessageResult
	{
		private int signInfo;

		private int signInTotalCount;

		private List<ItemShowPOD> shows;

		public ReSignInResult(Task<ReSignInResult> future)
			: base(future)
		{
		}

		public ReSignInResult(int code)
			: base(code)
		{
		}

		public new ReSignInResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal ReSignInResult(int code, int signInfo, int signInTotalCount, List<ItemShowPOD> shows)
		{
			base.code = code;
			this.signInfo = signInfo;
			this.signInTotalCount = signInTotalCount;
			this.shows = ((shows == null) ? null : new List<ItemShowPOD>(shows));
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<ReSignInResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 3305;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 3305;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_int(signInfo);
			outputStream.Write_int(signInTotalCount);
			outputStream.Write_list_pod(shows);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Activity.SC_reSignInResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", signInfo=");
			stringBuilder.Append(signInfo);
			stringBuilder.Append(", signInTotalCount=");
			stringBuilder.Append(signInTotalCount);
			stringBuilder.Append(", shows=");
			stringBuilder.Append(ListExtensions.ToString(shows));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifySignInfo : MessageNotify
	{
		private int signInfo;

		public NotifySignInfo(int signInfo)
		{
			this.signInfo = signInfo;
		}

		public override int GetMessageId()
		{
			return 3306;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 3306;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(signInfo);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Activity.SC_notifySignInfo { ");
			stringBuilder.Append("signInfo=");
			stringBuilder.Append(signInfo);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	private class SignInRequest : IReceiveMessage, IMessage
	{
		public void FromPackage(ReceivePackage package)
		{
			_ = package.InputStream;
		}

		public int GetMessageId()
		{
			return 3302;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Activity.signIn");
			return stringBuilder.ToString();
		}
	}

	private class ReSignInRequest : IReceiveMessage, IMessage
	{
		internal int dayOfMonth;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			dayOfMonth = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 3303;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Activity.reSignIn");
			stringBuilder.Append(", dayOfMonth=");
			stringBuilder.Append(dayOfMonth);
			return stringBuilder.ToString();
		}
	}

	Dictionary<int, MessageHandler> INetServerModule.GetModuleFunction()
	{
		return new Dictionary<int, MessageHandler>
		{
			{
				3302,
				(ISession session, IReceiveMessage data) =>
				{
					_ = (SignInRequest)data;
					return CS_signIn(session);
				}
			},
			{
				3303,
				(ISession session, IReceiveMessage data) =>
				{
					ReSignInRequest reSignInRequest = (ReSignInRequest)data;
					return CS_reSignIn(session, reSignInRequest.dayOfMonth);
				}
			}
		};
	}

	Dictionary<int, Func<IReceiveMessage>> INetServerModule.GetModuleRequest()
	{
		return new Dictionary<int, Func<IReceiveMessage>>
		{
			{
				3302,
				() => new SignInRequest()
			},
			{
				3303,
				() => new ReSignInRequest()
			}
		};
	}

	protected SignInResult CS_signIn(ISession session);

	protected ReSignInResult CS_reSignIn(ISession session, int dayOfMonth);

	SignInResult SC_signInResult(Task<SignInResult> future)
	{
		return new SignInResult(future);
	}

	SignInResult SC_signInResult(int code, int signInfo, int signInTotalCount, List<ItemShowPOD> shows)
	{
		return new SignInResult(code, signInfo, signInTotalCount, shows);
	}

	SignInResult SC_signInResult(int code)
	{
		return new SignInResult(code);
	}

	ReSignInResult SC_reSignInResult(Task<ReSignInResult> future)
	{
		return new ReSignInResult(future);
	}

	ReSignInResult SC_reSignInResult(int code, int signInfo, int signInTotalCount, List<ItemShowPOD> shows)
	{
		return new ReSignInResult(code, signInfo, signInTotalCount, shows);
	}

	ReSignInResult SC_reSignInResult(int code)
	{
		return new ReSignInResult(code);
	}

	bool SC_notifySignInfo(ISession session, int signInfo)
	{
		return NetProtocolHelper.SendMessage(session, new NotifySignInfo(signInfo));
	}

	void SC_notifySignInfo_Broadcast(List<ISession> sessions, int signInfo)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifySignInfo(signInfo));
	}
}
